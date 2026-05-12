using System.Numerics;
using Godot;

namespace ImGuiGodot;

public static class Widgets
{
	public static bool SubViewport(SubViewport svp)
	{
		return ImGuiGD.SubViewport(svp);
	}

	public static void Image(Texture2D tex, System.Numerics.Vector2 size)
	{
		ImGuiGD.Image(tex, size);
	}

	public static void Image(Texture2D tex, System.Numerics.Vector2 size, System.Numerics.Vector2 uv0)
	{
		ImGuiGD.Image(tex, size, uv0);
	}

	public static void Image(Texture2D tex, System.Numerics.Vector2 size, System.Numerics.Vector2 uv0, System.Numerics.Vector2 uv1)
	{
		ImGuiGD.Image(tex, size, uv0, uv1);
	}

	public static void Image(Texture2D tex, System.Numerics.Vector2 size, System.Numerics.Vector2 uv0, System.Numerics.Vector2 uv1, System.Numerics.Vector4 tint_col)
	{
		ImGuiGD.Image(tex, size, uv0, uv1, tint_col);
	}

	public static void Image(Texture2D tex, System.Numerics.Vector2 size, System.Numerics.Vector2 uv0, System.Numerics.Vector2 uv1, System.Numerics.Vector4 tint_col, System.Numerics.Vector4 border_col)
	{
		ImGuiGD.Image(tex, size, uv0, uv1, tint_col, border_col);
	}

	public static void Image(AtlasTexture tex, System.Numerics.Vector2 size)
	{
		ImGuiGD.Image(tex, size);
	}

	public static void Image(AtlasTexture tex, System.Numerics.Vector2 size, System.Numerics.Vector4 tint_col)
	{
		ImGuiGD.Image(tex, size, tint_col);
	}

	public static void Image(AtlasTexture tex, System.Numerics.Vector2 size, System.Numerics.Vector4 tint_col, System.Numerics.Vector4 border_col)
	{
		ImGuiGD.Image(tex, size, tint_col, border_col);
	}

	public static bool ImageButton(string str_id, Texture2D tex, System.Numerics.Vector2 size)
	{
		return ImGuiGD.ImageButton(str_id, tex, size);
	}

	public static bool ImageButton(string str_id, Texture2D tex, System.Numerics.Vector2 size, System.Numerics.Vector2 uv0)
	{
		return ImGuiGD.ImageButton(str_id, tex, size, uv0);
	}

	public static bool ImageButton(string str_id, Texture2D tex, System.Numerics.Vector2 size, System.Numerics.Vector2 uv0, System.Numerics.Vector2 uv1)
	{
		return ImGuiGD.ImageButton(str_id, tex, size, uv0, uv1);
	}

	public static bool ImageButton(string str_id, Texture2D tex, System.Numerics.Vector2 size, System.Numerics.Vector2 uv0, System.Numerics.Vector2 uv1, System.Numerics.Vector4 bg_col)
	{
		return ImGuiGD.ImageButton(str_id, tex, size, uv0, uv1, bg_col);
	}

	public static bool ImageButton(string str_id, Texture2D tex, System.Numerics.Vector2 size, System.Numerics.Vector2 uv0, System.Numerics.Vector2 uv1, System.Numerics.Vector4 bg_col, System.Numerics.Vector4 tint_col)
	{
		return ImGuiGD.ImageButton(str_id, tex, size, uv0, uv1, bg_col, tint_col);
	}

	public static bool ImageButton(string str_id, AtlasTexture tex, System.Numerics.Vector2 size)
	{
		return ImGuiGD.ImageButton(str_id, tex, size);
	}

	public static bool ImageButton(string str_id, AtlasTexture tex, System.Numerics.Vector2 size, System.Numerics.Vector4 bg_col)
	{
		return ImGuiGD.ImageButton(str_id, tex, size, bg_col);
	}

	public static bool ImageButton(string str_id, AtlasTexture tex, System.Numerics.Vector2 size, System.Numerics.Vector4 bg_col, System.Numerics.Vector4 tint_col)
	{
		return ImGuiGD.ImageButton(str_id, tex, size, bg_col, tint_col);
	}
}
