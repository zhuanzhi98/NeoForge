using System;
using System.Numerics;
using Godot;
using ImGuiNET;

namespace ImGuiGodot.Internal;

internal sealed class BackendNet : IBackend
{
	public float JoyAxisDeadZone
	{
		get
		{
			return State.Instance.JoyAxisDeadZone;
		}
		set
		{
			State.Instance.JoyAxisDeadZone = value;
		}
	}

	public float Scale
	{
		get
		{
			return State.Instance.Scale;
		}
		set
		{
			State.Instance.Scale = value;
		}
	}

	public bool Visible
	{
		get
		{
			return State.Instance.Layer.Visible;
		}
		set
		{
			State.Instance.Layer.Visible = value;
		}
	}

	public void AddFont(FontFile fontData, int fontSize, bool merge, ushort[]? glyphRanges)
	{
		State.Instance.Fonts.AddFont(fontData, fontSize, merge, glyphRanges);
	}

	public void AddFontDefault()
	{
		State.Instance.Fonts.AddFont(null, 13, merge: false, null);
	}

	public void Connect(Callable callable)
	{
		ImGuiController.Instance?.Signaler.Connect("imgui_layout", callable);
	}

	public void RebuildFontAtlas()
	{
		if (State.Instance.InProcessFrame)
		{
			throw new InvalidOperationException("fonts can't be changed during process");
		}
		bool flag = (bool)ProjectSettings.GetSetting("display/window/dpi/allow_hidpi");
		int num = Math.Max(1, DisplayServer.ScreenGetDpi() / 96);
		State.Instance.Fonts.RebuildFontAtlas(flag ? ((float)num * Scale) : Scale);
	}

	public void ResetFonts()
	{
		State.Instance.Fonts.ResetFonts();
	}

	public void SetIniFilename(string filename)
	{
		State.Instance.SetIniFilename(filename);
	}

	public void SetMainViewport(Viewport vp)
	{
		ImGuiController.Instance.SetMainViewport(vp);
	}

	public bool SubViewportWidget(SubViewport svp)
	{
		System.Numerics.Vector2 size = new System.Numerics.Vector2(svp.Size.X, svp.Size.Y);
		System.Numerics.Vector2 cursorScreenPos = ImGui.GetCursorScreenPos();
		System.Numerics.Vector2 p_max = new System.Numerics.Vector2(cursorScreenPos.X + size.X, cursorScreenPos.Y + size.Y);
		ImGui.GetWindowDrawList().AddImage((nint)svp.GetTexture().GetRid().Id, cursorScreenPos, p_max);
		ImGui.PushID(svp.NativeInstance);
		ImGui.InvisibleButton("godot_subviewport", size);
		ImGui.PopID();
		if (ImGui.IsItemHovered())
		{
			State.Instance.Input.CurrentSubViewport = svp;
			State.Instance.Input.CurrentSubViewportPos = cursorScreenPos;
			return true;
		}
		return false;
	}
}
