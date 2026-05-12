using System;
using System.Numerics;
using Godot;
using ImGuiGodot.Internal;
using ImGuiNET;

namespace ImGuiGodot;

public static class ImGuiGD
{
	private static readonly IBackend _backend;

	public static float JoyAxisDeadZone
	{
		get
		{
			return _backend.JoyAxisDeadZone;
		}
		set
		{
			_backend.JoyAxisDeadZone = value;
		}
	}

	public static float Scale
	{
		get
		{
			return _backend.Scale;
		}
		set
		{
			if (_backend.Scale != value && value >= 0.25f)
			{
				_backend.Scale = value;
				RebuildFontAtlas();
			}
		}
	}

	public static bool Visible
	{
		get
		{
			return _backend.Visible;
		}
		set
		{
			_backend.Visible = value;
		}
	}

	static ImGuiGD()
	{
		IBackend backend2;
		if (!ClassDB.ClassExists("ImGuiGD"))
		{
			IBackend backend = new BackendNet();
			backend2 = backend;
		}
		else
		{
			IBackend backend = new BackendNative();
			backend2 = backend;
		}
		_backend = backend2;
	}

	public static nint BindTexture(Texture2D tex)
	{
		return (nint)tex.GetRid().Id;
	}

	public static void ResetFonts()
	{
		_backend.ResetFonts();
	}

	public static void AddFont(FontFile fontData, int fontSize, bool merge = false, ushort[]? glyphRanges = null)
	{
		_backend.AddFont(fontData, fontSize, merge, glyphRanges);
	}

	public unsafe static void AddFont(FontFile fontData, int fontSize, bool merge, nint glyphRanges)
	{
		int num = 1;
		while (*(ushort*)(glyphRanges + (nint)num++ * (nint)2) != 0)
		{
		}
		ushort[] array = new ushort[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = *(ushort*)(glyphRanges + (nint)i * (nint)2);
		}
		_backend.AddFont(fontData, fontSize, merge, array);
	}

	public static void AddFontDefault()
	{
		_backend.AddFontDefault();
	}

	public static void RebuildFontAtlas()
	{
		_backend.RebuildFontAtlas();
	}

	public static void Connect(Callable callable)
	{
		_backend.Connect(callable);
	}

	public static void Connect(Action action)
	{
		Connect(Callable.From(action));
	}

	public static void SetMainViewport(Viewport vp)
	{
		_backend.SetMainViewport(vp);
	}

	public static bool ToolInit()
	{
		if (_backend is BackendNative backendNative)
		{
			backendNative.ToolInit();
			return true;
		}
		return false;
	}

	public static void SetIniFilename(string filename)
	{
		_backend.SetIniFilename(filename);
	}

	public static bool SubViewport(SubViewport svp)
	{
		return _backend.SubViewportWidget(svp);
	}

	public static void Image(Texture2D tex, System.Numerics.Vector2 size)
	{
		Image(tex, size, System.Numerics.Vector2.Zero, System.Numerics.Vector2.One, System.Numerics.Vector4.One, System.Numerics.Vector4.Zero);
	}

	public static void Image(Texture2D tex, System.Numerics.Vector2 size, System.Numerics.Vector2 uv0)
	{
		Image(tex, size, uv0, System.Numerics.Vector2.One, System.Numerics.Vector4.One, System.Numerics.Vector4.Zero);
	}

	public static void Image(Texture2D tex, System.Numerics.Vector2 size, System.Numerics.Vector2 uv0, System.Numerics.Vector2 uv1)
	{
		Image(tex, size, uv0, uv1, System.Numerics.Vector4.One, System.Numerics.Vector4.Zero);
	}

	public static void Image(Texture2D tex, System.Numerics.Vector2 size, System.Numerics.Vector2 uv0, System.Numerics.Vector2 uv1, System.Numerics.Vector4 tint_col)
	{
		Image(tex, size, uv0, uv1, tint_col, System.Numerics.Vector4.Zero);
	}

	public static void Image(Texture2D tex, System.Numerics.Vector2 size, System.Numerics.Vector2 uv0, System.Numerics.Vector2 uv1, System.Numerics.Vector4 tint_col, System.Numerics.Vector4 border_col)
	{
		ImGuiNative.igImage((nint)tex.GetRid().Id, size, uv0, uv1, tint_col, border_col);
	}

	public static void Image(AtlasTexture tex, System.Numerics.Vector2 size)
	{
		Image(tex, size, System.Numerics.Vector4.One, System.Numerics.Vector4.Zero);
	}

	public static void Image(AtlasTexture tex, System.Numerics.Vector2 size, System.Numerics.Vector4 tint_col)
	{
		Image(tex, size, tint_col, System.Numerics.Vector4.Zero);
	}

	public static void Image(AtlasTexture tex, System.Numerics.Vector2 size, System.Numerics.Vector4 tint_col, System.Numerics.Vector4 border_col)
	{
		var (uv, uv2) = GetAtlasUVs(tex);
		ImGuiNative.igImage((nint)tex.GetRid().Id, size, uv, uv2, tint_col, border_col);
	}

	public static bool ImageButton(string str_id, Texture2D tex, System.Numerics.Vector2 size)
	{
		return ImageButton(str_id, tex, size, System.Numerics.Vector2.Zero, System.Numerics.Vector2.One, System.Numerics.Vector4.Zero, System.Numerics.Vector4.One);
	}

	public static bool ImageButton(string str_id, Texture2D tex, System.Numerics.Vector2 size, System.Numerics.Vector2 uv0)
	{
		return ImageButton(str_id, tex, size, uv0, System.Numerics.Vector2.One, System.Numerics.Vector4.Zero, System.Numerics.Vector4.One);
	}

	public static bool ImageButton(string str_id, Texture2D tex, System.Numerics.Vector2 size, System.Numerics.Vector2 uv0, System.Numerics.Vector2 uv1)
	{
		return ImageButton(str_id, tex, size, uv0, uv1, System.Numerics.Vector4.Zero, System.Numerics.Vector4.One);
	}

	public static bool ImageButton(string str_id, Texture2D tex, System.Numerics.Vector2 size, System.Numerics.Vector2 uv0, System.Numerics.Vector2 uv1, System.Numerics.Vector4 bg_col)
	{
		return ImageButton(str_id, tex, size, uv0, uv1, bg_col, System.Numerics.Vector4.One);
	}

	public static bool ImageButton(string str_id, Texture2D tex, System.Numerics.Vector2 size, System.Numerics.Vector2 uv0, System.Numerics.Vector2 uv1, System.Numerics.Vector4 bg_col, System.Numerics.Vector4 tint_col)
	{
		return ImGui.ImageButton(str_id, (nint)tex.GetRid().Id, size, uv0, uv1, bg_col, tint_col);
	}

	public static bool ImageButton(string str_id, AtlasTexture tex, System.Numerics.Vector2 size)
	{
		return ImageButton(str_id, tex, size, System.Numerics.Vector4.Zero, System.Numerics.Vector4.One);
	}

	public static bool ImageButton(string str_id, AtlasTexture tex, System.Numerics.Vector2 size, System.Numerics.Vector4 bg_col)
	{
		return ImageButton(str_id, tex, size, bg_col, System.Numerics.Vector4.One);
	}

	public static bool ImageButton(string str_id, AtlasTexture tex, System.Numerics.Vector2 size, System.Numerics.Vector4 bg_col, System.Numerics.Vector4 tint_col)
	{
		var (uv, uv2) = GetAtlasUVs(tex);
		return ImGui.ImageButton(str_id, (nint)tex.GetRid().Id, size, uv, uv2, bg_col, tint_col);
	}

	private static (System.Numerics.Vector2 uv0, System.Numerics.Vector2 uv1) GetAtlasUVs(AtlasTexture tex)
	{
		Godot.Vector2 size = tex.Atlas.GetSize();
		Godot.Vector2 vector = tex.Region.Position / size;
		Godot.Vector2 vector2 = tex.Region.End / size;
		return (uv0: new System.Numerics.Vector2(vector.X, vector.Y), uv1: new System.Numerics.Vector2(vector2.X, vector2.Y));
	}
}
