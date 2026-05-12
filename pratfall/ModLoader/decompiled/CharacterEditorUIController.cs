using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/ui/hud/CharacterEditorUIController.cs")]
public class CharacterEditorUIController : UIViewControllerBase, ILifecycleHandler
{
	public new class MethodName : UIViewControllerBase.MethodName
	{
		public new static readonly StringName _EnterTree = "_EnterTree";

		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName OnPostLevelLoad = "OnPostLevelLoad";

		public static readonly StringName OnReady = "OnReady";

		public new static readonly StringName _Notification = "_Notification";

		public new static readonly StringName _Input = "_Input";

		public new static readonly StringName Show = "Show";

		public new static readonly StringName Hide = "Hide";

		public static readonly StringName UpdateDetails = "UpdateDetails";

		public static readonly StringName Randomize = "Randomize";

		public static readonly StringName OnCloseButtonClicked = "OnCloseButtonClicked";

		public static readonly StringName OnRandomizeButtonClicked = "OnRandomizeButtonClicked";

		public static readonly StringName ToggleCreatorCodePanel = "ToggleCreatorCodePanel";

		public static readonly StringName OnCancelCreatorCodeClicked = "OnCancelCreatorCodeClicked";

		public static readonly StringName OnCreatorCodeLineEditSubmitted = "OnCreatorCodeLineEditSubmitted";

		public static readonly StringName OnApplyCreatorCodeClicked = "OnApplyCreatorCodeClicked";
	}

	public new class PropertyName : UIViewControllerBase.PropertyName
	{
		public static readonly StringName CharacterEditorCameraScene = "CharacterEditorCameraScene";

		public static readonly StringName PlayerColorGrid = "PlayerColorGrid";

		public static readonly StringName NoseColorGrid = "NoseColorGrid";

		public static readonly StringName ShirtColorGrid = "ShirtColorGrid";

		public static readonly StringName CosmeticSlotGrids = "CosmeticSlotGrids";

		public static readonly StringName ScrollContainer = "ScrollContainer";

		public static readonly StringName FinishButton = "FinishButton";

		public static readonly StringName CosmeticDetails = "CosmeticDetails";

		public static readonly StringName CosmeticDetailsName = "CosmeticDetailsName";

		public static readonly StringName CosmeticDetailsUnlocked = "CosmeticDetailsUnlocked";

		public static readonly StringName LockedIcon = "LockedIcon";

		public static readonly StringName UnlockedIcon = "UnlockedIcon";

		public static readonly StringName CosmeticDetailsUnlockedByName = "CosmeticDetailsUnlockedByName";

		public static readonly StringName CosmeticDetailsUnlockedBy = "CosmeticDetailsUnlockedBy";

		public static readonly StringName CosmeticDetailsUnlockedContainer = "CosmeticDetailsUnlockedContainer";

		public static readonly StringName CosmeticDetailsNotInDemo = "CosmeticDetailsNotInDemo";

		public static readonly StringName CosmeticDetailsProgress = "CosmeticDetailsProgress";

		public static readonly StringName CosmeticDetailsProgressLabel = "CosmeticDetailsProgressLabel";

		public static readonly StringName CreatorCodePanel = "CreatorCodePanel";

		public static readonly StringName CreatorCodeLineEdit = "CreatorCodeLineEdit";

		public static readonly StringName _characterEditorCamera = "_characterEditorCamera";
	}

	public new class SignalName : UIViewControllerBase.SignalName
	{
	}

	public static CharacterEditorUIController Instance;

	[Export(PropertyHint.None, "")]
	public PackedScene CharacterEditorCameraScene;

	[Export(PropertyHint.None, "")]
	public CosmeticColorSlotGrid PlayerColorGrid;

	[Export(PropertyHint.None, "")]
	public CosmeticColorSlotGrid NoseColorGrid;

	[Export(PropertyHint.None, "")]
	public CosmeticColorSlotGrid ShirtColorGrid;

	[Export(PropertyHint.None, "")]
	public CosmeticSlotGrid[] CosmeticSlotGrids;

	[Export(PropertyHint.None, "")]
	public ScrollContainer ScrollContainer;

	[Export(PropertyHint.None, "")]
	public Control FinishButton;

	[Export(PropertyHint.None, "")]
	public Control CosmeticDetails;

	[Export(PropertyHint.None, "")]
	public Label CosmeticDetailsName;

	[Export(PropertyHint.None, "")]
	public TextureRect CosmeticDetailsUnlocked;

	[Export(PropertyHint.None, "")]
	public Texture2D LockedIcon;

	[Export(PropertyHint.None, "")]
	public Texture2D UnlockedIcon;

	[Export(PropertyHint.None, "")]
	public Label CosmeticDetailsUnlockedByName;

	[Export(PropertyHint.None, "")]
	public Label CosmeticDetailsUnlockedBy;

	[Export(PropertyHint.None, "")]
	public Control CosmeticDetailsUnlockedContainer;

	[Export(PropertyHint.None, "")]
	public Label CosmeticDetailsNotInDemo;

	[Export(PropertyHint.None, "")]
	public ProgressBar CosmeticDetailsProgress;

	[Export(PropertyHint.None, "")]
	public Label CosmeticDetailsProgressLabel;

	[Export(PropertyHint.None, "")]
	public Control CreatorCodePanel;

	[Export(PropertyHint.None, "")]
	public LineEdit CreatorCodeLineEdit;

	private CharacterEditorCamera _characterEditorCamera;

	public override void _EnterTree()
	{
		base._EnterTree();
		Instance = this;
	}

	public void OnStart()
	{
		if (LevelManager.Instance.IsValid())
		{
			LevelManager instance = LevelManager.Instance;
			instance.OnPostLevelLoad = (Action)Delegate.Combine(instance.OnPostLevelLoad, new Action(OnPostLevelLoad));
		}
	}

	public void OnDestroy()
	{
		if (LevelManager.Instance.IsValid())
		{
			LevelManager instance = LevelManager.Instance;
			instance.OnPostLevelLoad = (Action)Delegate.Remove(instance.OnPostLevelLoad, new Action(OnPostLevelLoad));
		}
	}

	private void OnPostLevelLoad()
	{
		if (IsVisible())
		{
			Hide();
		}
	}

	public void OnReady()
	{
		PlayerColorGrid.IsCurrentlySelectedColor = (int i) => i == SavegameManager.CurrentSavegame.PlayerColorIndex;
		CosmeticColorSlotGrid playerColorGrid = PlayerColorGrid;
		playerColorGrid.OnSelectedColor = (Action<CosmeticColorSlotGrid, int>)Delegate.Combine(playerColorGrid.OnSelectedColor, (Action<CosmeticColorSlotGrid, int>)delegate(CosmeticColorSlotGrid grid, int i)
		{
			if (Player.LocalPlayer.IsValid())
			{
				Player.LocalPlayer.SetColor(i);
			}
			UpdateDetails(show: false, null);
		});
		NoseColorGrid.IsCurrentlySelectedColor = (int i) => i == SavegameManager.CurrentSavegame.NoseColorIndex;
		CosmeticColorSlotGrid noseColorGrid = NoseColorGrid;
		noseColorGrid.OnSelectedColor = (Action<CosmeticColorSlotGrid, int>)Delegate.Combine(noseColorGrid.OnSelectedColor, (Action<CosmeticColorSlotGrid, int>)delegate(CosmeticColorSlotGrid grid, int i)
		{
			UpdateDetails(show: false, null);
			SavegameManager.CurrentSavegame.NoseColorIndex = i;
			SavegameManager.Save();
			if (Player.LocalPlayer.IsValid() && Player.LocalPlayer.PlayerCosmeticsComponent.IsValid())
			{
				Player.LocalPlayer.PlayerCosmeticsComponent.ApplyLocalColorsToNetwork();
			}
		});
		ShirtColorGrid.IsCurrentlySelectedColor = (int i) => i == SavegameManager.CurrentSavegame.ShirtColorIndex;
		CosmeticColorSlotGrid shirtColorGrid = ShirtColorGrid;
		shirtColorGrid.OnSelectedColor = (Action<CosmeticColorSlotGrid, int>)Delegate.Combine(shirtColorGrid.OnSelectedColor, (Action<CosmeticColorSlotGrid, int>)delegate(CosmeticColorSlotGrid grid, int i)
		{
			UpdateDetails(show: false, null);
			SavegameManager.CurrentSavegame.ShirtColorIndex = i;
			SavegameManager.Save();
			if (Player.LocalPlayer.IsValid() && Player.LocalPlayer.PlayerCosmeticsComponent.IsValid())
			{
				Player.LocalPlayer.PlayerCosmeticsComponent.ApplyLocalColorsToNetwork();
			}
		});
		PlayerColorGrid.UpdateUI();
		NoseColorGrid.UpdateUI();
		ShirtColorGrid.UpdateUI();
		CosmeticSlotGrid[] cosmeticSlotGrids = CosmeticSlotGrids;
		foreach (CosmeticSlotGrid obj in cosmeticSlotGrids)
		{
			obj.OnClickedCosmetic = (Action<CosmeticConfig, bool>)Delegate.Combine(obj.OnClickedCosmetic, (Action<CosmeticConfig, bool>)delegate(CosmeticConfig config, bool showDetails)
			{
				if (showDetails)
				{
					UpdateDetails(show: true, config);
				}
				if (Player.LocalPlayer.IsValid() && Player.LocalPlayer.PlayerCosmeticsComponent.IsValid())
				{
					Player.LocalPlayer.PlayerCosmeticsComponent.CheckCosmeticsForUnlocked(config.SlotType);
				}
				CosmeticSlotGrid[] cosmeticSlotGrids2 = CosmeticSlotGrids;
				for (int i = 0; i < cosmeticSlotGrids2.Length; i++)
				{
					cosmeticSlotGrids2[i].UpdateSelected();
				}
			});
		}
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	public override void _Input(InputEvent inputEvent)
	{
		base._Input(inputEvent);
		if (IsVisible() && InputManager.IsCursorVisible && inputEvent.IsActionReleased(InputActions.UiCancel))
		{
			WaitFrameJob.Create(delegate
			{
				GetViewport().SetInputAsHandled();
				OnCloseButtonClicked();
			}, 1uL);
		}
	}

	public override void Show()
	{
		if (!IsVisible())
		{
			Network.VoiceManager.EnableLocalVoicePlayerComponentUpdate = true;
			InputManager.Instance.RequestShowCursor(this);
			PlayerHudController.Instance.SetVisible(isVisible: false);
			Player.LocalPlayer.SetNodesHiddenLocally(hidden: false);
			if (LevelManager.GetActiveWorldRoot(out var worldRoot))
			{
				_characterEditorCamera = (CharacterEditorCamera)CharacterEditorCameraScene.Instantiate(PackedScene.GenEditState.Disabled);
				worldRoot.AddChild(_characterEditorCamera, forceReadableName: false, InternalMode.Disabled);
			}
			Player.LocalPlayer.FirstPersonMovementComponent.SetVerticalRotation(0f);
			Player.LocalPlayer.TalkAnimationBlendComponent.ShowMouthOpenABit = true;
			CosmeticSlotGrid[] cosmeticSlotGrids = CosmeticSlotGrids;
			for (int i = 0; i < cosmeticSlotGrids.Length; i++)
			{
				cosmeticSlotGrids[i].UpdateUI();
			}
			WaitFrameJob.Create(delegate
			{
				PlayerColorGrid.FirstControl.GrabFocus();
				for (int k = 0; k < PlayerColorGrid.AddedControls.Count; k++)
				{
					CosmeticColorItemEntry cosmeticColorItemEntry = PlayerColorGrid.AddedControls[k];
					if (k < PlayerColorGrid.GridControl.Columns)
					{
						cosmeticColorItemEntry.FocusNeighborTop = cosmeticColorItemEntry.GetPathTo(FinishButton);
					}
				}
				FinishButton.FocusNeighborBottom = FinishButton.GetPathTo(PlayerColorGrid.FirstControl);
			}, 1uL);
			ScrollContainer.SetVScroll(0);
		}
		base.Show();
	}

	public override void Hide()
	{
		if (IsVisible())
		{
			if (Player.LocalPlayer.IsValid() && Player.LocalPlayer.PlayerCosmeticsComponent.IsValid())
			{
				Player.LocalPlayer.PlayerCosmeticsComponent.CheckCosmeticsForUnlocked();
			}
			SavegameManager.Save();
			Network.VoiceManager.EnableLocalVoicePlayerComponentUpdate = false;
			InputManager.Instance.ReleaseShowCursor(this);
			PlayerHudController.Instance.SetVisible(isVisible: true);
			if (Player.LocalPlayer.IsValid())
			{
				Player.LocalPlayer.SetNodesHiddenLocally(hidden: true);
				Player.LocalPlayer.TalkAnimationBlendComponent.ShowMouthOpenABit = false;
			}
			if (_characterEditorCamera.IsValid())
			{
				_characterEditorCamera.QueueFree();
				_characterEditorCamera = null;
			}
		}
		base.Hide();
	}

	private void UpdateDetails(bool show, CosmeticConfig cosmeticConfig)
	{
		if (!cosmeticConfig.IsValid())
		{
			return;
		}
		if (!show)
		{
			CosmeticDetails.Visible = false;
			return;
		}
		CosmeticDetails.Visible = true;
		CosmeticDetailsName.Text = cosmeticConfig.GetDisplayName();
		CosmeticDetailsNotInDemo.Visible = false;
		CosmeticDetailsProgress.Visible = false;
		CosmeticDetailsUnlocked.Texture = (cosmeticConfig.IsLocallyUnlocked() ? UnlockedIcon : LockedIcon);
		if (cosmeticConfig.Requirement.IsValid() && Player.LocalPlayer.IsValid())
		{
			CosmeticDetailsUnlocked.Visible = true;
			CosmeticDetailsUnlockedContainer.Visible = true;
			CosmeticDetailsUnlockedBy.Text = string.Format(Localization.UnlockedByText, TranslationServer.Translate(new StringName(cosmeticConfig.Requirement.Description)));
			CosmeticDetailsUnlockedByName.Text = TranslationServer.Translate(new StringName(cosmeticConfig.Requirement.Name));
			{
				foreach (StatsRuntimeBehavior statBehavior in Player.LocalPlayer.StatsRuntimeComponent.GetStatBehaviors())
				{
					if (statBehavior.StatsConfig == cosmeticConfig.Requirement)
					{
						if (statBehavior.StatsConfig.ShowProgressbarIfAvailable && statBehavior.GetProgress(out var current2, out var max))
						{
							CosmeticDetailsProgress.Visible = true;
							CosmeticDetailsProgress.Value = current2 / max * 100f;
							CosmeticDetailsProgressLabel.Text = $"{current2}/{max}";
						}
						break;
					}
				}
				return;
			}
		}
		CosmeticDetailsUnlocked.Visible = false;
		CosmeticDetailsUnlockedContainer.Visible = false;
	}

	private void Randomize()
	{
		PlayerColorGrid.Randomize();
		NoseColorGrid.Randomize();
		ShirtColorGrid.Randomize();
		CosmeticSlotGrid[] cosmeticSlotGrids = CosmeticSlotGrids;
		for (int i = 0; i < cosmeticSlotGrids.Length; i++)
		{
			cosmeticSlotGrids[i].Randomize();
		}
	}

	private void OnCloseButtonClicked()
	{
		Hide();
	}

	private void OnRandomizeButtonClicked()
	{
		Randomize();
	}

	private void ToggleCreatorCodePanel()
	{
		CreatorCodePanel.Visible = !CreatorCodePanel.Visible;
		if (CreatorCodePanel.Visible)
		{
			CreatorCodeLineEdit.GrabFocus();
		}
	}

	private void OnCancelCreatorCodeClicked()
	{
		CreatorCodePanel.Visible = false;
		PlayerColorGrid.FirstControl.GrabFocus();
	}

	private void OnCreatorCodeLineEditSubmitted(string text)
	{
		OnApplyCreatorCodeClicked();
	}

	private void OnApplyCreatorCodeClicked()
	{
		string text = CreatorCodeLineEdit.Text;
		if (text.IsNullOrEmpty())
		{
			return;
		}
		CosmeticConfig cosmetic = null;
		IPersistentId[] allPersistendIds = PersistentIds.GetAllPersistendIds();
		for (int i = 0; i < allPersistendIds.Length; i++)
		{
			if (allPersistendIds[i] is CosmeticConfig cosmeticConfig && cosmeticConfig.CreatorCode == text.ToUpper())
			{
				cosmetic = cosmeticConfig;
			}
		}
		if (!cosmetic.IsValid())
		{
			return;
		}
		CreatorCodeLineEdit.Text = "";
		if (SavegameManager.CurrentSavegame.UnlockedCreatorCodes.Contains(text))
		{
			return;
		}
		ToastUIController.Instance.Show(string.Format(Localization.ToastUnlockedCreatorCodesText, cosmetic.GetDisplayName()));
		SavegameManager.CurrentSavegame.UnlockedCreatorCodes.Add(text);
		SavegameManager.Save(1.0, delegate
		{
			if (cosmetic.IsValid() && this.IsValid())
			{
				Player.LocalPlayer.PlayerCosmeticsComponent.ApplyCosmeticConfig(cosmetic);
				CosmeticSlotGrid[] cosmeticSlotGrids = CosmeticSlotGrids;
				for (int j = 0; j < cosmeticSlotGrids.Length; j++)
				{
					cosmeticSlotGrids[j].UpdateUI();
				}
				UpdateDetails(show: true, cosmetic);
			}
		});
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(17)
		{
			new MethodInfo(MethodName._EnterTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnPostLevelLoad, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnReady, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Notification, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "what", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName._Input, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "inputEvent", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(MethodName.Show, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.Hide, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.UpdateDetails, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "show", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Object, "cosmeticConfig", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false)
			}, null),
			new MethodInfo(MethodName.Randomize, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnCloseButtonClicked, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnRandomizeButtonClicked, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ToggleCreatorCodePanel, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnCancelCreatorCodeClicked, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnCreatorCodeLineEditSubmitted, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.OnApplyCreatorCodeClicked, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName._EnterTree && args.Count == 0)
		{
			_EnterTree();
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
		if (method == MethodName.OnPostLevelLoad && args.Count == 0)
		{
			OnPostLevelLoad();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnReady && args.Count == 0)
		{
			OnReady();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._Notification && args.Count == 1)
		{
			_Notification(VariantUtils.ConvertTo<int>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._Input && args.Count == 1)
		{
			_Input(VariantUtils.ConvertTo<InputEvent>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.Show && args.Count == 0)
		{
			Show();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.Hide && args.Count == 0)
		{
			Hide();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UpdateDetails && args.Count == 2)
		{
			UpdateDetails(VariantUtils.ConvertTo<bool>(in args[0]), VariantUtils.ConvertTo<CosmeticConfig>(in args[1]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.Randomize && args.Count == 0)
		{
			Randomize();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnCloseButtonClicked && args.Count == 0)
		{
			OnCloseButtonClicked();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnRandomizeButtonClicked && args.Count == 0)
		{
			OnRandomizeButtonClicked();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ToggleCreatorCodePanel && args.Count == 0)
		{
			ToggleCreatorCodePanel();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnCancelCreatorCodeClicked && args.Count == 0)
		{
			OnCancelCreatorCodeClicked();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnCreatorCodeLineEditSubmitted && args.Count == 1)
		{
			OnCreatorCodeLineEditSubmitted(VariantUtils.ConvertTo<string>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnApplyCreatorCodeClicked && args.Count == 0)
		{
			OnApplyCreatorCodeClicked();
			ret = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName._EnterTree)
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
		if (method == MethodName.OnPostLevelLoad)
		{
			return true;
		}
		if (method == MethodName.OnReady)
		{
			return true;
		}
		if (method == MethodName._Notification)
		{
			return true;
		}
		if (method == MethodName._Input)
		{
			return true;
		}
		if (method == MethodName.Show)
		{
			return true;
		}
		if (method == MethodName.Hide)
		{
			return true;
		}
		if (method == MethodName.UpdateDetails)
		{
			return true;
		}
		if (method == MethodName.Randomize)
		{
			return true;
		}
		if (method == MethodName.OnCloseButtonClicked)
		{
			return true;
		}
		if (method == MethodName.OnRandomizeButtonClicked)
		{
			return true;
		}
		if (method == MethodName.ToggleCreatorCodePanel)
		{
			return true;
		}
		if (method == MethodName.OnCancelCreatorCodeClicked)
		{
			return true;
		}
		if (method == MethodName.OnCreatorCodeLineEditSubmitted)
		{
			return true;
		}
		if (method == MethodName.OnApplyCreatorCodeClicked)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.CharacterEditorCameraScene)
		{
			CharacterEditorCameraScene = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.PlayerColorGrid)
		{
			PlayerColorGrid = VariantUtils.ConvertTo<CosmeticColorSlotGrid>(in value);
			return true;
		}
		if (name == PropertyName.NoseColorGrid)
		{
			NoseColorGrid = VariantUtils.ConvertTo<CosmeticColorSlotGrid>(in value);
			return true;
		}
		if (name == PropertyName.ShirtColorGrid)
		{
			ShirtColorGrid = VariantUtils.ConvertTo<CosmeticColorSlotGrid>(in value);
			return true;
		}
		if (name == PropertyName.CosmeticSlotGrids)
		{
			CosmeticSlotGrids = VariantUtils.ConvertToSystemArrayOfGodotObject<CosmeticSlotGrid>(in value);
			return true;
		}
		if (name == PropertyName.ScrollContainer)
		{
			ScrollContainer = VariantUtils.ConvertTo<ScrollContainer>(in value);
			return true;
		}
		if (name == PropertyName.FinishButton)
		{
			FinishButton = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.CosmeticDetails)
		{
			CosmeticDetails = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.CosmeticDetailsName)
		{
			CosmeticDetailsName = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == PropertyName.CosmeticDetailsUnlocked)
		{
			CosmeticDetailsUnlocked = VariantUtils.ConvertTo<TextureRect>(in value);
			return true;
		}
		if (name == PropertyName.LockedIcon)
		{
			LockedIcon = VariantUtils.ConvertTo<Texture2D>(in value);
			return true;
		}
		if (name == PropertyName.UnlockedIcon)
		{
			UnlockedIcon = VariantUtils.ConvertTo<Texture2D>(in value);
			return true;
		}
		if (name == PropertyName.CosmeticDetailsUnlockedByName)
		{
			CosmeticDetailsUnlockedByName = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == PropertyName.CosmeticDetailsUnlockedBy)
		{
			CosmeticDetailsUnlockedBy = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == PropertyName.CosmeticDetailsUnlockedContainer)
		{
			CosmeticDetailsUnlockedContainer = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.CosmeticDetailsNotInDemo)
		{
			CosmeticDetailsNotInDemo = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == PropertyName.CosmeticDetailsProgress)
		{
			CosmeticDetailsProgress = VariantUtils.ConvertTo<ProgressBar>(in value);
			return true;
		}
		if (name == PropertyName.CosmeticDetailsProgressLabel)
		{
			CosmeticDetailsProgressLabel = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == PropertyName.CreatorCodePanel)
		{
			CreatorCodePanel = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.CreatorCodeLineEdit)
		{
			CreatorCodeLineEdit = VariantUtils.ConvertTo<LineEdit>(in value);
			return true;
		}
		if (name == PropertyName._characterEditorCamera)
		{
			_characterEditorCamera = VariantUtils.ConvertTo<CharacterEditorCamera>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.CharacterEditorCameraScene)
		{
			value = VariantUtils.CreateFrom(in CharacterEditorCameraScene);
			return true;
		}
		if (name == PropertyName.PlayerColorGrid)
		{
			value = VariantUtils.CreateFrom(in PlayerColorGrid);
			return true;
		}
		if (name == PropertyName.NoseColorGrid)
		{
			value = VariantUtils.CreateFrom(in NoseColorGrid);
			return true;
		}
		if (name == PropertyName.ShirtColorGrid)
		{
			value = VariantUtils.CreateFrom(in ShirtColorGrid);
			return true;
		}
		if (name == PropertyName.CosmeticSlotGrids)
		{
			GodotObject[] cosmeticSlotGrids = CosmeticSlotGrids;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(cosmeticSlotGrids);
			return true;
		}
		if (name == PropertyName.ScrollContainer)
		{
			value = VariantUtils.CreateFrom(in ScrollContainer);
			return true;
		}
		if (name == PropertyName.FinishButton)
		{
			value = VariantUtils.CreateFrom(in FinishButton);
			return true;
		}
		if (name == PropertyName.CosmeticDetails)
		{
			value = VariantUtils.CreateFrom(in CosmeticDetails);
			return true;
		}
		if (name == PropertyName.CosmeticDetailsName)
		{
			value = VariantUtils.CreateFrom(in CosmeticDetailsName);
			return true;
		}
		if (name == PropertyName.CosmeticDetailsUnlocked)
		{
			value = VariantUtils.CreateFrom(in CosmeticDetailsUnlocked);
			return true;
		}
		if (name == PropertyName.LockedIcon)
		{
			value = VariantUtils.CreateFrom(in LockedIcon);
			return true;
		}
		if (name == PropertyName.UnlockedIcon)
		{
			value = VariantUtils.CreateFrom(in UnlockedIcon);
			return true;
		}
		if (name == PropertyName.CosmeticDetailsUnlockedByName)
		{
			value = VariantUtils.CreateFrom(in CosmeticDetailsUnlockedByName);
			return true;
		}
		if (name == PropertyName.CosmeticDetailsUnlockedBy)
		{
			value = VariantUtils.CreateFrom(in CosmeticDetailsUnlockedBy);
			return true;
		}
		if (name == PropertyName.CosmeticDetailsUnlockedContainer)
		{
			value = VariantUtils.CreateFrom(in CosmeticDetailsUnlockedContainer);
			return true;
		}
		if (name == PropertyName.CosmeticDetailsNotInDemo)
		{
			value = VariantUtils.CreateFrom(in CosmeticDetailsNotInDemo);
			return true;
		}
		if (name == PropertyName.CosmeticDetailsProgress)
		{
			value = VariantUtils.CreateFrom(in CosmeticDetailsProgress);
			return true;
		}
		if (name == PropertyName.CosmeticDetailsProgressLabel)
		{
			value = VariantUtils.CreateFrom(in CosmeticDetailsProgressLabel);
			return true;
		}
		if (name == PropertyName.CreatorCodePanel)
		{
			value = VariantUtils.CreateFrom(in CreatorCodePanel);
			return true;
		}
		if (name == PropertyName.CreatorCodeLineEdit)
		{
			value = VariantUtils.CreateFrom(in CreatorCodeLineEdit);
			return true;
		}
		if (name == PropertyName._characterEditorCamera)
		{
			value = VariantUtils.CreateFrom(in _characterEditorCamera);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.CharacterEditorCameraScene, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.PlayerColorGrid, PropertyHint.NodeType, "CosmeticColorSlotGrid", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.NoseColorGrid, PropertyHint.NodeType, "CosmeticColorSlotGrid", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ShirtColorGrid, PropertyHint.NodeType, "CosmeticColorSlotGrid", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Array, PropertyName.CosmeticSlotGrids, PropertyHint.TypeString, "24/34:CosmeticSlotGrid", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ScrollContainer, PropertyHint.NodeType, "ScrollContainer", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.FinishButton, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.CosmeticDetails, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.CosmeticDetailsName, PropertyHint.NodeType, "Label", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.CosmeticDetailsUnlocked, PropertyHint.NodeType, "TextureRect", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.LockedIcon, PropertyHint.ResourceType, "Texture2D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.UnlockedIcon, PropertyHint.ResourceType, "Texture2D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.CosmeticDetailsUnlockedByName, PropertyHint.NodeType, "Label", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.CosmeticDetailsUnlockedBy, PropertyHint.NodeType, "Label", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.CosmeticDetailsUnlockedContainer, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.CosmeticDetailsNotInDemo, PropertyHint.NodeType, "Label", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.CosmeticDetailsProgress, PropertyHint.NodeType, "ProgressBar", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.CosmeticDetailsProgressLabel, PropertyHint.NodeType, "Label", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.CreatorCodePanel, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.CreatorCodeLineEdit, PropertyHint.NodeType, "LineEdit", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName._characterEditorCamera, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.CharacterEditorCameraScene, Variant.From(in CharacterEditorCameraScene));
		info.AddProperty(PropertyName.PlayerColorGrid, Variant.From(in PlayerColorGrid));
		info.AddProperty(PropertyName.NoseColorGrid, Variant.From(in NoseColorGrid));
		info.AddProperty(PropertyName.ShirtColorGrid, Variant.From(in ShirtColorGrid));
		StringName cosmeticSlotGrids = PropertyName.CosmeticSlotGrids;
		GodotObject[] cosmeticSlotGrids2 = CosmeticSlotGrids;
		info.AddProperty(cosmeticSlotGrids, Variant.CreateFrom(cosmeticSlotGrids2));
		info.AddProperty(PropertyName.ScrollContainer, Variant.From(in ScrollContainer));
		info.AddProperty(PropertyName.FinishButton, Variant.From(in FinishButton));
		info.AddProperty(PropertyName.CosmeticDetails, Variant.From(in CosmeticDetails));
		info.AddProperty(PropertyName.CosmeticDetailsName, Variant.From(in CosmeticDetailsName));
		info.AddProperty(PropertyName.CosmeticDetailsUnlocked, Variant.From(in CosmeticDetailsUnlocked));
		info.AddProperty(PropertyName.LockedIcon, Variant.From(in LockedIcon));
		info.AddProperty(PropertyName.UnlockedIcon, Variant.From(in UnlockedIcon));
		info.AddProperty(PropertyName.CosmeticDetailsUnlockedByName, Variant.From(in CosmeticDetailsUnlockedByName));
		info.AddProperty(PropertyName.CosmeticDetailsUnlockedBy, Variant.From(in CosmeticDetailsUnlockedBy));
		info.AddProperty(PropertyName.CosmeticDetailsUnlockedContainer, Variant.From(in CosmeticDetailsUnlockedContainer));
		info.AddProperty(PropertyName.CosmeticDetailsNotInDemo, Variant.From(in CosmeticDetailsNotInDemo));
		info.AddProperty(PropertyName.CosmeticDetailsProgress, Variant.From(in CosmeticDetailsProgress));
		info.AddProperty(PropertyName.CosmeticDetailsProgressLabel, Variant.From(in CosmeticDetailsProgressLabel));
		info.AddProperty(PropertyName.CreatorCodePanel, Variant.From(in CreatorCodePanel));
		info.AddProperty(PropertyName.CreatorCodeLineEdit, Variant.From(in CreatorCodeLineEdit));
		info.AddProperty(PropertyName._characterEditorCamera, Variant.From(in _characterEditorCamera));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.CharacterEditorCameraScene, out var value))
		{
			CharacterEditorCameraScene = value.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.PlayerColorGrid, out var value2))
		{
			PlayerColorGrid = value2.As<CosmeticColorSlotGrid>();
		}
		if (info.TryGetProperty(PropertyName.NoseColorGrid, out var value3))
		{
			NoseColorGrid = value3.As<CosmeticColorSlotGrid>();
		}
		if (info.TryGetProperty(PropertyName.ShirtColorGrid, out var value4))
		{
			ShirtColorGrid = value4.As<CosmeticColorSlotGrid>();
		}
		if (info.TryGetProperty(PropertyName.CosmeticSlotGrids, out var value5))
		{
			CosmeticSlotGrids = value5.AsGodotObjectArray<CosmeticSlotGrid>();
		}
		if (info.TryGetProperty(PropertyName.ScrollContainer, out var value6))
		{
			ScrollContainer = value6.As<ScrollContainer>();
		}
		if (info.TryGetProperty(PropertyName.FinishButton, out var value7))
		{
			FinishButton = value7.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.CosmeticDetails, out var value8))
		{
			CosmeticDetails = value8.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.CosmeticDetailsName, out var value9))
		{
			CosmeticDetailsName = value9.As<Label>();
		}
		if (info.TryGetProperty(PropertyName.CosmeticDetailsUnlocked, out var value10))
		{
			CosmeticDetailsUnlocked = value10.As<TextureRect>();
		}
		if (info.TryGetProperty(PropertyName.LockedIcon, out var value11))
		{
			LockedIcon = value11.As<Texture2D>();
		}
		if (info.TryGetProperty(PropertyName.UnlockedIcon, out var value12))
		{
			UnlockedIcon = value12.As<Texture2D>();
		}
		if (info.TryGetProperty(PropertyName.CosmeticDetailsUnlockedByName, out var value13))
		{
			CosmeticDetailsUnlockedByName = value13.As<Label>();
		}
		if (info.TryGetProperty(PropertyName.CosmeticDetailsUnlockedBy, out var value14))
		{
			CosmeticDetailsUnlockedBy = value14.As<Label>();
		}
		if (info.TryGetProperty(PropertyName.CosmeticDetailsUnlockedContainer, out var value15))
		{
			CosmeticDetailsUnlockedContainer = value15.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.CosmeticDetailsNotInDemo, out var value16))
		{
			CosmeticDetailsNotInDemo = value16.As<Label>();
		}
		if (info.TryGetProperty(PropertyName.CosmeticDetailsProgress, out var value17))
		{
			CosmeticDetailsProgress = value17.As<ProgressBar>();
		}
		if (info.TryGetProperty(PropertyName.CosmeticDetailsProgressLabel, out var value18))
		{
			CosmeticDetailsProgressLabel = value18.As<Label>();
		}
		if (info.TryGetProperty(PropertyName.CreatorCodePanel, out var value19))
		{
			CreatorCodePanel = value19.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.CreatorCodeLineEdit, out var value20))
		{
			CreatorCodeLineEdit = value20.As<LineEdit>();
		}
		if (info.TryGetProperty(PropertyName._characterEditorCamera, out var value21))
		{
			_characterEditorCamera = value21.As<CharacterEditorCamera>();
		}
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
