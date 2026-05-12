public class InputSettingsKeyRemapping
{
	public string ActionName { get; set; } = string.Empty;

	public InputSettingsKeyRemapping_Key Key { get; set; }

	public bool HasKeyOverride { get; set; }

	public InputSettingsKeyRemapping_JoypadButton GamepadButton { get; set; }

	public bool HasGamepadButtonOverride { get; set; }
}
