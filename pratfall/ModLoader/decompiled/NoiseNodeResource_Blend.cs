using System.ComponentModel;
using Godot;
using Godot.Bridge;

[Tool]
[GlobalClass]
[ScriptPath("res://addons/tdd_noise_graph/NoiseNodeResource_Blend.cs")]
public class NoiseNodeResource_Blend : NoiseNodeResource_TwoInputOneOutput
{
	public new class MethodName : NoiseNodeResource_TwoInputOneOutput.MethodName
	{
	}

	public new class PropertyName : NoiseNodeResource_TwoInputOneOutput.PropertyName
	{
	}

	public new class SignalName : NoiseNodeResource_TwoInputOneOutput.SignalName
	{
	}

	public NoiseNodeResource_Blend()
	{
		base.TypeName = "Blend";
	}

	public override (float, float) GetValue2D(NoiseGraphResource noiseGraph, float x, float y, float z)
	{
		var (num, item) = GetValue3DOfInputIndex(noiseGraph, 0, x, y, z, 0f);
		var (num2, item2) = GetValue3DOfInputIndex(noiseGraph, 1, x, y, z, 0f);
		if (num > 0f && num2 <= 0f)
		{
			return (num, item);
		}
		if (num2 > 0f && num <= 0f)
		{
			return (num2, item2);
		}
		return ((num + num2) / 2f, item);
	}

	public override (float, float) GetValue3D(NoiseGraphResource noiseGraph, float x, float y, float z, float yBiomeOffset)
	{
		var (num, item) = GetValue3DOfInputIndex(noiseGraph, 0, x, y, z, yBiomeOffset);
		var (num2, item2) = GetValue3DOfInputIndex(noiseGraph, 1, x, y, z, yBiomeOffset);
		if (num > 0f && num2 <= 0f)
		{
			return (num, item);
		}
		if (num2 > 0f && num <= 0f)
		{
			return (num2, item2);
		}
		return ((num + num2) / 2f, item);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
	}
}
