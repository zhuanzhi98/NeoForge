using System;
using System.Collections.Generic;
using Godot;
using Godot.Collections;

public static class InputSettingsHelper
{
	public static List<string> GetActionsWithEvent(InputEvent iEvent, InputType inputType)
	{
		List<string> list = new List<string>();
		foreach (InputSettingsAction cachedActionName in InputActions.CachedActionNames)
		{
			foreach (InputEvent item in InputMap.ActionGetEvents(cachedActionName.ActionName))
			{
				if ((inputType != InputType.KeyboardAndMouse || item.IsKeyboardEvent()) && (inputType != InputType.Gamepad || item.IsGamepadEvent()) && iEvent.IsEqualsToEvent(item))
				{
					list.Add(cachedActionName.ActionName);
				}
			}
		}
		return list;
	}

	public static void RemoveInputActionEvents(string action, Func<InputEvent, bool> predicate)
	{
		StringName action2 = new StringName(action);
		Array<InputEvent> array = InputMap.ActionGetEvents(action2);
		for (int i = 0; i < array.Count; i++)
		{
			if (predicate(array[i]))
			{
				InputMap.ActionEraseEvent(action2, array[i]);
			}
		}
	}

	public static bool GetCurrentEventFor(string action, InputType inputType, out InputEvent iEvent, out bool isCustom)
	{
		isCustom = false;
		foreach (InputSettingsKeyRemapping inputAction in SettingsManager.Current.Input.InputActions)
		{
			if (inputAction.ActionName == action)
			{
				if (inputAction.HasKeyOverride && inputType == InputType.KeyboardAndMouse)
				{
					isCustom = true;
				}
				if (inputAction.HasGamepadButtonOverride && inputType == InputType.Gamepad)
				{
					isCustom = true;
				}
			}
		}
		foreach (InputEvent item in InputMap.ActionGetEvents(new StringName(action)))
		{
			if (inputType == InputType.KeyboardAndMouse && item.IsKeyboardEvent())
			{
				iEvent = item;
				return true;
			}
			if (inputType == InputType.Gamepad && item.IsGamepadEvent())
			{
				iEvent = item;
				return true;
			}
		}
		iEvent = null;
		return false;
	}

	public static string ToDisplayString(this InputEvent inputEvent)
	{
		if (inputEvent == null)
		{
			return "None";
		}
		string text = inputEvent.AsText();
		if (text.Contains('('))
		{
			text = text.Substring(0, text.IndexOf('(', StringComparison.InvariantCulture));
		}
		return text;
	}

	public static bool IsKeyboardEvent(this InputEvent inputEvent)
	{
		if (inputEvent is InputEventKey || inputEvent is InputEventMouseButton)
		{
			return true;
		}
		return false;
	}

	public static bool IsGamepadEvent(this InputEvent inputEvent)
	{
		if (inputEvent is InputEventJoypadButton || inputEvent is InputEventJoypadMotion)
		{
			return true;
		}
		return false;
	}

	public static bool IsEqualsToEvent(this InputEvent inputEvent, InputEvent other)
	{
		if (inputEvent == null && other == null)
		{
			return true;
		}
		if (inputEvent == null || other == null)
		{
			return false;
		}
		if (inputEvent is InputEventKey inputEventKey && other is InputEventKey inputEventKey2)
		{
			if (inputEventKey.Keycode == inputEventKey2.Keycode || inputEventKey.PhysicalKeycode == inputEventKey2.PhysicalKeycode)
			{
				return inputEventKey.GetModifiersMask() == inputEventKey2.GetModifiersMask();
			}
			return false;
		}
		if (inputEvent is InputEventMouseButton inputEventMouseButton && other is InputEventMouseButton inputEventMouseButton2)
		{
			return inputEventMouseButton.ButtonIndex == inputEventMouseButton2.ButtonIndex;
		}
		if (inputEvent is InputEventJoypadButton inputEventJoypadButton && other is InputEventJoypadButton inputEventJoypadButton2)
		{
			return inputEventJoypadButton.ButtonIndex == inputEventJoypadButton2.ButtonIndex;
		}
		if (inputEvent is InputEventJoypadMotion inputEventJoypadMotion && other is InputEventJoypadMotion inputEventJoypadMotion2)
		{
			bool flag = inputEventJoypadMotion.Axis == JoyAxis.TriggerLeft || inputEventJoypadMotion.Axis == JoyAxis.TriggerRight;
			if (inputEventJoypadMotion.Axis == inputEventJoypadMotion2.Axis)
			{
				if (!flag)
				{
					return Mathf.Sign(inputEventJoypadMotion.AxisValue) == Mathf.Sign(inputEventJoypadMotion2.AxisValue);
				}
				return true;
			}
			return false;
		}
		return false;
	}
}
