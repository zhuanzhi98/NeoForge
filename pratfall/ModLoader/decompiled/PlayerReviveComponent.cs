using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/PlayerReviveComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class PlayerReviveComponent : Node3D, IComponent, ILifecycleHandler
{
	public new class MethodName : Node3D.MethodName
	{
		public static readonly StringName RegisterInteractableCallbacks = "RegisterInteractableCallbacks";

		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnPostLevelLoad = "OnPostLevelLoad";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName RequestRevive = "RequestRevive";

		public static readonly StringName Revive = "Revive";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node3D.PropertyName
	{
		public static readonly StringName ReviveInteractable = "ReviveInteractable";

		public static readonly StringName ReviveHealth = "ReviveHealth";

		public static readonly StringName DirectReviveSound = "DirectReviveSound";

		public static readonly StringName IndirectReviveSound = "IndirectReviveSound";

		public static readonly StringName ReviveParticles = "ReviveParticles";
	}

	public new class SignalName : Node3D.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public InteractableComponent ReviveInteractable;

	[Export(PropertyHint.None, "")]
	public int ReviveHealth = 1;

	[Export(PropertyHint.None, "")]
	public AudioClip DirectReviveSound;

	[Export(PropertyHint.None, "")]
	public AudioClip IndirectReviveSound;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D ReviveParticles;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void RegisterInteractableCallbacks()
	{
		InteractableComponent reviveInteractable = ReviveInteractable;
		reviveInteractable.IsVisibleAsInteractionCondition = (Func<InteractionComponent, InteractableComponent, bool>)Delegate.Combine(reviveInteractable.IsVisibleAsInteractionCondition, (Func<InteractionComponent, InteractableComponent, bool>)delegate
		{
			Player entity = GetEntity<Player>();
			if (entity.IsValid() && entity.IsLocalPlayer())
			{
				return false;
			}
			return !CustomGameManager.GetGameSettings(CustomGameSettings.DisableDirectRevive, defaultValue: false) && Entity.DeathComponent.IsDead();
		});
		InteractableComponent reviveInteractable2 = ReviveInteractable;
		reviveInteractable2.OnLocalInteraction = (Action<InteractionComponent, InteractableComponent>)Delegate.Combine(reviveInteractable2.OnLocalInteraction, (Action<InteractionComponent, InteractableComponent>)delegate(InteractionComponent cmp, InteractableComponent interactable)
		{
			GameEventBus.Instance.SendEvent(GameplayTags.Stats_Gameplay_Revived_Player_Direct, new GameEvent<IEntity>(cmp.Entity));
			RequestRevive(ReviveInteractable.GlobalPosition, ReviveHealth, freeze: true, directRevive: true);
		});
		InteractableComponent reviveInteractable3 = ReviveInteractable;
		reviveInteractable3.OnInteraction = (Action<InteractionComponent, InteractableComponent>)Delegate.Combine(reviveInteractable3.OnInteraction, (Action<InteractionComponent, InteractableComponent>)delegate
		{
			DirectReviveSound.Play(ReviveInteractable.GlobalPosition);
		});
	}

	public void OnStart()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(NetworkEventReceived));
		RegisterInteractableCallbacks();
		LevelManager instance = LevelManager.Instance;
		instance.OnPostLevelLoad = (Action)Delegate.Combine(instance.OnPostLevelLoad, new Action(OnPostLevelLoad));
	}

	private void OnPostLevelLoad()
	{
		if (Entity.NetworkComponent.HasAuthority() && Entity.DeathComponent.IsDead())
		{
			Entity.DeathComponent.Resurrect();
			Entity.HitPointsComponent.HealFull();
		}
	}

	public void OnDestroy()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(NetworkEventReceived));
		LevelManager instance = LevelManager.Instance;
		instance.OnPostLevelLoad = (Action)Delegate.Remove(instance.OnPostLevelLoad, new Action(OnPostLevelLoad));
	}

	private void NetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 111)
		{
			NetworkEvent<Vector3, int, bool, bool, bool, bool> networkEvent = eventData.GetEvent<NetworkEvent<Vector3, int, bool, bool, bool, bool>>();
			Revive(networkEvent.Value1, networkEvent.Value2, networkEvent.Value3, networkEvent.Value4, networkEvent.Value5, networkEvent.Value6);
		}
	}

	public void RequestRevive(Vector3 pos, int health, bool freeze = true, bool directRevive = false, bool playEffects = false, bool byStatue = false)
	{
		Revive(pos, health, freeze, directRevive, playEffects, byStatue);
		Entity.NetworkComponent.SendEvent(111, new NetworkEvent<Vector3, int, bool, bool, bool, bool>(pos, health, freeze, directRevive, playEffects, byStatue), NetworkMessageSendOption.Reliable, "Constants.EventIdRequestRevive");
	}

	private void Revive(Vector3 pos, int health, bool freeze, bool directRevive = false, bool playEffects = true, bool byStatue = false)
	{
		RigidBody3D entity = GetEntity<RigidBody3D>();
		if (Entity.NetworkComponent.HasAuthority() && Entity.DeathComponent.IsDead())
		{
			if (byStatue)
			{
				GameEventBus.Instance.SendEvent(GameplayTags.Stats_Gameplay_Revived_Player_Statue, new GameEvent<IEntity>(Entity));
			}
			Entity.DeathComponent.Resurrect();
			Entity.HitPointsComponent.Heal((ushort)health);
			if (pos.IsFinite())
			{
				entity.GlobalPosition = pos;
			}
			entity.LinearVelocity = Vector3.Zero;
		}
		if (!directRevive)
		{
			IndirectReviveSound.Play(entity.GlobalPosition);
		}
		if (!playEffects)
		{
			return;
		}
		WaitJob.Create(delegate
		{
			if (this.IsValid())
			{
				ReviveParticles.Restart();
			}
		}, 0.10000000149011612);
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(7)
		{
			new MethodInfo(MethodName.RegisterInteractableCallbacks, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnPostLevelLoad, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.RequestRevive, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "health", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "freeze", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "directRevive", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "playEffects", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "byStatue", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.Revive, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "health", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "freeze", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "directRevive", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "playEffects", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "byStatue", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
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
		if (method == MethodName.RegisterInteractableCallbacks && args.Count == 0)
		{
			RegisterInteractableCallbacks();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnStart && args.Count == 0)
		{
			OnStart();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnPostLevelLoad && args.Count == 0)
		{
			OnPostLevelLoad();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnDestroy && args.Count == 0)
		{
			OnDestroy();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.RequestRevive && args.Count == 6)
		{
			RequestRevive(VariantUtils.ConvertTo<Vector3>(in args[0]), VariantUtils.ConvertTo<int>(in args[1]), VariantUtils.ConvertTo<bool>(in args[2]), VariantUtils.ConvertTo<bool>(in args[3]), VariantUtils.ConvertTo<bool>(in args[4]), VariantUtils.ConvertTo<bool>(in args[5]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.Revive && args.Count == 6)
		{
			Revive(VariantUtils.ConvertTo<Vector3>(in args[0]), VariantUtils.ConvertTo<int>(in args[1]), VariantUtils.ConvertTo<bool>(in args[2]), VariantUtils.ConvertTo<bool>(in args[3]), VariantUtils.ConvertTo<bool>(in args[4]), VariantUtils.ConvertTo<bool>(in args[5]));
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
		if (method == MethodName.RegisterInteractableCallbacks)
		{
			return true;
		}
		if (method == MethodName.OnStart)
		{
			return true;
		}
		if (method == MethodName.OnPostLevelLoad)
		{
			return true;
		}
		if (method == MethodName.OnDestroy)
		{
			return true;
		}
		if (method == MethodName.RequestRevive)
		{
			return true;
		}
		if (method == MethodName.Revive)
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
		if (name == PropertyName.ReviveInteractable)
		{
			ReviveInteractable = VariantUtils.ConvertTo<InteractableComponent>(in value);
			return true;
		}
		if (name == PropertyName.ReviveHealth)
		{
			ReviveHealth = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.DirectReviveSound)
		{
			DirectReviveSound = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.IndirectReviveSound)
		{
			IndirectReviveSound = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.ReviveParticles)
		{
			ReviveParticles = VariantUtils.ConvertTo<GpuParticles3D>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.ReviveInteractable)
		{
			value = VariantUtils.CreateFrom(in ReviveInteractable);
			return true;
		}
		if (name == PropertyName.ReviveHealth)
		{
			value = VariantUtils.CreateFrom(in ReviveHealth);
			return true;
		}
		if (name == PropertyName.DirectReviveSound)
		{
			value = VariantUtils.CreateFrom(in DirectReviveSound);
			return true;
		}
		if (name == PropertyName.IndirectReviveSound)
		{
			value = VariantUtils.CreateFrom(in IndirectReviveSound);
			return true;
		}
		if (name == PropertyName.ReviveParticles)
		{
			value = VariantUtils.CreateFrom(in ReviveParticles);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.ReviveInteractable, PropertyHint.NodeType, "InteractableComponent", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.ReviveHealth, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.DirectReviveSound, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.IndirectReviveSound, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ReviveParticles, PropertyHint.NodeType, "GPUParticles3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.ReviveInteractable, Variant.From(in ReviveInteractable));
		info.AddProperty(PropertyName.ReviveHealth, Variant.From(in ReviveHealth));
		info.AddProperty(PropertyName.DirectReviveSound, Variant.From(in DirectReviveSound));
		info.AddProperty(PropertyName.IndirectReviveSound, Variant.From(in IndirectReviveSound));
		info.AddProperty(PropertyName.ReviveParticles, Variant.From(in ReviveParticles));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.ReviveInteractable, out var value))
		{
			ReviveInteractable = value.As<InteractableComponent>();
		}
		if (info.TryGetProperty(PropertyName.ReviveHealth, out var value2))
		{
			ReviveHealth = value2.As<int>();
		}
		if (info.TryGetProperty(PropertyName.DirectReviveSound, out var value3))
		{
			DirectReviveSound = value3.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.IndirectReviveSound, out var value4))
		{
			IndirectReviveSound = value4.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.ReviveParticles, out var value5))
		{
			ReviveParticles = value5.As<GpuParticles3D>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.PlayerReviveComponent;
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
