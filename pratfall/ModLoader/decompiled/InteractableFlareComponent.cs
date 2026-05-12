using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[ScriptPath("res://scripts/gameplay/interaction/interactables/InteractableFlareComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class InteractableFlareComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName UpdateLight = "UpdateLight";

		public static readonly StringName OnUpdate = "OnUpdate";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName Enabled = "Enabled";

		public static readonly StringName Duration = "Duration";

		public static readonly StringName DurationWhenStuckToPlayer = "DurationWhenStuckToPlayer";

		public static readonly StringName Light = "Light";

		public static readonly StringName Curve = "Curve";

		public static readonly StringName Mesh = "Mesh";

		public static readonly StringName ApplyBiomeFlareColor = "ApplyBiomeFlareColor";

		public static readonly StringName LightEnergyMin = "LightEnergyMin";

		public static readonly StringName LightEnergyMax = "LightEnergyMax";

		public static readonly StringName LightEnergyGainPerDistance = "LightEnergyGainPerDistance";

		public static readonly StringName LightAttenuationMin = "LightAttenuationMin";

		public static readonly StringName LightAttenuationMax = "LightAttenuationMax";

		public static readonly StringName LightAttenuationGainPerDistance = "LightAttenuationGainPerDistance";

		public static readonly StringName LightEnergyHub = "LightEnergyHub";

		public static readonly StringName LightAttenuationHub = "LightAttenuationHub";

		public static readonly StringName _currentTime = "_currentTime";

		public static readonly StringName _startingEnergy = "_startingEnergy";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public bool Enabled = true;

	[Export(PropertyHint.None, "")]
	public float Duration = 60f;

	[Export(PropertyHint.None, "")]
	public float DurationWhenStuckToPlayer = 20f;

	[Export(PropertyHint.None, "")]
	public OmniLight3D Light;

	[Export(PropertyHint.None, "")]
	public Curve Curve;

	[Export(PropertyHint.None, "")]
	public MeshInstance3D Mesh;

	[Export(PropertyHint.None, "")]
	public bool ApplyBiomeFlareColor = true;

	[Export(PropertyHint.None, "")]
	public float LightEnergyMin = 1f;

	[Export(PropertyHint.None, "")]
	public float LightEnergyMax = 10f;

	[Export(PropertyHint.None, "")]
	public float LightEnergyGainPerDistance = 0.5f;

	[Export(PropertyHint.None, "")]
	public float LightAttenuationMin;

	[Export(PropertyHint.None, "")]
	public float LightAttenuationMax = 1f;

	[Export(PropertyHint.None, "")]
	public float LightAttenuationGainPerDistance = 0.1f;

	[Export(PropertyHint.None, "")]
	public float LightEnergyHub = 0.3f;

	[Export(PropertyHint.None, "")]
	public float LightAttenuationHub;

	public NetworkVarByte OwnerId = new NetworkVarByte(0);

	private float _currentTime;

	private float _startingEnergy;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(OwnerId);
		OwnerId.OnValueChanged += delegate(byte b)
		{
			Player player = PlayerManager.Instance.GetPlayer(b);
			if (player.IsValid())
			{
				ThrowFlareComponent throwFlareComponent = player.ThrowFlareComponent;
				if (throwFlareComponent.IsValid())
				{
					Mesh.SetSurfaceOverrideMaterial(0, throwFlareComponent.CurrentFlareMaterial);
				}
			}
		};
		UpdateLight();
	}

	public void OnStart()
	{
		if (!Enabled)
		{
			return;
		}
		_startingEnergy = Light.LightEnergy;
		if (Entity.StickyComponent.IsValid())
		{
			StickyComponent stickyComponent = Entity.StickyComponent;
			stickyComponent.OnStuckToObject = (Action<Node3D>)Delegate.Combine(stickyComponent.OnStuckToObject, (Action<Node3D>)delegate(Node3D obj)
			{
				if (this.IsValid())
				{
					Player player = obj as Player;
					if (player.IsValid())
					{
						Duration = DurationWhenStuckToPlayer;
						if (!Entity.NetworkComponent.HasAuthority() && player.NetworkComponent.HasAuthority())
						{
							Entity.NetworkComponent.SendEvent(149, default(NetworkEvent), NetworkMessageSendOption.Reliable, "Constants.EventIdNotifyFlareStick");
						}
					}
				}
			});
		}
		if (ApplyBiomeFlareColor && WorldEntity.Instance.IsValid())
		{
			Light.LightColor = WorldEntity.Instance.WorldEnvironmentBlendComponent.GetFlareColor();
		}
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
		if (eventId == 149 && Entity.NetworkComponent.HasAuthority())
		{
			Duration = DurationWhenStuckToPlayer;
		}
	}

	private void UpdateLight()
	{
		Node3D entity = GetEntity<Node3D>();
		if (WorldEntity.Instance.IsValid())
		{
			if (WorldEntity.Instance.IsHub)
			{
				Light.LightEnergy = LightEnergyHub * Curve.Sample(_currentTime / Duration);
				Light.OmniAttenuation = LightAttenuationHub;
			}
			else if (Player.LocalPlayer.IsValid())
			{
				float num = Player.LocalPlayer.GlobalPosition.DistanceTo(entity.GlobalPosition);
				float value = LightEnergyMin + num * LightEnergyGainPerDistance;
				value = Mathf.Clamp(value, LightEnergyMin, LightEnergyMax);
				Light.LightEnergy = value * Curve.Sample(_currentTime / Duration);
				Light.OmniAttenuation = Mathf.Clamp(LightAttenuationMin + num * LightAttenuationGainPerDistance, LightAttenuationMin, LightAttenuationMax);
			}
		}
	}

	public void OnUpdate(double delta)
	{
		if (!Enabled)
		{
			return;
		}
		Node3D entity = GetEntity<Node3D>();
		_currentTime += (float)delta;
		UpdateLight();
		if (_currentTime > Duration)
		{
			NetworkComponent networkComponent = Entity.NetworkComponent;
			if (networkComponent.IsValid() && networkComponent.HasAuthority())
			{
				entity.QueueFree();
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
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.UpdateLight, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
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
		if (method == MethodName.OnDestroy && args.Count == 0)
		{
			OnDestroy();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UpdateLight && args.Count == 0)
		{
			UpdateLight();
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
		if (method == MethodName.OnDestroy)
		{
			return true;
		}
		if (method == MethodName.UpdateLight)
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
		if (name == PropertyName.Enabled)
		{
			Enabled = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.Duration)
		{
			Duration = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.DurationWhenStuckToPlayer)
		{
			DurationWhenStuckToPlayer = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.Light)
		{
			Light = VariantUtils.ConvertTo<OmniLight3D>(in value);
			return true;
		}
		if (name == PropertyName.Curve)
		{
			Curve = VariantUtils.ConvertTo<Curve>(in value);
			return true;
		}
		if (name == PropertyName.Mesh)
		{
			Mesh = VariantUtils.ConvertTo<MeshInstance3D>(in value);
			return true;
		}
		if (name == PropertyName.ApplyBiomeFlareColor)
		{
			ApplyBiomeFlareColor = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.LightEnergyMin)
		{
			LightEnergyMin = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.LightEnergyMax)
		{
			LightEnergyMax = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.LightEnergyGainPerDistance)
		{
			LightEnergyGainPerDistance = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.LightAttenuationMin)
		{
			LightAttenuationMin = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.LightAttenuationMax)
		{
			LightAttenuationMax = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.LightAttenuationGainPerDistance)
		{
			LightAttenuationGainPerDistance = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.LightEnergyHub)
		{
			LightEnergyHub = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.LightAttenuationHub)
		{
			LightAttenuationHub = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._currentTime)
		{
			_currentTime = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._startingEnergy)
		{
			_startingEnergy = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Enabled)
		{
			value = VariantUtils.CreateFrom(in Enabled);
			return true;
		}
		if (name == PropertyName.Duration)
		{
			value = VariantUtils.CreateFrom(in Duration);
			return true;
		}
		if (name == PropertyName.DurationWhenStuckToPlayer)
		{
			value = VariantUtils.CreateFrom(in DurationWhenStuckToPlayer);
			return true;
		}
		if (name == PropertyName.Light)
		{
			value = VariantUtils.CreateFrom(in Light);
			return true;
		}
		if (name == PropertyName.Curve)
		{
			value = VariantUtils.CreateFrom(in Curve);
			return true;
		}
		if (name == PropertyName.Mesh)
		{
			value = VariantUtils.CreateFrom(in Mesh);
			return true;
		}
		if (name == PropertyName.ApplyBiomeFlareColor)
		{
			value = VariantUtils.CreateFrom(in ApplyBiomeFlareColor);
			return true;
		}
		if (name == PropertyName.LightEnergyMin)
		{
			value = VariantUtils.CreateFrom(in LightEnergyMin);
			return true;
		}
		if (name == PropertyName.LightEnergyMax)
		{
			value = VariantUtils.CreateFrom(in LightEnergyMax);
			return true;
		}
		if (name == PropertyName.LightEnergyGainPerDistance)
		{
			value = VariantUtils.CreateFrom(in LightEnergyGainPerDistance);
			return true;
		}
		if (name == PropertyName.LightAttenuationMin)
		{
			value = VariantUtils.CreateFrom(in LightAttenuationMin);
			return true;
		}
		if (name == PropertyName.LightAttenuationMax)
		{
			value = VariantUtils.CreateFrom(in LightAttenuationMax);
			return true;
		}
		if (name == PropertyName.LightAttenuationGainPerDistance)
		{
			value = VariantUtils.CreateFrom(in LightAttenuationGainPerDistance);
			return true;
		}
		if (name == PropertyName.LightEnergyHub)
		{
			value = VariantUtils.CreateFrom(in LightEnergyHub);
			return true;
		}
		if (name == PropertyName.LightAttenuationHub)
		{
			value = VariantUtils.CreateFrom(in LightAttenuationHub);
			return true;
		}
		if (name == PropertyName._currentTime)
		{
			value = VariantUtils.CreateFrom(in _currentTime);
			return true;
		}
		if (name == PropertyName._startingEnergy)
		{
			value = VariantUtils.CreateFrom(in _startingEnergy);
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
			new PropertyInfo(Variant.Type.Float, PropertyName.Duration, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.DurationWhenStuckToPlayer, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Light, PropertyHint.NodeType, "OmniLight3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Curve, PropertyHint.ResourceType, "Curve", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Mesh, PropertyHint.NodeType, "MeshInstance3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.ApplyBiomeFlareColor, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.LightEnergyMin, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.LightEnergyMax, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.LightEnergyGainPerDistance, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.LightAttenuationMin, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.LightAttenuationMax, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.LightAttenuationGainPerDistance, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.LightEnergyHub, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.LightAttenuationHub, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName._currentTime, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._startingEnergy, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Enabled, Variant.From(in Enabled));
		info.AddProperty(PropertyName.Duration, Variant.From(in Duration));
		info.AddProperty(PropertyName.DurationWhenStuckToPlayer, Variant.From(in DurationWhenStuckToPlayer));
		info.AddProperty(PropertyName.Light, Variant.From(in Light));
		info.AddProperty(PropertyName.Curve, Variant.From(in Curve));
		info.AddProperty(PropertyName.Mesh, Variant.From(in Mesh));
		info.AddProperty(PropertyName.ApplyBiomeFlareColor, Variant.From(in ApplyBiomeFlareColor));
		info.AddProperty(PropertyName.LightEnergyMin, Variant.From(in LightEnergyMin));
		info.AddProperty(PropertyName.LightEnergyMax, Variant.From(in LightEnergyMax));
		info.AddProperty(PropertyName.LightEnergyGainPerDistance, Variant.From(in LightEnergyGainPerDistance));
		info.AddProperty(PropertyName.LightAttenuationMin, Variant.From(in LightAttenuationMin));
		info.AddProperty(PropertyName.LightAttenuationMax, Variant.From(in LightAttenuationMax));
		info.AddProperty(PropertyName.LightAttenuationGainPerDistance, Variant.From(in LightAttenuationGainPerDistance));
		info.AddProperty(PropertyName.LightEnergyHub, Variant.From(in LightEnergyHub));
		info.AddProperty(PropertyName.LightAttenuationHub, Variant.From(in LightAttenuationHub));
		info.AddProperty(PropertyName._currentTime, Variant.From(in _currentTime));
		info.AddProperty(PropertyName._startingEnergy, Variant.From(in _startingEnergy));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Enabled, out var value))
		{
			Enabled = value.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.Duration, out var value2))
		{
			Duration = value2.As<float>();
		}
		if (info.TryGetProperty(PropertyName.DurationWhenStuckToPlayer, out var value3))
		{
			DurationWhenStuckToPlayer = value3.As<float>();
		}
		if (info.TryGetProperty(PropertyName.Light, out var value4))
		{
			Light = value4.As<OmniLight3D>();
		}
		if (info.TryGetProperty(PropertyName.Curve, out var value5))
		{
			Curve = value5.As<Curve>();
		}
		if (info.TryGetProperty(PropertyName.Mesh, out var value6))
		{
			Mesh = value6.As<MeshInstance3D>();
		}
		if (info.TryGetProperty(PropertyName.ApplyBiomeFlareColor, out var value7))
		{
			ApplyBiomeFlareColor = value7.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.LightEnergyMin, out var value8))
		{
			LightEnergyMin = value8.As<float>();
		}
		if (info.TryGetProperty(PropertyName.LightEnergyMax, out var value9))
		{
			LightEnergyMax = value9.As<float>();
		}
		if (info.TryGetProperty(PropertyName.LightEnergyGainPerDistance, out var value10))
		{
			LightEnergyGainPerDistance = value10.As<float>();
		}
		if (info.TryGetProperty(PropertyName.LightAttenuationMin, out var value11))
		{
			LightAttenuationMin = value11.As<float>();
		}
		if (info.TryGetProperty(PropertyName.LightAttenuationMax, out var value12))
		{
			LightAttenuationMax = value12.As<float>();
		}
		if (info.TryGetProperty(PropertyName.LightAttenuationGainPerDistance, out var value13))
		{
			LightAttenuationGainPerDistance = value13.As<float>();
		}
		if (info.TryGetProperty(PropertyName.LightEnergyHub, out var value14))
		{
			LightEnergyHub = value14.As<float>();
		}
		if (info.TryGetProperty(PropertyName.LightAttenuationHub, out var value15))
		{
			LightAttenuationHub = value15.As<float>();
		}
		if (info.TryGetProperty(PropertyName._currentTime, out var value16))
		{
			_currentTime = value16.As<float>();
		}
		if (info.TryGetProperty(PropertyName._startingEnergy, out var value17))
		{
			_startingEnergy = value17.As<float>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.InteractableFlareComponent;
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
