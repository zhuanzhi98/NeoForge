using System.ComponentModel;
using Godot;
using Godot.Bridge;

[Tool]
[GlobalClass]
[ScriptPath("res://addons/tdd_noise_graph/NoiseNodeResource_Abs.cs")]
public class NoiseNodeResource_Abs : NoiseNodeResource_OneInputOneOutput
{
	public new class MethodName : NoiseNodeResource_OneInputOneOutput.MethodName
	{
	}

	public new class PropertyName : NoiseNodeResource_OneInputOneOutput.PropertyName
	{
	}

	public new class SignalName : NoiseNodeResource_OneInputOneOutput.SignalName
	{
	}

	public NoiseNodeResource_Abs()
	{
		base.TypeName = "Abs";
	}

	public override (float, float) GetValue2D(NoiseGraphResource noiseGraph, float x, float y, float z)
	{
		var (s, item) = GetValue3DOfInputIndex(noiseGraph, 0, x, y, z, 0f);
		return (Mathf.Abs(s), item);
	}

	public override (float, float) GetValue3D(NoiseGraphResource noiseGraph, float x, float y, float z, float yBiomeOffset)
	{
		var (s, item) = GetValue3DOfInputIndex(noiseGraph, 0, x, y, z, yBiomeOffset);
		return (Mathf.Abs(s), item);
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
