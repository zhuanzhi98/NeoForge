using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/procedural/Generators/Generator_SpawnPipe.cs")]
public class Generator_SpawnPipe : Generator_SpawnObjectCelled
{
	public new class MethodName : Generator_SpawnObjectCelled.MethodName
	{
	}

	public new class PropertyName : Generator_SpawnObjectCelled.PropertyName
	{
		public static readonly StringName Radius = "Radius";

		public static readonly StringName Length = "Length";

		public static readonly StringName StepSize = "StepSize";

		public static readonly StringName DirectionAxis = "DirectionAxis";

		public static readonly StringName PipeChance = "PipeChance";
	}

	public new class SignalName : Generator_SpawnObjectCelled.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public float Radius = 3f;

	[Export(PropertyHint.None, "")]
	public float Length = 30f;

	[Export(PropertyHint.None, "")]
	public float StepSize = 2f;

	[Export(PropertyHint.None, "")]
	public Vector3 DirectionAxis = new Vector3(1f, 0f, 0f);

	[Export(PropertyHint.None, "")]
	public float PipeChance = 30f;

	protected override void RunObjectSDF(Vector3I pos, Vector3I pipePos, Vector3 rotation, ref float depth)
	{
		Vector3 vector = pos - pipePos;
		vector = new Basis(Quaternion.FromEuler(new Vector3(Mathf.DegToRad(rotation.X), Mathf.DegToRad(rotation.Y), Mathf.DegToRad(rotation.Z)))).Inverse() * vector;
		float num = Length * 0.5f;
		float z = Mathf.Clamp(vector.Z, 0f - num, num);
		Vector3 vector2 = new Vector3(0f, 0f, z);
		float num2 = (vector - vector2).Length() - Radius;
		depth = VoxelField3D.SmoothMax(depth, 0f - num2, 0.5f);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.Radius)
		{
			Radius = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.Length)
		{
			Length = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.StepSize)
		{
			StepSize = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.DirectionAxis)
		{
			DirectionAxis = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == PropertyName.PipeChance)
		{
			PipeChance = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Radius)
		{
			value = VariantUtils.CreateFrom(in Radius);
			return true;
		}
		if (name == PropertyName.Length)
		{
			value = VariantUtils.CreateFrom(in Length);
			return true;
		}
		if (name == PropertyName.StepSize)
		{
			value = VariantUtils.CreateFrom(in StepSize);
			return true;
		}
		if (name == PropertyName.DirectionAxis)
		{
			value = VariantUtils.CreateFrom(in DirectionAxis);
			return true;
		}
		if (name == PropertyName.PipeChance)
		{
			value = VariantUtils.CreateFrom(in PipeChance);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, PropertyName.Radius, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.Length, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.StepSize, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector3, PropertyName.DirectionAxis, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.PipeChance, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Radius, Variant.From(in Radius));
		info.AddProperty(PropertyName.Length, Variant.From(in Length));
		info.AddProperty(PropertyName.StepSize, Variant.From(in StepSize));
		info.AddProperty(PropertyName.DirectionAxis, Variant.From(in DirectionAxis));
		info.AddProperty(PropertyName.PipeChance, Variant.From(in PipeChance));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Radius, out var value))
		{
			Radius = value.As<float>();
		}
		if (info.TryGetProperty(PropertyName.Length, out var value2))
		{
			Length = value2.As<float>();
		}
		if (info.TryGetProperty(PropertyName.StepSize, out var value3))
		{
			StepSize = value3.As<float>();
		}
		if (info.TryGetProperty(PropertyName.DirectionAxis, out var value4))
		{
			DirectionAxis = value4.As<Vector3>();
		}
		if (info.TryGetProperty(PropertyName.PipeChance, out var value5))
		{
			PipeChance = value5.As<float>();
		}
	}
}
