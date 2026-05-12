using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/PlayerMaterialBootComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class PlayerMaterialBootComponent : Node3D, IComponent, ILifecycleHandler
{
	public new class MethodName : Node3D.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName RequestEnableForSeconds = "RequestEnableForSeconds";

		public static readonly StringName EnableForSeconds = "EnableForSeconds";

		public static readonly StringName OnPhysicsUpdate = "OnPhysicsUpdate";

		public static readonly StringName ApplyGround = "ApplyGround";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node3D.PropertyName
	{
		public static readonly StringName IsEnabled = "IsEnabled";

		public static readonly StringName Enabled = "Enabled";

		public static readonly StringName Material = "Material";

		public static readonly StringName OnlyChangeMaterial = "OnlyChangeMaterial";

		public static readonly StringName Radius = "Radius";

		public static readonly StringName GameplayTag = "GameplayTag";

		public static readonly StringName Identifier = "Identifier";

		public static readonly StringName DisableOnGameRestart = "DisableOnGameRestart";

		public static readonly StringName Particles = "Particles";

		public static readonly StringName OnEnabledClip = "OnEnabledClip";

		public static readonly StringName OnDisabledClip = "OnDisabledClip";

		public static readonly StringName _lastPosition = "_lastPosition";

		public static readonly StringName _wasGrounded = "_wasGrounded";
	}

	public new class SignalName : Node3D.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public bool Enabled;

	[Export(PropertyHint.None, "")]
	public MaterialConfig Material;

	[Export(PropertyHint.None, "")]
	public MaterialConfig OnlyChangeMaterial;

	[Export(PropertyHint.None, "")]
	public float Radius = 1f;

	[Export(PropertyHint.None, "")]
	public GameplayTag GameplayTag;

	[Export(PropertyHint.None, "")]
	public byte Identifier;

	[Export(PropertyHint.None, "")]
	public bool DisableOnGameRestart;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D Particles;

	[Export(PropertyHint.None, "")]
	public AudioClip OnEnabledClip;

	[Export(PropertyHint.None, "")]
	public AudioClip OnDisabledClip;

	private Vector3 _lastPosition;

	private bool _wasGrounded;

	private JobHandle _jobHandle;

	private NetworkVarBool _enabled = new NetworkVarBool();

	private IEntity __internalEntity;

	public bool IsEnabled => _enabled.Value;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_enabled);
		_enabled.OnValueChanged += delegate(bool b)
		{
			RigidBody3D entity = GetEntity<RigidBody3D>();
			if (b)
			{
				OnEnabledClip.Play(entity.GlobalPosition);
			}
			else
			{
				OnDisabledClip.Play(entity.GlobalPosition);
			}
			if (b && !Particles.IsEmitting())
			{
				Particles.Emitting = true;
			}
			else if (!b && Particles.IsEmitting())
			{
				Particles.Emitting = false;
			}
		};
	}

	public void OnStart()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
		GameEventBus.OnGameEventReceived += OnGameEventReceived;
	}

	public void OnDestroy()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
		GameEventBus.OnGameEventReceived -= OnGameEventReceived;
	}

	private void OnGameEventReceived(GameplayTag tag, IGameEvent eventData)
	{
		if (tag == GameplayTags.Game_Restart && DisableOnGameRestart)
		{
			Job.Cancel(ref _jobHandle);
			Enabled = false;
			if (Entity.NetworkComponent.HasAuthority())
			{
				_enabled.Value = false;
			}
		}
	}

	public void RequestEnableForSeconds(float seconds)
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			EnableForSeconds(seconds);
		}
		else
		{
			Entity.NetworkComponent.SendEvent(137, new NetworkEvent<byte, float>(Identifier, seconds), NetworkMessageSendOption.Reliable, "Constants.EventIdBootApplyStart");
		}
	}

	public void EnableForSeconds(float seconds)
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			Enabled = true;
			_enabled.Value = true;
			Job.Cancel(ref _jobHandle);
			_jobHandle = WaitJob.Create(delegate
			{
				Enabled = false;
				_enabled.Value = false;
			}, seconds);
		}
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 130)
		{
			NetworkEvent<byte, Vector3> networkEvent = eventData.GetEvent<NetworkEvent<byte, Vector3>>();
			if (networkEvent.Value1 == Identifier)
			{
				ApplyGround(networkEvent.Value2);
			}
		}
		if (eventId == 137)
		{
			NetworkEvent<byte, float> networkEvent2 = eventData.GetEvent<NetworkEvent<byte, float>>();
			if (networkEvent2.Value1 == Identifier)
			{
				EnableForSeconds(networkEvent2.Value2);
			}
		}
	}

	public void OnPhysicsUpdate(double delta)
	{
		RigidBody3DEntity entity = GetEntity<RigidBody3DEntity>();
		if (Entity.NetworkComponent.HasAuthority() && Enabled)
		{
			if (_wasGrounded != Entity.FirstPersonMovementComponent.IsGrounded)
			{
				_wasGrounded = Entity.FirstPersonMovementComponent.IsGrounded;
				ApplyGround(entity.GlobalPosition);
			}
			if (Entity.FirstPersonMovementComponent.IsGrounded && _lastPosition.DistanceSquaredTo(entity.GlobalPosition) > Radius * Radius / 4f)
			{
				_lastPosition = entity.GlobalPosition;
				ApplyGround(entity.GlobalPosition);
			}
		}
	}

	private void ApplyGround(Vector3 pos)
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			Entity.NetworkComponent.SendEvent(130, new NetworkEvent<byte, Vector3>(Identifier, pos), NetworkMessageSendOption.Reliable, "Constants.EventIdBootApply");
		}
		ProceduralCaveComponent.Instance.VoxelField.ChangeMaterialInSphere(pos, Radius, Material, (VoxelData voxel) => !OnlyChangeMaterial.IsValid() || voxel.materialId == OnlyChangeMaterial.MaterialId);
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(8)
		{
			new MethodInfo(MethodName.OnReady, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.RequestEnableForSeconds, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "seconds", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.EnableForSeconds, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "seconds", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.OnPhysicsUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.ApplyGround, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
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
		if (method == MethodName.RequestEnableForSeconds && args.Count == 1)
		{
			RequestEnableForSeconds(VariantUtils.ConvertTo<float>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.EnableForSeconds && args.Count == 1)
		{
			EnableForSeconds(VariantUtils.ConvertTo<float>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnPhysicsUpdate && args.Count == 1)
		{
			OnPhysicsUpdate(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ApplyGround && args.Count == 1)
		{
			ApplyGround(VariantUtils.ConvertTo<Vector3>(in args[0]));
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
		if (method == MethodName.RequestEnableForSeconds)
		{
			return true;
		}
		if (method == MethodName.EnableForSeconds)
		{
			return true;
		}
		if (method == MethodName.OnPhysicsUpdate)
		{
			return true;
		}
		if (method == MethodName.ApplyGround)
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
		if (name == PropertyName.Enabled)
		{
			Enabled = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.Material)
		{
			Material = VariantUtils.ConvertTo<MaterialConfig>(in value);
			return true;
		}
		if (name == PropertyName.OnlyChangeMaterial)
		{
			OnlyChangeMaterial = VariantUtils.ConvertTo<MaterialConfig>(in value);
			return true;
		}
		if (name == PropertyName.Radius)
		{
			Radius = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.GameplayTag)
		{
			GameplayTag = VariantUtils.ConvertTo<GameplayTag>(in value);
			return true;
		}
		if (name == PropertyName.Identifier)
		{
			Identifier = VariantUtils.ConvertTo<byte>(in value);
			return true;
		}
		if (name == PropertyName.DisableOnGameRestart)
		{
			DisableOnGameRestart = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.Particles)
		{
			Particles = VariantUtils.ConvertTo<GpuParticles3D>(in value);
			return true;
		}
		if (name == PropertyName.OnEnabledClip)
		{
			OnEnabledClip = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.OnDisabledClip)
		{
			OnDisabledClip = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName._lastPosition)
		{
			_lastPosition = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == PropertyName._wasGrounded)
		{
			_wasGrounded = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.IsEnabled)
		{
			value = VariantUtils.CreateFrom<bool>(IsEnabled);
			return true;
		}
		if (name == PropertyName.Enabled)
		{
			value = VariantUtils.CreateFrom(in Enabled);
			return true;
		}
		if (name == PropertyName.Material)
		{
			value = VariantUtils.CreateFrom(in Material);
			return true;
		}
		if (name == PropertyName.OnlyChangeMaterial)
		{
			value = VariantUtils.CreateFrom(in OnlyChangeMaterial);
			return true;
		}
		if (name == PropertyName.Radius)
		{
			value = VariantUtils.CreateFrom(in Radius);
			return true;
		}
		if (name == PropertyName.GameplayTag)
		{
			value = VariantUtils.CreateFrom(in GameplayTag);
			return true;
		}
		if (name == PropertyName.Identifier)
		{
			value = VariantUtils.CreateFrom(in Identifier);
			return true;
		}
		if (name == PropertyName.DisableOnGameRestart)
		{
			value = VariantUtils.CreateFrom(in DisableOnGameRestart);
			return true;
		}
		if (name == PropertyName.Particles)
		{
			value = VariantUtils.CreateFrom(in Particles);
			return true;
		}
		if (name == PropertyName.OnEnabledClip)
		{
			value = VariantUtils.CreateFrom(in OnEnabledClip);
			return true;
		}
		if (name == PropertyName.OnDisabledClip)
		{
			value = VariantUtils.CreateFrom(in OnDisabledClip);
			return true;
		}
		if (name == PropertyName._lastPosition)
		{
			value = VariantUtils.CreateFrom(in _lastPosition);
			return true;
		}
		if (name == PropertyName._wasGrounded)
		{
			value = VariantUtils.CreateFrom(in _wasGrounded);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Bool, PropertyName.Enabled, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Material, PropertyHint.ResourceType, "MaterialConfig", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.OnlyChangeMaterial, PropertyHint.ResourceType, "MaterialConfig", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.Radius, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.GameplayTag, PropertyHint.ResourceType, "GameplayTag", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.Identifier, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.DisableOnGameRestart, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Particles, PropertyHint.NodeType, "GPUParticles3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.OnEnabledClip, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.OnDisabledClip, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector3, PropertyName._lastPosition, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName._wasGrounded, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName.IsEnabled, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Enabled, Variant.From(in Enabled));
		info.AddProperty(PropertyName.Material, Variant.From(in Material));
		info.AddProperty(PropertyName.OnlyChangeMaterial, Variant.From(in OnlyChangeMaterial));
		info.AddProperty(PropertyName.Radius, Variant.From(in Radius));
		info.AddProperty(PropertyName.GameplayTag, Variant.From(in GameplayTag));
		info.AddProperty(PropertyName.Identifier, Variant.From(in Identifier));
		info.AddProperty(PropertyName.DisableOnGameRestart, Variant.From(in DisableOnGameRestart));
		info.AddProperty(PropertyName.Particles, Variant.From(in Particles));
		info.AddProperty(PropertyName.OnEnabledClip, Variant.From(in OnEnabledClip));
		info.AddProperty(PropertyName.OnDisabledClip, Variant.From(in OnDisabledClip));
		info.AddProperty(PropertyName._lastPosition, Variant.From(in _lastPosition));
		info.AddProperty(PropertyName._wasGrounded, Variant.From(in _wasGrounded));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Enabled, out var value))
		{
			Enabled = value.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.Material, out var value2))
		{
			Material = value2.As<MaterialConfig>();
		}
		if (info.TryGetProperty(PropertyName.OnlyChangeMaterial, out var value3))
		{
			OnlyChangeMaterial = value3.As<MaterialConfig>();
		}
		if (info.TryGetProperty(PropertyName.Radius, out var value4))
		{
			Radius = value4.As<float>();
		}
		if (info.TryGetProperty(PropertyName.GameplayTag, out var value5))
		{
			GameplayTag = value5.As<GameplayTag>();
		}
		if (info.TryGetProperty(PropertyName.Identifier, out var value6))
		{
			Identifier = value6.As<byte>();
		}
		if (info.TryGetProperty(PropertyName.DisableOnGameRestart, out var value7))
		{
			DisableOnGameRestart = value7.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.Particles, out var value8))
		{
			Particles = value8.As<GpuParticles3D>();
		}
		if (info.TryGetProperty(PropertyName.OnEnabledClip, out var value9))
		{
			OnEnabledClip = value9.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.OnDisabledClip, out var value10))
		{
			OnDisabledClip = value10.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName._lastPosition, out var value11))
		{
			_lastPosition = value11.As<Vector3>();
		}
		if (info.TryGetProperty(PropertyName._wasGrounded, out var value12))
		{
			_wasGrounded = value12.As<bool>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.PlayerMaterialBootComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public LifecycleUpdateType GetUpdateType()
	{
		return LifecycleUpdateType.PhysicUpdate;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ProcessNotification(int what)
	{
		LifecycleHelper.ProcessNotification(this, this, what);
	}
}
