using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/BatExplodeComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class BatExplodeComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnUpdate = "OnUpdate";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName DistanceToExplode = "DistanceToExplode";

		public static readonly StringName GravityScale = "GravityScale";

		public static readonly StringName FuseAudioPlayer = "FuseAudioPlayer";

		public static readonly StringName FuseParticles = "FuseParticles";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public float DistanceToExplode = 3f;

	[Export(PropertyHint.None, "")]
	public float GravityScale = 0.5f;

	[Export(PropertyHint.None, "")]
	public AudioStreamPlayer3D FuseAudioPlayer;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D FuseParticles;

	private NetworkVarBool _hasTarget = new NetworkVarBool();

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_hasTarget);
		_hasTarget.OnValueChanged += delegate(bool b)
		{
			if (b)
			{
				Entity.ExplosionComponent.StartDetonation();
				FuseAudioPlayer.Play();
				if (FuseParticles.IsValid())
				{
					FuseParticles.Emitting = true;
				}
			}
			else
			{
				Entity.ExplosionComponent.StopDetonation();
				FuseAudioPlayer.Stop();
				if (FuseParticles.IsValid())
				{
					FuseParticles.Emitting = false;
				}
			}
		};
	}

	public void OnStart()
	{
		ExplosionComponent explosionComponent = Entity.ExplosionComponent;
		explosionComponent.OnExplosion = (Action<ExplosionComponent>)Delegate.Combine(explosionComponent.OnExplosion, (Action<ExplosionComponent>)delegate
		{
			FuseAudioPlayer.Stop();
			if (FuseParticles.IsValid())
			{
				FuseParticles.Emitting = false;
			}
			if (Entity.NetworkComponent.HasAuthority())
			{
				Entity.DeathComponent.Kill();
			}
		});
		PickaxeHittableComponent pickaxeHittableComponent = Entity.PickaxeHittableComponent;
		pickaxeHittableComponent.OnHit = (Action<Vector3, IEntity>)Delegate.Combine(pickaxeHittableComponent.OnHit, (Action<Vector3, IEntity>)delegate
		{
			if (Entity.NetworkComponent.HasAuthority())
			{
				_hasTarget.Value = true;
			}
		});
	}

	public void OnUpdate(double delta)
	{
		if (Entity.NetworkComponent.HasAuthority() && Entity.BatFlyingMovementComponent.HasTarget && Entity.BatFlyingMovementComponent.Target.IsValid())
		{
			Node3D entity = GetEntity<Node3D>();
			if (entity.IsValid() && Entity.BatFlyingMovementComponent.Target.GlobalPosition.DistanceTo(entity.GlobalPosition) < DistanceToExplode)
			{
				_hasTarget.Value = true;
			}
		}
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(4)
		{
			new MethodInfo(MethodName.OnReady, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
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
		if (method == MethodName.OnUpdate && args.Count == 1)
		{
			OnUpdate(VariantUtils.ConvertTo<double>(in args[0]));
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
		if (method == MethodName.OnUpdate)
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
		if (name == PropertyName.DistanceToExplode)
		{
			DistanceToExplode = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.GravityScale)
		{
			GravityScale = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.FuseAudioPlayer)
		{
			FuseAudioPlayer = VariantUtils.ConvertTo<AudioStreamPlayer3D>(in value);
			return true;
		}
		if (name == PropertyName.FuseParticles)
		{
			FuseParticles = VariantUtils.ConvertTo<GpuParticles3D>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.DistanceToExplode)
		{
			value = VariantUtils.CreateFrom(in DistanceToExplode);
			return true;
		}
		if (name == PropertyName.GravityScale)
		{
			value = VariantUtils.CreateFrom(in GravityScale);
			return true;
		}
		if (name == PropertyName.FuseAudioPlayer)
		{
			value = VariantUtils.CreateFrom(in FuseAudioPlayer);
			return true;
		}
		if (name == PropertyName.FuseParticles)
		{
			value = VariantUtils.CreateFrom(in FuseParticles);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, PropertyName.DistanceToExplode, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.GravityScale, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.FuseAudioPlayer, PropertyHint.NodeType, "AudioStreamPlayer3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.FuseParticles, PropertyHint.NodeType, "GPUParticles3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.DistanceToExplode, Variant.From(in DistanceToExplode));
		info.AddProperty(PropertyName.GravityScale, Variant.From(in GravityScale));
		info.AddProperty(PropertyName.FuseAudioPlayer, Variant.From(in FuseAudioPlayer));
		info.AddProperty(PropertyName.FuseParticles, Variant.From(in FuseParticles));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.DistanceToExplode, out var value))
		{
			DistanceToExplode = value.As<float>();
		}
		if (info.TryGetProperty(PropertyName.GravityScale, out var value2))
		{
			GravityScale = value2.As<float>();
		}
		if (info.TryGetProperty(PropertyName.FuseAudioPlayer, out var value3))
		{
			FuseAudioPlayer = value3.As<AudioStreamPlayer3D>();
		}
		if (info.TryGetProperty(PropertyName.FuseParticles, out var value4))
		{
			FuseParticles = value4.As<GpuParticles3D>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.BatExplodeComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public LifecycleUpdateType GetUpdateType()
	{
		return LifecycleUpdateType.Update;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ProcessNotification(int what)
	{
		LifecycleHelper.ProcessNotification(this, this, what);
	}
}
