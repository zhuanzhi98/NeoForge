using System.Collections.Generic;
using System.Text.Json.Serialization;
using Godot;

public class InputSettings
{
	private static readonly InputSettings _defaults = new InputSettings();

	[JsonIgnore]
	public InputSettings Defaults => _defaults;

	public List<InputSettingsKeyRemapping> InputActions { get; set; } = new List<InputSettingsKeyRemapping>();

	public float MouseSensitivity { get; set; } = 1f;

	public float GamepadCameraSensitivity { get; set; } = 1f;

	public bool InvertXAxis { get; set; }

	public bool InvertYAxis { get; set; }

	public void Apply(bool isInitialApply = false)
	{
		InputMap.LoadFromProjectSettings();
		foreach (InputSettingsKeyRemapping inputAction in InputActions)
		{
			if (inputAction.HasKeyOverride)
			{
				InputSettingsHelper.RemoveInputActionEvents(inputAction.ActionName, (InputEvent e) => e.IsKeyboardEvent());
				if (inputAction.Key != null)
				{
					InputMap.ActionAddEvent(new StringName(inputAction.ActionName), inputAction.Key.GetInputEvent());
				}
			}
			if (inputAction.HasGamepadButtonOverride)
			{
				InputSettingsHelper.RemoveInputActionEvents(inputAction.ActionName, (InputEvent e) => e.IsGamepadEvent());
				if (inputAction.GamepadButton != null)
				{
					InputMap.ActionAddEvent(new StringName(inputAction.ActionName), inputAction.GamepadButton.GetInputEvent());
				}
			}
		}
	}

	public void SetRemapping(string actionName, InputType inputType, InputEvent inputEvent)
	{
		InputSettingsKeyRemapping inputSettingsKeyRemapping = null;
		foreach (InputSettingsKeyRemapping inputAction in InputActions)
		{
			if (inputAction.ActionName == actionName)
			{
				inputSettingsKeyRemapping = inputAction;
				break;
			}
		}
		if (inputSettingsKeyRemapping == null)
		{
			inputSettingsKeyRemapping = new InputSettingsKeyRemapping
			{
				ActionName = actionName
			};
			InputActions.Add(inputSettingsKeyRemapping);
		}
		switch (inputType)
		{
		case InputType.KeyboardAndMouse:
			inputSettingsKeyRemapping.HasKeyOverride = true;
			inputSettingsKeyRemapping.Key = ((inputEvent != null) ? new InputSettingsKeyRemapping_Key(inputEvent) : null);
			break;
		case InputType.Gamepad:
			inputSettingsKeyRemapping.HasGamepadButtonOverride = true;
			inputSettingsKeyRemapping.GamepadButton = ((inputEvent != null) ? new InputSettingsKeyRemapping_JoypadButton(inputEvent) : null);
			break;
		}
		SettingsManager.SaveSettings();
		Apply();
	}

	public void ResetRemapping(string actionName, InputType inputType)
	{
		foreach (InputSettingsKeyRemapping inputAction in InputActions)
		{
			if (inputAction.ActionName == actionName)
			{
				switch (inputType)
				{
				case InputType.KeyboardAndMouse:
					inputAction.HasKeyOverride = false;
					inputAction.Key = null;
					break;
				case InputType.Gamepad:
					inputAction.HasGamepadButtonOverride = false;
					inputAction.GamepadButton = null;
					break;
				}
				if (!inputAction.HasKeyOverride && !inputAction.HasGamepadButtonOverride)
				{
					InputActions.Remove(inputAction);
				}
				break;
			}
		}
		SettingsManager.SaveSettings();
		Apply();
	}
}
