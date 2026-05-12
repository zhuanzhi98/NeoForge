using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/PlayerTeleportEffectComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class PlayerTeleportEffectComponent : Node3D, IComponent, ILifecycleHandler
{
	public new class MethodName : Node3D.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName PlayEffect = "PlayEffect";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node3D.PropertyName
	{
		public static readonly StringName AudioPlayer = "AudioPlayer";

		public static readonly StringName Particles = "Particles";

		public static readonly StringName ParticleSpeedScale = "ParticleSpeedScale";

		public static readonly StringName EffectCurve = "EffectCurve";

		public static readonly StringName WormHoleAnimationPreloadTime = "WormHoleAnimationPreloadTime";
	}

	public new class SignalName : Node3D.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public AudioStreamPlayer3D AudioPlayer;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D Particles;

	[Export(PropertyHint.None, "")]
	public Vector2 ParticleSpeedScale = new Vector2(0.8f, 2f);

	[Export(PropertyHint.None, "")]
	public Curve EffectCurve;

	[Export(PropertyHint.None, "")]
	public float WormHoleAnimationPreloadTime = 0.5f;

	private JobHandle _spawnJob;

	private NetworkVarBool _effectActive = new NetworkVarBool();

	private NetworkVarFloat _effectSpeedScale = new NetworkVarFloat();

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_effectActive);
		Entity.NetworkComponent.RegisterVar(_effectSpeedScale);
		_effectActive.OnValueChanged += delegate(bool b)
		{
			Particles.Emitting = b;
			AudioPlayer.Playing = b;
		};
		_effectSpeedScale.OnValueChanged += delegate(float f)
		{
			Particles.SpeedScale = Mathf.Lerp(ParticleSpeedScale.X, ParticleSpeedScale.Y, EffectCurve.Sample(f));
			Particles.AmountRatio = EffectCurve.Sample(f);
		};
	}

	public void OnStart()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	public void OnDestroy()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
		Job.Cancel(ref _spawnJob);
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 144 && Entity.NetworkComponent.HasAuthority())
		{
			PlayEffect(eventData.GetEvent<NetworkEvent<float>>().Value);
		}
	}

	public void PlayEffect(float duration)
	{
		WaitJob.Create(delegate
		{
			if (this.IsValid())
			{
				Player entity = GetEntity<Player>();
				ExplosionManager.Instance.PlayWormholeAnimation(entity.GlobalPosition + entity.PlayerHeight * Vector3.Up * 0.5f);
			}
		}, duration - WormHoleAnimationPreloadTime);
		if (!Entity.NetworkComponent.HasAuthority())
		{
			Entity.NetworkComponent.SendEvent(144, new NetworkEvent<float>(duration), NetworkMessageSendOption.Reliable, "Constants.EventIdRequestStartTeleportEffect");
			return;
		}
		_effectSpeedScale.Value = ParticleSpeedScale.X;
		_effectActive.Value = true;
		_spawnJob = LerpJob.Create(delegate(LerpJob j, float p)
		{
			_effectSpeedScale.Value = p;
		}, delegate
		{
			_effectSpeedScale.Value = ParticleSpeedScale.X;
			_effectActive.Value = false;
		}, duration, delegate
		{
			_effectSpeedScale.Value = ParticleSpeedScale.X;
			_effectActive.Value = false;
		});
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(5)
		{
			new MethodInfo(MethodName.OnReady, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.PlayEffect, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "duration", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName._Notification, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "what", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.OnReady && args.Count == 0)
		{
			OnReady();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnStart && args.Count == 0)
		{
			OnStart();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnDestroy && args.Count == 0)
		{
			OnDestroy();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.PlayEffect && args.Count == 1)
		{
			PlayEffect(VariantUtils.ConvertTo<float>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._Notification && args.Count == 1)
		{
			_Notification(VariantUtils.ConvertTo<int>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName.OnReady)
		{
			return true;
		}
		if (method == MethodName.OnStart)
		{
			return true;
		}
		if (method == MethodName.OnDestroy)
		{
			return true;
		}
		if (method == MethodName.PlayEffect)
		{
			return true;
		}
		if (method == MethodName._Notification)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.AudioPlayer)
		{
			AudioPlayer = VariantUtils.ConvertTo<AudioStreamPlayer3D>(in value);
			return true;
		}
		if (name == PropertyName.Particles)
		{
			Particles = VariantUtils.ConvertTo<GpuParticles3D>(in value);
			return true;
		}
		if (name == PropertyName.ParticleSpeedScale)
		{
			ParticleSpeedScale = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == PropertyName.EffectCurve)
		{
			EffectCurve = VariantUtils.ConvertTo<Curve>(in value);
			return true;
		}
		if (name == PropertyName.WormHoleAnimationPreloadTime)
		{
			WormHoleAnimationPreloadTime = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.AudioPlayer)
		{
			value = VariantUtils.CreateFrom(in AudioPlayer);
			return true;
		}
		if (name == PropertyName.Particles)
		{
			value = VariantUtils.CreateFrom(in Particles);
			return true;
		}
		if (name == PropertyName.ParticleSpeedScale)
		{
			value = VariantUtils.CreateFrom(in ParticleSpeedScale);
			return true;
		}
		if (name == PropertyName.EffectCurve)
		{
			value = VariantUtils.CreateFrom(in EffectCurve);
			return true;
		}
		if (name == PropertyName.WormHoleAnimationPreloadTime)
		{
			value = VariantUtils.CreateFrom(in WormHoleAnimationPreloadTime);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.AudioPlayer, PropertyHint.NodeType, "AudioStreamPlayer3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Particles, PropertyHint.NodeType, "GPUParticles3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector2, PropertyName.ParticleSpeedScale, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.EffectCurve, PropertyHint.ResourceType, "Curve", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.WormHoleAnimationPreloadTime, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.AudioPlayer, Variant.From(in AudioPlayer));
		info.AddProperty(PropertyName.Particles, Variant.From(in Particles));
		info.AddProperty(PropertyName.ParticleSpeedScale, Variant.From(in ParticleSpeedScale));
		info.AddProperty(PropertyName.EffectCurve, Variant.From(in EffectCurve));
		info.AddProperty(PropertyName.WormHoleAnimationPreloadTime, Variant.From(in WormHoleAnimationPreloadTime));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.AudioPlayer, out var value))
		{
			AudioPlayer = value.As<AudioStreamPlayer3D>();
		}
		if (info.TryGetProperty(PropertyName.Particles, out var value2))
		{
			Particles = value2.As<GpuParticles3D>();
		}
		if (info.TryGetProperty(PropertyName.ParticleSpeedScale, out var value3))
		{
			ParticleSpeedScale = value3.As<Vector2>();
		}
		if (info.TryGetProperty(PropertyName.EffectCurve, out var value4))
		{
			EffectCurve = value4.As<Curve>();
		}
		if (info.TryGetProperty(PropertyName.WormHoleAnimationPreloadTime, out var value5))
		{
			WormHoleAnimationPreloadTime = value5.As<float>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.PlayerTeleportEffectComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public LifecycleUpdateType GetUpdateType()
	{
		return LifecycleUpdateType.None;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ProcessNotification(int what)
	{
		LifecycleHelper.ProcessNotification(this, this, what);
	}
}
