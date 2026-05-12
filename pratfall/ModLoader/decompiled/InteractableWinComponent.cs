using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[ScriptPath("res://scripts/gameplay/interaction/interactables/InteractableWinComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class InteractableWinComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName CheckForBallInInventories = "CheckForBallInInventories";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName TriggerGameEnd = "TriggerGameEnd";

		public static readonly StringName ShowGameOver = "ShowGameOver";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName Interactable = "Interactable";

		public static readonly StringName EndPanelDuration = "EndPanelDuration";

		public static readonly StringName StoryPanelsGroup = "StoryPanelsGroup";

		public static readonly StringName _gameOverShown = "_gameOverShown";

		public static readonly StringName _isShowingPopup = "_isShowingPopup";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public InteractableComponent Interactable;

	[Export(PropertyHint.None, "")]
	public float EndPanelDuration = 3f;

	[Export(PropertyHint.None, "")]
	public ResourceGroup StoryPanelsGroup;

	private bool _gameOverShown;

	private bool _isShowingPopup;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		InteractableComponent interactable = Interactable;
		interactable.OnLocalInteraction = (Action<InteractionComponent, InteractableComponent>)Delegate.Combine(interactable.OnLocalInteraction, (Action<InteractionComponent, InteractableComponent>)delegate
		{
			DialogUIShowOptions options = new DialogUIShowOptions
			{
				Title = Localization.DialogRescueDogPopupTitleText,
				Message = Localization.DialogRescueDogPopupText,
				OkButtonText = Localization.DialogYesText,
				CancelButtonText = Localization.DialogNoText
			};
			_isShowingPopup = true;
			DialogUIViewController.Instance.Show(options, delegate(bool result)
			{
				if (this.IsValid())
				{
					_isShowingPopup = false;
					if (result)
					{
						TriggerGameEnd();
						Entity.NetworkComponent.SendEvent(145, default(NetworkEvent), NetworkMessageSendOption.Reliable, "Constants.EventIdTriggerGameEnd");
					}
				}
			});
		});
		InteractableComponent interactable2 = Interactable;
		interactable2.OnInteraction = (Action<InteractionComponent, InteractableComponent>)Delegate.Combine(interactable2.OnInteraction, (Action<InteractionComponent, InteractableComponent>)delegate
		{
			CheckForBallInInventories();
		});
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	private void CheckForBallInInventories()
	{
		if (!PlayerManager.Instance.IsValid())
		{
			return;
		}
		foreach (Player item in PlayerManager.Instance.GetAllPlayer())
		{
			if (!item.IsValid() || !item.InventoryComponent.IsValid())
			{
				continue;
			}
			InventoryComponent inventoryComponent = item.InventoryComponent;
			for (int i = 0; i < inventoryComponent.SlotCount; i++)
			{
				IEntity entity = inventoryComponent.GetInteractable(i) as IEntity;
				if (entity.IsEntityValid() && entity.InteractableUnlockDogBallAchievementComponent.IsValid())
				{
					entity.InteractableUnlockDogBallAchievementComponent.TriggerUnlock();
				}
			}
		}
	}

	public void OnDestroy()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 115)
		{
			ShowGameOver();
		}
		if (eventId == 145)
		{
			TriggerGameEnd();
		}
	}

	private void TriggerGameEnd()
	{
		if (_gameOverShown)
		{
			return;
		}
		_gameOverShown = true;
		if (_isShowingPopup)
		{
			DialogUIViewController.Instance.OnCancelButtonClicked();
		}
		GameEventBus.Instance.SendEvent(GameplayTags.Stats_Gameplay_Win, new GameEvent());
		GameModeManager.Instance.OnGameModeEnd(success: true);
		Texture2D[] panels = StoryPanelsGroup.LoadAll<Texture2D>();
		StoryPanelUIController.Instance.ShowStoryPanels(panels, showControls: false);
		WaitJob.Create(delegate
		{
			StoryPanelUIController.Instance.Hide();
			if (Entity.NetworkComponent.HasAuthority())
			{
				ShowGameOver();
				Entity.NetworkComponent.SendEvent(115, default(NetworkEvent), NetworkMessageSendOption.Reliable, "Constants.EventIdGameOver");
			}
		}, EndPanelDuration);
	}

	private void ShowGameOver()
	{
		WorldEntity.Instance.GameHasEnded = true;
		GameEventBus.Instance.SendEvent(GameplayTags.Stats_Gameplay_Finish_Game, new GameEvent());
		GameOverUIController.Instance.Show(success: true);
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
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.CheckForBallInInventories, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.TriggerGameEnd, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ShowGameOver, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Notification, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "what", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.OnStart && args.Count == 0)
		{
			OnStart();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.CheckForBallInInventories && args.Count == 0)
		{
			CheckForBallInInventories();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnDestroy && args.Count == 0)
		{
			OnDestroy();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.TriggerGameEnd && args.Count == 0)
		{
			TriggerGameEnd();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ShowGameOver && args.Count == 0)
		{
			ShowGameOver();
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
		if (method == MethodName.OnStart)
		{
			return true;
		}
		if (method == MethodName.CheckForBallInInventories)
		{
			return true;
		}
		if (method == MethodName.OnDestroy)
		{
			return true;
		}
		if (method == MethodName.TriggerGameEnd)
		{
			return true;
		}
		if (method == MethodName.ShowGameOver)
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
		if (name == PropertyName.Interactable)
		{
			Interactable = VariantUtils.ConvertTo<InteractableComponent>(in value);
			return true;
		}
		if (name == PropertyName.EndPanelDuration)
		{
			EndPanelDuration = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.StoryPanelsGroup)
		{
			StoryPanelsGroup = VariantUtils.ConvertTo<ResourceGroup>(in value);
			return true;
		}
		if (name == PropertyName._gameOverShown)
		{
			_gameOverShown = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._isShowingPopup)
		{
			_isShowingPopup = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Interactable)
		{
			value = VariantUtils.CreateFrom(in Interactable);
			return true;
		}
		if (name == PropertyName.EndPanelDuration)
		{
			value = VariantUtils.CreateFrom(in EndPanelDuration);
			return true;
		}
		if (name == PropertyName.StoryPanelsGroup)
		{
			value = VariantUtils.CreateFrom(in StoryPanelsGroup);
			return true;
		}
		if (name == PropertyName._gameOverShown)
		{
			value = VariantUtils.CreateFrom(in _gameOverShown);
			return true;
		}
		if (name == PropertyName._isShowingPopup)
		{
			value = VariantUtils.CreateFrom(in _isShowingPopup);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.Interactable, PropertyHint.NodeType, "InteractableComponent", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.EndPanelDuration, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.StoryPanelsGroup, PropertyHint.ResourceType, "ResourceGroup", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName._gameOverShown, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName._isShowingPopup, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Interactable, Variant.From(in Interactable));
		info.AddProperty(PropertyName.EndPanelDuration, Variant.From(in EndPanelDuration));
		info.AddProperty(PropertyName.StoryPanelsGroup, Variant.From(in StoryPanelsGroup));
		info.AddProperty(PropertyName._gameOverShown, Variant.From(in _gameOverShown));
		info.AddProperty(PropertyName._isShowingPopup, Variant.From(in _isShowingPopup));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Interactable, out var value))
		{
			Interactable = value.As<InteractableComponent>();
		}
		if (info.TryGetProperty(PropertyName.EndPanelDuration, out var value2))
		{
			EndPanelDuration = value2.As<float>();
		}
		if (info.TryGetProperty(PropertyName.StoryPanelsGroup, out var value3))
		{
			StoryPanelsGroup = value3.As<ResourceGroup>();
		}
		if (info.TryGetProperty(PropertyName._gameOverShown, out var value4))
		{
			_gameOverShown = value4.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._isShowingPopup, out var value5))
		{
			_isShowingPopup = value5.As<bool>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.InteractableWinComponent;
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
