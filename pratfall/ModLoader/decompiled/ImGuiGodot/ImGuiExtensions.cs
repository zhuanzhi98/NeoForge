using System.Numerics;
using Godot;
using ImGuiGodot.Internal;
using ImGuiNET;

namespace ImGuiGodot;

public static class ImGuiExtensions
{
	public static ImGuiKey ToImGuiKey(this Key key)
	{
		return ImGuiGodot.Internal.Input.ConvertKey(key);
	}

	public static ImGuiKey ToImGuiKey(this JoyButton button)
	{
		return ImGuiGodot.Internal.Input.ConvertJoyButton(button);
	}

	public static System.Numerics.Vector4 ToVector4(this Color color)
	{
		return new System.Numerics.Vector4(color.R, color.G, color.B, color.A);
	}

	public static System.Numerics.Vector3 ToVector3(this Color color)
	{
		return new System.Numerics.Vector3(color.R, color.G, color.B);
	}

	public static Color ToColor(this System.Numerics.Vector3 vec)
	{
		return new Color(vec.X, vec.Y, vec.Z);
	}

	public static Color ToColor(this System.Numerics.Vector4 vec)
	{
		return new Color(vec.X, vec.Y, vec.Z, vec.W);
	}

	public static void SetIniFilename(this ImGuiIOPtr io, string fileName)
	{
		ImGuiGD.SetIniFilename(fileName);
	}
}
