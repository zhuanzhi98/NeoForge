using Godot;

public class InputSettingsKeyRemapping_JoypadButton
{
	public JoyButton ButtonIndex { get; set; } = JoyButton.Invalid;

	public JoyAxis Axis { get; set; } = JoyAxis.Invalid;

	public InputSettingsKeyRemapping_JoypadButton()
	{
	}

	public InputSettingsKeyRemapping_JoypadButton(InputEvent e)
	{
		if (e is InputEventJoypadButton inputEventJoypadButton)
		{
			ButtonIndex = inputEventJoypadButton.ButtonIndex;
		}
		if (e is InputEventJoypadMotion inputEventJoypadMotion)
		{
			Axis = inputEventJoypadMotion.Axis;
		}
	}

	public InputEvent GetInputEvent()
	{
		if (Axis != JoyAxis.Invalid)
		{
			return new InputEventJoypadMotion
			{
				Axis = Axis
			};
		}
		return new InputEventJoypadButton
		{
			ButtonIndex = ButtonIndex
		};
	}
}
