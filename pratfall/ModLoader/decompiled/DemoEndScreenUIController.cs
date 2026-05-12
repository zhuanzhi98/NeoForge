using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Steamworks;

[GlobalClass]
[ScriptPath("res://scripts/ui/hud/DemoEndScreenUIController.cs")]
public class DemoEndScreenUIController : UIViewControllerBase, ILifecycleHandler
{
	public new class MethodName : UIViewControllerBase.MethodName
	{
		public new static readonly StringName _EnterTree = "_EnterTree";

		public new static readonly StringName OnUIUpdate = "OnUIUpdate";

		public new static readonly StringName Show = "Show";

		public static readonly StringName OnPostLevelLoad = "OnPostLevelLoad";

		public new static readonly StringName Hide = "Hide";

		public static readonly StringName ShowDemoEndScreen = "ShowDemoEndScreen";

		public static readonly StringName OnContinueButtonClicked = "OnContinueButtonClicked";

		public static readonly StringName OnWishlistButtonClicked = "OnWishlistButtonClicked";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : UIViewControllerBase.PropertyName
	{
		public static readonly StringName VideoPlayer = "VideoPlayer";

		public static readonly StringName FullVideoPath = "FullVideoPath";

		public static readonly StringName SmallVideoPath = "SmallVideoPath";

		public static readonly StringName ContinueButton = "ContinueButton";
	}

	public new class SignalName : UIViewControllerBase.SignalName
	{
	}

	public static DemoEndScreenUIController Instance;

	[Export(PropertyHint.None, "")]
	public VideoStreamPlayer VideoPlayer;

	[Export(PropertyHint.None, "")]
	public string FullVideoPath;

	[Export(PropertyHint.None, "")]
	public string SmallVideoPath;

	[Export(PropertyHint.None, "")]
	public Button ContinueButton;

	private Action _onComplete;

	public override void _EnterTree()
	{
		base._EnterTree();
		Instance = this;
		if (VideoPlayer.Stream == null)
		{
			VideoStreamTheora videoStreamTheora = new VideoStreamTheora();
			videoStreamTheora.File = ((!Game.Platform.IsHandheld()) ? FullVideoPath : SmallVideoPath);
			VideoPlayer.Stream = videoStreamTheora;
		}
	}

	public override void OnUIUpdate(double delta)
	{
		base.OnUIUpdate(delta);
		if (Input.IsActionJustPressed(InputActions.UiCancel))
		{
			WaitFrameJob.Create(delegate
			{
				GetViewport().SetInputAsHandled();
				OnContinueButtonClicked();
			}, 1uL);
		}
	}

	public void ShowWithCompletion(Action onComplete)
	{
		_onComplete = onComplete;
		Show();
		ContinueButton.Disabled = true;
		WaitJob.Create(delegate
		{
			if (ContinueButton.IsValid())
			{
				ContinueButton.Disabled = false;
			}
		}, 1.0);
	}

	public override void Show()
	{
		if (!IsVisible())
		{
			WaitFrameJob.Create(delegate
			{
				VideoPlayer.CustomMinimumSize = new Vector2(0f, VideoPlayer.Size.X * 0.5625f);
			}, 1uL);
			if (LevelManager.Instance.IsValid())
			{
				LevelManager instance = LevelManager.Instance;
				instance.OnPostLevelLoad = (Action)Delegate.Combine(instance.OnPostLevelLoad, new Action(OnPostLevelLoad));
			}
			VideoPlayer.Play();
			int gameMode = -1;
			if (GameModeManager.Instance.IsValid())
			{
				gameMode = GameModeManager.Instance.GetCurrentModeIndex();
			}
			Analytics.Track("DemoOver", new AnalyticsGenericGameplay(GameController.Instance.SessionId_Gameplay, GameController.Instance.SessionId_Run, gameMode));
			InputManager.Instance.RequestShowCursor(this);
			if (PlayerManager.Instance.IsValid())
			{
				foreach (Player item in PlayerManager.Instance.GetAllPlayer())
				{
					item.NetworkVoicePlayerComponent.Spatial3DEnabled = false;
				}
			}
		}
		base.Show();
	}

	private void OnPostLevelLoad()
	{
		Hide();
	}

	public override void Hide()
	{
		if (IsVisible())
		{
			if (LevelManager.Instance.IsValid())
			{
				LevelManager instance = LevelManager.Instance;
				instance.OnPostLevelLoad = (Action)Delegate.Remove(instance.OnPostLevelLoad, new Action(OnPostLevelLoad));
			}
			_onComplete = null;
			VideoPlayer.Stop();
			InputManager.Instance.ReleaseShowCursor(this);
			if (PlayerManager.Instance.IsValid())
			{
				foreach (Player item in PlayerManager.Instance.GetAllPlayer())
				{
					item.NetworkVoicePlayerComponent.Spatial3DEnabled = true;
					item.NetworkVoicePlayerComponent.SetAudioPosition(Vector3.Zero, local: true, Basis.Identity);
				}
			}
		}
		base.Hide();
	}

	[DebugAction("Demo")]
	public void ShowDemoEndScreen()
	{
		if (Instance.IsValid())
		{
			Instance.Show();
		}
	}

	private void OnContinueButtonClicked()
	{
		Action onComplete = _onComplete;
		Hide();
		onComplete?.Invoke();
	}

	private void OnWishlistButtonClicked()
	{
		if (SteamClient.IsValid)
		{
			SteamFriends.OpenStoreOverlay(new AppId
			{
				Value = Game.Config.Steam.AppId
			});
		}
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(9)
		{
			new MethodInfo(MethodName._EnterTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnUIUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.Show, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnPostLevelLoad, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.Hide, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ShowDemoEndScreen, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnContinueButtonClicked, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnWishlistButtonClicked, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Notification, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "what", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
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
		if (method == MethodName.OnUIUpdate && args.Count == 1)
		{
			OnUIUpdate(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.Show && args.Count == 0)
		{
			Show();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnPostLevelLoad && args.Count == 0)
		{
			OnPostLevelLoad();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.Hide && args.Count == 0)
		{
			Hide();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ShowDemoEndScreen && args.Count == 0)
		{
			ShowDemoEndScreen();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnContinueButtonClicked && args.Count == 0)
		{
			OnContinueButtonClicked();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnWishlistButtonClicked && args.Count == 0)
		{
			OnWishlistButtonClicked();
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
		if (method == MethodName._EnterTree)
		{
			return true;
		}
		if (method == MethodName.OnUIUpdate)
		{
			return true;
		}
		if (method == MethodName.Show)
		{
			return true;
		}
		if (method == MethodName.OnPostLevelLoad)
		{
			return true;
		}
		if (method == MethodName.Hide)
		{
			return true;
		}
		if (method == MethodName.ShowDemoEndScreen)
		{
			return true;
		}
		if (method == MethodName.OnContinueButtonClicked)
		{
			return true;
		}
		if (method == MethodName.OnWishlistButtonClicked)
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
		if (name == PropertyName.VideoPlayer)
		{
			VideoPlayer = VariantUtils.ConvertTo<VideoStreamPlayer>(in value);
			return true;
		}
		if (name == PropertyName.FullVideoPath)
		{
			FullVideoPath = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == PropertyName.SmallVideoPath)
		{
			SmallVideoPath = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == PropertyName.ContinueButton)
		{
			ContinueButton = VariantUtils.ConvertTo<Button>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.VideoPlayer)
		{
			value = VariantUtils.CreateFrom(in VideoPlayer);
			return true;
		}
		if (name == PropertyName.FullVideoPath)
		{
			value = VariantUtils.CreateFrom(in FullVideoPath);
			return true;
		}
		if (name == PropertyName.SmallVideoPath)
		{
			value = VariantUtils.CreateFrom(in SmallVideoPath);
			return true;
		}
		if (name == PropertyName.ContinueButton)
		{
			value = VariantUtils.CreateFrom(in ContinueButton);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.VideoPlayer, PropertyHint.NodeType, "VideoStreamPlayer", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.String, PropertyName.FullVideoPath, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.String, PropertyName.SmallVideoPath, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ContinueButton, PropertyHint.NodeType, "Button", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.VideoPlayer, Variant.From(in VideoPlayer));
		info.AddProperty(PropertyName.FullVideoPath, Variant.From(in FullVideoPath));
		info.AddProperty(PropertyName.SmallVideoPath, Variant.From(in SmallVideoPath));
		info.AddProperty(PropertyName.ContinueButton, Variant.From(in ContinueButton));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.VideoPlayer, out var value))
		{
			VideoPlayer = value.As<VideoStreamPlayer>();
		}
		if (info.TryGetProperty(PropertyName.FullVideoPath, out var value2))
		{
			FullVideoPath = value2.As<string>();
		}
		if (info.TryGetProperty(PropertyName.SmallVideoPath, out var value3))
		{
			SmallVideoPath = value3.As<string>();
		}
		if (info.TryGetProperty(PropertyName.ContinueButton, out var value4))
		{
			ContinueButton = value4.As<Button>();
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
