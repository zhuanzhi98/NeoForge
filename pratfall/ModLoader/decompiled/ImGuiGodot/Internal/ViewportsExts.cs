using System.Numerics;
using Godot;

namespace ImGuiGodot.Internal;

internal static class ViewportsExts
{
	internal static System.Numerics.Vector2 ToImVec2(this Vector2I v)
	{
		return new System.Numerics.Vector2(v.X, v.Y);
	}

	internal static Vector2I ToVector2I(this System.Numerics.Vector2 v)
	{
		return new Vector2I((int)v.X, (int)v.Y);
	}
}
