using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.Collections;
using Godot.NativeInterop;

[RequireComponent<ContactListenerComponent>]
[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/PlayerCatchComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class PlayerCatchComponent : Node3D, IComponent, ILifecycleHandler
{
	public new class MethodName : Node3D.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName ClearCatchToggle = "ClearCatchToggle";

		public static readonly StringName OnUpdate = "OnUpdate";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node3D.PropertyName
	{
		public static readonly StringName IsCatching = "IsCatching";

		public static readonly StringName Trigger = "Trigger";

		public static readonly StringName RaiseHandAudio = "RaiseHandAudio";

		public static readonly StringName LowerHandAudio = "LowerHandAudio";

		public static readonly StringName CatchAudio = "CatchAudio";

		public static readonly StringName OverlapCheckRange = "OverlapCheckRange";

		public static readonly StringName OverlapCheckHeight = "OverlapCheckHeight";

		public static readonly StringName _catchToggle = "_catchToggle";
	}

	public new class SignalName : Node3D.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public Area3D Trigger;

	[Export(PropertyHint.None, "")]
	public AudioClip RaiseHandAudio;

	[Export(PropertyHint.None, "")]
	public AudioClip LowerHandAudio;

	[Export(PropertyHint.None, "")]
	public AudioClip CatchAudio;

	[Export(PropertyHint.None, "")]
	public Vector2 OverlapCheckRange = new Vector2(5f, 100f);

	[Export(PropertyHint.None, "")]
	public float OverlapCheckHeight = 4f;

	private bool _catchToggle;

	private static readonly PhysicsRayQueryParameters3D RaycastParams = new PhysicsRayQueryParameters3D();

	private readonly NetworkVarBool _isCatching = new NetworkVarBool();

	private readonly NetworkVarInt _isPromptingToJump = new NetworkVarInt();

	private IEntity __internalEntity;

	public bool IsCatching => _isCatching.Value;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_isCatching);
		Entity.NetworkComponent.RegisterVar(_isPromptingToJump);
		_isCatching.OnValueChanged += delegate(bool isCatching)
		{
			Entity.PlayerAnimationComponent.SetCatching(isCatching);
			Node3D entity = GetEntity<Node3D>();
			if (isCatching)
			{
				RaiseHandAudio.Play(entity.GlobalPosition);
			}
			else
			{
				LowerHandAudio.Play(entity.GlobalPosition);
			}
			if (Entity.NetworkComponent.HasAuthority() && isCatching)
			{
				Entity.InventoryComponent.SetCurrentSelectedSlot(-1, toggleOff: false);
				Entity.PlayerHandSlotComponent.SetCurrentSlot(Entity.PlayerHandSlotComponent.EmptySlot);
			}
		};
		_isPromptingToJump.OnValueChanged += delegate(int b)
		{
			if (Player.LocalPlayer.IsValid())
			{
				if (b == Player.LocalPlayer.GetPlayerId())
				{
					Entity.PlayerCosmeticsComponent.SetOutlineEnabled(enabled: true);
				}
				else
				{
					Entity.PlayerCosmeticsComponent.SetOutlineEnabled(enabled: false);
				}
			}
		};
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 118)
		{
			NetworkEvent<NetworkId, int> networkEvent = eventData.GetEvent<NetworkEvent<NetworkId, int>>();
			if (networkEvent.Value1 == Entity.NetworkComponent.NetworkId)
			{
				GameEventBus.Instance.SendEvent(GameplayTags.Stats_Gameplay_Caught_Player, new GameEvent<IEntity>(Entity));
			}
			Node3D entity = GetEntity<Node3D>();
			CatchAudio.Play(entity.GlobalPosition, networkEvent.Value2);
		}
	}

	public void OnStart()
	{
		Trigger.BodyEntered += delegate(Node3D node)
		{
			if (node != GetEntity<Player>() && _isCatching.Value && Entity.FirstPersonMovementComponent.IsGrounded)
			{
				Player player = node as Player;
				if (player.NetworkComponent.HasAuthority() && player.PlayerFallDamageComponent.IsFalling(0.5f))
				{
					player.PlayerFallDamageComponent.ResetFallDamage();
					Node3D entity = GetEntity<Node3D>();
					int value = CatchAudio.Play(entity.GlobalPosition);
					Entity.NetworkComponent.SendEvent(118, new NetworkEvent<NetworkId, int>(Entity.NetworkComponent.NetworkId, value), NetworkMessageSendOption.Reliable, "Constants.EventIdCaughtPlayer");
					GameEventBus.Instance.SendEvent(GameplayTags.Stats_Gameplay_Caught_Player, new GameEvent<IEntity>(Entity));
				}
			}
		};
	}

	public void ClearCatchToggle()
	{
		_catchToggle = false;
	}

	public void OnUpdate(double delta)
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		if (InputManager.IsCursorVisible || !networkComponent.IsValid() || !networkComponent.HasAuthority())
		{
			return;
		}
		if (Input.IsActionJustPressed(InputActions.CatchToggle) && !Entity.DeathComponent.IsDead())
		{
			_catchToggle = !_catchToggle;
		}
		if (Entity.DeathComponent.IsDead() || Entity.PlayerUnconsciousComponent.IsUnconscious)
		{
			ClearCatchToggle();
		}
		_isCatching.Value = (Input.IsActionPressed(InputActions.Catch) || _catchToggle) && !Entity.DeathComponent.IsDead();
		if (Entity.InventoryComponent.CurrentSelectedSlot != -1)
		{
			ClearCatchToggle();
		}
		bool flag = false;
		Camera3D camera = Entity.FirstPersonMovementComponent.Camera;
		if (!camera.IsValid())
		{
			return;
		}
		Vector3 globalPosition = camera.GlobalPosition;
		Vector3 vector = -camera.GlobalBasis.Z;
		Player player = null;
		if (RaycastOtherPlayers(GetWorld3D().DirectSpaceState, globalPosition, globalPosition + vector * OverlapCheckRange.Y, out var _, out var _, out var obj))
		{
			Player parentOfType = Helper.GetParentOfType<Player>(obj);
			if (parentOfType.IsValid() && !parentOfType.DeathComponent.IsDead())
			{
				Vector3 vector2 = parentOfType.GlobalPosition - globalPosition;
				if (vector2.LengthSquared() > OverlapCheckRange.X * OverlapCheckRange.X && vector2.Y > OverlapCheckHeight)
				{
					flag = true;
					player = parentOfType;
				}
			}
		}
		if (flag && _isCatching.Value)
		{
			_isPromptingToJump.Value = player.GetPlayerId();
		}
		else
		{
			_isPromptingToJump.Value = -1;
		}
		PlayerHudController.Instance.CatchButtonPromptParent.Visible = flag;
	}

	private static bool RaycastOtherPlayers(PhysicsDirectSpaceState3D spaceState, Vector3 from, Vector3 to, out Vector3 pos, out Vector3 normal, out Node obj)
	{
		RaycastParams.From = from;
		RaycastParams.To = to;
		RaycastParams.CollisionMask = 1024u;
		RaycastParams.CollideWithAreas = true;
		RaycastParams.CollideWithBodies = false;
		Dictionary dictionary = spaceState.IntersectRay(RaycastParams);
		if (dictionary.Count > 0)
		{
			pos = (Vector3)dictionary[Constants.PositionVariant];
			normal = (Vector3)dictionary[Constants.NormalVariant];
			obj = dictionary[Constants.ColliderVariant].As<Node>();
			return true;
		}
		pos = Vector3.Zero;
		normal = Vector3.Zero;
		obj = null;
		return false;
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
			new MethodInfo(MethodName.ClearCatchToggle, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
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
		if (method == MethodName.ClearCatchToggle && args.Count == 0)
		{
			ClearCatchToggle();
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
		if (method == MethodName.ClearCatchToggle)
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
		if (name == PropertyName.Trigger)
		{
			Trigger = VariantUtils.ConvertTo<Area3D>(in value);
			return true;
		}
		if (name == PropertyName.RaiseHandAudio)
		{
			RaiseHandAudio = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.LowerHandAudio)
		{
			LowerHandAudio = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.CatchAudio)
		{
			CatchAudio = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.OverlapCheckRange)
		{
			OverlapCheckRange = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == PropertyName.OverlapCheckHeight)
		{
			OverlapCheckHeight = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._catchToggle)
		{
			_catchToggle = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.IsCatching)
		{
			value = VariantUtils.CreateFrom<bool>(IsCatching);
			return true;
		}
		if (name == PropertyName.Trigger)
		{
			value = VariantUtils.CreateFrom(in Trigger);
			return true;
		}
		if (name == PropertyName.RaiseHandAudio)
		{
			value = VariantUtils.CreateFrom(in RaiseHandAudio);
			return true;
		}
		if (name == PropertyName.LowerHandAudio)
		{
			value = VariantUtils.CreateFrom(in LowerHandAudio);
			return true;
		}
		if (name == PropertyName.CatchAudio)
		{
			value = VariantUtils.CreateFrom(in CatchAudio);
			return true;
		}
		if (name == PropertyName.OverlapCheckRange)
		{
			value = VariantUtils.CreateFrom(in OverlapCheckRange);
			return true;
		}
		if (name == PropertyName.OverlapCheckHeight)
		{
			value = VariantUtils.CreateFrom(in OverlapCheckHeight);
			return true;
		}
		if (name == PropertyName._catchToggle)
		{
			value = VariantUtils.CreateFrom(in _catchToggle);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.Trigger, PropertyHint.NodeType, "Area3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.RaiseHandAudio, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.LowerHandAudio, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.CatchAudio, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector2, PropertyName.OverlapCheckRange, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.OverlapCheckHeight, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.IsCatching, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName._catchToggle, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Trigger, Variant.From(in Trigger));
		info.AddProperty(PropertyName.RaiseHandAudio, Variant.From(in RaiseHandAudio));
		info.AddProperty(PropertyName.LowerHandAudio, Variant.From(in LowerHandAudio));
		info.AddProperty(PropertyName.CatchAudio, Variant.From(in CatchAudio));
		info.AddProperty(PropertyName.OverlapCheckRange, Variant.From(in OverlapCheckRange));
		info.AddProperty(PropertyName.OverlapCheckHeight, Variant.From(in OverlapCheckHeight));
		info.AddProperty(PropertyName._catchToggle, Variant.From(in _catchToggle));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Trigger, out var value))
		{
			Trigger = value.As<Area3D>();
		}
		if (info.TryGetProperty(PropertyName.RaiseHandAudio, out var value2))
		{
			RaiseHandAudio = value2.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.LowerHandAudio, out var value3))
		{
			LowerHandAudio = value3.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.CatchAudio, out var value4))
		{
			CatchAudio = value4.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.OverlapCheckRange, out var value5))
		{
			OverlapCheckRange = value5.As<Vector2>();
		}
		if (info.TryGetProperty(PropertyName.OverlapCheckHeight, out var value6))
		{
			OverlapCheckHeight = value6.As<float>();
		}
		if (info.TryGetProperty(PropertyName._catchToggle, out var value7))
		{
			_catchToggle = value7.As<bool>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.PlayerCatchComponent;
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
