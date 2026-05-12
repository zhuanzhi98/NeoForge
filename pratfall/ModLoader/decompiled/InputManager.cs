using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://addons/tdd_shared_code/input/InputManager.cs")]
public class InputManager : Node
{
	public new class MethodName : Node.MethodName
	{
		public new static readonly StringName _EnterTree = "_EnterTree";

		public new static readonly StringName _Ready = "_Ready";

		public new static readonly StringName _ExitTree = "_ExitTree";

		public static readonly StringName InputOnJoyConnectionChanged = "InputOnJoyConnectionChanged";

		public new static readonly StringName _PhysicsProcess = "_PhysicsProcess";

		public new static readonly StringName _Input = "_Input";

		public static readonly StringName SetLastInputSource = "SetLastInputSource";

		public static readonly StringName SetLastInputSourceToGamepad = "SetLastInputSourceToGamepad";

		public static readonly StringName SetDeviceId = "SetDeviceId";

		public static readonly StringName GetGamepadType = "GetGamepadType";

		public static readonly StringName CheckIfCursorShowRequestsAreValid = "CheckIfCursorShowRequestsAreValid";

		public static readonly StringName UpdateCursorMode = "UpdateCursorMode";

		public static readonly StringName IsInputSourceKeyboardOrMouse = "IsInputSourceKeyboardOrMouse";

		public static readonly StringName IsInputSourceGamepad = "IsInputSourceGamepad";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName JoypadDeadzone = "JoypadDeadzone";

		public static readonly StringName OverrideProcessMode = "OverrideProcessMode";
	}

	public new class SignalName : Node.SignalName
	{
	}

	public static InputManager Instance;

	[Export(PropertyHint.Range, "0,1,0.01")]
	public float JoypadDeadzone = 0.15f;

	[Export(PropertyHint.None, "")]
	public bool OverrideProcessMode = true;

	public static Action<bool> OnCurrentControllerConnectionChanged;

	public static Action<InputSource> OnLastInputSourceChanged;

	private static readonly List<object> CursorShowRequests = new List<object>(8);

	private static InputSource _lastInputSource = InputSource.None;

	private static string _lastDeviceName;

	private static readonly (string[] Keywords, InputSource Source)[] GamepadProfiles = new(string[], InputSource)[4]
	{
		(new string[3] { "xbox", "xinput", "x-input" }, InputSource.Xbox),
		(new string[2] { "dualsense", "ps5" }, InputSource.DualSense),
		(new string[2] { "dualshock", "ps4" }, InputSource.DualShock),
		(new string[3] { "switch", "joy-con", "pro controller" }, InputSource.Switch)
	};

	public static bool CheckGamepadType { get; set; } = true;

	public static InputSource OverrideInputSource { get; set; } = InputSource.None;

	public static InputSource FallbackGamepadInputSource { get; set; } = InputSource.Xbox;

	public static InputSource LastInputSource
	{
		get
		{
			if (OverrideInputSource == InputSource.None)
			{
				return _lastInputSource;
			}
			return OverrideInputSource;
		}
	}

	public static InputType LastInputType { get; private set; } = InputType.KeyboardAndMouse;

	public static int LastDeviceId { get; private set; } = -1;

	public static string LastDeviceName => _lastDeviceName;

	public static bool IsCursorVisible { get; private set; } = true;

	public static int CursorShowRequestsCount => CursorShowRequests.Count;

	public override void _EnterTree()
	{
		base._EnterTree();
		Input.JoyConnectionChanged += InputOnJoyConnectionChanged;
	}

	public override void _Ready()
	{
		Instance = this;
		if (OverrideProcessMode)
		{
			base.ProcessMode = ProcessModeEnum.Always;
		}
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		Input.JoyConnectionChanged -= InputOnJoyConnectionChanged;
	}

	private void InputOnJoyConnectionChanged(long device, bool connected)
	{
		if (LastDeviceId == device)
		{
			OnCurrentControllerConnectionChanged?.Invoke(connected);
		}
	}

	public override void _PhysicsProcess(double delta)
	{
		base._PhysicsProcess(delta);
		if (CursorShowRequests.Count > 0)
		{
			CheckIfCursorShowRequestsAreValid();
		}
	}

	public override void _Input(InputEvent inputEvent)
	{
		base._Input(inputEvent);
		if (inputEvent is InputEventKey inputEventKey)
		{
			if (inputEventKey.Pressed && !inputEventKey.Echo)
			{
				LastInputType = InputType.KeyboardAndMouse;
				SetLastInputSource(InputSource.Keyboard);
			}
		}
		else if (inputEvent is InputEventMouseButton inputEventMouseButton)
		{
			if (inputEventMouseButton.Pressed)
			{
				LastInputType = InputType.KeyboardAndMouse;
				SetLastInputSource(InputSource.Mouse);
			}
		}
		else if (inputEvent is InputEventMouseMotion { Relative: var relative })
		{
			if (relative.LengthSquared() > 0.0001f)
			{
				LastInputType = InputType.KeyboardAndMouse;
				SetLastInputSource(InputSource.Mouse);
			}
		}
		else if (inputEvent is InputEventJoypadButton inputEventJoypadButton)
		{
			if (inputEventJoypadButton.Pressed)
			{
				LastInputType = InputType.Gamepad;
				SetLastInputSourceToGamepad();
				SetDeviceId(inputEventJoypadButton.Device);
			}
		}
		else if (inputEvent is InputEventJoypadMotion inputEventJoypadMotion)
		{
			if (Mathf.Abs(inputEventJoypadMotion.AxisValue) >= JoypadDeadzone)
			{
				LastInputType = InputType.Gamepad;
				SetLastInputSourceToGamepad();
				SetDeviceId(inputEventJoypadMotion.Device);
			}
		}
		else if ((inputEvent is InputEventScreenTouch || inputEvent is InputEventScreenDrag) ? true : false)
		{
			LastInputType = InputType.KeyboardAndMouse;
			SetLastInputSource(InputSource.Mouse);
		}
	}

	private void SetLastInputSource(InputSource source)
	{
		if (_lastInputSource != source)
		{
			_lastInputSource = source;
			UpdateCursorMode();
			OnLastInputSourceChanged?.Invoke(source);
		}
	}

	private void SetLastInputSourceToGamepad()
	{
		if (CheckGamepadType)
		{
			_lastDeviceName = Input.GetJoyName(LastDeviceId);
			InputSource gamepadType = GetGamepadType(_lastDeviceName);
			SetLastInputSource(gamepadType);
		}
		else
		{
			SetLastInputSource(FallbackGamepadInputSource);
		}
	}

	private void SetDeviceId(int deviceId)
	{
		if (LastDeviceId != deviceId)
		{
			LastDeviceId = deviceId;
			SetLastInputSourceToGamepad();
		}
	}

	private static InputSource GetGamepadType(string deviceName)
	{
		if (Game.Platform.IsHandheld())
		{
			return InputSource.SteamDeck;
		}
		if (!string.IsNullOrEmpty(deviceName))
		{
			(string[], InputSource)[] gamepadProfiles = GamepadProfiles;
			for (int i = 0; i < gamepadProfiles.Length; i++)
			{
				(string[], InputSource) tuple = gamepadProfiles[i];
				string[] item = tuple.Item1;
				foreach (string value in item)
				{
					if (deviceName.Contains(value, StringComparison.OrdinalIgnoreCase))
					{
						return tuple.Item2;
					}
				}
			}
		}
		return FallbackGamepadInputSource;
	}

	public void RequestShowCursor(object requester)
	{
		if (!CursorShowRequests.Contains(requester))
		{
			CursorShowRequests.Add(requester);
			UpdateCursorMode();
		}
	}

	public void ReleaseShowCursor(object requester)
	{
		if (CursorShowRequests.Remove(requester))
		{
			UpdateCursorMode();
		}
	}

	private void CheckIfCursorShowRequestsAreValid()
	{
		bool flag = false;
		for (int num = CursorShowRequests.Count - 1; num >= 0; num--)
		{
			object obj = CursorShowRequests[num];
			if (obj == null || (obj is GodotObject godotObject && !godotObject.IsValid()))
			{
				CursorShowRequests.RemoveAt(num);
				flag = true;
			}
		}
		if (flag)
		{
			UpdateCursorMode();
		}
	}

	private void UpdateCursorMode()
	{
		if (LastInputType != InputType.Gamepad)
		{
			if (CursorShowRequests.Count > 0)
			{
				Input.SetMouseMode(Input.MouseModeEnum.Visible);
			}
			else
			{
				Input.SetMouseMode(Input.MouseModeEnum.Captured);
			}
		}
		else
		{
			Input.SetMouseMode(Input.MouseModeEnum.Hidden);
		}
		IsCursorVisible = CursorShowRequests.Count > 0;
	}

	public static bool IsInputSourceKeyboardOrMouse(InputSource source)
	{
		if ((uint)(source - 1) <= 1u)
		{
			return true;
		}
		return false;
	}

	public static bool IsInputSourceGamepad(InputSource source)
	{
		if ((uint)(source - 3) <= 4u)
		{
			return true;
		}
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(14)
		{
			new MethodInfo(MethodName._EnterTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._ExitTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.InputOnJoyConnectionChanged, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "device", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "connected", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName._PhysicsProcess, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName._Input, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "inputEvent", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(MethodName.SetLastInputSource, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "source", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SetLastInputSourceToGamepad, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SetDeviceId, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "deviceId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.GetGamepadType, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "deviceName", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.CheckIfCursorShowRequestsAreValid, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.UpdateCursorMode, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.IsInputSourceKeyboardOrMouse, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "source", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.IsInputSourceGamepad, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "source", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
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
		if (method == MethodName.InputOnJoyConnectionChanged && args.Count == 2)
		{
			InputOnJoyConnectionChanged(VariantUtils.ConvertTo<long>(in args[0]), VariantUtils.ConvertTo<bool>(in args[1]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._PhysicsProcess && args.Count == 1)
		{
			_PhysicsProcess(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._Input && args.Count == 1)
		{
			_Input(VariantUtils.ConvertTo<InputEvent>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetLastInputSource && args.Count == 1)
		{
			SetLastInputSource(VariantUtils.ConvertTo<InputSource>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetLastInputSourceToGamepad && args.Count == 0)
		{
			SetLastInputSourceToGamepad();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetDeviceId && args.Count == 1)
		{
			SetDeviceId(VariantUtils.ConvertTo<int>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GetGamepadType && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<InputSource>(GetGamepadType(VariantUtils.ConvertTo<string>(in args[0])));
			return true;
		}
		if (method == MethodName.CheckIfCursorShowRequestsAreValid && args.Count == 0)
		{
			CheckIfCursorShowRequestsAreValid();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UpdateCursorMode && args.Count == 0)
		{
			UpdateCursorMode();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.IsInputSourceKeyboardOrMouse && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<bool>(IsInputSourceKeyboardOrMouse(VariantUtils.ConvertTo<InputSource>(in args[0])));
			return true;
		}
		if (method == MethodName.IsInputSourceGamepad && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<bool>(IsInputSourceGamepad(VariantUtils.ConvertTo<InputSource>(in args[0])));
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool InvokeGodotClassStaticMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.GetGamepadType && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<InputSource>(GetGamepadType(VariantUtils.ConvertTo<string>(in args[0])));
			return true;
		}
		if (method == MethodName.IsInputSourceKeyboardOrMouse && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<bool>(IsInputSourceKeyboardOrMouse(VariantUtils.ConvertTo<InputSource>(in args[0])));
			return true;
		}
		if (method == MethodName.IsInputSourceGamepad && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<bool>(IsInputSourceGamepad(VariantUtils.ConvertTo<InputSource>(in args[0])));
			return true;
		}
		ret = default(godot_variant);
		return false;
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
		if (method == MethodName.InputOnJoyConnectionChanged)
		{
			return true;
		}
		if (method == MethodName._PhysicsProcess)
		{
			return true;
		}
		if (method == MethodName._Input)
		{
			return true;
		}
		if (method == MethodName.SetLastInputSource)
		{
			return true;
		}
		if (method == MethodName.SetLastInputSourceToGamepad)
		{
			return true;
		}
		if (method == MethodName.SetDeviceId)
		{
			return true;
		}
		if (method == MethodName.GetGamepadType)
		{
			return true;
		}
		if (method == MethodName.CheckIfCursorShowRequestsAreValid)
		{
			return true;
		}
		if (method == MethodName.UpdateCursorMode)
		{
			return true;
		}
		if (method == MethodName.IsInputSourceKeyboardOrMouse)
		{
			return true;
		}
		if (method == MethodName.IsInputSourceGamepad)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.JoypadDeadzone)
		{
			JoypadDeadzone = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.OverrideProcessMode)
		{
			OverrideProcessMode = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.JoypadDeadzone)
		{
			value = VariantUtils.CreateFrom(in JoypadDeadzone);
			return true;
		}
		if (name == PropertyName.OverrideProcessMode)
		{
			value = VariantUtils.CreateFrom(in OverrideProcessMode);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, PropertyName.JoypadDeadzone, PropertyHint.Range, "0,1,0.01", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.OverrideProcessMode, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.JoypadDeadzone, Variant.From(in JoypadDeadzone));
		info.AddProperty(PropertyName.OverrideProcessMode, Variant.From(in OverrideProcessMode));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.JoypadDeadzone, out var value))
		{
			JoypadDeadzone = value.As<float>();
		}
		if (info.TryGetProperty(PropertyName.OverrideProcessMode, out var value2))
		{
			OverrideProcessMode = value2.As<bool>();
		}
	}
}
