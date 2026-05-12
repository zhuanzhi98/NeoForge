using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[ScriptPath("res://scripts/ui/hud/PlayerEmoteUIController.cs")]
public class PlayerEmoteUIController : Control, ILifecycleHandler
{
	public new class MethodName : Control.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public new static readonly StringName _Input = "_Input";

		public static readonly StringName OnUpdate = "OnUpdate";

		public static readonly StringName SetLastHoveredButton = "SetLastHoveredButton";

		public static readonly StringName HideEmoteView = "HideEmoteView";

		public static readonly StringName GetEmoteButtonAtMousePosition = "GetEmoteButtonAtMousePosition";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Control.PropertyName
	{
		public static readonly StringName EmoteButtons = "EmoteButtons";

		public static readonly StringName MaxDistance = "MaxDistance";

		public static readonly StringName MinDistance = "MinDistance";

		public static readonly StringName _isActive = "_isActive";

		public static readonly StringName _lastHoveredButton = "_lastHoveredButton";
	}

	public new class SignalName : Control.SignalName
	{
	}

	public static PlayerEmoteUIController Instance;

	[Export(PropertyHint.None, "")]
	public EmoteButton[] EmoteButtons;

	[Export(PropertyHint.None, "")]
	public float MaxDistance;

	[Export(PropertyHint.None, "")]
	public float MinDistance;

	private readonly TaskQueue _tasks = new TaskQueue();

	private bool _isActive;

	private EmoteButton _lastHoveredButton;

	public void OnReady()
	{
		Instance = this;
	}

	public override void _Input(InputEvent @event)
	{
		base._Input(@event);
		if (@event is InputEventMouseButton && _isActive)
		{
			HideEmoteView();
		}
	}

	public void OnUpdate(double delta)
	{
		if (Input.IsActionJustPressed(InputActions.Emote) && !InputManager.IsCursorVisible && Player.LocalPlayer.IsValid() && !Player.LocalPlayer.PlayerUnconsciousComponent.IsUnconscious)
		{
			_isActive = true;
			SetLastHoveredButton(null);
			_tasks.Clear();
			base.Visible = true;
			_tasks.Add(CommonTasks.FadeIn(this, 0.25));
			InputManager.Instance.RequestShowCursor(this);
		}
		if (Input.IsActionJustPressed(InputActions.UiAccept) && _isActive)
		{
			HideEmoteView();
		}
		if (Input.IsActionJustReleased(InputActions.Emote) && _isActive)
		{
			HideEmoteView();
		}
		if (_isActive)
		{
			SetLastHoveredButton(GetEmoteButtonAtMousePosition());
		}
	}

	private void SetLastHoveredButton(EmoteButton button)
	{
		if (_lastHoveredButton != button)
		{
			if (_lastHoveredButton.IsValid())
			{
				_lastHoveredButton.SetHovered(hovered: false);
			}
			_lastHoveredButton = button;
			if (_lastHoveredButton.IsValid())
			{
				_lastHoveredButton.SetHovered(hovered: true);
			}
		}
	}

	public void HideEmoteView()
	{
		_isActive = false;
		bool flag = false;
		if (_lastHoveredButton.IsValid())
		{
			_lastHoveredButton.TriggerPressed();
			flag = true;
		}
		if (!flag && Player.LocalPlayer.IsValid() && Player.LocalPlayer.PlayerEmoteComponent.IsValid())
		{
			Player.LocalPlayer.PlayerEmoteComponent.PlayEmote(AnimationStateEmoteType.None);
		}
		_tasks.Clear();
		_tasks.Add(CommonTasks.FadeOut(this, 0.25));
		_tasks.Add(CommonTasks.Execute(delegate
		{
			base.Visible = false;
		}));
		InputManager.Instance.ReleaseShowCursor(this);
		SetLastHoveredButton(null);
	}

	public EmoteButton GetEmoteButtonAtMousePosition()
	{
		Vector2 localMousePosition = GetLocalMousePosition();
		Vector2 vector = base.Size / 2f;
		Vector2 vector2 = localMousePosition - vector;
		if (InputManager.LastInputType == InputType.Gamepad)
		{
			vector2 = Input.GetVector(InputActions.MoveLeft, InputActions.MoveRight, InputActions.MoveForward, InputActions.MoveBackward);
			if (vector2.Length() < 0.5f)
			{
				return null;
			}
		}
		else if (vector2.Length() > MaxDistance || vector2.Length() < MinDistance)
		{
			return null;
		}
		int value = (int)((Mathf.RadToDeg(Mathf.Atan2(vector2.Y, vector2.X)) + 112.5f + 360f) % 360f / 45f);
		value = Mathf.Clamp(value, 0, EmoteButtons.Length - 1);
		return EmoteButtons[value];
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
			new MethodInfo(MethodName.OnReady, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Input, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "event", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(MethodName.OnUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SetLastHoveredButton, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "button", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false)
			}, null),
			new MethodInfo(MethodName.HideEmoteView, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetEmoteButtonAtMousePosition, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal, null, null),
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
		if (method == MethodName._Input && args.Count == 1)
		{
			_Input(VariantUtils.ConvertTo<InputEvent>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnUpdate && args.Count == 1)
		{
			OnUpdate(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetLastHoveredButton && args.Count == 1)
		{
			SetLastHoveredButton(VariantUtils.ConvertTo<EmoteButton>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.HideEmoteView && args.Count == 0)
		{
			HideEmoteView();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GetEmoteButtonAtMousePosition && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<EmoteButton>(GetEmoteButtonAtMousePosition());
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
		if (method == MethodName._Input)
		{
			return true;
		}
		if (method == MethodName.OnUpdate)
		{
			return true;
		}
		if (method == MethodName.SetLastHoveredButton)
		{
			return true;
		}
		if (method == MethodName.HideEmoteView)
		{
			return true;
		}
		if (method == MethodName.GetEmoteButtonAtMousePosition)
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
		if (name == PropertyName.EmoteButtons)
		{
			EmoteButtons = VariantUtils.ConvertToSystemArrayOfGodotObject<EmoteButton>(in value);
			return true;
		}
		if (name == PropertyName.MaxDistance)
		{
			MaxDistance = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.MinDistance)
		{
			MinDistance = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._isActive)
		{
			_isActive = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._lastHoveredButton)
		{
			_lastHoveredButton = VariantUtils.ConvertTo<EmoteButton>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.EmoteButtons)
		{
			GodotObject[] emoteButtons = EmoteButtons;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(emoteButtons);
			return true;
		}
		if (name == PropertyName.MaxDistance)
		{
			value = VariantUtils.CreateFrom(in MaxDistance);
			return true;
		}
		if (name == PropertyName.MinDistance)
		{
			value = VariantUtils.CreateFrom(in MinDistance);
			return true;
		}
		if (name == PropertyName._isActive)
		{
			value = VariantUtils.CreateFrom(in _isActive);
			return true;
		}
		if (name == PropertyName._lastHoveredButton)
		{
			value = VariantUtils.CreateFrom(in _lastHoveredButton);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Array, PropertyName.EmoteButtons, PropertyHint.TypeString, "24/34:EmoteButton", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.MaxDistance, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.MinDistance, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName._isActive, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._lastHoveredButton, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		StringName emoteButtons = PropertyName.EmoteButtons;
		GodotObject[] emoteButtons2 = EmoteButtons;
		info.AddProperty(emoteButtons, Variant.CreateFrom(emoteButtons2));
		info.AddProperty(PropertyName.MaxDistance, Variant.From(in MaxDistance));
		info.AddProperty(PropertyName.MinDistance, Variant.From(in MinDistance));
		info.AddProperty(PropertyName._isActive, Variant.From(in _isActive));
		info.AddProperty(PropertyName._lastHoveredButton, Variant.From(in _lastHoveredButton));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.EmoteButtons, out var value))
		{
			EmoteButtons = value.AsGodotObjectArray<EmoteButton>();
		}
		if (info.TryGetProperty(PropertyName.MaxDistance, out var value2))
		{
			MaxDistance = value2.As<float>();
		}
		if (info.TryGetProperty(PropertyName.MinDistance, out var value3))
		{
			MinDistance = value3.As<float>();
		}
		if (info.TryGetProperty(PropertyName._isActive, out var value4))
		{
			_isActive = value4.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._lastHoveredButton, out var value5))
		{
			_lastHoveredButton = value5.As<EmoteButton>();
		}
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
