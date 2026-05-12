using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/manager/DynamicParticleSystem.cs")]
public class DynamicParticleSystem : Resource
{
	public new class MethodName : Resource.MethodName
	{
	}

	public new class PropertyName : Resource.PropertyName
	{
		public static readonly StringName Meshes = "Meshes";

		public static readonly StringName NumParticles = "NumParticles";

		public static readonly StringName SpawnRadius = "SpawnRadius";

		public static readonly StringName VelocityRange = "VelocityRange";

		public static readonly StringName RandomVelocity = "RandomVelocity";

		public static readonly StringName LifeTime = "LifeTime";

		public static readonly StringName ShrinkDuration = "ShrinkDuration";

		public static readonly StringName Scale = "Scale";

		public static readonly StringName Material = "Material";
	}

	public new class SignalName : Resource.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public Mesh[] Meshes;

	[Export(PropertyHint.None, "")]
	public int NumParticles = 10;

	[Export(PropertyHint.None, "")]
	public float SpawnRadius = 1f;

	[Export(PropertyHint.None, "")]
	public Vector2 VelocityRange = new Vector2(2f, 5f);

	[Export(PropertyHint.None, "")]
	public bool RandomVelocity;

	[Export(PropertyHint.None, "")]
	public Vector2 LifeTime = new Vector2(1f, 3f);

	[Export(PropertyHint.None, "")]
	public float ShrinkDuration = 0.2f;

	[Export(PropertyHint.None, "")]
	public float Scale = 1f;

	[Export(PropertyHint.None, "")]
	public Material Material;

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.Meshes)
		{
			Meshes = VariantUtils.ConvertToSystemArrayOfGodotObject<Mesh>(in value);
			return true;
		}
		if (name == PropertyName.NumParticles)
		{
			NumParticles = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.SpawnRadius)
		{
			SpawnRadius = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.VelocityRange)
		{
			VelocityRange = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == PropertyName.RandomVelocity)
		{
			RandomVelocity = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.LifeTime)
		{
			LifeTime = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == PropertyName.ShrinkDuration)
		{
			ShrinkDuration = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.Scale)
		{
			Scale = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.Material)
		{
			Material = VariantUtils.ConvertTo<Material>(in value);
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
		if (name == PropertyName.NumParticles)
		{
			value = VariantUtils.CreateFrom(in NumParticles);
			return true;
		}
		if (name == PropertyName.SpawnRadius)
		{
			value = VariantUtils.CreateFrom(in SpawnRadius);
			return true;
		}
		if (name == PropertyName.VelocityRange)
		{
			value = VariantUtils.CreateFrom(in VelocityRange);
			return true;
		}
		if (name == PropertyName.RandomVelocity)
		{
			value = VariantUtils.CreateFrom(in RandomVelocity);
			return true;
		}
		if (name == PropertyName.LifeTime)
		{
			value = VariantUtils.CreateFrom(in LifeTime);
			return true;
		}
		if (name == PropertyName.ShrinkDuration)
		{
			value = VariantUtils.CreateFrom(in ShrinkDuration);
			return true;
		}
		if (name == PropertyName.Scale)
		{
			value = VariantUtils.CreateFrom(in Scale);
			return true;
		}
		if (name == PropertyName.Material)
		{
			value = VariantUtils.CreateFrom(in Material);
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
			new PropertyInfo(Variant.Type.Int, PropertyName.NumParticles, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.SpawnRadius, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector2, PropertyName.VelocityRange, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.RandomVelocity, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector2, PropertyName.LifeTime, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.ShrinkDuration, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.Scale, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Material, PropertyHint.ResourceType, "Material", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		StringName meshes = PropertyName.Meshes;
		GodotObject[] meshes2 = Meshes;
		info.AddProperty(meshes, Variant.CreateFrom(meshes2));
		info.AddProperty(PropertyName.NumParticles, Variant.From(in NumParticles));
		info.AddProperty(PropertyName.SpawnRadius, Variant.From(in SpawnRadius));
		info.AddProperty(PropertyName.VelocityRange, Variant.From(in VelocityRange));
		info.AddProperty(PropertyName.RandomVelocity, Variant.From(in RandomVelocity));
		info.AddProperty(PropertyName.LifeTime, Variant.From(in LifeTime));
		info.AddProperty(PropertyName.ShrinkDuration, Variant.From(in ShrinkDuration));
		info.AddProperty(PropertyName.Scale, Variant.From(in Scale));
		info.AddProperty(PropertyName.Material, Variant.From(in Material));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Meshes, out var value))
		{
			Meshes = value.AsGodotObjectArray<Mesh>();
		}
		if (info.TryGetProperty(PropertyName.NumParticles, out var value2))
		{
			NumParticles = value2.As<int>();
		}
		if (info.TryGetProperty(PropertyName.SpawnRadius, out var value3))
		{
			SpawnRadius = value3.As<float>();
		}
		if (info.TryGetProperty(PropertyName.VelocityRange, out var value4))
		{
			VelocityRange = value4.As<Vector2>();
		}
		if (info.TryGetProperty(PropertyName.RandomVelocity, out var value5))
		{
			RandomVelocity = value5.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.LifeTime, out var value6))
		{
			LifeTime = value6.As<Vector2>();
		}
		if (info.TryGetProperty(PropertyName.ShrinkDuration, out var value7))
		{
			ShrinkDuration = value7.As<float>();
		}
		if (info.TryGetProperty(PropertyName.Scale, out var value8))
		{
			Scale = value8.As<float>();
		}
		if (info.TryGetProperty(PropertyName.Material, out var value9))
		{
			Material = value9.As<Material>();
		}
	}
}
