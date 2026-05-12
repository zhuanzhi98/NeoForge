using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/procedural/Generators/InstancedMeshSpawnSetting.cs")]
public class InstancedMeshSpawnSetting : Resource
{
	public new class MethodName : Resource.MethodName
	{
	}

	public new class PropertyName : Resource.PropertyName
	{
		public static readonly StringName Meshes = "Meshes";

		public static readonly StringName ScaleRange = "ScaleRange";

		public static readonly StringName AmountPerUnit = "AmountPerUnit";
	}

	public new class SignalName : Resource.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public Mesh[] Meshes;

	[Export(PropertyHint.None, "")]
	public Vector2 ScaleRange = new Vector2(1f, 1f);

	[Export(PropertyHint.None, "")]
	public Vector2I AmountPerUnit = new Vector2I(1, 3);

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.Meshes)
		{
			Meshes = VariantUtils.ConvertToSystemArrayOfGodotObject<Mesh>(in value);
			return true;
		}
		if (name == PropertyName.ScaleRange)
		{
			ScaleRange = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == PropertyName.AmountPerUnit)
		{
			AmountPerUnit = VariantUtils.ConvertTo<Vector2I>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Meshes)
		{
			GodotObject[] meshes = Meshes;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(meshes);
			return true;
		}
		if (name == PropertyName.ScaleRange)
		{
			value = VariantUtils.CreateFrom(in ScaleRange);
			return true;
		}
		if (name == PropertyName.AmountPerUnit)
		{
			value = VariantUtils.CreateFrom(in AmountPerUnit);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Array, PropertyName.Meshes, PropertyHint.TypeString, "24/17:Mesh", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector2, PropertyName.ScaleRange, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector2I, PropertyName.AmountPerUnit, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		StringName meshes = PropertyName.Meshes;
		GodotObject[] meshes2 = Meshes;
		info.AddProperty(meshes, Variant.CreateFrom(meshes2));
		info.AddProperty(PropertyName.ScaleRange, Variant.From(in ScaleRange));
		info.AddProperty(PropertyName.AmountPerUnit, Variant.From(in AmountPerUnit));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Meshes, out var value))
		{
			Meshes = value.AsGodotObjectArray<Mesh>();
		}
		if (info.TryGetProperty(PropertyName.ScaleRange, out var value2))
		{
			ScaleRange = value2.As<Vector2>();
		}
		if (info.TryGetProperty(PropertyName.AmountPerUnit, out var value3))
		{
			AmountPerUnit = value3.As<Vector2I>();
		}
	}
}
