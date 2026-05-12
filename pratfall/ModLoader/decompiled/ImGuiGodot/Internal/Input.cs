using System;
using System.Numerics;
using Godot;
using ImGuiNET;

namespace ImGuiGodot.Internal;

internal class Input
{
	private Godot.Vector2 _mouseWheel = Godot.Vector2.Zero;

	private ImGuiMouseCursor _currentCursor = ImGuiMouseCursor.None;

	private readonly bool _hasMouse = DisplayServer.HasFeature(DisplayServer.Feature.Mouse);

	private bool _takingTextInput;

	internal SubViewport? PreviousSubViewport { get; set; }

	internal SubViewport? CurrentSubViewport { get; set; }

	internal System.Numerics.Vector2 CurrentSubViewportPos { get; set; }

	protected unsafe virtual void UpdateMousePos(ImGuiIOPtr io)
	{
		Vector2I position = DisplayServer.MouseGetPosition();
		if (io.ConfigFlags.HasFlag(ImGuiConfigFlags.ViewportsEnable))
		{
			if (io.WantSetMousePos)
			{
				int[] windowList = DisplayServer.GetWindowList();
				foreach (int windowId in windowList)
				{
					if (DisplayServer.WindowIsFocused(windowId))
					{
						Vector2I vector2I = DisplayServer.WindowGetPosition(windowId);
						Godot.Input.WarpMouse(new Godot.Vector2(io.MousePos.X - (float)vector2I.X, io.MousePos.Y - (float)vector2I.Y));
						break;
					}
				}
				return;
			}
			io.AddMousePosEvent(position.X, position.Y);
			uint id = 0u;
			int windowAtScreenPosition = DisplayServer.GetWindowAtScreenPosition(position);
			if (windowAtScreenPosition != -1)
			{
				ImGuiViewportPtr imGuiViewportPtr = ImGui.FindViewportByPlatformHandle(windowAtScreenPosition);
				if (imGuiViewportPtr.NativePtr != null)
				{
					id = imGuiViewportPtr.ID;
				}
			}
			io.AddMouseViewportEvent(id);
		}
		else if (io.WantSetMousePos)
		{
			Godot.Input.WarpMouse(new Godot.Vector2(io.MousePos.X, io.MousePos.Y));
		}
		else
		{
			Vector2I position2 = State.Instance.Layer.GetWindow().Position;
			io.AddMousePosEvent(position.X - position2.X, position.Y - position2.Y);
		}
	}

	private void UpdateMouse(ImGuiIOPtr io)
	{
		UpdateMousePos(io);
		if (_mouseWheel != Godot.Vector2.Zero)
		{
			io.AddMouseWheelEvent(_mouseWheel.X, _mouseWheel.Y);
			_mouseWheel = Godot.Vector2.Zero;
		}
		if (io.WantCaptureMouse && !io.ConfigFlags.HasFlag(ImGuiConfigFlags.NoMouseCursorChange))
		{
			ImGuiMouseCursor mouseCursor = ImGui.GetMouseCursor();
			if (mouseCursor != _currentCursor)
			{
				DisplayServer.CursorSetShape(ConvertCursorShape(mouseCursor));
				_currentCursor = mouseCursor;
			}
		}
		else
		{
			_currentCursor = ImGuiMouseCursor.None;
		}
	}

	public void Update(ImGuiIOPtr io)
	{
		if (_hasMouse)
		{
			UpdateMouse(io);
		}
		PreviousSubViewport = CurrentSubViewport;
		CurrentSubViewport = null;
	}

	protected void ProcessSubViewportWidget(InputEvent evt)
	{
		if (CurrentSubViewport != null)
		{
			if (CurrentSubViewport != PreviousSubViewport)
			{
				CurrentSubViewport.Notification(1010);
			}
			InputEvent inputEvent = evt.Duplicate() as InputEvent;
			if (inputEvent is InputEventMouse inputEventMouse)
			{
				ImGuiIOPtr iO = ImGui.GetIO();
				Vector2I vector2I = DisplayServer.MouseGetPosition();
				Vector2I vector2I2 = Vector2I.Zero;
				if (!iO.ConfigFlags.HasFlag(ImGuiConfigFlags.ViewportsEnable))
				{
					vector2I2 = State.Instance.Layer.GetWindow().Position;
				}
				inputEventMouse.Position = new Godot.Vector2((float)(vector2I.X - vector2I2.X) - CurrentSubViewportPos.X, (float)(vector2I.Y - vector2I2.Y) - CurrentSubViewportPos.Y).Clamp(Godot.Vector2.Zero, CurrentSubViewport.Size);
			}
			CurrentSubViewport.PushInput(inputEvent, inLocalCoords: true);
		}
		else
		{
			PreviousSubViewport?.Notification(1011);
		}
	}

	protected bool HandleEvent(InputEvent evt)
	{
		ImGuiIOPtr iO = ImGui.GetIO();
		bool result = false;
		if (iO.WantTextInput && !_takingTextInput)
		{
			State.Instance.Layer.GetViewport().GuiReleaseFocus();
		}
		_takingTextInput = iO.WantTextInput;
		if (evt is InputEventMouseMotion inputEventMouseMotion)
		{
			result = iO.WantCaptureMouse;
			inputEventMouseMotion.Dispose();
		}
		else if (evt is InputEventMouseButton { ButtonIndex: var buttonIndex } inputEventMouseButton)
		{
			MouseButton num = buttonIndex - 1;
			if ((ulong)num <= 8uL)
			{
				switch ((int)num)
				{
				case 0:
					iO.AddMouseButtonEvent(0, inputEventMouseButton.Pressed);
					break;
				case 1:
					iO.AddMouseButtonEvent(1, inputEventMouseButton.Pressed);
					break;
				case 2:
					iO.AddMouseButtonEvent(2, inputEventMouseButton.Pressed);
					break;
				case 7:
					iO.AddMouseButtonEvent(3, inputEventMouseButton.Pressed);
					break;
				case 8:
					iO.AddMouseButtonEvent(4, inputEventMouseButton.Pressed);
					break;
				case 3:
					_mouseWheel.Y = inputEventMouseButton.Factor;
					break;
				case 4:
					_mouseWheel.Y = 0f - inputEventMouseButton.Factor;
					break;
				case 5:
					_mouseWheel.X = 0f - inputEventMouseButton.Factor;
					break;
				case 6:
					_mouseWheel.X = inputEventMouseButton.Factor;
					break;
				}
			}
			result = iO.WantCaptureMouse;
			inputEventMouseButton.Dispose();
		}
		else if (evt is InputEventKey inputEventKey)
		{
			UpdateKeyMods(iO);
			ImGuiKey imGuiKey = ConvertKey(inputEventKey.Keycode);
			bool pressed = inputEventKey.Pressed;
			long unicode = inputEventKey.Unicode;
			if (imGuiKey != ImGuiKey.None)
			{
				iO.AddKeyEvent(imGuiKey, pressed);
			}
			if (pressed && unicode != 0L && iO.WantTextInput)
			{
				iO.AddInputCharacterUTF16((ushort)unicode);
			}
			result = iO.WantCaptureKeyboard || iO.WantTextInput;
			inputEventKey.Dispose();
		}
		else if (evt is InputEventPanGesture inputEventPanGesture)
		{
			_mouseWheel = new Godot.Vector2(0f - inputEventPanGesture.Delta.X, 0f - inputEventPanGesture.Delta.Y);
			result = iO.WantCaptureMouse;
			inputEventPanGesture.Dispose();
		}
		else if (iO.ConfigFlags.HasFlag(ImGuiConfigFlags.NavEnableGamepad))
		{
			if (evt is InputEventJoypadButton inputEventJoypadButton)
			{
				ImGuiKey imGuiKey2 = ConvertJoyButton(inputEventJoypadButton.ButtonIndex);
				if (imGuiKey2 != ImGuiKey.None)
				{
					iO.AddKeyEvent(imGuiKey2, inputEventJoypadButton.Pressed);
					result = true;
				}
				inputEventJoypadButton.Dispose();
			}
			else if (evt is InputEventJoypadMotion inputEventJoypadMotion)
			{
				bool down = true;
				float num2 = inputEventJoypadMotion.AxisValue;
				if (Math.Abs(num2) < State.Instance.JoyAxisDeadZone)
				{
					num2 = 0f;
					down = false;
				}
				JoyAxis axis = inputEventJoypadMotion.Axis;
				if ((ulong)axis <= 5uL)
				{
					switch ((int)axis)
					{
					case 0:
						iO.AddKeyAnalogEvent(ImGuiKey.GamepadLStickRight, down, num2);
						break;
					case 1:
						iO.AddKeyAnalogEvent(ImGuiKey.GamepadLStickDown, down, num2);
						break;
					case 2:
						iO.AddKeyAnalogEvent(ImGuiKey.GamepadRStickRight, down, num2);
						break;
					case 3:
						iO.AddKeyAnalogEvent(ImGuiKey.GamepadRStickDown, down, num2);
						break;
					case 4:
						iO.AddKeyAnalogEvent(ImGuiKey.GamepadL2, down, num2);
						break;
					case 5:
						iO.AddKeyAnalogEvent(ImGuiKey.GamepadR2, down, num2);
						break;
					}
				}
				result = true;
				inputEventJoypadMotion.Dispose();
			}
		}
		return result;
	}

	public virtual bool ProcessInput(InputEvent evt)
	{
		ProcessSubViewportWidget(evt);
		return HandleEvent(evt);
	}

	public static void ProcessNotification(long what)
	{
		long num = what - 2013;
		if ((ulong)num <= 4uL)
		{
			switch ((int)num)
			{
			case 3:
				ImGui.GetIO().AddFocusEvent(focused: true);
				break;
			case 4:
				ImGui.GetIO().AddFocusEvent(focused: false);
				break;
			case 0:
				ImGui.GetIO().ClearInputKeys();
				break;
			case 1:
			case 2:
				break;
			}
		}
	}

	private static void UpdateKeyMods(ImGuiIOPtr io)
	{
		io.AddKeyEvent(ImGuiKey.ModCtrl, Godot.Input.IsKeyPressed(Key.Ctrl));
		io.AddKeyEvent(ImGuiKey.ModShift, Godot.Input.IsKeyPressed(Key.Shift));
		io.AddKeyEvent(ImGuiKey.ModAlt, Godot.Input.IsKeyPressed(Key.Alt));
		io.AddKeyEvent(ImGuiKey.ModSuper, Godot.Input.IsKeyPressed(Key.Meta));
	}

	private static DisplayServer.CursorShape ConvertCursorShape(ImGuiMouseCursor cur)
	{
		return cur switch
		{
			ImGuiMouseCursor.Arrow => DisplayServer.CursorShape.Arrow, 
			ImGuiMouseCursor.TextInput => DisplayServer.CursorShape.Ibeam, 
			ImGuiMouseCursor.ResizeAll => DisplayServer.CursorShape.Move, 
			ImGuiMouseCursor.ResizeNS => DisplayServer.CursorShape.Vsize, 
			ImGuiMouseCursor.ResizeEW => DisplayServer.CursorShape.Hsize, 
			ImGuiMouseCursor.ResizeNESW => DisplayServer.CursorShape.Bdiagsize, 
			ImGuiMouseCursor.ResizeNWSE => DisplayServer.CursorShape.Fdiagsize, 
			ImGuiMouseCursor.Hand => DisplayServer.CursorShape.PointingHand, 
			ImGuiMouseCursor.NotAllowed => DisplayServer.CursorShape.Forbidden, 
			_ => DisplayServer.CursorShape.Arrow, 
		};
	}

	public static ImGuiKey ConvertJoyButton(JoyButton btn)
	{
		if ((ulong)btn <= 14uL)
		{
			switch ((int)btn)
			{
			case 6:
				return ImGuiKey.GamepadStart;
			case 4:
				return ImGuiKey.GamepadBack;
			case 3:
				return ImGuiKey.GamepadFaceUp;
			case 0:
				return ImGuiKey.GamepadFaceDown;
			case 2:
				return ImGuiKey.GamepadFaceLeft;
			case 1:
				return ImGuiKey.GamepadFaceRight;
			case 11:
				return ImGuiKey.GamepadDpadUp;
			case 12:
				return ImGuiKey.GamepadDpadDown;
			case 13:
				return ImGuiKey.GamepadDpadLeft;
			case 14:
				return ImGuiKey.GamepadDpadRight;
			case 9:
				return ImGuiKey.GamepadL1;
			case 10:
				return ImGuiKey.GamepadR1;
			case 7:
				return ImGuiKey.GamepadL3;
			case 8:
				return ImGuiKey.GamepadR3;
			}
		}
		return ImGuiKey.None;
	}

	public static ImGuiKey ConvertKey(Key k)
	{
		Key num = k - 32;
		if ((ulong)num <= 64uL)
		{
			switch ((int)num)
			{
			case 0:
				return ImGuiKey.Space;
			case 16:
				return ImGuiKey._0;
			case 17:
				return ImGuiKey._1;
			case 18:
				return ImGuiKey._2;
			case 19:
				return ImGuiKey._3;
			case 20:
				return ImGuiKey._4;
			case 21:
				return ImGuiKey._5;
			case 22:
				return ImGuiKey._6;
			case 23:
				return ImGuiKey._7;
			case 24:
				return ImGuiKey._8;
			case 25:
				return ImGuiKey._9;
			case 7:
				return ImGuiKey.Apostrophe;
			case 12:
				return ImGuiKey.Comma;
			case 13:
				return ImGuiKey.Minus;
			case 14:
				return ImGuiKey.Period;
			case 15:
				return ImGuiKey.Slash;
			case 27:
				return ImGuiKey.Semicolon;
			case 29:
				return ImGuiKey.Equal;
			case 59:
				return ImGuiKey.LeftBracket;
			case 60:
				return ImGuiKey.Backslash;
			case 61:
				return ImGuiKey.RightBracket;
			case 64:
				return ImGuiKey.GraveAccent;
			case 33:
				return ImGuiKey.A;
			case 34:
				return ImGuiKey.B;
			case 35:
				return ImGuiKey.C;
			case 36:
				return ImGuiKey.D;
			case 37:
				return ImGuiKey.E;
			case 38:
				return ImGuiKey.F;
			case 39:
				return ImGuiKey.G;
			case 40:
				return ImGuiKey.H;
			case 41:
				return ImGuiKey.I;
			case 42:
				return ImGuiKey.J;
			case 43:
				return ImGuiKey.K;
			case 44:
				return ImGuiKey.L;
			case 45:
				return ImGuiKey.M;
			case 46:
				return ImGuiKey.N;
			case 47:
				return ImGuiKey.O;
			case 48:
				return ImGuiKey.P;
			case 49:
				return ImGuiKey.Q;
			case 50:
				return ImGuiKey.R;
			case 51:
				return ImGuiKey.S;
			case 52:
				return ImGuiKey.T;
			case 53:
				return ImGuiKey.U;
			case 54:
				return ImGuiKey.V;
			case 55:
				return ImGuiKey.W;
			case 56:
				return ImGuiKey.X;
			case 57:
				return ImGuiKey.Y;
			case 58:
				return ImGuiKey.Z;
			case 1:
			case 2:
			case 3:
			case 4:
			case 5:
			case 6:
			case 8:
			case 9:
			case 10:
			case 11:
			case 26:
			case 28:
			case 30:
			case 31:
			case 32:
			case 62:
			case 63:
				goto IL_06b4;
			}
		}
		Key num2 = k - 4194305;
		if ((ulong)num2 <= 65uL)
		{
			switch ((int)num2)
			{
			case 1:
				return ImGuiKey.NamedKey_BEGIN;
			case 14:
				return ImGuiKey.LeftArrow;
			case 16:
				return ImGuiKey.RightArrow;
			case 15:
				return ImGuiKey.UpArrow;
			case 17:
				return ImGuiKey.DownArrow;
			case 18:
				return ImGuiKey.PageUp;
			case 19:
				return ImGuiKey.PageDown;
			case 12:
				return ImGuiKey.Home;
			case 13:
				return ImGuiKey.End;
			case 6:
				return ImGuiKey.Insert;
			case 7:
				return ImGuiKey.Delete;
			case 3:
				return ImGuiKey.Backspace;
			case 4:
				return ImGuiKey.Enter;
			case 0:
				return ImGuiKey.Escape;
			case 21:
				return ImGuiKey.LeftCtrl;
			case 20:
				return ImGuiKey.LeftShift;
			case 23:
				return ImGuiKey.LeftAlt;
			case 22:
				return ImGuiKey.LeftSuper;
			case 65:
				return ImGuiKey.Menu;
			case 24:
				return ImGuiKey.CapsLock;
			case 26:
				return ImGuiKey.ScrollLock;
			case 25:
				return ImGuiKey.NumLock;
			case 9:
				return ImGuiKey.PrintScreen;
			case 8:
				return ImGuiKey.Pause;
			case 5:
				return ImGuiKey.KeypadEnter;
			case 27:
				return ImGuiKey.F1;
			case 28:
				return ImGuiKey.F2;
			case 29:
				return ImGuiKey.F3;
			case 30:
				return ImGuiKey.F4;
			case 31:
				return ImGuiKey.F5;
			case 32:
				return ImGuiKey.F6;
			case 33:
				return ImGuiKey.F7;
			case 34:
				return ImGuiKey.F8;
			case 35:
				return ImGuiKey.F9;
			case 36:
				return ImGuiKey.F10;
			case 37:
				return ImGuiKey.F11;
			case 38:
				return ImGuiKey.F12;
			case 2:
			case 10:
			case 11:
			case 39:
			case 40:
			case 41:
			case 42:
			case 43:
			case 44:
			case 45:
			case 46:
			case 47:
			case 48:
			case 49:
			case 50:
			case 51:
			case 52:
			case 53:
			case 54:
			case 55:
			case 56:
			case 57:
			case 58:
			case 59:
			case 60:
			case 61:
			case 62:
			case 63:
			case 64:
				goto IL_06b4;
			}
		}
		Key num3 = k - 4194433;
		if ((ulong)num3 <= 14uL)
		{
			switch ((int)num3)
			{
			case 5:
				return ImGuiKey.Keypad0;
			case 6:
				return ImGuiKey.Keypad1;
			case 7:
				return ImGuiKey.Keypad2;
			case 8:
				return ImGuiKey.Keypad3;
			case 9:
				return ImGuiKey.Keypad4;
			case 10:
				return ImGuiKey.Keypad5;
			case 11:
				return ImGuiKey.Keypad6;
			case 12:
				return ImGuiKey.Keypad7;
			case 13:
				return ImGuiKey.Keypad8;
			case 14:
				return ImGuiKey.Keypad9;
			case 3:
				return ImGuiKey.KeypadDecimal;
			case 1:
				return ImGuiKey.KeypadDivide;
			case 0:
				return ImGuiKey.KeypadMultiply;
			case 2:
				return ImGuiKey.KeypadSubtract;
			case 4:
				return ImGuiKey.KeypadAdd;
			}
		}
		goto IL_06b4;
		IL_06b4:
		return ImGuiKey.None;
	}
}
