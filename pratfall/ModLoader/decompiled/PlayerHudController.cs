using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[ScriptPath("res://scripts/ui/hud/PlayerHudController.cs")]
public class PlayerHudController : Node
{
	public new class MethodName : Node.MethodName
	{
		public new static readonly StringName _EnterTree = "_EnterTree";

		public new static readonly StringName _Ready = "_Ready";

		public new static readonly StringName _ExitTree = "_ExitTree";

		public static readonly StringName CanSpectateOtherPlayer = "CanSpectateOtherPlayer";

		public static readonly StringName OnPauseMenuShow = "OnPauseMenuShow";

		public static readonly StringName OnPauseMenuHide = "OnPauseMenuHide";

		public static readonly StringName OnGameModeChanged = "OnGameModeChanged";

		public static readonly StringName SetVisible = "SetVisible";

		public static readonly StringName ClearInteraction = "ClearInteraction";

		public static readonly StringName UpdateInteraction = "UpdateInteraction";

		public static readonly StringName UpdateInteractionButtonPrompt = "UpdateInteractionButtonPrompt";

		public static readonly StringName ShowDamageVignette = "ShowDamageVignette";

		public static readonly StringName SetNetworkConnectionProblemIndicatorVisible = "SetNetworkConnectionProblemIndicatorVisible";

		public static readonly StringName SetSpectatorName = "SetSpectatorName";

		public static readonly StringName SetSpectatorButtonPromptsVisible = "SetSpectatorButtonPromptsVisible";

		public new static readonly StringName _Process = "_Process";

		public static readonly StringName UpdateIsSpeakingIndicator = "UpdateIsSpeakingIndicator";

		public static readonly StringName ToggleSpectatorMode = "ToggleSpectatorMode";

		public static readonly StringName HideFpsLabel = "HideFpsLabel";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName IsSpectating = "IsSpectating";

		public static readonly StringName RootLayer = "RootLayer";

		public static readonly StringName RootControl = "RootControl";

		public static readonly StringName Crosshair = "Crosshair";

		public static readonly StringName FadeOverlay = "FadeOverlay";

		public static readonly StringName SpectatorRoot = "SpectatorRoot";

		public static readonly StringName SpectatorNameLabel = "SpectatorNameLabel";

		public static readonly StringName SpectatorButtonPrompts = "SpectatorButtonPrompts";

		public static readonly StringName InteractionLabel = "InteractionLabel";

		public static readonly StringName InteractionButtonPrompt = "InteractionButtonPrompt";

		public static readonly StringName CatchButtonPromptParent = "CatchButtonPromptParent";

		public static readonly StringName InteractionPanel = "InteractionPanel";

		public static readonly StringName FpsLabel = "FpsLabel";

		public static readonly StringName CountdownLabel = "CountdownLabel";

		public static readonly StringName ThrowPowerProgressBar = "ThrowPowerProgressBar";

		public static readonly StringName PrimaryActionProgressBar = "PrimaryActionProgressBar";

		public static readonly StringName InteractProgressBar = "InteractProgressBar";

		public static readonly StringName Vignette = "Vignette";

		public static readonly StringName DamageVignette = "DamageVignette";

		public static readonly StringName PlayerHealthBar = "PlayerHealthBar";

		public static readonly StringName BossHealthBar = "BossHealthBar";

		public static readonly StringName NetworkProblemIndicator = "NetworkProblemIndicator";

		public static readonly StringName IsSpeakingIndicator = "IsSpeakingIndicator";

		public static readonly StringName ModeIcon = "ModeIcon";

		public static readonly StringName StandardIcon = "StandardIcon";

		public static readonly StringName CustomIcon = "CustomIcon";

		public static readonly StringName ChallengeIcon = "ChallengeIcon";

		public static readonly StringName FadeDuration = "FadeDuration";

		public static readonly StringName SpectateFadeDuration = "SpectateFadeDuration";

		public static readonly StringName SpectateFadeDelay = "SpectateFadeDelay";

		public static readonly StringName NetworkIssueFadeSpeed = "NetworkIssueFadeSpeed";

		public static readonly StringName NetworkIssueMinAlpha = "NetworkIssueMinAlpha";

		public static readonly StringName _vignetteMaterial = "_vignetteMaterial";

		public static readonly StringName _isSpectating = "_isSpectating";

		public static readonly StringName _isNetworkConnectionProblemIndicatorVisible = "_isNetworkConnectionProblemIndicatorVisible";

		public static readonly StringName _voicePlayerComponent = "_voicePlayerComponent";
	}

	public new class SignalName : Node.SignalName
	{
	}

	public static PlayerHudController Instance;

	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public CanvasLayer RootLayer;

	[Export(PropertyHint.None, "")]
	public Control RootControl;

	[Export(PropertyHint.None, "")]
	public Control Crosshair;

	[Export(PropertyHint.None, "")]
	public ColorRect FadeOverlay;

	[Export(PropertyHint.None, "")]
	public Control SpectatorRoot;

	[Export(PropertyHint.None, "")]
	public Label SpectatorNameLabel;

	[Export(PropertyHint.None, "")]
	public Control[] SpectatorButtonPrompts;

	[Export(PropertyHint.None, "")]
	public Label InteractionLabel;

	[Export(PropertyHint.None, "")]
	public ButtonPromptControl InteractionButtonPrompt;

	[Export(PropertyHint.None, "")]
	public Control CatchButtonPromptParent;

	[Export(PropertyHint.None, "")]
	public Control InteractionPanel;

	[Export(PropertyHint.None, "")]
	public Label FpsLabel;

	[Export(PropertyHint.None, "")]
	public Label CountdownLabel;

	[Export(PropertyHint.None, "")]
	public TextureProgressBar ThrowPowerProgressBar;

	[Export(PropertyHint.None, "")]
	public TextureProgressBar PrimaryActionProgressBar;

	[Export(PropertyHint.None, "")]
	public TextureProgressBar InteractProgressBar;

	[Export(PropertyHint.None, "")]
	public TextureRect Vignette;

	[Export(PropertyHint.None, "")]
	public TextureRect DamageVignette;

	[Export(PropertyHint.None, "")]
	public HealthBarUIController PlayerHealthBar;

	[Export(PropertyHint.None, "")]
	public HealthBarUIController BossHealthBar;

	[Export(PropertyHint.None, "")]
	public Control NetworkProblemIndicator;

	[Export(PropertyHint.None, "")]
	public Control IsSpeakingIndicator;

	[Export(PropertyHint.None, "")]
	public TextureRect ModeIcon;

	[Export(PropertyHint.None, "")]
	public Texture2D StandardIcon;

	[Export(PropertyHint.None, "")]
	public Texture2D CustomIcon;

	[Export(PropertyHint.None, "")]
	public Texture2D ChallengeIcon;

	[ExportGroup("Settings", "")]
	[Export(PropertyHint.None, "")]
	public double FadeDuration = 0.2;

	[Export(PropertyHint.None, "")]
	public double SpectateFadeDuration = 0.2;

	[Export(PropertyHint.None, "")]
	public double SpectateFadeDelay = 0.1;

	[Export(PropertyHint.None, "")]
	public double NetworkIssueFadeSpeed = 4.0;

	[Export(PropertyHint.None, "")]
	public float NetworkIssueMinAlpha = 0.4f;

	private ShaderMaterial _vignetteMaterial;

	private readonly TaskQueue _tasks = new TaskQueue();

	private bool _isSpectating;

	private JobHandle _damageVignetteJob;

	private JobHandle _networkIssueJob;

	private bool _isNetworkConnectionProblemIndicatorVisible;

	private NetworkVoicePlayerComponent _voicePlayerComponent;

	public bool IsSpectating => _isSpectating;

	public override void _EnterTree()
	{
		base._EnterTree();
		Instance = this;
		if (FpsLabel.IsValid())
		{
			FpsLabel.QueueFree();
		}
		_vignetteMaterial = Vignette.Material as ShaderMaterial;
		PauseMenuUIViewController instance = PauseMenuUIViewController.Instance;
		instance.OnShow = (Action)Delegate.Combine(instance.OnShow, new Action(OnPauseMenuShow));
		PauseMenuUIViewController instance2 = PauseMenuUIViewController.Instance;
		instance2.OnHide = (Action)Delegate.Combine(instance2.OnHide, new Action(OnPauseMenuHide));
		GameModeManager.OnGameModeChanged = (Action<byte>)Delegate.Combine(GameModeManager.OnGameModeChanged, new Action<byte>(OnGameModeChanged));
	}

	public override void _Ready()
	{
		base._Ready();
		SetSpectatorButtonPromptsVisible(isVisible: false);
		SpectatorRoot.SetVisible(visible: false);
		NetworkProblemIndicator.Visible = false;
		if (IsSpeakingIndicator.IsValid())
		{
			IsSpeakingIndicator.SetVisible(visible: false);
		}
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		PauseMenuUIViewController instance = PauseMenuUIViewController.Instance;
		instance.OnShow = (Action)Delegate.Remove(instance.OnShow, new Action(OnPauseMenuShow));
		PauseMenuUIViewController instance2 = PauseMenuUIViewController.Instance;
		instance2.OnHide = (Action)Delegate.Remove(instance2.OnHide, new Action(OnPauseMenuHide));
		GameModeManager.OnGameModeChanged = (Action<byte>)Delegate.Remove(GameModeManager.OnGameModeChanged, new Action<byte>(OnGameModeChanged));
		_tasks.Clear();
		Job.Cancel(ref _networkIssueJob);
	}

	public bool CanSpectateOtherPlayer()
	{
		if (_isSpectating && Player.LocalPlayer.PlayerSpectateOnDeathComponent.SpectatorCamera.IsValid())
		{
			return Player.LocalPlayer.PlayerSpectateOnDeathComponent.SpectatorCamera.AllowedToSpectateOtherPlayers;
		}
		return false;
	}

	private void OnPauseMenuShow()
	{
		SetVisible(isVisible: false);
	}

	private void OnPauseMenuHide()
	{
		SetVisible(isVisible: true);
	}

	private void OnGameModeChanged(byte index)
	{
		GameModeBaseConfig mode = GameModeManager.Instance.GetMode(index);
		if (mode.IsValid())
		{
			if (mode.ModeType == GameModeType.Speedrun)
			{
				ModeIcon.Texture = ChallengeIcon;
			}
			else if (mode.ModeType == GameModeType.Custom)
			{
				ModeIcon.Texture = CustomIcon;
			}
			else
			{
				ModeIcon.Texture = StandardIcon;
			}
		}
	}

	public void SetVisible(bool isVisible)
	{
		if (isVisible)
		{
			RootLayer.Visible = true;
			RootControl.Modulate = Colors.Transparent;
			_tasks.Add(CommonTasks.FadeIn(RootControl, FadeDuration));
		}
		else
		{
			RootLayer.Visible = false;
			RootControl.Modulate = Colors.White;
			_tasks.Add(CommonTasks.FadeOut(RootControl, FadeDuration));
		}
	}

	public void ClearInteraction()
	{
		InteractionButtonPrompt.Visible = false;
		InteractionPanel.Visible = false;
		InteractionLabel.Text = string.Empty;
	}

	public void UpdateInteraction(string interactionText)
	{
		InteractionPanel.Visible = interactionText.IsNotNullOrEmpty();
		InteractionLabel.Text = interactionText;
	}

	public void UpdateInteractionButtonPrompt(ButtonPromptOptions options)
	{
		InteractionButtonPrompt.Visible = true;
		InteractionButtonPrompt.UpdateWithActionName(options.ActionName, options.GetDescription());
	}

	public void ShowDamageVignette(float duration = 0.5f)
	{
		DamageVignette.Visible = true;
		Job.Cancel(ref _damageVignetteJob);
		_damageVignetteJob = WaitJob.Create(delegate
		{
			if (this.IsValid())
			{
				DamageVignette.Visible = false;
				_damageVignetteJob = JobHandle.Invalid;
			}
		}, duration);
	}

	public void SetNetworkConnectionProblemIndicatorVisible(bool visible)
	{
		if (_isNetworkConnectionProblemIndicatorVisible == visible)
		{
			return;
		}
		_isNetworkConnectionProblemIndicatorVisible = visible;
		if (_isNetworkConnectionProblemIndicatorVisible)
		{
			NetworkProblemIndicator.Visible = true;
			double elapsed = 0.0;
			_networkIssueJob = Job.Create(delegate(JobHandle _, double delta)
			{
				if (!NetworkProblemIndicator.IsValid())
				{
					Job.Cancel(ref _networkIssueJob);
				}
				else
				{
					elapsed += delta;
					float a = Mathf.Clamp(0.5f + 0.5f * Mathf.Sin((float)(elapsed * NetworkIssueFadeSpeed)), NetworkIssueMinAlpha, 1f);
					NetworkProblemIndicator.Modulate = new Color(1f, 1f, 1f, a);
				}
			});
		}
		else
		{
			NetworkProblemIndicator.Modulate = Colors.White;
			NetworkProblemIndicator.Visible = false;
			Job.Cancel(ref _networkIssueJob);
		}
	}

	public void SetSpectatorName(string name)
	{
		SpectatorNameLabel.Text = name;
	}

	public void SetSpectatorButtonPromptsVisible(bool isVisible)
	{
		if (isVisible)
		{
			_tasks.Add(CommonTasks.FadeIn(SpectatorRoot, SpectateFadeDuration));
		}
		else
		{
			SpectatorRoot.Modulate = new Color(1f, 1f, 1f, 0f);
		}
	}

	public void SetSpectatorMode(bool isSpectating, Action onFadeInCompleted = null)
	{
		if (_isSpectating != isSpectating)
		{
			_isSpectating = isSpectating;
			_tasks.Add(CommonTasks.FadeIn(FadeOverlay, SpectateFadeDuration));
			_tasks.Add(CommonTasks.Execute(onFadeInCompleted));
			_tasks.Add(CommonTasks.Wait(SpectateFadeDelay));
			_tasks.Add(CommonTasks.FadeOut(FadeOverlay, SpectateFadeDuration));
			SpectatorRoot.SetVisible(_isSpectating);
			Crosshair.SetVisible(!_isSpectating);
		}
	}

	public override void _Process(double delta)
	{
		if (Player.LocalPlayer.IsValid())
		{
			float value = Mathf.Remap(0f - Player.LocalPlayer.LinearVelocity.Y, 6f, 10f, 0f, 0.3f);
			if (_isSpectating)
			{
				value = 0f;
			}
			_vignetteMaterial.SetShaderParameter(Constants.MainAlphaShaderParam, Mathf.Clamp(value, 0f, 0.3f));
			UpdateIsSpeakingIndicator();
		}
	}

	private void UpdateIsSpeakingIndicator()
	{
		if (!IsSpeakingIndicator.IsValid())
		{
			return;
		}
		if (!_voicePlayerComponent.IsValid())
		{
			if (!Player.LocalPlayer.IsValid())
			{
				IsSpeakingIndicator.SetVisible(visible: false);
				return;
			}
			_voicePlayerComponent = Player.LocalPlayer.NetworkVoicePlayerComponent;
			if (!_voicePlayerComponent.IsValid())
			{
				IsSpeakingIndicator.SetVisible(visible: false);
				return;
			}
		}
		IsSpeakingIndicator.SetVisible(_voicePlayerComponent.HasVoiceData);
	}

	[DebugAction("UI")]
	public void ToggleSpectatorMode()
	{
		SetSpectatorMode(!_isSpectating);
	}

	[DebugAction("UI")]
	public void HideFpsLabel()
	{
		if (FpsLabel.IsValid())
		{
			FpsLabel.Visible = !FpsLabel.Visible;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(19)
		{
			new MethodInfo(MethodName._EnterTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._ExitTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.CanSpectateOtherPlayer, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnPauseMenuShow, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnPauseMenuHide, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnGameModeChanged, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "index", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SetVisible, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "isVisible", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.ClearInteraction, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.UpdateInteraction, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "interactionText", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.UpdateInteractionButtonPrompt, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "options", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false)
			}, null),
			new MethodInfo(MethodName.ShowDamageVignette, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "duration", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SetNetworkConnectionProblemIndicatorVisible, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "visible", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SetSpectatorName, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "name", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SetSpectatorButtonPromptsVisible, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "isVisible", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName._Process, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.UpdateIsSpeakingIndicator, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ToggleSpectatorMode, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.HideFpsLabel, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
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
		if (method == MethodName._Ready && args.Count == 0)
		{
			_Ready();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._ExitTree && args.Count == 0)
		{
			_ExitTree();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.CanSpectateOtherPlayer && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<bool>(CanSpectateOtherPlayer());
			return true;
		}
		if (method == MethodName.OnPauseMenuShow && args.Count == 0)
		{
			OnPauseMenuShow();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnPauseMenuHide && args.Count == 0)
		{
			OnPauseMenuHide();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnGameModeChanged && args.Count == 1)
		{
			OnGameModeChanged(VariantUtils.ConvertTo<byte>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetVisible && args.Count == 1)
		{
			SetVisible(VariantUtils.ConvertTo<bool>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ClearInteraction && args.Count == 0)
		{
			ClearInteraction();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UpdateInteraction && args.Count == 1)
		{
			UpdateInteraction(VariantUtils.ConvertTo<string>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UpdateInteractionButtonPrompt && args.Count == 1)
		{
			UpdateInteractionButtonPrompt(VariantUtils.ConvertTo<ButtonPromptOptions>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ShowDamageVignette && args.Count == 1)
		{
			ShowDamageVignette(VariantUtils.ConvertTo<float>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetNetworkConnectionProblemIndicatorVisible && args.Count == 1)
		{
			SetNetworkConnectionProblemIndicatorVisible(VariantUtils.ConvertTo<bool>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetSpectatorName && args.Count == 1)
		{
			SetSpectatorName(VariantUtils.ConvertTo<string>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetSpectatorButtonPromptsVisible && args.Count == 1)
		{
			SetSpectatorButtonPromptsVisible(VariantUtils.ConvertTo<bool>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._Process && args.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UpdateIsSpeakingIndicator && args.Count == 0)
		{
			UpdateIsSpeakingIndicator();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ToggleSpectatorMode && args.Count == 0)
		{
			ToggleSpectatorMode();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.HideFpsLabel && args.Count == 0)
		{
			HideFpsLabel();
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
		if (method == MethodName._Ready)
		{
			return true;
		}
		if (method == MethodName._ExitTree)
		{
			return true;
		}
		if (method == MethodName.CanSpectateOtherPlayer)
		{
			return true;
		}
		if (method == MethodName.OnPauseMenuShow)
		{
			return true;
		}
		if (method == MethodName.OnPauseMenuHide)
		{
			return true;
		}
		if (method == MethodName.OnGameModeChanged)
		{
			return true;
		}
		if (method == MethodName.SetVisible)
		{
			return true;
		}
		if (method == MethodName.ClearInteraction)
		{
			return true;
		}
		if (method == MethodName.UpdateInteraction)
		{
			return true;
		}
		if (method == MethodName.UpdateInteractionButtonPrompt)
		{
			return true;
		}
		if (method == MethodName.ShowDamageVignette)
		{
			return true;
		}
		if (method == MethodName.SetNetworkConnectionProblemIndicatorVisible)
		{
			return true;
		}
		if (method == MethodName.SetSpectatorName)
		{
			return true;
		}
		if (method == MethodName.SetSpectatorButtonPromptsVisible)
		{
			return true;
		}
		if (method == MethodName._Process)
		{
			return true;
		}
		if (method == MethodName.UpdateIsSpeakingIndicator)
		{
			return true;
		}
		if (method == MethodName.ToggleSpectatorMode)
		{
			return true;
		}
		if (method == MethodName.HideFpsLabel)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.RootLayer)
		{
			RootLayer = VariantUtils.ConvertTo<CanvasLayer>(in value);
			return true;
		}
		if (name == PropertyName.RootControl)
		{
			RootControl = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.Crosshair)
		{
			Crosshair = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.FadeOverlay)
		{
			FadeOverlay = VariantUtils.ConvertTo<ColorRect>(in value);
			return true;
		}
		if (name == PropertyName.SpectatorRoot)
		{
			SpectatorRoot = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.SpectatorNameLabel)
		{
			SpectatorNameLabel = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == PropertyName.SpectatorButtonPrompts)
		{
			SpectatorButtonPrompts = VariantUtils.ConvertToSystemArrayOfGodotObject<Control>(in value);
			return true;
		}
		if (name == PropertyName.InteractionLabel)
		{
			InteractionLabel = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == PropertyName.InteractionButtonPrompt)
		{
			InteractionButtonPrompt = VariantUtils.ConvertTo<ButtonPromptControl>(in value);
			return true;
		}
		if (name == PropertyName.CatchButtonPromptParent)
		{
			CatchButtonPromptParent = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.InteractionPanel)
		{
			InteractionPanel = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.FpsLabel)
		{
			FpsLabel = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == PropertyName.CountdownLabel)
		{
			CountdownLabel = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == PropertyName.ThrowPowerProgressBar)
		{
			ThrowPowerProgressBar = VariantUtils.ConvertTo<TextureProgressBar>(in value);
			return true;
		}
		if (name == PropertyName.PrimaryActionProgressBar)
		{
			PrimaryActionProgressBar = VariantUtils.ConvertTo<TextureProgressBar>(in value);
			return true;
		}
		if (name == PropertyName.InteractProgressBar)
		{
			InteractProgressBar = VariantUtils.ConvertTo<TextureProgressBar>(in value);
			return true;
		}
		if (name == PropertyName.Vignette)
		{
			Vignette = VariantUtils.ConvertTo<TextureRect>(in value);
			return true;
		}
		if (name == PropertyName.DamageVignette)
		{
			DamageVignette = VariantUtils.ConvertTo<TextureRect>(in value);
			return true;
		}
		if (name == PropertyName.PlayerHealthBar)
		{
			PlayerHealthBar = VariantUtils.ConvertTo<HealthBarUIController>(in value);
			return true;
		}
		if (name == PropertyName.BossHealthBar)
		{
			BossHealthBar = VariantUtils.ConvertTo<HealthBarUIController>(in value);
			return true;
		}
		if (name == PropertyName.NetworkProblemIndicator)
		{
			NetworkProblemIndicator = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.IsSpeakingIndicator)
		{
			IsSpeakingIndicator = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.ModeIcon)
		{
			ModeIcon = VariantUtils.ConvertTo<TextureRect>(in value);
			return true;
		}
		if (name == PropertyName.StandardIcon)
		{
			StandardIcon = VariantUtils.ConvertTo<Texture2D>(in value);
			return true;
		}
		if (name == PropertyName.CustomIcon)
		{
			CustomIcon = VariantUtils.ConvertTo<Texture2D>(in value);
			return true;
		}
		if (name == PropertyName.ChallengeIcon)
		{
			ChallengeIcon = VariantUtils.ConvertTo<Texture2D>(in value);
			return true;
		}
		if (name == PropertyName.FadeDuration)
		{
			FadeDuration = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == PropertyName.SpectateFadeDuration)
		{
			SpectateFadeDuration = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == PropertyName.SpectateFadeDelay)
		{
			SpectateFadeDelay = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == PropertyName.NetworkIssueFadeSpeed)
		{
			NetworkIssueFadeSpeed = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == PropertyName.NetworkIssueMinAlpha)
		{
			NetworkIssueMinAlpha = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._vignetteMaterial)
		{
			_vignetteMaterial = VariantUtils.ConvertTo<ShaderMaterial>(in value);
			return true;
		}
		if (name == PropertyName._isSpectating)
		{
			_isSpectating = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._isNetworkConnectionProblemIndicatorVisible)
		{
			_isNetworkConnectionProblemIndicatorVisible = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._voicePlayerComponent)
		{
			_voicePlayerComponent = VariantUtils.ConvertTo<NetworkVoicePlayerComponent>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.IsSpectating)
		{
			value = VariantUtils.CreateFrom<bool>(IsSpectating);
			return true;
		}
		if (name == PropertyName.RootLayer)
		{
			value = VariantUtils.CreateFrom(in RootLayer);
			return true;
		}
		if (name == PropertyName.RootControl)
		{
			value = VariantUtils.CreateFrom(in RootControl);
			return true;
		}
		if (name == PropertyName.Crosshair)
		{
			value = VariantUtils.CreateFrom(in Crosshair);
			return true;
		}
		if (name == PropertyName.FadeOverlay)
		{
			value = VariantUtils.CreateFrom(in FadeOverlay);
			return true;
		}
		if (name == PropertyName.SpectatorRoot)
		{
			value = VariantUtils.CreateFrom(in SpectatorRoot);
			return true;
		}
		if (name == PropertyName.SpectatorNameLabel)
		{
			value = VariantUtils.CreateFrom(in SpectatorNameLabel);
			return true;
		}
		if (name == PropertyName.SpectatorButtonPrompts)
		{
			GodotObject[] spectatorButtonPrompts = SpectatorButtonPrompts;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(spectatorButtonPrompts);
			return true;
		}
		if (name == PropertyName.InteractionLabel)
		{
			value = VariantUtils.CreateFrom(in InteractionLabel);
			return true;
		}
		if (name == PropertyName.InteractionButtonPrompt)
		{
			value = VariantUtils.CreateFrom(in InteractionButtonPrompt);
			return true;
		}
		if (name == PropertyName.CatchButtonPromptParent)
		{
			value = VariantUtils.CreateFrom(in CatchButtonPromptParent);
			return true;
		}
		if (name == PropertyName.InteractionPanel)
		{
			value = VariantUtils.CreateFrom(in InteractionPanel);
			return true;
		}
		if (name == PropertyName.FpsLabel)
		{
			value = VariantUtils.CreateFrom(in FpsLabel);
			return true;
		}
		if (name == PropertyName.CountdownLabel)
		{
			value = VariantUtils.CreateFrom(in CountdownLabel);
			return true;
		}
		if (name == PropertyName.ThrowPowerProgressBar)
		{
			value = VariantUtils.CreateFrom(in ThrowPowerProgressBar);
			return true;
		}
		if (name == PropertyName.PrimaryActionProgressBar)
		{
			value = VariantUtils.CreateFrom(in PrimaryActionProgressBar);
			return true;
		}
		if (name == PropertyName.InteractProgressBar)
		{
			value = VariantUtils.CreateFrom(in InteractProgressBar);
			return true;
		}
		if (name == PropertyName.Vignette)
		{
			value = VariantUtils.CreateFrom(in Vignette);
			return true;
		}
		if (name == PropertyName.DamageVignette)
		{
			value = VariantUtils.CreateFrom(in DamageVignette);
			return true;
		}
		if (name == PropertyName.PlayerHealthBar)
		{
			value = VariantUtils.CreateFrom(in PlayerHealthBar);
			return true;
		}
		if (name == PropertyName.BossHealthBar)
		{
			value = VariantUtils.CreateFrom(in BossHealthBar);
			return true;
		}
		if (name == PropertyName.NetworkProblemIndicator)
		{
			value = VariantUtils.CreateFrom(in NetworkProblemIndicator);
			return true;
		}
		if (name == PropertyName.IsSpeakingIndicator)
		{
			value = VariantUtils.CreateFrom(in IsSpeakingIndicator);
			return true;
		}
		if (name == PropertyName.ModeIcon)
		{
			value = VariantUtils.CreateFrom(in ModeIcon);
			return true;
		}
		if (name == PropertyName.StandardIcon)
		{
			value = VariantUtils.CreateFrom(in StandardIcon);
			return true;
		}
		if (name == PropertyName.CustomIcon)
		{
			value = VariantUtils.CreateFrom(in CustomIcon);
			return true;
		}
		if (name == PropertyName.ChallengeIcon)
		{
			value = VariantUtils.CreateFrom(in ChallengeIcon);
			return true;
		}
		if (name == PropertyName.FadeDuration)
		{
			value = VariantUtils.CreateFrom(in FadeDuration);
			return true;
		}
		if (name == PropertyName.SpectateFadeDuration)
		{
			value = VariantUtils.CreateFrom(in SpectateFadeDuration);
			return true;
		}
		if (name == PropertyName.SpectateFadeDelay)
		{
			value = VariantUtils.CreateFrom(in SpectateFadeDelay);
			return true;
		}
		if (name == PropertyName.NetworkIssueFadeSpeed)
		{
			value = VariantUtils.CreateFrom(in NetworkIssueFadeSpeed);
			return true;
		}
		if (name == PropertyName.NetworkIssueMinAlpha)
		{
			value = VariantUtils.CreateFrom(in NetworkIssueMinAlpha);
			return true;
		}
		if (name == PropertyName._vignetteMaterial)
		{
			value = VariantUtils.CreateFrom(in _vignetteMaterial);
			return true;
		}
		if (name == PropertyName._isSpectating)
		{
			value = VariantUtils.CreateFrom(in _isSpectating);
			return true;
		}
		if (name == PropertyName._isNetworkConnectionProblemIndicatorVisible)
		{
			value = VariantUtils.CreateFrom(in _isNetworkConnectionProblemIndicatorVisible);
			return true;
		}
		if (name == PropertyName._voicePlayerComponent)
		{
			value = VariantUtils.CreateFrom(in _voicePlayerComponent);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Nil, "Mappings", PropertyHint.None, "", PropertyUsageFlags.Group, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.RootLayer, PropertyHint.NodeType, "CanvasLayer", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.RootControl, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Crosshair, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.FadeOverlay, PropertyHint.NodeType, "ColorRect", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.SpectatorRoot, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.SpectatorNameLabel, PropertyHint.NodeType, "Label", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Array, PropertyName.SpectatorButtonPrompts, PropertyHint.TypeString, "24/34:Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.InteractionLabel, PropertyHint.NodeType, "Label", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.InteractionButtonPrompt, PropertyHint.NodeType, "ButtonPromptControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.CatchButtonPromptParent, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.InteractionPanel, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.FpsLabel, PropertyHint.NodeType, "Label", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.CountdownLabel, PropertyHint.NodeType, "Label", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ThrowPowerProgressBar, PropertyHint.NodeType, "TextureProgressBar", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.PrimaryActionProgressBar, PropertyHint.NodeType, "TextureProgressBar", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.InteractProgressBar, PropertyHint.NodeType, "TextureProgressBar", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Vignette, PropertyHint.NodeType, "TextureRect", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.DamageVignette, PropertyHint.NodeType, "TextureRect", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.PlayerHealthBar, PropertyHint.NodeType, "HealthBarUIController", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.BossHealthBar, PropertyHint.NodeType, "HealthBarUIController", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.NetworkProblemIndicator, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.IsSpeakingIndicator, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ModeIcon, PropertyHint.NodeType, "TextureRect", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.StandardIcon, PropertyHint.ResourceType, "Texture2D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.CustomIcon, PropertyHint.ResourceType, "Texture2D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ChallengeIcon, PropertyHint.ResourceType, "Texture2D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Nil, "Settings", PropertyHint.None, "", PropertyUsageFlags.Group, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.FadeDuration, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.SpectateFadeDuration, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.SpectateFadeDelay, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.NetworkIssueFadeSpeed, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.NetworkIssueMinAlpha, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.IsSpectating, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._vignetteMaterial, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName._isSpectating, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName._isNetworkConnectionProblemIndicatorVisible, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._voicePlayerComponent, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.RootLayer, Variant.From(in RootLayer));
		info.AddProperty(PropertyName.RootControl, Variant.From(in RootControl));
		info.AddProperty(PropertyName.Crosshair, Variant.From(in Crosshair));
		info.AddProperty(PropertyName.FadeOverlay, Variant.From(in FadeOverlay));
		info.AddProperty(PropertyName.SpectatorRoot, Variant.From(in SpectatorRoot));
		info.AddProperty(PropertyName.SpectatorNameLabel, Variant.From(in SpectatorNameLabel));
		StringName spectatorButtonPrompts = PropertyName.SpectatorButtonPrompts;
		GodotObject[] spectatorButtonPrompts2 = SpectatorButtonPrompts;
		info.AddProperty(spectatorButtonPrompts, Variant.CreateFrom(spectatorButtonPrompts2));
		info.AddProperty(PropertyName.InteractionLabel, Variant.From(in InteractionLabel));
		info.AddProperty(PropertyName.InteractionButtonPrompt, Variant.From(in InteractionButtonPrompt));
		info.AddProperty(PropertyName.CatchButtonPromptParent, Variant.From(in CatchButtonPromptParent));
		info.AddProperty(PropertyName.InteractionPanel, Variant.From(in InteractionPanel));
		info.AddProperty(PropertyName.FpsLabel, Variant.From(in FpsLabel));
		info.AddProperty(PropertyName.CountdownLabel, Variant.From(in CountdownLabel));
		info.AddProperty(PropertyName.ThrowPowerProgressBar, Variant.From(in ThrowPowerProgressBar));
		info.AddProperty(PropertyName.PrimaryActionProgressBar, Variant.From(in PrimaryActionProgressBar));
		info.AddProperty(PropertyName.InteractProgressBar, Variant.From(in InteractProgressBar));
		info.AddProperty(PropertyName.Vignette, Variant.From(in Vignette));
		info.AddProperty(PropertyName.DamageVignette, Variant.From(in DamageVignette));
		info.AddProperty(PropertyName.PlayerHealthBar, Variant.From(in PlayerHealthBar));
		info.AddProperty(PropertyName.BossHealthBar, Variant.From(in BossHealthBar));
		info.AddProperty(PropertyName.NetworkProblemIndicator, Variant.From(in NetworkProblemIndicator));
		info.AddProperty(PropertyName.IsSpeakingIndicator, Variant.From(in IsSpeakingIndicator));
		info.AddProperty(PropertyName.ModeIcon, Variant.From(in ModeIcon));
		info.AddProperty(PropertyName.StandardIcon, Variant.From(in StandardIcon));
		info.AddProperty(PropertyName.CustomIcon, Variant.From(in CustomIcon));
		info.AddProperty(PropertyName.ChallengeIcon, Variant.From(in ChallengeIcon));
		info.AddProperty(PropertyName.FadeDuration, Variant.From(in FadeDuration));
		info.AddProperty(PropertyName.SpectateFadeDuration, Variant.From(in SpectateFadeDuration));
		info.AddProperty(PropertyName.SpectateFadeDelay, Variant.From(in SpectateFadeDelay));
		info.AddProperty(PropertyName.NetworkIssueFadeSpeed, Variant.From(in NetworkIssueFadeSpeed));
		info.AddProperty(PropertyName.NetworkIssueMinAlpha, Variant.From(in NetworkIssueMinAlpha));
		info.AddProperty(PropertyName._vignetteMaterial, Variant.From(in _vignetteMaterial));
		info.AddProperty(PropertyName._isSpectating, Variant.From(in _isSpectating));
		info.AddProperty(PropertyName._isNetworkConnectionProblemIndicatorVisible, Variant.From(in _isNetworkConnectionProblemIndicatorVisible));
		info.AddProperty(PropertyName._voicePlayerComponent, Variant.From(in _voicePlayerComponent));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.RootLayer, out var value))
		{
			RootLayer = value.As<CanvasLayer>();
		}
		if (info.TryGetProperty(PropertyName.RootControl, out var value2))
		{
			RootControl = value2.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.Crosshair, out var value3))
		{
			Crosshair = value3.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.FadeOverlay, out var value4))
		{
			FadeOverlay = value4.As<ColorRect>();
		}
		if (info.TryGetProperty(PropertyName.SpectatorRoot, out var value5))
		{
			SpectatorRoot = value5.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.SpectatorNameLabel, out var value6))
		{
			SpectatorNameLabel = value6.As<Label>();
		}
		if (info.TryGetProperty(PropertyName.SpectatorButtonPrompts, out var value7))
		{
			SpectatorButtonPrompts = value7.AsGodotObjectArray<Control>();
		}
		if (info.TryGetProperty(PropertyName.InteractionLabel, out var value8))
		{
			InteractionLabel = value8.As<Label>();
		}
		if (info.TryGetProperty(PropertyName.InteractionButtonPrompt, out var value9))
		{
			InteractionButtonPrompt = value9.As<ButtonPromptControl>();
		}
		if (info.TryGetProperty(PropertyName.CatchButtonPromptParent, out var value10))
		{
			CatchButtonPromptParent = value10.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.InteractionPanel, out var value11))
		{
			InteractionPanel = value11.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.FpsLabel, out var value12))
		{
			FpsLabel = value12.As<Label>();
		}
		if (info.TryGetProperty(PropertyName.CountdownLabel, out var value13))
		{
			CountdownLabel = value13.As<Label>();
		}
		if (info.TryGetProperty(PropertyName.ThrowPowerProgressBar, out var value14))
		{
			ThrowPowerProgressBar = value14.As<TextureProgressBar>();
		}
		if (info.TryGetProperty(PropertyName.PrimaryActionProgressBar, out var value15))
		{
			PrimaryActionProgressBar = value15.As<TextureProgressBar>();
		}
		if (info.TryGetProperty(PropertyName.InteractProgressBar, out var value16))
		{
			InteractProgressBar = value16.As<TextureProgressBar>();
		}
		if (info.TryGetProperty(PropertyName.Vignette, out var value17))
		{
			Vignette = value17.As<TextureRect>();
		}
		if (info.TryGetProperty(PropertyName.DamageVignette, out var value18))
		{
			DamageVignette = value18.As<TextureRect>();
		}
		if (info.TryGetProperty(PropertyName.PlayerHealthBar, out var value19))
		{
			PlayerHealthBar = value19.As<HealthBarUIController>();
		}
		if (info.TryGetProperty(PropertyName.BossHealthBar, out var value20))
		{
			BossHealthBar = value20.As<HealthBarUIController>();
		}
		if (info.TryGetProperty(PropertyName.NetworkProblemIndicator, out var value21))
		{
			NetworkProblemIndicator = value21.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.IsSpeakingIndicator, out var value22))
		{
			IsSpeakingIndicator = value22.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.ModeIcon, out var value23))
		{
			ModeIcon = value23.As<TextureRect>();
		}
		if (info.TryGetProperty(PropertyName.StandardIcon, out var value24))
		{
			StandardIcon = value24.As<Texture2D>();
		}
		if (info.TryGetProperty(PropertyName.CustomIcon, out var value25))
		{
			CustomIcon = value25.As<Texture2D>();
		}
		if (info.TryGetProperty(PropertyName.ChallengeIcon, out var value26))
		{
			ChallengeIcon = value26.As<Texture2D>();
		}
		if (info.TryGetProperty(PropertyName.FadeDuration, out var value27))
		{
			FadeDuration = value27.As<double>();
		}
		if (info.TryGetProperty(PropertyName.SpectateFadeDuration, out var value28))
		{
			SpectateFadeDuration = value28.As<double>();
		}
		if (info.TryGetProperty(PropertyName.SpectateFadeDelay, out var value29))
		{
			SpectateFadeDelay = value29.As<double>();
		}
		if (info.TryGetProperty(PropertyName.NetworkIssueFadeSpeed, out var value30))
		{
			NetworkIssueFadeSpeed = value30.As<double>();
		}
		if (info.TryGetProperty(PropertyName.NetworkIssueMinAlpha, out var value31))
		{
			NetworkIssueMinAlpha = value31.As<float>();
		}
		if (info.TryGetProperty(PropertyName._vignetteMaterial, out var value32))
		{
			_vignetteMaterial = value32.As<ShaderMaterial>();
		}
		if (info.TryGetProperty(PropertyName._isSpectating, out var value33))
		{
			_isSpectating = value33.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._isNetworkConnectionProblemIndicatorVisible, out var value34))
		{
			_isNetworkConnectionProblemIndicatorVisible = value34.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._voicePlayerComponent, out var value35))
		{
			_voicePlayerComponent = value35.As<NetworkVoicePlayerComponent>();
		}
	}
}
