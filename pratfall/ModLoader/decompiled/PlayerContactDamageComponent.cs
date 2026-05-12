using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/PlayerContactDamageComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class PlayerContactDamageComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName ApplyDamageFrom = "ApplyDamageFrom";

		public static readonly StringName ShowDamageEffect = "ShowDamageEffect";

		public static readonly StringName OnUpdate = "OnUpdate";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName DamageInterval = "DamageInterval";

		public static readonly StringName DamageSound = "DamageSound";

		public static readonly StringName _currentTime = "_currentTime";

		public static readonly StringName _lastMaterial = "_lastMaterial";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public float DamageInterval = 0.5f;

	[Export(PropertyHint.None, "")]
	public AudioClip DamageSound;

	private float _currentTime;

	private MaterialConfig _lastMaterial;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	public void OnDestroy()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 128)
		{
			ShowDamageEffect();
		}
	}

	public void ApplyDamageFrom(MaterialConfig config, bool resetTime = true)
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			_lastMaterial = config;
			if (resetTime)
			{
				_currentTime = 0f;
			}
			Entity.HitPointsComponent.TakeDamage(config.Damage);
			Entity.NetworkComponent.SendEvent(128, default(NetworkEvent), NetworkMessageSendOption.Reliable, "Constants.EventIdContactDamage");
			ShowDamageEffect();
			PlayerHudController.Instance.ShowDamageVignette();
		}
	}

	private void ShowDamageEffect()
	{
		Node3D entity = GetEntity<Node3D>();
		DamageSound.Play(entity.GlobalPosition);
	}

	public void OnUpdate(double delta)
	{
		if (!Entity.NetworkComponent.HasAuthority() || Entity.DeathComponent.IsDead() || Entity.RagdollComponent.IsRagdollEnabled)
		{
			return;
		}
		MaterialConfig currentGroundMaterial = Entity.FirstPersonMovementComponent.CurrentGroundMaterial;
		if (!Entity.FirstPersonMovementComponent.IsGrounded)
		{
			return;
		}
		if (currentGroundMaterial != _lastMaterial)
		{
			_currentTime = 0f;
			_lastMaterial = currentGroundMaterial;
		}
		if (currentGroundMaterial.IsValid() && currentGroundMaterial.Damage > 0)
		{
			_currentTime += (float)delta;
			if (_currentTime > DamageInterval)
			{
				_currentTime -= DamageInterval;
				ApplyDamageFrom(currentGroundMaterial, resetTime: false);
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
		return new List<MethodInfo>(6)
		{
			new MethodInfo(MethodName.OnReady, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ApplyDamageFrom, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "config", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false),
				new PropertyInfo(Variant.Type.Bool, "resetTime", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.ShowDamageEffect, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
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
		if (method == MethodName.OnDestroy && args.Count == 0)
		{
			OnDestroy();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ApplyDamageFrom && args.Count == 2)
		{
			ApplyDamageFrom(VariantUtils.ConvertTo<MaterialConfig>(in args[0]), VariantUtils.ConvertTo<bool>(in args[1]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ShowDamageEffect && args.Count == 0)
		{
			ShowDamageEffect();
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
		if (method == MethodName.OnDestroy)
		{
			return true;
		}
		if (method == MethodName.ApplyDamageFrom)
		{
			return true;
		}
		if (method == MethodName.ShowDamageEffect)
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
		if (name == PropertyName.DamageInterval)
		{
			DamageInterval = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.DamageSound)
		{
			DamageSound = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName._currentTime)
		{
			_currentTime = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._lastMaterial)
		{
			_lastMaterial = VariantUtils.ConvertTo<MaterialConfig>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.DamageInterval)
		{
			value = VariantUtils.CreateFrom(in DamageInterval);
			return true;
		}
		if (name == PropertyName.DamageSound)
		{
			value = VariantUtils.CreateFrom(in DamageSound);
			return true;
		}
		if (name == PropertyName._currentTime)
		{
			value = VariantUtils.CreateFrom(in _currentTime);
			return true;
		}
		if (name == PropertyName._lastMaterial)
		{
			value = VariantUtils.CreateFrom(in _lastMaterial);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, PropertyName.DamageInterval, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.DamageSound, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName._currentTime, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._lastMaterial, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.DamageInterval, Variant.From(in DamageInterval));
		info.AddProperty(PropertyName.DamageSound, Variant.From(in DamageSound));
		info.AddProperty(PropertyName._currentTime, Variant.From(in _currentTime));
		info.AddProperty(PropertyName._lastMaterial, Variant.From(in _lastMaterial));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.DamageInterval, out var value))
		{
			DamageInterval = value.As<float>();
		}
		if (info.TryGetProperty(PropertyName.DamageSound, out var value2))
		{
			DamageSound = value2.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName._currentTime, out var value3))
		{
			_currentTime = value3.As<float>();
		}
		if (info.TryGetProperty(PropertyName._lastMaterial, out var value4))
		{
			_lastMaterial = value4.As<MaterialConfig>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.PlayerContactDamageComponent;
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
