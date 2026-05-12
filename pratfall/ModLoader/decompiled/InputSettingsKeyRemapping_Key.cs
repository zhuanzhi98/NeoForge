using Godot;

public class InputSettingsKeyRemapping_Key
{
	public MouseButton MouseButton { get; set; }

	public MouseButtonMask MouseButtonMask { get; set; } = MouseButtonMask.Left;

	public Key Keycode { get; set; }

	public Key PhysicalKeycode { get; set; }

	public Key KeyLabel { get; set; }

	public long Unicode { get; set; }

	public KeyLocation Location { get; set; }

	public bool CommandOrControlAutoremap { get; set; }

	public bool AltPressed { get; set; }

	public bool ShiftPressed { get; set; }

	public bool CtrlPressed { get; set; }

	public bool MetaPressed { get; set; }

	public InputSettingsKeyRemapping_Key()
	{
	}

	public InputSettingsKeyRemapping_Key(InputEvent e)
	{
		if (e is InputEventKey inputEventKey)
		{
			Keycode = inputEventKey.Keycode;
			PhysicalKeycode = inputEventKey.PhysicalKeycode;
			KeyLabel = inputEventKey.KeyLabel;
			Unicode = inputEventKey.Unicode;
			Location = inputEventKey.Location;
			CommandOrControlAutoremap = inputEventKey.CommandOrControlAutoremap;
			AltPressed = inputEventKey.AltPressed;
			ShiftPressed = inputEventKey.ShiftPressed;
			CtrlPressed = inputEventKey.CtrlPressed;
			MetaPressed = inputEventKey.MetaPressed;
		}
		if (e is InputEventMouseButton inputEventMouseButton)
		{
			MouseButton = inputEventMouseButton.ButtonIndex;
			MouseButtonMask = inputEventMouseButton.ButtonMask;
			CommandOrControlAutoremap = inputEventMouseButton.CommandOrControlAutoremap;
			AltPressed = inputEventMouseButton.AltPressed;
			ShiftPressed = inputEventMouseButton.ShiftPressed;
			CtrlPressed = inputEventMouseButton.CtrlPressed;
			MetaPressed = inputEventMouseButton.MetaPressed;
		}
	}

	public InputEvent GetInputEvent()
	{
		if (MouseButton != MouseButton.None)
		{
			return new InputEventMouseButton
			{
				ButtonIndex = MouseButton,
				AltPressed = AltPressed,
				ButtonMask = MouseButtonMask,
				CommandOrControlAutoremap = CommandOrControlAutoremap,
				ShiftPressed = ShiftPressed,
				CtrlPressed = CtrlPressed,
				MetaPressed = MetaPressed
			};
		}
		return new InputEventKey
		{
			Keycode = Keycode,
			PhysicalKeycode = PhysicalKeycode,
			KeyLabel = KeyLabel,
			Unicode = Unicode,
			Location = Location,
			CommandOrControlAutoremap = CommandOrControlAutoremap,
			AltPressed = AltPressed,
			ShiftPressed = ShiftPressed,
			CtrlPressed = CtrlPressed,
			MetaPressed = MetaPressed
		};
	}
}
