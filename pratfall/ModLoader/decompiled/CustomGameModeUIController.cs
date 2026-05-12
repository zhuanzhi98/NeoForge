using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.Collections;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/ui/hud/CustomGameModeUIController.cs")]
public class CustomGameModeUIController : UIViewControllerBase
{
	public new class MethodName : UIViewControllerBase.MethodName
	{
		public new static readonly StringName _EnterTree = "_EnterTree";

		public new static readonly StringName _ExitTree = "_ExitTree";

		public new static readonly StringName Show = "Show";

		public new static readonly StringName Hide = "Hide";

		public static readonly StringName OnSingleSettingChanged = "OnSingleSettingChanged";

		public static readonly StringName OnCustomSettingsChanged = "OnCustomSettingsChanged";

		public static readonly StringName OnOnLocalChanged = "OnOnLocalChanged";

		public new static readonly StringName _Ready = "_Ready";

		public static readonly StringName IsReadonly = "IsReadonly";

		public static readonly StringName UpdateReadonly = "UpdateReadonly";

		public static readonly StringName UpdateText = "UpdateText";

		public new static readonly StringName OnUIUpdate = "OnUIUpdate";

		public static readonly StringName SetupSegments = "SetupSegments";

		public static readonly StringName SetupDefaultSegments = "SetupDefaultSegments";

		public static readonly StringName SetupToggle = "SetupToggle";

		public static readonly StringName SetupPresets = "SetupPresets";

		public static readonly StringName SetupMaterials = "SetupMaterials";

		public static readonly StringName SetTabActive = "SetTabActive";

		public new static readonly StringName OnGuiFocusChanged = "OnGuiFocusChanged";

		public static readonly StringName OnCloseButtonClicked = "OnCloseButtonClicked";

		public static readonly StringName UpdateInputChange = "UpdateInputChange";

		public new static readonly StringName _Input = "_Input";

		public static readonly StringName HandleTabBar = "HandleTabBar";

		public static readonly StringName UpdateCustomizationTabViews = "UpdateCustomizationTabViews";

		public static readonly StringName DisableAllHazardsAndPlants = "DisableAllHazardsAndPlants";

		public static readonly StringName EnableAllHazardsAndPlants = "EnableAllHazardsAndPlants";

		public static readonly StringName DisableAllFood = "DisableAllFood";

		public static readonly StringName EnableAllFood = "EnableAllFood";

		public static readonly StringName DisableAllItems = "DisableAllItems";

		public static readonly StringName EnableAllItems = "EnableAllItems";
	}

	public new class PropertyName : UIViewControllerBase.PropertyName
	{
		public static readonly StringName CustomizationControl = "CustomizationControl";

		public static readonly StringName CustomizationTabBar = "CustomizationTabBar";

		public static readonly StringName CustomizationTabBarItems = "CustomizationTabBarItems";

		public static readonly StringName AllControls = "AllControls";

		public static readonly StringName ButtonsToMakeReadonly = "ButtonsToMakeReadonly";

		public static readonly StringName SegmentsPresets = "SegmentsPresets";

		public static readonly StringName SegmentsBiomeGeneration = "SegmentsBiomeGeneration";

		public static readonly StringName SegmentsBiomeLength = "SegmentsBiomeLength";

		public static readonly StringName ValueInputSeed = "ValueInputSeed";

		public static readonly StringName SegmentsHydrantCheckpoints = "SegmentsHydrantCheckpoints";

		public static readonly StringName ToggleDisableDirectRevive = "ToggleDisableDirectRevive";

		public static readonly StringName ToggleDisableHydrantRevive = "ToggleDisableHydrantRevive";

		public static readonly StringName SegmentsExplosionRadius = "SegmentsExplosionRadius";

		public static readonly StringName SegmentsExplosionDamage = "SegmentsExplosionDamage";

		public static readonly StringName ToggleLowGravity = "ToggleLowGravity";

		public static readonly StringName MaterialControls = "MaterialControls";

		public static readonly StringName ValidMaterials = "ValidMaterials";

		public static readonly StringName GridToggleControlsHazardsPlants = "GridToggleControlsHazardsPlants";

		public static readonly StringName SegmentsFallDamage = "SegmentsFallDamage";

		public static readonly StringName ToggleFallRagdoll = "ToggleFallRagdoll";

		public static readonly StringName SegmentsHealthDrain = "SegmentsHealthDrain";

		public static readonly StringName ToggleDisableRagdollOnHit = "ToggleDisableRagdollOnHit";

		public static readonly StringName ToggleDisableJump = "ToggleDisableJump";

		public static readonly StringName ToggleDisableGlowsticks = "ToggleDisableGlowsticks";

		public static readonly StringName ToggleDisablePickaxe = "ToggleDisablePickaxe";

		public static readonly StringName ToggleDisableHighSpeedPickaxe = "ToggleDisableHighSpeedPickaxe";

		public static readonly StringName SegmentsPickaxeStrength = "SegmentsPickaxeStrength";

		public static readonly StringName SegmentsPackageAmount = "SegmentsPackageAmount";

		public static readonly StringName SegmentsSnackBoxAmount = "SegmentsSnackBoxAmount";

		public static readonly StringName SegmentsReviveAmount = "SegmentsReviveAmount";

		public static readonly StringName ToggleInfiniteAmmo = "ToggleInfiniteAmmo";

		public static readonly StringName GridToggleControlsFood = "GridToggleControlsFood";

		public static readonly StringName GridToggleControlsItems = "GridToggleControlsItems";

		public static readonly StringName SegmentsEnemiesWorm = "SegmentsEnemiesWorm";

		public static readonly StringName SegmentsEnemiesBonkBat = "SegmentsEnemiesBonkBat";

		public static readonly StringName SegmentsEnemiesBoomBat = "SegmentsEnemiesBoomBat";

		public static readonly StringName SegmentsEnemiesBiteBat = "SegmentsEnemiesBiteBat";

		public static readonly StringName ShowGamepadControls = "ShowGamepadControls";

		public static readonly StringName ShowKeyboardControls = "ShowKeyboardControls";

		public static readonly StringName TabDefaultFocusControls = "TabDefaultFocusControls";

		public static readonly StringName _lastInputSource = "_lastInputSource";

		public static readonly StringName _isApplyingPreset = "_isApplyingPreset";

		public static readonly StringName _currentControl = "_currentControl";
	}

	public new class SignalName : UIViewControllerBase.SignalName
	{
	}

	public static CustomGameModeUIController Instance;

	[Export(PropertyHint.None, "")]
	public Control CustomizationControl;

	[Export(PropertyHint.None, "")]
	public TabBar CustomizationTabBar;

	[Export(PropertyHint.None, "")]
	public Control[] CustomizationTabBarItems;

	[Export(PropertyHint.None, "")]
	public UIControlBase[] AllControls;

	[Export(PropertyHint.None, "")]
	public Button[] ButtonsToMakeReadonly;

	[Export(PropertyHint.None, "")]
	public CarouselSegmentUIControl SegmentsPresets;

	[ExportGroup("General", "")]
	[Export(PropertyHint.None, "")]
	public CarouselSegmentUIControl SegmentsBiomeGeneration;

	[Export(PropertyHint.None, "")]
	public CarouselSegmentUIControl SegmentsBiomeLength;

	[Export(PropertyHint.None, "")]
	public ValueInputUIControl ValueInputSeed;

	[Export(PropertyHint.None, "")]
	public CarouselSegmentUIControl SegmentsHydrantCheckpoints;

	[Export(PropertyHint.None, "")]
	public ToggleUIControl ToggleDisableDirectRevive;

	[Export(PropertyHint.None, "")]
	public ToggleUIControl ToggleDisableHydrantRevive;

	[Export(PropertyHint.None, "")]
	public CarouselSegmentUIControl SegmentsExplosionRadius;

	[Export(PropertyHint.None, "")]
	public CarouselSegmentUIControl SegmentsExplosionDamage;

	[Export(PropertyHint.None, "")]
	public ToggleUIControl ToggleLowGravity;

	[ExportGroup("Cave", "")]
	[Export(PropertyHint.None, "")]
	public CarouselSegmentUIControl[] MaterialControls;

	[Export(PropertyHint.None, "")]
	public MaterialConfig[] ValidMaterials;

	[Export(PropertyHint.None, "")]
	public GridToggleUIControl[] GridToggleControlsHazardsPlants;

	[ExportGroup("Player", "")]
	[Export(PropertyHint.None, "")]
	public CarouselSegmentUIControl SegmentsFallDamage;

	[Export(PropertyHint.None, "")]
	public ToggleUIControl ToggleFallRagdoll;

	[Export(PropertyHint.None, "")]
	public CarouselSegmentUIControl SegmentsHealthDrain;

	[Export(PropertyHint.None, "")]
	public ToggleUIControl ToggleDisableRagdollOnHit;

	[Export(PropertyHint.None, "")]
	public ToggleUIControl ToggleDisableJump;

	[Export(PropertyHint.None, "")]
	public ToggleUIControl ToggleDisableGlowsticks;

	[Export(PropertyHint.None, "")]
	public ToggleUIControl ToggleDisablePickaxe;

	[Export(PropertyHint.None, "")]
	public ToggleUIControl ToggleDisableHighSpeedPickaxe;

	[Export(PropertyHint.None, "")]
	public CarouselSegmentUIControl SegmentsPickaxeStrength;

	[ExportGroup("Items", "")]
	[Export(PropertyHint.None, "")]
	public CarouselSegmentUIControl SegmentsPackageAmount;

	[Export(PropertyHint.None, "")]
	public CarouselSegmentUIControl SegmentsSnackBoxAmount;

	[Export(PropertyHint.None, "")]
	public CarouselSegmentUIControl SegmentsReviveAmount;

	[Export(PropertyHint.None, "")]
	public ToggleUIControl ToggleInfiniteAmmo;

	[Export(PropertyHint.None, "")]
	public GridToggleUIControl[] GridToggleControlsFood;

	[Export(PropertyHint.None, "")]
	public GridToggleUIControl[] GridToggleControlsItems;

	[ExportGroup("Enemies", "")]
	[Export(PropertyHint.None, "")]
	public CarouselSegmentUIControl SegmentsEnemiesWorm;

	[Export(PropertyHint.None, "")]
	public CarouselSegmentUIControl SegmentsEnemiesBonkBat;

	[Export(PropertyHint.None, "")]
	public CarouselSegmentUIControl SegmentsEnemiesBoomBat;

	[Export(PropertyHint.None, "")]
	public CarouselSegmentUIControl SegmentsEnemiesBiteBat;

	[ExportGroup("Input", "")]
	[Export(PropertyHint.None, "")]
	public Control[] ShowGamepadControls;

	[Export(PropertyHint.None, "")]
	public Control[] ShowKeyboardControls;

	[Export(PropertyHint.None, "")]
	public Control[] TabDefaultFocusControls;

	private InputSource _lastInputSource;

	private Action _onResetToCurrentSetting;

	private bool _isApplyingPreset;

	private UIControlBase _currentControl;

	public override void _EnterTree()
	{
		base._EnterTree();
		Instance = this;
		LocalizationManager.OnLocalChanged += OnOnLocalChanged;
		GameEventBus.OnGameEventReceived += GameEventBusOnOnGameEventReceived;
		CustomGameManager instance = CustomGameManager.Instance;
		instance.OnSingleSettingChanged = (Action)Delegate.Combine(instance.OnSingleSettingChanged, new Action(OnSingleSettingChanged));
		CustomGameManager instance2 = CustomGameManager.Instance;
		instance2.OnSettingsChanged = (Action)Delegate.Combine(instance2.OnSettingsChanged, new Action(OnCustomSettingsChanged));
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		LocalizationManager.OnLocalChanged -= OnOnLocalChanged;
		GameEventBus.OnGameEventReceived -= GameEventBusOnOnGameEventReceived;
		CustomGameManager instance = CustomGameManager.Instance;
		instance.OnSingleSettingChanged = (Action)Delegate.Remove(instance.OnSingleSettingChanged, new Action(OnSingleSettingChanged));
		CustomGameManager instance2 = CustomGameManager.Instance;
		instance2.OnSettingsChanged = (Action)Delegate.Remove(instance2.OnSettingsChanged, new Action(OnCustomSettingsChanged));
	}

	public override void Show()
	{
		OnCustomSettingsChanged();
		UpdateReadonly();
		base.Show();
	}

	public override void Hide()
	{
		if (!IsReadonly())
		{
			CustomGameManager.Instance.WriteToFile();
		}
		base.Hide();
	}

	private void OnSingleSettingChanged()
	{
		if (this.IsValid() && IsVisible() && SegmentsPresets.IsValid() && !_isApplyingPreset)
		{
			SegmentsPresets.SetCurrentValue(SegmentsPresets.Values.Count - 1);
			CustomGameManager.Instance.SetSetting(CustomGameSettings.SelectedPreset, SegmentsPresets.Values.Count - 1, notify: false);
		}
	}

	private void OnCustomSettingsChanged()
	{
		_onResetToCurrentSetting?.Invoke();
	}

	private void OnOnLocalChanged(string locale)
	{
		UpdateText();
	}

	public override void _Ready()
	{
		base._Ready();
		SetupPresets();
		SetupSegments(SegmentsBiomeGeneration, new Array<string>
		{
			Localization.CustomModeCaveGenerationAllBiomes,
			Localization.CustomModeCaveGenerationDirtBiome,
			Localization.CustomModeCaveGenerationIceBiome,
			Localization.CustomModeCaveGenerationLavaBiome
		}, new Array<int> { 0, 1, 2, 3 }, 0, CustomGameSettings.SingleBiome);
		SetupSegments(SegmentsBiomeLength, new Array<string>
		{
			Localization.CustomModeBiomeLengthVeryShort,
			Localization.CustomModeBiomeLengthShort,
			Localization.CustomModeBiomeLengthDefault,
			Localization.CustomModeBiomeLengthLong,
			Localization.CustomModeBiomeLengthVeryLong,
			Localization.CustomModeBiomeLengthInfinite
		}, new Array<int> { 0, 1, 2, 3, 4, 5 }, 2, CustomGameSettings.BiomeLength);
		CarouselSegmentUIControl segmentsBiomeGeneration = SegmentsBiomeGeneration;
		segmentsBiomeGeneration.OnValueChanged = (Action<int>)Delegate.Combine(segmentsBiomeGeneration.OnValueChanged, (Action<int>)delegate(int i)
		{
			if (i == 0 && SegmentsBiomeLength.CurrentIndex == 5)
			{
				SegmentsBiomeLength.SetCurrentValue(2);
			}
		});
		CarouselSegmentUIControl segmentsBiomeLength = SegmentsBiomeLength;
		segmentsBiomeLength.OnValueChanged = (Action<int>)Delegate.Combine(segmentsBiomeLength.OnValueChanged, (Action<int>)delegate(int i)
		{
			if (i == 5 && SegmentsBiomeGeneration.CurrentIndex == 0)
			{
				SegmentsBiomeGeneration.SetCurrentValue(1);
			}
		});
		ValueInputUIControl valueInputSeed = ValueInputSeed;
		valueInputSeed.OnTextChanged = (Action<string>)Delegate.Combine(valueInputSeed.OnTextChanged, (Action<string>)delegate(string text)
		{
			if (!IsReadonly())
			{
				if (text.IsNullOrEmpty())
				{
					CustomGameManager.Instance.ClearSetting(CustomGameSettings.UseFixedSeed);
					CustomGameManager.Instance.ClearSetting(CustomGameSettings.FixedSeed);
					CustomGameManager.Instance.FixedSeedString = "";
				}
				else
				{
					int value = (int)text.Hash();
					CustomGameManager.Instance.FixedSeedString = text;
					CustomGameManager.Instance.SetSetting(CustomGameSettings.UseFixedSeed, 1);
					CustomGameManager.Instance.SetSetting(CustomGameSettings.FixedSeed, value);
				}
			}
		});
		_onResetToCurrentSetting = (Action)Delegate.Combine(_onResetToCurrentSetting, (Action)delegate
		{
			if (CustomGameManager.Instance.IsValid() && CustomGameManager.Instance.FixedSeedString != null)
			{
				ValueInputSeed.LineEdit.Text = CustomGameManager.Instance.FixedSeedString;
			}
			else
			{
				ValueInputSeed.LineEdit.Text = "";
			}
		});
		SetupSegments(SegmentsHydrantCheckpoints, new Array<string>
		{
			Localization.CustomModeHydrantRetriesOff,
			"1",
			"2",
			"3",
			"4",
			"5",
			Localization.CustomModeHydrantRetriesInfinite
		}, new Array<int> { 0, 1, 2, 3, 4, 5, 6 }, 0, CustomGameSettings.CheckpointAtHydrant);
		SetupToggle(ToggleDisableDirectRevive, defaultValue: false, CustomGameSettings.DisableDirectRevive);
		SetupToggle(ToggleDisableHydrantRevive, defaultValue: false, CustomGameSettings.DisableHydrantRevive);
		SetupSegments(SegmentsExplosionRadius, new Array<string> { "0.5", "1", "1.5", "2" }, new Array<int> { 50, 100, 150, 200 }, 1, CustomGameSettings.ExplosionRadius);
		SetupSegments(SegmentsExplosionDamage, new Array<string> { "0", "25%", "50%", "75%", "100%", "200%" }, new Array<int> { 0, 25, 50, 75, 100, 200 }, 4, CustomGameSettings.ExplosionDamage);
		SetupToggle(ToggleLowGravity, defaultValue: false, CustomGameSettings.LowGravity);
		SetupMaterials();
		SetupDefaultSegments(SegmentsFallDamage, CustomGameSettings.FallDamage);
		SetupToggle(ToggleFallRagdoll, defaultValue: true, CustomGameSettings.FallRagdoll);
		SetupSegments(SegmentsHealthDrain, new Array<string>
		{
			Localization.CustomModeOff,
			Localization.CustomModeLow,
			Localization.CustomModeHigh
		}, new Array<int> { 0, 1, 2 }, 0, CustomGameSettings.HealthDrain);
		SetupToggle(ToggleDisableRagdollOnHit, defaultValue: false, CustomGameSettings.DisableRagdollWhenHitByItems);
		SetupToggle(ToggleDisableJump, defaultValue: false, CustomGameSettings.DisableJump);
		SetupToggle(ToggleDisableGlowsticks, defaultValue: false, CustomGameSettings.DisableGlowsticks);
		SetupToggle(ToggleDisablePickaxe, defaultValue: false, CustomGameSettings.DisablePickaxe);
		SetupToggle(ToggleDisableHighSpeedPickaxe, defaultValue: false, CustomGameSettings.HighSpeedPickaxe);
		SetupSegments(SegmentsPickaxeStrength, new Array<string> { "100%", "150%", "200%", "250%", "300%" }, new Array<int> { 100, 150, 200, 250, 300 }, 0, CustomGameSettings.DiggingStrength);
		SetupDefaultSegments(SegmentsPackageAmount, CustomGameSettings.PackageSpawnRate);
		SetupDefaultSegments(SegmentsSnackBoxAmount, CustomGameSettings.SnackBoxSpawnRate);
		SetupDefaultSegments(SegmentsReviveAmount, CustomGameSettings.ReviveSpawnRate);
		SetupToggle(ToggleInfiniteAmmo, defaultValue: false, CustomGameSettings.InfiniteAmmo);
		SetupDefaultSegments(SegmentsEnemiesWorm, CustomGameSettings.WormSpawnFrequency);
		SetupDefaultSegments(SegmentsEnemiesBonkBat, CustomGameSettings.BatKickSpawnFrequency);
		SetupDefaultSegments(SegmentsEnemiesBoomBat, CustomGameSettings.BatBombSpawnFrequency);
		SetupDefaultSegments(SegmentsEnemiesBiteBat, CustomGameSettings.BatEatSpawnFrequency);
		GridToggleUIControl[] gridToggleControlsHazardsPlants = GridToggleControlsHazardsPlants;
		foreach (GridToggleUIControl uiControl in gridToggleControlsHazardsPlants)
		{
			_onResetToCurrentSetting = (Action)Delegate.Combine(_onResetToCurrentSetting, (Action)delegate
			{
				uiControl.ResetToCurrentSetting();
			});
		}
		gridToggleControlsHazardsPlants = GridToggleControlsFood;
		foreach (GridToggleUIControl uiControl2 in gridToggleControlsHazardsPlants)
		{
			_onResetToCurrentSetting = (Action)Delegate.Combine(_onResetToCurrentSetting, (Action)delegate
			{
				uiControl2.ResetToCurrentSetting();
			});
		}
		gridToggleControlsHazardsPlants = GridToggleControlsItems;
		foreach (GridToggleUIControl uiControl3 in gridToggleControlsHazardsPlants)
		{
			_onResetToCurrentSetting = (Action)Delegate.Combine(_onResetToCurrentSetting, (Action)delegate
			{
				uiControl3.ResetToCurrentSetting();
			});
		}
		UpdateText();
		UpdateCustomizationTabViews();
		UpdateReadonly();
	}

	private bool IsReadonly()
	{
		if (LevelManager.Instance.IsValid())
		{
			return !LevelManager.Instance.NetworkComponent.HasAuthority();
		}
		return true;
	}

	private void UpdateReadonly()
	{
		bool flag = IsReadonly();
		UIControlBase[] allControls = AllControls;
		for (int i = 0; i < allControls.Length; i++)
		{
			allControls[i].SetEnabled(!flag);
		}
		CarouselSegmentUIControl[] materialControls = MaterialControls;
		for (int i = 0; i < materialControls.Length; i++)
		{
			materialControls[i].SetEnabled(!flag);
		}
		GridToggleUIControl[] gridToggleControlsHazardsPlants = GridToggleControlsHazardsPlants;
		for (int i = 0; i < gridToggleControlsHazardsPlants.Length; i++)
		{
			gridToggleControlsHazardsPlants[i].SetEnabled(!flag);
		}
		gridToggleControlsHazardsPlants = GridToggleControlsFood;
		for (int i = 0; i < gridToggleControlsHazardsPlants.Length; i++)
		{
			gridToggleControlsHazardsPlants[i].SetEnabled(!flag);
		}
		gridToggleControlsHazardsPlants = GridToggleControlsItems;
		for (int i = 0; i < gridToggleControlsHazardsPlants.Length; i++)
		{
			gridToggleControlsHazardsPlants[i].SetEnabled(!flag);
		}
		Button[] buttonsToMakeReadonly = ButtonsToMakeReadonly;
		foreach (Button obj in buttonsToMakeReadonly)
		{
			obj.Disabled = flag;
			obj.FocusMode = (Control.FocusModeEnum)((!flag) ? 2 : 0);
		}
	}

	protected void UpdateText()
	{
		SegmentsPresets.Title.Text = Localization.GameModePreset;
		SegmentsBiomeGeneration.Title.Text = Localization.CustomModeCaveGeneration;
		SegmentsBiomeLength.Title.Text = Localization.CustomModeBiomeLength;
		ValueInputSeed.Title.Text = Localization.CustomModeFixedSeed;
		ValueInputSeed.LineEdit.PlaceholderText = Localization.CustomModeSeed;
		SegmentsHydrantCheckpoints.Title.Text = Localization.CustomModeHydrantRetries;
		ToggleDisableDirectRevive.Title.Text = Localization.CustomModeDisableDirectRevive;
		ToggleDisableHydrantRevive.Title.Text = Localization.CustomModeDisableHydrantRevive;
		SegmentsExplosionRadius.Title.Text = Localization.CustomModeExplosionRadius;
		SegmentsExplosionDamage.Title.Text = Localization.CustomModeExplosionDamage;
		ToggleLowGravity.Title.Text = Localization.CustomModeLowGravity;
		for (int i = 0; i < MaterialControls.Length; i++)
		{
			MaterialControls[i].Title.Text = ValidMaterials[i].Name.GetLocalizedValue();
		}
		GridToggleUIControl[] gridToggleControlsHazardsPlants = GridToggleControlsHazardsPlants;
		for (int j = 0; j < gridToggleControlsHazardsPlants.Length; j++)
		{
			gridToggleControlsHazardsPlants[j].UpdateText();
		}
		SegmentsFallDamage.Title.Text = Localization.CustomModeFallDamage;
		ToggleFallRagdoll.Title.Text = Localization.CustomModeFallRagdoll;
		SegmentsHealthDrain.Title.Text = Localization.CustomModeHealthDrain;
		ToggleDisableRagdollOnHit.Title.Text = Localization.CustomModeDisableRagdollWhenHitByItems;
		ToggleDisableJump.Title.Text = Localization.CustomModeDisableJump;
		ToggleDisableGlowsticks.Title.Text = Localization.CustomModeDisableGlowsticks;
		ToggleDisablePickaxe.Title.Text = Localization.CustomModeDisablePickaxe;
		ToggleDisableHighSpeedPickaxe.Title.Text = Localization.CustomModeHighSpeedPickaxe;
		SegmentsPickaxeStrength.Title.Text = Localization.CustomModePickaxeStrength;
		SegmentsPackageAmount.Title.Text = Localization.CustomModePackageAmount;
		SegmentsSnackBoxAmount.Title.Text = Localization.CustomModeSnackBoxAmount;
		SegmentsReviveAmount.Title.Text = Localization.CustomModeReviveIdolAmount;
		ToggleInfiniteAmmo.Title.Text = Localization.CustomModeInfiniteAmmo;
		gridToggleControlsHazardsPlants = GridToggleControlsFood;
		for (int j = 0; j < gridToggleControlsHazardsPlants.Length; j++)
		{
			gridToggleControlsHazardsPlants[j].UpdateText();
		}
		gridToggleControlsHazardsPlants = GridToggleControlsItems;
		for (int j = 0; j < gridToggleControlsHazardsPlants.Length; j++)
		{
			gridToggleControlsHazardsPlants[j].UpdateText();
		}
		SegmentsEnemiesWorm.Title.Text = Localization.CustomModeWorm;
		SegmentsEnemiesBonkBat.Title.Text = Localization.CustomModeBonkBat;
		SegmentsEnemiesBoomBat.Title.Text = Localization.CustomModeBoomBat;
		SegmentsEnemiesBiteBat.Title.Text = Localization.CustomModeBiteBat;
	}

	public override void OnUIUpdate(double delta)
	{
		base.OnUIUpdate(delta);
		SegmentsPresets.OnUIUpdate(delta);
		SegmentsBiomeGeneration.OnUIUpdate(delta);
		SegmentsBiomeLength.OnUIUpdate(delta);
		ValueInputSeed.OnUIUpdate(delta);
		SegmentsHydrantCheckpoints.OnUIUpdate(delta);
		ToggleDisableDirectRevive.OnUIUpdate(delta);
		ToggleDisableHydrantRevive.OnUIUpdate(delta);
		SegmentsExplosionRadius.OnUIUpdate(delta);
		SegmentsExplosionDamage.OnUIUpdate(delta);
		ToggleLowGravity.OnUIUpdate(delta);
		for (int i = 0; i < MaterialControls.Length; i++)
		{
			MaterialControls[i].OnUIUpdate(delta);
		}
		GridToggleUIControl[] gridToggleControlsHazardsPlants = GridToggleControlsHazardsPlants;
		for (int j = 0; j < gridToggleControlsHazardsPlants.Length; j++)
		{
			gridToggleControlsHazardsPlants[j].OnUIUpdate(delta);
		}
		SegmentsFallDamage.OnUIUpdate(delta);
		ToggleFallRagdoll.OnUIUpdate(delta);
		SegmentsHealthDrain.OnUIUpdate(delta);
		ToggleDisableRagdollOnHit.OnUIUpdate(delta);
		ToggleDisableJump.OnUIUpdate(delta);
		ToggleDisableGlowsticks.OnUIUpdate(delta);
		ToggleDisablePickaxe.OnUIUpdate(delta);
		ToggleDisableHighSpeedPickaxe.OnUIUpdate(delta);
		SegmentsPickaxeStrength.OnUIUpdate(delta);
		SegmentsPackageAmount.OnUIUpdate(delta);
		SegmentsSnackBoxAmount.OnUIUpdate(delta);
		SegmentsReviveAmount.OnUIUpdate(delta);
		ToggleInfiniteAmmo.OnUIUpdate(delta);
		gridToggleControlsHazardsPlants = GridToggleControlsFood;
		for (int j = 0; j < gridToggleControlsHazardsPlants.Length; j++)
		{
			gridToggleControlsHazardsPlants[j].OnUIUpdate(delta);
		}
		gridToggleControlsHazardsPlants = GridToggleControlsItems;
		for (int j = 0; j < gridToggleControlsHazardsPlants.Length; j++)
		{
			gridToggleControlsHazardsPlants[j].OnUIUpdate(delta);
		}
		SegmentsEnemiesWorm.OnUIUpdate(delta);
		SegmentsEnemiesBonkBat.OnUIUpdate(delta);
		SegmentsEnemiesBoomBat.OnUIUpdate(delta);
		SegmentsEnemiesBiteBat.OnUIUpdate(delta);
		UpdateInputChange();
		if (Input.IsActionJustPressed(InputActions.UiResetOption) && _currentControl.IsValid())
		{
			_currentControl.ApplyDefaultValue();
			UISoundManager.Instance.Play(UISoundType.Click);
		}
	}

	private void SetupSegments(CarouselSegmentUIControl segmentControl, Array<string> segments, Array<int> values, int defaultIndex, CustomGameSettings setting)
	{
		segmentControl.SetValues(segments);
		segmentControl.SetCurrentValue(values.IndexOf(CustomGameManager.GetGameSettingsIntRaw(setting, values[defaultIndex])));
		segmentControl.SetDefaultValue(defaultIndex);
		CarouselSegmentUIControl carouselSegmentUIControl = segmentControl;
		carouselSegmentUIControl.OnValueChanged = (Action<int>)Delegate.Combine(carouselSegmentUIControl.OnValueChanged, (Action<int>)delegate(int value)
		{
			if (!IsReadonly())
			{
				if (value == defaultIndex)
				{
					CustomGameManager.Instance.ClearSetting(setting);
				}
				else
				{
					CustomGameManager.Instance.SetSetting(setting, values[value]);
				}
			}
		});
		_onResetToCurrentSetting = (Action)Delegate.Combine(_onResetToCurrentSetting, (Action)delegate
		{
			if (segmentControl.IsValid())
			{
				segmentControl.SetCurrentValue(values.IndexOf(CustomGameManager.GetGameSettingsIntRaw(setting, values[defaultIndex])));
			}
		});
	}

	private void SetupDefaultSegments(CarouselSegmentUIControl segmentControl, CustomGameSettings setting)
	{
		SetupSegments(segmentControl, new Array<string>
		{
			Localization.CustomModeOff,
			Localization.CustomModeLow,
			Localization.CustomModeDefault,
			Localization.CustomModeHigh
		}, new Array<int> { 0, 1, 2, 3 }, 2, setting);
	}

	private void SetupToggle(ToggleUIControl toggleControl, bool defaultValue, CustomGameSettings setting)
	{
		toggleControl.SetValues(new Array<string>
		{
			Localization.OffText,
			Localization.OnText
		});
		toggleControl.SetCurrentValue(CustomGameManager.GetGameSettingsIntRaw(setting, defaultValue ? 1 : 0));
		toggleControl.SetDefaultValue(defaultValue ? 1 : 0);
		ToggleUIControl toggleUIControl = toggleControl;
		toggleUIControl.OnValueChanged = (Action<int>)Delegate.Combine(toggleUIControl.OnValueChanged, (Action<int>)delegate(int value)
		{
			if (!IsReadonly())
			{
				if (value == (defaultValue ? 1 : 0))
				{
					CustomGameManager.Instance.ClearSetting(setting);
				}
				else
				{
					CustomGameManager.Instance.SetSetting(setting, value);
				}
			}
		});
		_onResetToCurrentSetting = (Action)Delegate.Combine(_onResetToCurrentSetting, (Action)delegate
		{
			if (toggleControl.IsValid())
			{
				toggleControl.SetCurrentValue(CustomGameManager.GetGameSettingsIntRaw(setting, defaultValue ? 1 : 0));
			}
		});
	}

	private void SetupPresets()
	{
		Array<string> presetNames = new Array<string>();
		CustomGamePreset[] presets = CustomGameManager.Instance.Presets;
		foreach (CustomGamePreset customGamePreset in presets)
		{
			presetNames.Add(customGamePreset.Name.GetLocalizedValue());
		}
		presetNames.Add(Localization.CustomPresetCustom);
		SegmentsPresets.SetValues(presetNames);
		SegmentsPresets.SetCurrentValue(CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.SelectedPreset, 0));
		SegmentsPresets.SetDefaultValue(0);
		CarouselSegmentUIControl segmentsPresets = SegmentsPresets;
		segmentsPresets.OnValueChanged = (Action<int>)Delegate.Combine(segmentsPresets.OnValueChanged, (Action<int>)delegate(int value)
		{
			if (!IsReadonly())
			{
				if (value != presetNames.Count - 1)
				{
					_isApplyingPreset = true;
					CustomGameManager.Instance.ApplyPreset(CustomGameManager.Instance.Presets[value]);
					CustomGameManager.Instance.SetSetting(CustomGameSettings.SelectedPreset, value, notify: false);
					_isApplyingPreset = false;
				}
				else
				{
					_isApplyingPreset = true;
					CustomGameManager.Instance.SetSetting(CustomGameSettings.SelectedPreset, value, notify: false);
					_isApplyingPreset = false;
				}
			}
		});
		_onResetToCurrentSetting = (Action)Delegate.Combine(_onResetToCurrentSetting, (Action)delegate
		{
			if (SegmentsPresets.IsValid() && !_isApplyingPreset)
			{
				SegmentsPresets.SetCurrentValue(CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.SelectedPreset, 0), sendNotification: false);
			}
		});
	}

	private void SetupMaterials()
	{
		Array<string> array = new Array<string>();
		Array<int> materialIds = new Array<int>();
		Array<Texture2D> materialIcons = new Array<Texture2D>();
		MaterialConfig[] validMaterials = ValidMaterials;
		foreach (MaterialConfig materialConfig in validMaterials)
		{
			array.Add(materialConfig.Name.GetLocalizedValue());
			materialIds.Add(materialConfig.MaterialId);
			materialIcons.Add(materialConfig.Icon);
		}
		for (int j = 0; j < MaterialControls.Length; j++)
		{
			CarouselSegmentUIControl control = MaterialControls[j];
			CustomGameSettings setting = CustomGameManager.GetGameSettingsForMaterial((byte)materialIds[j]);
			control.IconTitle.Visible = true;
			control.IconTitle.Texture = materialIcons[j];
			control.IconValue.Visible = true;
			control.SetValues(array);
			control.SetCurrentValue(materialIds.IndexOf(CustomGameManager.GetGameSettingsIntRaw(setting, materialIds[j])));
			control.IconValue.Texture = materialIcons[control.CurrentIndex];
			control.SetDefaultValue(j);
			int materialId = materialIds[j];
			int defaultIndex = j;
			CarouselSegmentUIControl carouselSegmentUIControl = control;
			carouselSegmentUIControl.OnValueChanged = (Action<int>)Delegate.Combine(carouselSegmentUIControl.OnValueChanged, (Action<int>)delegate(int value)
			{
				if (!IsReadonly())
				{
					if (value == defaultIndex)
					{
						CustomGameManager.Instance.ClearSetting(setting);
					}
					else
					{
						CustomGameManager.Instance.SetSetting(setting, materialIds[value]);
					}
				}
				control.IconValue.Texture = materialIcons[value];
			});
			_onResetToCurrentSetting = (Action)Delegate.Combine(_onResetToCurrentSetting, (Action)delegate
			{
				if (control.IsValid())
				{
					control.SetCurrentValue(materialIds.IndexOf(CustomGameManager.GetGameSettingsIntRaw(setting, materialId)));
				}
			});
		}
	}

	private void SetTabActive(int index)
	{
		UpdateCustomizationTabViews();
		if (InputManager.LastInputType == InputType.Gamepad)
		{
			TabDefaultFocusControls[index].GrabFocus();
		}
	}

	public override void OnGuiFocusChanged(Control node)
	{
		base.OnGuiFocusChanged(node);
		if (node is UIControlBase currentControl)
		{
			_currentControl = currentControl;
		}
		else
		{
			_currentControl = null;
		}
	}

	private void GameEventBusOnOnGameEventReceived(GameplayTag tag, IGameEvent eventData)
	{
		if (object.Equals(tag, GameplayTags.Game_Restart) && IsVisible())
		{
			OnCloseButtonClicked();
		}
	}

	private void OnCloseButtonClicked()
	{
		Hide();
	}

	public void UpdateInputChange()
	{
		InputSource lastInputSource = InputManager.LastInputSource;
		if (lastInputSource == _lastInputSource)
		{
			return;
		}
		if (InputManager.IsInputSourceGamepad(lastInputSource))
		{
			Control[] showKeyboardControls = ShowKeyboardControls;
			for (int i = 0; i < showKeyboardControls.Length; i++)
			{
				showKeyboardControls[i].Visible = false;
			}
			showKeyboardControls = ShowGamepadControls;
			for (int i = 0; i < showKeyboardControls.Length; i++)
			{
				showKeyboardControls[i].Visible = true;
			}
		}
		if (InputManager.IsInputSourceKeyboardOrMouse(lastInputSource))
		{
			Control[] showKeyboardControls = ShowKeyboardControls;
			for (int i = 0; i < showKeyboardControls.Length; i++)
			{
				showKeyboardControls[i].Visible = true;
			}
			showKeyboardControls = ShowGamepadControls;
			for (int i = 0; i < showKeyboardControls.Length; i++)
			{
				showKeyboardControls[i].Visible = false;
			}
		}
	}

	public override void _Input(InputEvent inputEvent)
	{
		base._Input(inputEvent);
		if (!IsVisible() || !InputManager.IsCursorVisible)
		{
			return;
		}
		HandleTabBar(CustomizationTabBar);
		if (inputEvent.IsActionReleased(InputActions.UiCancel))
		{
			WaitFrameJob.Create(delegate
			{
				GetViewport().SetInputAsHandled();
				OnCloseButtonClicked();
			}, 1uL);
		}
	}

	public void HandleTabBar(TabBar tabBar)
	{
		if (Input.IsActionJustPressed(InputActions.UiTabNext))
		{
			int currentTab = tabBar.CurrentTab;
			currentTab = (currentTab + 1) % tabBar.TabCount;
			tabBar.SetCurrentTab(currentTab);
		}
		if (Input.IsActionJustPressed(InputActions.UiTabPrev))
		{
			int currentTab2 = tabBar.CurrentTab;
			currentTab2 = (currentTab2 - 1 + tabBar.TabCount) % tabBar.TabCount;
			tabBar.SetCurrentTab(currentTab2);
		}
	}

	private void UpdateCustomizationTabViews()
	{
		int currentTab = CustomizationTabBar.GetCurrentTab();
		for (int i = 0; i < CustomizationTabBar.TabCount; i++)
		{
			CustomizationTabBarItems[i].SetVisible(i == currentTab);
		}
	}

	private void DisableAllHazardsAndPlants()
	{
		GridToggleUIControl[] gridToggleControlsHazardsPlants = GridToggleControlsHazardsPlants;
		for (int i = 0; i < gridToggleControlsHazardsPlants.Length; i++)
		{
			gridToggleControlsHazardsPlants[i].SetCurrentValue(0);
		}
	}

	private void EnableAllHazardsAndPlants()
	{
		GridToggleUIControl[] gridToggleControlsHazardsPlants = GridToggleControlsHazardsPlants;
		for (int i = 0; i < gridToggleControlsHazardsPlants.Length; i++)
		{
			gridToggleControlsHazardsPlants[i].SetCurrentValue(1);
		}
	}

	private void DisableAllFood()
	{
		GridToggleUIControl[] gridToggleControlsFood = GridToggleControlsFood;
		for (int i = 0; i < gridToggleControlsFood.Length; i++)
		{
			gridToggleControlsFood[i].SetCurrentValue(0);
		}
	}

	private void EnableAllFood()
	{
		GridToggleUIControl[] gridToggleControlsFood = GridToggleControlsFood;
		for (int i = 0; i < gridToggleControlsFood.Length; i++)
		{
			gridToggleControlsFood[i].SetCurrentValue(1);
		}
	}

	private void DisableAllItems()
	{
		GridToggleUIControl[] gridToggleControlsItems = GridToggleControlsItems;
		for (int i = 0; i < gridToggleControlsItems.Length; i++)
		{
			gridToggleControlsItems[i].SetCurrentValue(0);
		}
	}

	private void EnableAllItems()
	{
		GridToggleUIControl[] gridToggleControlsItems = GridToggleControlsItems;
		for (int i = 0; i < gridToggleControlsItems.Length; i++)
		{
			gridToggleControlsItems[i].SetCurrentValue(1);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(30)
		{
			new MethodInfo(MethodName._EnterTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._ExitTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.Show, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.Hide, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnSingleSettingChanged, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnCustomSettingsChanged, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnOnLocalChanged, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "locale", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.IsReadonly, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.UpdateReadonly, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.UpdateText, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnUIUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SetupSegments, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "segmentControl", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("MarginContainer"), exported: false),
				new PropertyInfo(Variant.Type.Array, "segments", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Array, "values", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "defaultIndex", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "setting", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SetupDefaultSegments, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "segmentControl", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("MarginContainer"), exported: false),
				new PropertyInfo(Variant.Type.Int, "setting", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SetupToggle, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "toggleControl", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("MarginContainer"), exported: false),
				new PropertyInfo(Variant.Type.Bool, "defaultValue", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "setting", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SetupPresets, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SetupMaterials, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SetTabActive, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "index", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.OnGuiFocusChanged, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "node", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false)
			}, null),
			new MethodInfo(MethodName.OnCloseButtonClicked, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.UpdateInputChange, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Input, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "inputEvent", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(MethodName.HandleTabBar, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "tabBar", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("TabBar"), exported: false)
			}, null),
			new MethodInfo(MethodName.UpdateCustomizationTabViews, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.DisableAllHazardsAndPlants, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.EnableAllHazardsAndPlants, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.DisableAllFood, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.EnableAllFood, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.DisableAllItems, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.EnableAllItems, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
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
		if (method == MethodName._ExitTree && args.Count == 0)
		{
			_ExitTree();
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
		if (method == MethodName.OnSingleSettingChanged && args.Count == 0)
		{
			OnSingleSettingChanged();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnCustomSettingsChanged && args.Count == 0)
		{
			OnCustomSettingsChanged();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnOnLocalChanged && args.Count == 1)
		{
			OnOnLocalChanged(VariantUtils.ConvertTo<string>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._Ready && args.Count == 0)
		{
			_Ready();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.IsReadonly && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<bool>(IsReadonly());
			return true;
		}
		if (method == MethodName.UpdateReadonly && args.Count == 0)
		{
			UpdateReadonly();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UpdateText && args.Count == 0)
		{
			UpdateText();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnUIUpdate && args.Count == 1)
		{
			OnUIUpdate(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetupSegments && args.Count == 5)
		{
			SetupSegments(VariantUtils.ConvertTo<CarouselSegmentUIControl>(in args[0]), VariantUtils.ConvertToArray<string>(in args[1]), VariantUtils.ConvertToArray<int>(in args[2]), VariantUtils.ConvertTo<int>(in args[3]), VariantUtils.ConvertTo<CustomGameSettings>(in args[4]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetupDefaultSegments && args.Count == 2)
		{
			SetupDefaultSegments(VariantUtils.ConvertTo<CarouselSegmentUIControl>(in args[0]), VariantUtils.ConvertTo<CustomGameSettings>(in args[1]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetupToggle && args.Count == 3)
		{
			SetupToggle(VariantUtils.ConvertTo<ToggleUIControl>(in args[0]), VariantUtils.ConvertTo<bool>(in args[1]), VariantUtils.ConvertTo<CustomGameSettings>(in args[2]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetupPresets && args.Count == 0)
		{
			SetupPresets();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetupMaterials && args.Count == 0)
		{
			SetupMaterials();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetTabActive && args.Count == 1)
		{
			SetTabActive(VariantUtils.ConvertTo<int>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnGuiFocusChanged && args.Count == 1)
		{
			OnGuiFocusChanged(VariantUtils.ConvertTo<Control>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnCloseButtonClicked && args.Count == 0)
		{
			OnCloseButtonClicked();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UpdateInputChange && args.Count == 0)
		{
			UpdateInputChange();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._Input && args.Count == 1)
		{
			_Input(VariantUtils.ConvertTo<InputEvent>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.HandleTabBar && args.Count == 1)
		{
			HandleTabBar(VariantUtils.ConvertTo<TabBar>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UpdateCustomizationTabViews && args.Count == 0)
		{
			UpdateCustomizationTabViews();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.DisableAllHazardsAndPlants && args.Count == 0)
		{
			DisableAllHazardsAndPlants();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.EnableAllHazardsAndPlants && args.Count == 0)
		{
			EnableAllHazardsAndPlants();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.DisableAllFood && args.Count == 0)
		{
			DisableAllFood();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.EnableAllFood && args.Count == 0)
		{
			EnableAllFood();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.DisableAllItems && args.Count == 0)
		{
			DisableAllItems();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.EnableAllItems && args.Count == 0)
		{
			EnableAllItems();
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
		if (method == MethodName._ExitTree)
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
		if (method == MethodName.OnSingleSettingChanged)
		{
			return true;
		}
		if (method == MethodName.OnCustomSettingsChanged)
		{
			return true;
		}
		if (method == MethodName.OnOnLocalChanged)
		{
			return true;
		}
		if (method == MethodName._Ready)
		{
			return true;
		}
		if (method == MethodName.IsReadonly)
		{
			return true;
		}
		if (method == MethodName.UpdateReadonly)
		{
			return true;
		}
		if (method == MethodName.UpdateText)
		{
			return true;
		}
		if (method == MethodName.OnUIUpdate)
		{
			return true;
		}
		if (method == MethodName.SetupSegments)
		{
			return true;
		}
		if (method == MethodName.SetupDefaultSegments)
		{
			return true;
		}
		if (method == MethodName.SetupToggle)
		{
			return true;
		}
		if (method == MethodName.SetupPresets)
		{
			return true;
		}
		if (method == MethodName.SetupMaterials)
		{
			return true;
		}
		if (method == MethodName.SetTabActive)
		{
			return true;
		}
		if (method == MethodName.OnGuiFocusChanged)
		{
			return true;
		}
		if (method == MethodName.OnCloseButtonClicked)
		{
			return true;
		}
		if (method == MethodName.UpdateInputChange)
		{
			return true;
		}
		if (method == MethodName._Input)
		{
			return true;
		}
		if (method == MethodName.HandleTabBar)
		{
			return true;
		}
		if (method == MethodName.UpdateCustomizationTabViews)
		{
			return true;
		}
		if (method == MethodName.DisableAllHazardsAndPlants)
		{
			return true;
		}
		if (method == MethodName.EnableAllHazardsAndPlants)
		{
			return true;
		}
		if (method == MethodName.DisableAllFood)
		{
			return true;
		}
		if (method == MethodName.EnableAllFood)
		{
			return true;
		}
		if (method == MethodName.DisableAllItems)
		{
			return true;
		}
		if (method == MethodName.EnableAllItems)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.CustomizationControl)
		{
			CustomizationControl = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.CustomizationTabBar)
		{
			CustomizationTabBar = VariantUtils.ConvertTo<TabBar>(in value);
			return true;
		}
		if (name == PropertyName.CustomizationTabBarItems)
		{
			CustomizationTabBarItems = VariantUtils.ConvertToSystemArrayOfGodotObject<Control>(in value);
			return true;
		}
		if (name == PropertyName.AllControls)
		{
			AllControls = VariantUtils.ConvertToSystemArrayOfGodotObject<UIControlBase>(in value);
			return true;
		}
		if (name == PropertyName.ButtonsToMakeReadonly)
		{
			ButtonsToMakeReadonly = VariantUtils.ConvertToSystemArrayOfGodotObject<Button>(in value);
			return true;
		}
		if (name == PropertyName.SegmentsPresets)
		{
			SegmentsPresets = VariantUtils.ConvertTo<CarouselSegmentUIControl>(in value);
			return true;
		}
		if (name == PropertyName.SegmentsBiomeGeneration)
		{
			SegmentsBiomeGeneration = VariantUtils.ConvertTo<CarouselSegmentUIControl>(in value);
			return true;
		}
		if (name == PropertyName.SegmentsBiomeLength)
		{
			SegmentsBiomeLength = VariantUtils.ConvertTo<CarouselSegmentUIControl>(in value);
			return true;
		}
		if (name == PropertyName.ValueInputSeed)
		{
			ValueInputSeed = VariantUtils.ConvertTo<ValueInputUIControl>(in value);
			return true;
		}
		if (name == PropertyName.SegmentsHydrantCheckpoints)
		{
			SegmentsHydrantCheckpoints = VariantUtils.ConvertTo<CarouselSegmentUIControl>(in value);
			return true;
		}
		if (name == PropertyName.ToggleDisableDirectRevive)
		{
			ToggleDisableDirectRevive = VariantUtils.ConvertTo<ToggleUIControl>(in value);
			return true;
		}
		if (name == PropertyName.ToggleDisableHydrantRevive)
		{
			ToggleDisableHydrantRevive = VariantUtils.ConvertTo<ToggleUIControl>(in value);
			return true;
		}
		if (name == PropertyName.SegmentsExplosionRadius)
		{
			SegmentsExplosionRadius = VariantUtils.ConvertTo<CarouselSegmentUIControl>(in value);
			return true;
		}
		if (name == PropertyName.SegmentsExplosionDamage)
		{
			SegmentsExplosionDamage = VariantUtils.ConvertTo<CarouselSegmentUIControl>(in value);
			return true;
		}
		if (name == PropertyName.ToggleLowGravity)
		{
			ToggleLowGravity = VariantUtils.ConvertTo<ToggleUIControl>(in value);
			return true;
		}
		if (name == PropertyName.MaterialControls)
		{
			MaterialControls = VariantUtils.ConvertToSystemArrayOfGodotObject<CarouselSegmentUIControl>(in value);
			return true;
		}
		if (name == PropertyName.ValidMaterials)
		{
			ValidMaterials = VariantUtils.ConvertToSystemArrayOfGodotObject<MaterialConfig>(in value);
			return true;
		}
		if (name == PropertyName.GridToggleControlsHazardsPlants)
		{
			GridToggleControlsHazardsPlants = VariantUtils.ConvertToSystemArrayOfGodotObject<GridToggleUIControl>(in value);
			return true;
		}
		if (name == PropertyName.SegmentsFallDamage)
		{
			SegmentsFallDamage = VariantUtils.ConvertTo<CarouselSegmentUIControl>(in value);
			return true;
		}
		if (name == PropertyName.ToggleFallRagdoll)
		{
			ToggleFallRagdoll = VariantUtils.ConvertTo<ToggleUIControl>(in value);
			return true;
		}
		if (name == PropertyName.SegmentsHealthDrain)
		{
			SegmentsHealthDrain = VariantUtils.ConvertTo<CarouselSegmentUIControl>(in value);
			return true;
		}
		if (name == PropertyName.ToggleDisableRagdollOnHit)
		{
			ToggleDisableRagdollOnHit = VariantUtils.ConvertTo<ToggleUIControl>(in value);
			return true;
		}
		if (name == PropertyName.ToggleDisableJump)
		{
			ToggleDisableJump = VariantUtils.ConvertTo<ToggleUIControl>(in value);
			return true;
		}
		if (name == PropertyName.ToggleDisableGlowsticks)
		{
			ToggleDisableGlowsticks = VariantUtils.ConvertTo<ToggleUIControl>(in value);
			return true;
		}
		if (name == PropertyName.ToggleDisablePickaxe)
		{
			ToggleDisablePickaxe = VariantUtils.ConvertTo<ToggleUIControl>(in value);
			return true;
		}
		if (name == PropertyName.ToggleDisableHighSpeedPickaxe)
		{
			ToggleDisableHighSpeedPickaxe = VariantUtils.ConvertTo<ToggleUIControl>(in value);
			return true;
		}
		if (name == PropertyName.SegmentsPickaxeStrength)
		{
			SegmentsPickaxeStrength = VariantUtils.ConvertTo<CarouselSegmentUIControl>(in value);
			return true;
		}
		if (name == PropertyName.SegmentsPackageAmount)
		{
			SegmentsPackageAmount = VariantUtils.ConvertTo<CarouselSegmentUIControl>(in value);
			return true;
		}
		if (name == PropertyName.SegmentsSnackBoxAmount)
		{
			SegmentsSnackBoxAmount = VariantUtils.ConvertTo<CarouselSegmentUIControl>(in value);
			return true;
		}
		if (name == PropertyName.SegmentsReviveAmount)
		{
			SegmentsReviveAmount = VariantUtils.ConvertTo<CarouselSegmentUIControl>(in value);
			return true;
		}
		if (name == PropertyName.ToggleInfiniteAmmo)
		{
			ToggleInfiniteAmmo = VariantUtils.ConvertTo<ToggleUIControl>(in value);
			return true;
		}
		if (name == PropertyName.GridToggleControlsFood)
		{
			GridToggleControlsFood = VariantUtils.ConvertToSystemArrayOfGodotObject<GridToggleUIControl>(in value);
			return true;
		}
		if (name == PropertyName.GridToggleControlsItems)
		{
			GridToggleControlsItems = VariantUtils.ConvertToSystemArrayOfGodotObject<GridToggleUIControl>(in value);
			return true;
		}
		if (name == PropertyName.SegmentsEnemiesWorm)
		{
			SegmentsEnemiesWorm = VariantUtils.ConvertTo<CarouselSegmentUIControl>(in value);
			return true;
		}
		if (name == PropertyName.SegmentsEnemiesBonkBat)
		{
			SegmentsEnemiesBonkBat = VariantUtils.ConvertTo<CarouselSegmentUIControl>(in value);
			return true;
		}
		if (name == PropertyName.SegmentsEnemiesBoomBat)
		{
			SegmentsEnemiesBoomBat = VariantUtils.ConvertTo<CarouselSegmentUIControl>(in value);
			return true;
		}
		if (name == PropertyName.SegmentsEnemiesBiteBat)
		{
			SegmentsEnemiesBiteBat = VariantUtils.ConvertTo<CarouselSegmentUIControl>(in value);
			return true;
		}
		if (name == PropertyName.ShowGamepadControls)
		{
			ShowGamepadControls = VariantUtils.ConvertToSystemArrayOfGodotObject<Control>(in value);
			return true;
		}
		if (name == PropertyName.ShowKeyboardControls)
		{
			ShowKeyboardControls = VariantUtils.ConvertToSystemArrayOfGodotObject<Control>(in value);
			return true;
		}
		if (name == PropertyName.TabDefaultFocusControls)
		{
			TabDefaultFocusControls = VariantUtils.ConvertToSystemArrayOfGodotObject<Control>(in value);
			return true;
		}
		if (name == PropertyName._lastInputSource)
		{
			_lastInputSource = VariantUtils.ConvertTo<InputSource>(in value);
			return true;
		}
		if (name == PropertyName._isApplyingPreset)
		{
			_isApplyingPreset = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._currentControl)
		{
			_currentControl = VariantUtils.ConvertTo<UIControlBase>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.CustomizationControl)
		{
			value = VariantUtils.CreateFrom(in CustomizationControl);
			return true;
		}
		if (name == PropertyName.CustomizationTabBar)
		{
			value = VariantUtils.CreateFrom(in CustomizationTabBar);
			return true;
		}
		if (name == PropertyName.CustomizationTabBarItems)
		{
			GodotObject[] customizationTabBarItems = CustomizationTabBarItems;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(customizationTabBarItems);
			return true;
		}
		if (name == PropertyName.AllControls)
		{
			GodotObject[] customizationTabBarItems = AllControls;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(customizationTabBarItems);
			return true;
		}
		if (name == PropertyName.ButtonsToMakeReadonly)
		{
			GodotObject[] customizationTabBarItems = ButtonsToMakeReadonly;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(customizationTabBarItems);
			return true;
		}
		if (name == PropertyName.SegmentsPresets)
		{
			value = VariantUtils.CreateFrom(in SegmentsPresets);
			return true;
		}
		if (name == PropertyName.SegmentsBiomeGeneration)
		{
			value = VariantUtils.CreateFrom(in SegmentsBiomeGeneration);
			return true;
		}
		if (name == PropertyName.SegmentsBiomeLength)
		{
			value = VariantUtils.CreateFrom(in SegmentsBiomeLength);
			return true;
		}
		if (name == PropertyName.ValueInputSeed)
		{
			value = VariantUtils.CreateFrom(in ValueInputSeed);
			return true;
		}
		if (name == PropertyName.SegmentsHydrantCheckpoints)
		{
			value = VariantUtils.CreateFrom(in SegmentsHydrantCheckpoints);
			return true;
		}
		if (name == PropertyName.ToggleDisableDirectRevive)
		{
			value = VariantUtils.CreateFrom(in ToggleDisableDirectRevive);
			return true;
		}
		if (name == PropertyName.ToggleDisableHydrantRevive)
		{
			value = VariantUtils.CreateFrom(in ToggleDisableHydrantRevive);
			return true;
		}
		if (name == PropertyName.SegmentsExplosionRadius)
		{
			value = VariantUtils.CreateFrom(in SegmentsExplosionRadius);
			return true;
		}
		if (name == PropertyName.SegmentsExplosionDamage)
		{
			value = VariantUtils.CreateFrom(in SegmentsExplosionDamage);
			return true;
		}
		if (name == PropertyName.ToggleLowGravity)
		{
			value = VariantUtils.CreateFrom(in ToggleLowGravity);
			return true;
		}
		if (name == PropertyName.MaterialControls)
		{
			GodotObject[] customizationTabBarItems = MaterialControls;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(customizationTabBarItems);
			return true;
		}
		if (name == PropertyName.ValidMaterials)
		{
			GodotObject[] customizationTabBarItems = ValidMaterials;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(customizationTabBarItems);
			return true;
		}
		if (name == PropertyName.GridToggleControlsHazardsPlants)
		{
			GodotObject[] customizationTabBarItems = GridToggleControlsHazardsPlants;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(customizationTabBarItems);
			return true;
		}
		if (name == PropertyName.SegmentsFallDamage)
		{
			value = VariantUtils.CreateFrom(in SegmentsFallDamage);
			return true;
		}
		if (name == PropertyName.ToggleFallRagdoll)
		{
			value = VariantUtils.CreateFrom(in ToggleFallRagdoll);
			return true;
		}
		if (name == PropertyName.SegmentsHealthDrain)
		{
			value = VariantUtils.CreateFrom(in SegmentsHealthDrain);
			return true;
		}
		if (name == PropertyName.ToggleDisableRagdollOnHit)
		{
			value = VariantUtils.CreateFrom(in ToggleDisableRagdollOnHit);
			return true;
		}
		if (name == PropertyName.ToggleDisableJump)
		{
			value = VariantUtils.CreateFrom(in ToggleDisableJump);
			return true;
		}
		if (name == PropertyName.ToggleDisableGlowsticks)
		{
			value = VariantUtils.CreateFrom(in ToggleDisableGlowsticks);
			return true;
		}
		if (name == PropertyName.ToggleDisablePickaxe)
		{
			value = VariantUtils.CreateFrom(in ToggleDisablePickaxe);
			return true;
		}
		if (name == PropertyName.ToggleDisableHighSpeedPickaxe)
		{
			value = VariantUtils.CreateFrom(in ToggleDisableHighSpeedPickaxe);
			return true;
		}
		if (name == PropertyName.SegmentsPickaxeStrength)
		{
			value = VariantUtils.CreateFrom(in SegmentsPickaxeStrength);
			return true;
		}
		if (name == PropertyName.SegmentsPackageAmount)
		{
			value = VariantUtils.CreateFrom(in SegmentsPackageAmount);
			return true;
		}
		if (name == PropertyName.SegmentsSnackBoxAmount)
		{
			value = VariantUtils.CreateFrom(in SegmentsSnackBoxAmount);
			return true;
		}
		if (name == PropertyName.SegmentsReviveAmount)
		{
			value = VariantUtils.CreateFrom(in SegmentsReviveAmount);
			return true;
		}
		if (name == PropertyName.ToggleInfiniteAmmo)
		{
			value = VariantUtils.CreateFrom(in ToggleInfiniteAmmo);
			return true;
		}
		if (name == PropertyName.GridToggleControlsFood)
		{
			GodotObject[] customizationTabBarItems = GridToggleControlsFood;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(customizationTabBarItems);
			return true;
		}
		if (name == PropertyName.GridToggleControlsItems)
		{
			GodotObject[] customizationTabBarItems = GridToggleControlsItems;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(customizationTabBarItems);
			return true;
		}
		if (name == PropertyName.SegmentsEnemiesWorm)
		{
			value = VariantUtils.CreateFrom(in SegmentsEnemiesWorm);
			return true;
		}
		if (name == PropertyName.SegmentsEnemiesBonkBat)
		{
			value = VariantUtils.CreateFrom(in SegmentsEnemiesBonkBat);
			return true;
		}
		if (name == PropertyName.SegmentsEnemiesBoomBat)
		{
			value = VariantUtils.CreateFrom(in SegmentsEnemiesBoomBat);
			return true;
		}
		if (name == PropertyName.SegmentsEnemiesBiteBat)
		{
			value = VariantUtils.CreateFrom(in SegmentsEnemiesBiteBat);
			return true;
		}
		if (name == PropertyName.ShowGamepadControls)
		{
			GodotObject[] customizationTabBarItems = ShowGamepadControls;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(customizationTabBarItems);
			return true;
		}
		if (name == PropertyName.ShowKeyboardControls)
		{
			GodotObject[] customizationTabBarItems = ShowKeyboardControls;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(customizationTabBarItems);
			return true;
		}
		if (name == PropertyName.TabDefaultFocusControls)
		{
			GodotObject[] customizationTabBarItems = TabDefaultFocusControls;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(customizationTabBarItems);
			return true;
		}
		if (name == PropertyName._lastInputSource)
		{
			value = VariantUtils.CreateFrom(in _lastInputSource);
			return true;
		}
		if (name == PropertyName._isApplyingPreset)
		{
			value = VariantUtils.CreateFrom(in _isApplyingPreset);
			return true;
		}
		if (name == PropertyName._currentControl)
		{
			value = VariantUtils.CreateFrom(in _currentControl);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.CustomizationControl, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.CustomizationTabBar, PropertyHint.NodeType, "TabBar", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Array, PropertyName.CustomizationTabBarItems, PropertyHint.TypeString, "24/34:Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Array, PropertyName.AllControls, PropertyHint.TypeString, "24/34:MarginContainer", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Array, PropertyName.ButtonsToMakeReadonly, PropertyHint.TypeString, "24/34:Button", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.SegmentsPresets, PropertyHint.NodeType, "CarouselSegmentUIControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Nil, "General", PropertyHint.None, "", PropertyUsageFlags.Group, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.SegmentsBiomeGeneration, PropertyHint.NodeType, "CarouselSegmentUIControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.SegmentsBiomeLength, PropertyHint.NodeType, "CarouselSegmentUIControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ValueInputSeed, PropertyHint.NodeType, "ValueInputUIControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.SegmentsHydrantCheckpoints, PropertyHint.NodeType, "CarouselSegmentUIControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ToggleDisableDirectRevive, PropertyHint.NodeType, "ToggleUIControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ToggleDisableHydrantRevive, PropertyHint.NodeType, "ToggleUIControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.SegmentsExplosionRadius, PropertyHint.NodeType, "CarouselSegmentUIControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.SegmentsExplosionDamage, PropertyHint.NodeType, "CarouselSegmentUIControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ToggleLowGravity, PropertyHint.NodeType, "ToggleUIControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Nil, "Cave", PropertyHint.None, "", PropertyUsageFlags.Group, exported: true),
			new PropertyInfo(Variant.Type.Array, PropertyName.MaterialControls, PropertyHint.TypeString, "24/34:CarouselSegmentUIControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Array, PropertyName.ValidMaterials, PropertyHint.TypeString, "24/17:MaterialConfig", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Array, PropertyName.GridToggleControlsHazardsPlants, PropertyHint.TypeString, "24/34:GridToggleUIControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Nil, "Player", PropertyHint.None, "", PropertyUsageFlags.Group, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.SegmentsFallDamage, PropertyHint.NodeType, "CarouselSegmentUIControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ToggleFallRagdoll, PropertyHint.NodeType, "ToggleUIControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.SegmentsHealthDrain, PropertyHint.NodeType, "CarouselSegmentUIControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ToggleDisableRagdollOnHit, PropertyHint.NodeType, "ToggleUIControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ToggleDisableJump, PropertyHint.NodeType, "ToggleUIControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ToggleDisableGlowsticks, PropertyHint.NodeType, "ToggleUIControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ToggleDisablePickaxe, PropertyHint.NodeType, "ToggleUIControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ToggleDisableHighSpeedPickaxe, PropertyHint.NodeType, "ToggleUIControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.SegmentsPickaxeStrength, PropertyHint.NodeType, "CarouselSegmentUIControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Nil, "Items", PropertyHint.None, "", PropertyUsageFlags.Group, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.SegmentsPackageAmount, PropertyHint.NodeType, "CarouselSegmentUIControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.SegmentsSnackBoxAmount, PropertyHint.NodeType, "CarouselSegmentUIControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.SegmentsReviveAmount, PropertyHint.NodeType, "CarouselSegmentUIControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ToggleInfiniteAmmo, PropertyHint.NodeType, "ToggleUIControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Array, PropertyName.GridToggleControlsFood, PropertyHint.TypeString, "24/34:GridToggleUIControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Array, PropertyName.GridToggleControlsItems, PropertyHint.TypeString, "24/34:GridToggleUIControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Nil, "Enemies", PropertyHint.None, "", PropertyUsageFlags.Group, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.SegmentsEnemiesWorm, PropertyHint.NodeType, "CarouselSegmentUIControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.SegmentsEnemiesBonkBat, PropertyHint.NodeType, "CarouselSegmentUIControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.SegmentsEnemiesBoomBat, PropertyHint.NodeType, "CarouselSegmentUIControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.SegmentsEnemiesBiteBat, PropertyHint.NodeType, "CarouselSegmentUIControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Nil, "Input", PropertyHint.None, "", PropertyUsageFlags.Group, exported: true),
			new PropertyInfo(Variant.Type.Array, PropertyName.ShowGamepadControls, PropertyHint.TypeString, "24/34:Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Array, PropertyName.ShowKeyboardControls, PropertyHint.TypeString, "24/34:Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Array, PropertyName.TabDefaultFocusControls, PropertyHint.TypeString, "24/34:Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName._lastInputSource, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName._isApplyingPreset, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._currentControl, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.CustomizationControl, Variant.From(in CustomizationControl));
		info.AddProperty(PropertyName.CustomizationTabBar, Variant.From(in CustomizationTabBar));
		StringName customizationTabBarItems = PropertyName.CustomizationTabBarItems;
		GodotObject[] customizationTabBarItems2 = CustomizationTabBarItems;
		info.AddProperty(customizationTabBarItems, Variant.CreateFrom(customizationTabBarItems2));
		StringName allControls = PropertyName.AllControls;
		customizationTabBarItems2 = AllControls;
		info.AddProperty(allControls, Variant.CreateFrom(customizationTabBarItems2));
		StringName buttonsToMakeReadonly = PropertyName.ButtonsToMakeReadonly;
		customizationTabBarItems2 = ButtonsToMakeReadonly;
		info.AddProperty(buttonsToMakeReadonly, Variant.CreateFrom(customizationTabBarItems2));
		info.AddProperty(PropertyName.SegmentsPresets, Variant.From(in SegmentsPresets));
		info.AddProperty(PropertyName.SegmentsBiomeGeneration, Variant.From(in SegmentsBiomeGeneration));
		info.AddProperty(PropertyName.SegmentsBiomeLength, Variant.From(in SegmentsBiomeLength));
		info.AddProperty(PropertyName.ValueInputSeed, Variant.From(in ValueInputSeed));
		info.AddProperty(PropertyName.SegmentsHydrantCheckpoints, Variant.From(in SegmentsHydrantCheckpoints));
		info.AddProperty(PropertyName.ToggleDisableDirectRevive, Variant.From(in ToggleDisableDirectRevive));
		info.AddProperty(PropertyName.ToggleDisableHydrantRevive, Variant.From(in ToggleDisableHydrantRevive));
		info.AddProperty(PropertyName.SegmentsExplosionRadius, Variant.From(in SegmentsExplosionRadius));
		info.AddProperty(PropertyName.SegmentsExplosionDamage, Variant.From(in SegmentsExplosionDamage));
		info.AddProperty(PropertyName.ToggleLowGravity, Variant.From(in ToggleLowGravity));
		StringName materialControls = PropertyName.MaterialControls;
		customizationTabBarItems2 = MaterialControls;
		info.AddProperty(materialControls, Variant.CreateFrom(customizationTabBarItems2));
		StringName validMaterials = PropertyName.ValidMaterials;
		customizationTabBarItems2 = ValidMaterials;
		info.AddProperty(validMaterials, Variant.CreateFrom(customizationTabBarItems2));
		StringName gridToggleControlsHazardsPlants = PropertyName.GridToggleControlsHazardsPlants;
		customizationTabBarItems2 = GridToggleControlsHazardsPlants;
		info.AddProperty(gridToggleControlsHazardsPlants, Variant.CreateFrom(customizationTabBarItems2));
		info.AddProperty(PropertyName.SegmentsFallDamage, Variant.From(in SegmentsFallDamage));
		info.AddProperty(PropertyName.ToggleFallRagdoll, Variant.From(in ToggleFallRagdoll));
		info.AddProperty(PropertyName.SegmentsHealthDrain, Variant.From(in SegmentsHealthDrain));
		info.AddProperty(PropertyName.ToggleDisableRagdollOnHit, Variant.From(in ToggleDisableRagdollOnHit));
		info.AddProperty(PropertyName.ToggleDisableJump, Variant.From(in ToggleDisableJump));
		info.AddProperty(PropertyName.ToggleDisableGlowsticks, Variant.From(in ToggleDisableGlowsticks));
		info.AddProperty(PropertyName.ToggleDisablePickaxe, Variant.From(in ToggleDisablePickaxe));
		info.AddProperty(PropertyName.ToggleDisableHighSpeedPickaxe, Variant.From(in ToggleDisableHighSpeedPickaxe));
		info.AddProperty(PropertyName.SegmentsPickaxeStrength, Variant.From(in SegmentsPickaxeStrength));
		info.AddProperty(PropertyName.SegmentsPackageAmount, Variant.From(in SegmentsPackageAmount));
		info.AddProperty(PropertyName.SegmentsSnackBoxAmount, Variant.From(in SegmentsSnackBoxAmount));
		info.AddProperty(PropertyName.SegmentsReviveAmount, Variant.From(in SegmentsReviveAmount));
		info.AddProperty(PropertyName.ToggleInfiniteAmmo, Variant.From(in ToggleInfiniteAmmo));
		StringName gridToggleControlsFood = PropertyName.GridToggleControlsFood;
		customizationTabBarItems2 = GridToggleControlsFood;
		info.AddProperty(gridToggleControlsFood, Variant.CreateFrom(customizationTabBarItems2));
		StringName gridToggleControlsItems = PropertyName.GridToggleControlsItems;
		customizationTabBarItems2 = GridToggleControlsItems;
		info.AddProperty(gridToggleControlsItems, Variant.CreateFrom(customizationTabBarItems2));
		info.AddProperty(PropertyName.SegmentsEnemiesWorm, Variant.From(in SegmentsEnemiesWorm));
		info.AddProperty(PropertyName.SegmentsEnemiesBonkBat, Variant.From(in SegmentsEnemiesBonkBat));
		info.AddProperty(PropertyName.SegmentsEnemiesBoomBat, Variant.From(in SegmentsEnemiesBoomBat));
		info.AddProperty(PropertyName.SegmentsEnemiesBiteBat, Variant.From(in SegmentsEnemiesBiteBat));
		StringName showGamepadControls = PropertyName.ShowGamepadControls;
		customizationTabBarItems2 = ShowGamepadControls;
		info.AddProperty(showGamepadControls, Variant.CreateFrom(customizationTabBarItems2));
		StringName showKeyboardControls = PropertyName.ShowKeyboardControls;
		customizationTabBarItems2 = ShowKeyboardControls;
		info.AddProperty(showKeyboardControls, Variant.CreateFrom(customizationTabBarItems2));
		StringName tabDefaultFocusControls = PropertyName.TabDefaultFocusControls;
		customizationTabBarItems2 = TabDefaultFocusControls;
		info.AddProperty(tabDefaultFocusControls, Variant.CreateFrom(customizationTabBarItems2));
		info.AddProperty(PropertyName._lastInputSource, Variant.From(in _lastInputSource));
		info.AddProperty(PropertyName._isApplyingPreset, Variant.From(in _isApplyingPreset));
		info.AddProperty(PropertyName._currentControl, Variant.From(in _currentControl));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.CustomizationControl, out var value))
		{
			CustomizationControl = value.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.CustomizationTabBar, out var value2))
		{
			CustomizationTabBar = value2.As<TabBar>();
		}
		if (info.TryGetProperty(PropertyName.CustomizationTabBarItems, out var value3))
		{
			CustomizationTabBarItems = value3.AsGodotObjectArray<Control>();
		}
		if (info.TryGetProperty(PropertyName.AllControls, out var value4))
		{
			AllControls = value4.AsGodotObjectArray<UIControlBase>();
		}
		if (info.TryGetProperty(PropertyName.ButtonsToMakeReadonly, out var value5))
		{
			ButtonsToMakeReadonly = value5.AsGodotObjectArray<Button>();
		}
		if (info.TryGetProperty(PropertyName.SegmentsPresets, out var value6))
		{
			SegmentsPresets = value6.As<CarouselSegmentUIControl>();
		}
		if (info.TryGetProperty(PropertyName.SegmentsBiomeGeneration, out var value7))
		{
			SegmentsBiomeGeneration = value7.As<CarouselSegmentUIControl>();
		}
		if (info.TryGetProperty(PropertyName.SegmentsBiomeLength, out var value8))
		{
			SegmentsBiomeLength = value8.As<CarouselSegmentUIControl>();
		}
		if (info.TryGetProperty(PropertyName.ValueInputSeed, out var value9))
		{
			ValueInputSeed = value9.As<ValueInputUIControl>();
		}
		if (info.TryGetProperty(PropertyName.SegmentsHydrantCheckpoints, out var value10))
		{
			SegmentsHydrantCheckpoints = value10.As<CarouselSegmentUIControl>();
		}
		if (info.TryGetProperty(PropertyName.ToggleDisableDirectRevive, out var value11))
		{
			ToggleDisableDirectRevive = value11.As<ToggleUIControl>();
		}
		if (info.TryGetProperty(PropertyName.ToggleDisableHydrantRevive, out var value12))
		{
			ToggleDisableHydrantRevive = value12.As<ToggleUIControl>();
		}
		if (info.TryGetProperty(PropertyName.SegmentsExplosionRadius, out var value13))
		{
			SegmentsExplosionRadius = value13.As<CarouselSegmentUIControl>();
		}
		if (info.TryGetProperty(PropertyName.SegmentsExplosionDamage, out var value14))
		{
			SegmentsExplosionDamage = value14.As<CarouselSegmentUIControl>();
		}
		if (info.TryGetProperty(PropertyName.ToggleLowGravity, out var value15))
		{
			ToggleLowGravity = value15.As<ToggleUIControl>();
		}
		if (info.TryGetProperty(PropertyName.MaterialControls, out var value16))
		{
			MaterialControls = value16.AsGodotObjectArray<CarouselSegmentUIControl>();
		}
		if (info.TryGetProperty(PropertyName.ValidMaterials, out var value17))
		{
			ValidMaterials = value17.AsGodotObjectArray<MaterialConfig>();
		}
		if (info.TryGetProperty(PropertyName.GridToggleControlsHazardsPlants, out var value18))
		{
			GridToggleControlsHazardsPlants = value18.AsGodotObjectArray<GridToggleUIControl>();
		}
		if (info.TryGetProperty(PropertyName.SegmentsFallDamage, out var value19))
		{
			SegmentsFallDamage = value19.As<CarouselSegmentUIControl>();
		}
		if (info.TryGetProperty(PropertyName.ToggleFallRagdoll, out var value20))
		{
			ToggleFallRagdoll = value20.As<ToggleUIControl>();
		}
		if (info.TryGetProperty(PropertyName.SegmentsHealthDrain, out var value21))
		{
			SegmentsHealthDrain = value21.As<CarouselSegmentUIControl>();
		}
		if (info.TryGetProperty(PropertyName.ToggleDisableRagdollOnHit, out var value22))
		{
			ToggleDisableRagdollOnHit = value22.As<ToggleUIControl>();
		}
		if (info.TryGetProperty(PropertyName.ToggleDisableJump, out var value23))
		{
			ToggleDisableJump = value23.As<ToggleUIControl>();
		}
		if (info.TryGetProperty(PropertyName.ToggleDisableGlowsticks, out var value24))
		{
			ToggleDisableGlowsticks = value24.As<ToggleUIControl>();
		}
		if (info.TryGetProperty(PropertyName.ToggleDisablePickaxe, out var value25))
		{
			ToggleDisablePickaxe = value25.As<ToggleUIControl>();
		}
		if (info.TryGetProperty(PropertyName.ToggleDisableHighSpeedPickaxe, out var value26))
		{
			ToggleDisableHighSpeedPickaxe = value26.As<ToggleUIControl>();
		}
		if (info.TryGetProperty(PropertyName.SegmentsPickaxeStrength, out var value27))
		{
			SegmentsPickaxeStrength = value27.As<CarouselSegmentUIControl>();
		}
		if (info.TryGetProperty(PropertyName.SegmentsPackageAmount, out var value28))
		{
			SegmentsPackageAmount = value28.As<CarouselSegmentUIControl>();
		}
		if (info.TryGetProperty(PropertyName.SegmentsSnackBoxAmount, out var value29))
		{
			SegmentsSnackBoxAmount = value29.As<CarouselSegmentUIControl>();
		}
		if (info.TryGetProperty(PropertyName.SegmentsReviveAmount, out var value30))
		{
			SegmentsReviveAmount = value30.As<CarouselSegmentUIControl>();
		}
		if (info.TryGetProperty(PropertyName.ToggleInfiniteAmmo, out var value31))
		{
			ToggleInfiniteAmmo = value31.As<ToggleUIControl>();
		}
		if (info.TryGetProperty(PropertyName.GridToggleControlsFood, out var value32))
		{
			GridToggleControlsFood = value32.AsGodotObjectArray<GridToggleUIControl>();
		}
		if (info.TryGetProperty(PropertyName.GridToggleControlsItems, out var value33))
		{
			GridToggleControlsItems = value33.AsGodotObjectArray<GridToggleUIControl>();
		}
		if (info.TryGetProperty(PropertyName.SegmentsEnemiesWorm, out var value34))
		{
			SegmentsEnemiesWorm = value34.As<CarouselSegmentUIControl>();
		}
		if (info.TryGetProperty(PropertyName.SegmentsEnemiesBonkBat, out var value35))
		{
			SegmentsEnemiesBonkBat = value35.As<CarouselSegmentUIControl>();
		}
		if (info.TryGetProperty(PropertyName.SegmentsEnemiesBoomBat, out var value36))
		{
			SegmentsEnemiesBoomBat = value36.As<CarouselSegmentUIControl>();
		}
		if (info.TryGetProperty(PropertyName.SegmentsEnemiesBiteBat, out var value37))
		{
			SegmentsEnemiesBiteBat = value37.As<CarouselSegmentUIControl>();
		}
		if (info.TryGetProperty(PropertyName.ShowGamepadControls, out var value38))
		{
			ShowGamepadControls = value38.AsGodotObjectArray<Control>();
		}
		if (info.TryGetProperty(PropertyName.ShowKeyboardControls, out var value39))
		{
			ShowKeyboardControls = value39.AsGodotObjectArray<Control>();
		}
		if (info.TryGetProperty(PropertyName.TabDefaultFocusControls, out var value40))
		{
			TabDefaultFocusControls = value40.AsGodotObjectArray<Control>();
		}
		if (info.TryGetProperty(PropertyName._lastInputSource, out var value41))
		{
			_lastInputSource = value41.As<InputSource>();
		}
		if (info.TryGetProperty(PropertyName._isApplyingPreset, out var value42))
		{
			_isApplyingPreset = value42.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._currentControl, out var value43))
		{
			_currentControl = value43.As<UIControlBase>();
		}
	}
}
