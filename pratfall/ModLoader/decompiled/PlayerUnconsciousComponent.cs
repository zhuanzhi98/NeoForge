using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/PlayerUnconsciousComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class PlayerUnconsciousComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public new static readonly StringName _Ready = "_Ready";

		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnDestroy = "OnDestroy";

		public new static readonly StringName _Process = "_Process";

		public static readonly StringName ResetPlayerRotation = "ResetPlayerRotation";

		public static readonly StringName RequestSetUnconsciousFor = "RequestSetUnconsciousFor";

		public static readonly StringName SetUnconsciousFor = "SetUnconsciousFor";

		public static readonly StringName SetUnconscious = "SetUnconscious";

		public static readonly StringName InternalSetUnconscious = "InternalSetUnconscious";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName IsUnconscious = "IsUnconscious";

		public static readonly StringName HitSound = "HitSound";

		public static readonly StringName CameraHeadNode = "CameraHeadNode";

		public static readonly StringName unconsciousSeconds = "unconsciousSeconds";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public AudioClip HitSound;

	[Export(PropertyHint.None, "")]
	public Node3D CameraHeadNode;

	private float unconsciousSeconds = -1f;

	private NetworkVarBool _isUnconscious = new NetworkVarBool();

	private IEntity __internalEntity;

	public bool IsUnconscious => _isUnconscious.Value;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public override void _Ready()
	{
		base._Ready();
		Entity.NetworkComponent.RegisterVar(_isUnconscious);
		DeathComponent deathComponent = Entity.DeathComponent;
		deathComponent.OnDeath = (Action)Delegate.Combine(deathComponent.OnDeath, (Action)delegate
		{
			unconsciousSeconds = -1f;
			SetUnconscious(unconscious: true);
		});
		DeathComponent deathComponent2 = Entity.DeathComponent;
		deathComponent2.OnResurrect = (Action)Delegate.Combine(deathComponent2.OnResurrect, (Action)delegate
		{
			SetUnconscious(unconscious: false);
			ResetPlayerRotation();
		});
		_isUnconscious.OnValueChanged += delegate(bool b)
		{
			InternalSetUnconscious(b);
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
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 135)
		{
			SetUnconsciousFor(eventData.GetEvent<NetworkEvent<float>>().Value);
		}
	}

	public override void _Process(double delta)
	{
		base._Process(delta);
		if (unconsciousSeconds > 0f)
		{
			unconsciousSeconds -= (float)delta;
			if (unconsciousSeconds <= 0f)
			{
				SetUnconscious(unconscious: false);
				unconsciousSeconds = -1f;
			}
		}
	}

	private void ResetPlayerRotation()
	{
		Node3D entity = GetEntity<Node3D>();
		Vector3 globalRotation = entity.GlobalRotation;
		globalRotation.X = 0f;
		globalRotation.Z = 0f;
		entity.GlobalRotation = globalRotation;
	}

	public void RequestSetUnconsciousFor(float seconds)
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			SetUnconsciousFor(seconds);
		}
		else
		{
			Entity.NetworkComponent.SendEvent(135, new NetworkEvent<float>(seconds), NetworkMessageSendOption.Reliable, "Constants.EventIdSetUnconscious");
		}
	}

	[DebugConsoleCommand(null, null)]
	public void SetUnconsciousFor(float seconds)
	{
		if (!_isUnconscious)
		{
			unconsciousSeconds = seconds;
			SetUnconscious(unconscious: true);
		}
	}

	public void SetUnconscious(bool unconscious)
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			_isUnconscious.Value = unconscious;
		}
	}

	public void InternalSetUnconscious(bool unconscious)
	{
		Entity.RagdollComponent.SetRagdollEnabled(unconscious);
		if (unconscious)
		{
			HitSound.Play(GetEntity<RigidBody3D>().GlobalPosition);
			if (Entity.NetworkComponent.HasAuthority())
			{
				GameEventBus.Instance.SendEvent(GameplayTags.Stats_Gameplay_Unconscious, new GameEvent<IEntity, int>(Entity, 1));
				Entity.FirstPersonMovementComponent.ProcessMovementInput = false;
				Entity.FirstPersonMovementComponent.ProcessRotationInput = false;
				Entity.InteractionComponent.IsEnabled = false;
			}
		}
		else
		{
			Entity.InteractionComponent.IsEnabled = true;
			if (Entity.NetworkComponent.HasAuthority())
			{
				Entity.FirstPersonMovementComponent.ProcessMovementInput = true;
				Entity.FirstPersonMovementComponent.ProcessRotationInput = true;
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
		return new List<MethodInfo>(10)
		{
			new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Process, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.ResetPlayerRotation, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.RequestSetUnconsciousFor, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "seconds", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SetUnconsciousFor, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "seconds", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SetUnconscious, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "unconscious", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.InternalSetUnconscious, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "unconscious", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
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
		if (method == MethodName._Ready && args.Count == 0)
		{
			_Ready();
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
		if (method == MethodName._Process && args.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ResetPlayerRotation && args.Count == 0)
		{
			ResetPlayerRotation();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.RequestSetUnconsciousFor && args.Count == 1)
		{
			RequestSetUnconsciousFor(VariantUtils.ConvertTo<float>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetUnconsciousFor && args.Count == 1)
		{
			SetUnconsciousFor(VariantUtils.ConvertTo<float>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetUnconscious && args.Count == 1)
		{
			SetUnconscious(VariantUtils.ConvertTo<bool>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.InternalSetUnconscious && args.Count == 1)
		{
			InternalSetUnconscious(VariantUtils.ConvertTo<bool>(in args[0]));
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
		if (method == MethodName._Ready)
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
		if (method == MethodName._Process)
		{
			return true;
		}
		if (method == MethodName.ResetPlayerRotation)
		{
			return true;
		}
		if (method == MethodName.RequestSetUnconsciousFor)
		{
			return true;
		}
		if (method == MethodName.SetUnconsciousFor)
		{
			return true;
		}
		if (method == MethodName.SetUnconscious)
		{
			return true;
		}
		if (method == MethodName.InternalSetUnconscious)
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
		if (name == PropertyName.HitSound)
		{
			HitSound = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.CameraHeadNode)
		{
			CameraHeadNode = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.unconsciousSeconds)
		{
			unconsciousSeconds = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.IsUnconscious)
		{
			value = VariantUtils.CreateFrom<bool>(IsUnconscious);
			return true;
		}
		if (name == PropertyName.HitSound)
		{
			value = VariantUtils.CreateFrom(in HitSound);
			return true;
		}
		if (name == PropertyName.CameraHeadNode)
		{
			value = VariantUtils.CreateFrom(in CameraHeadNode);
			return true;
		}
		if (name == PropertyName.unconsciousSeconds)
		{
			value = VariantUtils.CreateFrom(in unconsciousSeconds);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.HitSound, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.CameraHeadNode, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.IsUnconscious, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName.unconsciousSeconds, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.HitSound, Variant.From(in HitSound));
		info.AddProperty(PropertyName.CameraHeadNode, Variant.From(in CameraHeadNode));
		info.AddProperty(PropertyName.unconsciousSeconds, Variant.From(in unconsciousSeconds));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.HitSound, out var value))
		{
			HitSound = value.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.CameraHeadNode, out var value2))
		{
			CameraHeadNode = value2.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.unconsciousSeconds, out var value3))
		{
			unconsciousSeconds = value3.As<float>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.PlayerUnconsciousComponent;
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
