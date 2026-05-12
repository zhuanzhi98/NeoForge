using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/ui/voice_control/PlayerVoiceUiController.cs")]
public class PlayerVoiceUiController : MarginContainer
{
	public new class MethodName : MarginContainer.MethodName
	{
		public new static readonly StringName _Ready = "_Ready";

		public new static readonly StringName _Process = "_Process";

		public static readonly StringName OnVolumeSliderChanged = "OnVolumeSliderChanged";

		public static readonly StringName OnMuteButtonPressed = "OnMuteButtonPressed";

		public static readonly StringName OnKickButtonPressed = "OnKickButtonPressed";

		public static readonly StringName UpdatePingLabel = "UpdatePingLabel";

		public static readonly StringName UpdatePlayerName = "UpdatePlayerName";

		public static readonly StringName UpdateUI = "UpdateUI";

		public static readonly StringName UpdateIsSpeakingIndicator = "UpdateIsSpeakingIndicator";
	}

	public new class PropertyName : MarginContainer.PropertyName
	{
		public static readonly StringName IsLocalPlayer = "IsLocalPlayer";

		public static readonly StringName PlayerComponent = "PlayerComponent";

		public static readonly StringName NameLabel = "NameLabel";

		public static readonly StringName VolumeSlider = "VolumeSlider";

		public static readonly StringName VolumeSliderPlaceholder = "VolumeSliderPlaceholder";

		public static readonly StringName MuteButton = "MuteButton";

		public static readonly StringName KickButton = "KickButton";

		public static readonly StringName KickButtonSpacer = "KickButtonSpacer";

		public static readonly StringName IsSpeakingIndicator = "IsSpeakingIndicator";

		public static readonly StringName PingLabel = "PingLabel";

		public static readonly StringName MuteStateIcon = "MuteStateIcon";

		public static readonly StringName UnmuteStateIcon = "UnmuteStateIcon";

		public static readonly StringName ShowKickButton = "ShowKickButton";

		public static readonly StringName _isMuted = "_isMuted";

		public static readonly StringName _hasPlayerName = "_hasPlayerName";

		public static readonly StringName _lastPing = "_lastPing";
	}

	public new class SignalName : MarginContainer.SignalName
	{
	}

	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public Label NameLabel;

	[Export(PropertyHint.None, "")]
	public Slider VolumeSlider;

	[Export(PropertyHint.None, "")]
	public Control VolumeSliderPlaceholder;

	[Export(PropertyHint.None, "")]
	public Button MuteButton;

	[Export(PropertyHint.None, "")]
	public Button KickButton;

	[Export(PropertyHint.None, "")]
	public Control KickButtonSpacer;

	[Export(PropertyHint.None, "")]
	public Control IsSpeakingIndicator;

	[Export(PropertyHint.None, "")]
	public Label PingLabel;

	[Export(PropertyHint.None, "")]
	public Texture2D MuteStateIcon;

	[Export(PropertyHint.None, "")]
	public Texture2D UnmuteStateIcon;

	[Export(PropertyHint.None, "")]
	public bool ShowKickButton = true;

	private bool _isMuted;

	private bool _hasPlayerName;

	private double _lastPing = -1.0;

	public INetworkLobbyMember LobbyMember { get; private set; }

	public bool IsLocalPlayer { get; private set; }

	public NetworkVoicePlayerComponent PlayerComponent { get; private set; }

	public override void _Ready()
	{
		base._Ready();
		VolumeSlider.Step = 0.10000000149011612;
		VolumeSlider.MinValue = 0.0;
		VolumeSlider.MaxValue = 2.0;
		if (IsSpeakingIndicator.IsValid())
		{
			IsSpeakingIndicator.Modulate = Colors.Transparent;
		}
		if (KickButton.IsValid())
		{
			KickButton.Visible = false;
			KickButtonSpacer.Visible = false;
		}
	}

	public override void _Process(double delta)
	{
		base._Process(delta);
		if (InputManager.IsCursorVisible)
		{
			UpdateIsSpeakingIndicator();
			UpdatePingLabel();
			if (!_hasPlayerName && NameLabel.IsValid())
			{
				UpdatePlayerName();
			}
		}
	}

	public void SetVoiceComponent(NetworkVoicePlayerComponent playerComponent, INetworkLobbyMember lobbyMember)
	{
		LobbyMember = lobbyMember;
		IsLocalPlayer = lobbyMember.IsLocal;
		PlayerComponent = playerComponent;
		if (PlayerComponent.IsValid())
		{
			if (ShowKickButton && KickButton.IsValid())
			{
				bool visible = Network.LobbyManager.IsLobbyOwner && !IsLocalPlayer;
				KickButton.Visible = visible;
				KickButtonSpacer.Visible = visible;
			}
			UpdatePlayerName();
			if (lobbyMember.IsLocal)
			{
				VolumeSlider.SetVisible(visible: false);
				VolumeSliderPlaceholder.SetVisible(visible: true);
			}
			else
			{
				VolumeSlider.SetVisible(visible: true);
				VolumeSliderPlaceholder.SetVisible(visible: false);
				float voiceGain = PlayerComponent.GetVoiceGain();
				VolumeSlider.Value = Mathf.Pow(voiceGain / PlayerComponent.InitialVoiceGain, 0.4f);
			}
			UpdateUI();
		}
	}

	private void OnVolumeSliderChanged(double value)
	{
		if (PlayerComponent.IsValid())
		{
			float normalizedVoiceGain = (float)value;
			PlayerComponent.SetNormalizedVoiceGain(normalizedVoiceGain);
		}
	}

	private void OnMuteButtonPressed()
	{
		if (PlayerComponent.IsValid())
		{
			_isMuted = !_isMuted;
			if (IsLocalPlayer)
			{
				Network.VoiceManager.Mute(_isMuted);
			}
			PlayerComponent.SetEnabled(!_isMuted);
			UpdateUI();
		}
	}

	private void OnKickButtonPressed()
	{
		if (!PlayerComponent.IsValid())
		{
			return;
		}
		DialogUIShowOptions options = new DialogUIShowOptions
		{
			Title = string.Format(Localization.KickPlayerTitleText, NameLabel.Text),
			Message = string.Empty,
			OkButtonText = Localization.DialogYesText,
			CancelButtonText = Localization.DialogNoText,
			HideCancelButton = false
		};
		DialogUIViewController.Instance.Show(options, delegate(bool result)
		{
			if (result)
			{
				byte ownerIndex = PlayerComponent.GetOwnerIndex();
				INetworkLobbyMember memberByIndex = Network.LobbyManager.GetMemberByIndex(ownerIndex);
				if (memberByIndex != null)
				{
					Network.ConnectionManager.KickPlayer(memberByIndex);
				}
			}
		});
	}

	private void UpdatePingLabel()
	{
		if (!PingLabel.IsValid() || !PingLabel.Visible || !Network.IsReady || Network.IsShuttingDown || LobbyMember == null || LobbyMember.IsLocal || LobbyMember.Status != NetworkConnectionStatus.Connected)
		{
			return;
		}
		double ping = LobbyMember.Ping;
		if (!(Math.Abs(ping - _lastPing) < 1.0))
		{
			_lastPing = ping;
			PingLabel.Text = $"{ping:F0}ms";
			if (_lastPing < 100.0)
			{
				PingLabel.Modulate = Colors.Green;
			}
			else if (_lastPing < 200.0)
			{
				PingLabel.Modulate = Colors.Orange;
			}
			else
			{
				PingLabel.Modulate = Colors.Red;
			}
		}
	}

	private void UpdatePlayerName()
	{
		if (!PlayerComponent.IsValid())
		{
			_hasPlayerName = false;
			return;
		}
		byte ownerIndex = PlayerComponent.GetOwnerIndex();
		Player player = PlayerManager.Instance.GetPlayer(ownerIndex);
		if (player.IsValid())
		{
			_hasPlayerName = true;
			NameLabel.Text = player.GetPlayerName();
		}
		else
		{
			_hasPlayerName = false;
			NameLabel.Text = string.Empty;
		}
	}

	private void UpdateUI()
	{
		if (PlayerComponent.IsValid())
		{
			if (PlayerComponent.IsEnabled())
			{
				MuteButton.Icon = UnmuteStateIcon;
				VolumeSlider.SetEditable(editable: true);
			}
			else
			{
				MuteButton.Icon = MuteStateIcon;
				VolumeSlider.SetEditable(editable: false);
			}
		}
	}

	private void UpdateIsSpeakingIndicator()
	{
		if (PlayerComponent.IsValid() && IsSpeakingIndicator.IsValid())
		{
			IsSpeakingIndicator.Modulate = (PlayerComponent.HasVoiceData ? Colors.White : Colors.Transparent);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(9)
		{
			new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Process, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.OnVolumeSliderChanged, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "value", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.OnMuteButtonPressed, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnKickButtonPressed, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.UpdatePingLabel, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.UpdatePlayerName, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.UpdateUI, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.UpdateIsSpeakingIndicator, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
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
		if (method == MethodName._Process && args.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnVolumeSliderChanged && args.Count == 1)
		{
			OnVolumeSliderChanged(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnMuteButtonPressed && args.Count == 0)
		{
			OnMuteButtonPressed();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnKickButtonPressed && args.Count == 0)
		{
			OnKickButtonPressed();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UpdatePingLabel && args.Count == 0)
		{
			UpdatePingLabel();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UpdatePlayerName && args.Count == 0)
		{
			UpdatePlayerName();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UpdateUI && args.Count == 0)
		{
			UpdateUI();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UpdateIsSpeakingIndicator && args.Count == 0)
		{
			UpdateIsSpeakingIndicator();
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
		if (method == MethodName._Process)
		{
			return true;
		}
		if (method == MethodName.OnVolumeSliderChanged)
		{
			return true;
		}
		if (method == MethodName.OnMuteButtonPressed)
		{
			return true;
		}
		if (method == MethodName.OnKickButtonPressed)
		{
			return true;
		}
		if (method == MethodName.UpdatePingLabel)
		{
			return true;
		}
		if (method == MethodName.UpdatePlayerName)
		{
			return true;
		}
		if (method == MethodName.UpdateUI)
		{
			return true;
		}
		if (method == MethodName.UpdateIsSpeakingIndicator)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.IsLocalPlayer)
		{
			IsLocalPlayer = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.PlayerComponent)
		{
			PlayerComponent = VariantUtils.ConvertTo<NetworkVoicePlayerComponent>(in value);
			return true;
		}
		if (name == PropertyName.NameLabel)
		{
			NameLabel = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == PropertyName.VolumeSlider)
		{
			VolumeSlider = VariantUtils.ConvertTo<Slider>(in value);
			return true;
		}
		if (name == PropertyName.VolumeSliderPlaceholder)
		{
			VolumeSliderPlaceholder = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.MuteButton)
		{
			MuteButton = VariantUtils.ConvertTo<Button>(in value);
			return true;
		}
		if (name == PropertyName.KickButton)
		{
			KickButton = VariantUtils.ConvertTo<Button>(in value);
			return true;
		}
		if (name == PropertyName.KickButtonSpacer)
		{
			KickButtonSpacer = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.IsSpeakingIndicator)
		{
			IsSpeakingIndicator = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.PingLabel)
		{
			PingLabel = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == PropertyName.MuteStateIcon)
		{
			MuteStateIcon = VariantUtils.ConvertTo<Texture2D>(in value);
			return true;
		}
		if (name == PropertyName.UnmuteStateIcon)
		{
			UnmuteStateIcon = VariantUtils.ConvertTo<Texture2D>(in value);
			return true;
		}
		if (name == PropertyName.ShowKickButton)
		{
			ShowKickButton = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._isMuted)
		{
			_isMuted = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._hasPlayerName)
		{
			_hasPlayerName = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._lastPing)
		{
			_lastPing = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.IsLocalPlayer)
		{
			value = VariantUtils.CreateFrom<bool>(IsLocalPlayer);
			return true;
		}
		if (name == PropertyName.PlayerComponent)
		{
			value = VariantUtils.CreateFrom<NetworkVoicePlayerComponent>(PlayerComponent);
			return true;
		}
		if (name == PropertyName.NameLabel)
		{
			value = VariantUtils.CreateFrom(in NameLabel);
			return true;
		}
		if (name == PropertyName.VolumeSlider)
		{
			value = VariantUtils.CreateFrom(in VolumeSlider);
			return true;
		}
		if (name == PropertyName.VolumeSliderPlaceholder)
		{
			value = VariantUtils.CreateFrom(in VolumeSliderPlaceholder);
			return true;
		}
		if (name == PropertyName.MuteButton)
		{
			value = VariantUtils.CreateFrom(in MuteButton);
			return true;
		}
		if (name == PropertyName.KickButton)
		{
			value = VariantUtils.CreateFrom(in KickButton);
			return true;
		}
		if (name == PropertyName.KickButtonSpacer)
		{
			value = VariantUtils.CreateFrom(in KickButtonSpacer);
			return true;
		}
		if (name == PropertyName.IsSpeakingIndicator)
		{
			value = VariantUtils.CreateFrom(in IsSpeakingIndicator);
			return true;
		}
		if (name == PropertyName.PingLabel)
		{
			value = VariantUtils.CreateFrom(in PingLabel);
			return true;
		}
		if (name == PropertyName.MuteStateIcon)
		{
			value = VariantUtils.CreateFrom(in MuteStateIcon);
			return true;
		}
		if (name == PropertyName.UnmuteStateIcon)
		{
			value = VariantUtils.CreateFrom(in UnmuteStateIcon);
			return true;
		}
		if (name == PropertyName.ShowKickButton)
		{
			value = VariantUtils.CreateFrom(in ShowKickButton);
			return true;
		}
		if (name == PropertyName._isMuted)
		{
			value = VariantUtils.CreateFrom(in _isMuted);
			return true;
		}
		if (name == PropertyName._hasPlayerName)
		{
			value = VariantUtils.CreateFrom(in _hasPlayerName);
			return true;
		}
		if (name == PropertyName._lastPing)
		{
			value = VariantUtils.CreateFrom(in _lastPing);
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
			new PropertyInfo(Variant.Type.Object, PropertyName.NameLabel, PropertyHint.NodeType, "Label", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.VolumeSlider, PropertyHint.NodeType, "Slider", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.VolumeSliderPlaceholder, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.MuteButton, PropertyHint.NodeType, "Button", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.KickButton, PropertyHint.NodeType, "Button", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.KickButtonSpacer, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.IsSpeakingIndicator, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.PingLabel, PropertyHint.NodeType, "Label", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.MuteStateIcon, PropertyHint.ResourceType, "Texture2D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.UnmuteStateIcon, PropertyHint.ResourceType, "Texture2D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.ShowKickButton, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.IsLocalPlayer, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName.PlayerComponent, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName._isMuted, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName._hasPlayerName, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._lastPing, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.IsLocalPlayer, Variant.From<bool>(IsLocalPlayer));
		info.AddProperty(PropertyName.PlayerComponent, Variant.From<NetworkVoicePlayerComponent>(PlayerComponent));
		info.AddProperty(PropertyName.NameLabel, Variant.From(in NameLabel));
		info.AddProperty(PropertyName.VolumeSlider, Variant.From(in VolumeSlider));
		info.AddProperty(PropertyName.VolumeSliderPlaceholder, Variant.From(in VolumeSliderPlaceholder));
		info.AddProperty(PropertyName.MuteButton, Variant.From(in MuteButton));
		info.AddProperty(PropertyName.KickButton, Variant.From(in KickButton));
		info.AddProperty(PropertyName.KickButtonSpacer, Variant.From(in KickButtonSpacer));
		info.AddProperty(PropertyName.IsSpeakingIndicator, Variant.From(in IsSpeakingIndicator));
		info.AddProperty(PropertyName.PingLabel, Variant.From(in PingLabel));
		info.AddProperty(PropertyName.MuteStateIcon, Variant.From(in MuteStateIcon));
		info.AddProperty(PropertyName.UnmuteStateIcon, Variant.From(in UnmuteStateIcon));
		info.AddProperty(PropertyName.ShowKickButton, Variant.From(in ShowKickButton));
		info.AddProperty(PropertyName._isMuted, Variant.From(in _isMuted));
		info.AddProperty(PropertyName._hasPlayerName, Variant.From(in _hasPlayerName));
		info.AddProperty(PropertyName._lastPing, Variant.From(in _lastPing));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.IsLocalPlayer, out var value))
		{
			IsLocalPlayer = value.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.PlayerComponent, out var value2))
		{
			PlayerComponent = value2.As<NetworkVoicePlayerComponent>();
		}
		if (info.TryGetProperty(PropertyName.NameLabel, out var value3))
		{
			NameLabel = value3.As<Label>();
		}
		if (info.TryGetProperty(PropertyName.VolumeSlider, out var value4))
		{
			VolumeSlider = value4.As<Slider>();
		}
		if (info.TryGetProperty(PropertyName.VolumeSliderPlaceholder, out var value5))
		{
			VolumeSliderPlaceholder = value5.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.MuteButton, out var value6))
		{
			MuteButton = value6.As<Button>();
		}
		if (info.TryGetProperty(PropertyName.KickButton, out var value7))
		{
			KickButton = value7.As<Button>();
		}
		if (info.TryGetProperty(PropertyName.KickButtonSpacer, out var value8))
		{
			KickButtonSpacer = value8.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.IsSpeakingIndicator, out var value9))
		{
			IsSpeakingIndicator = value9.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.PingLabel, out var value10))
		{
			PingLabel = value10.As<Label>();
		}
		if (info.TryGetProperty(PropertyName.MuteStateIcon, out var value11))
		{
			MuteStateIcon = value11.As<Texture2D>();
		}
		if (info.TryGetProperty(PropertyName.UnmuteStateIcon, out var value12))
		{
			UnmuteStateIcon = value12.As<Texture2D>();
		}
		if (info.TryGetProperty(PropertyName.ShowKickButton, out var value13))
		{
			ShowKickButton = value13.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._isMuted, out var value14))
		{
			_isMuted = value14.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._hasPlayerName, out var value15))
		{
			_hasPlayerName = value15.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._lastPing, out var value16))
		{
			_lastPing = value16.As<double>();
		}
	}
}
