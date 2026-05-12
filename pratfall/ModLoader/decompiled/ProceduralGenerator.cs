using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/procedural/Generators/ProceduralGenerator.cs")]
public class ProceduralGenerator : Resource
{
	public new class MethodName : Resource.MethodName
	{
	}

	public new class PropertyName : Resource.PropertyName
	{
		public static readonly StringName RunForUninitializedChunks = "RunForUninitializedChunks";

		public static readonly StringName RunForEntitySpawn = "RunForEntitySpawn";

		public static readonly StringName UseOverrideSeed = "UseOverrideSeed";

		public static readonly StringName OverrideSeed = "OverrideSeed";
	}

	public new class SignalName : Resource.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public bool RunForUninitializedChunks;

	[Export(PropertyHint.None, "")]
	public bool RunForEntitySpawn;

	[Export(PropertyHint.None, "")]
	public bool UseOverrideSeed;

	[Export(PropertyHint.None, "")]
	public int OverrideSeed;

	public virtual void Setup(VoxelField3D field, BiomeDepthMapping biomeMapping, int seed)
	{
	}

	public virtual void Generate(VoxelField3D field, ChunkSpawnType spawnType, BiomeDepthMapping biomeMapping, Vector3I pos, ref float depth, ref byte materialId)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.RunForUninitializedChunks)
		{
			RunForUninitializedChunks = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.RunForEntitySpawn)
		{
			RunForEntitySpawn = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.UseOverrideSeed)
		{
			UseOverrideSeed = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.OverrideSeed)
		{
			OverrideSeed = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.RunForUninitializedChunks)
		{
			value = VariantUtils.CreateFrom(in RunForUninitializedChunks);
			return true;
		}
		if (name == PropertyName.RunForEntitySpawn)
		{
			value = VariantUtils.CreateFrom(in RunForEntitySpawn);
			return true;
		}
		if (name == PropertyName.UseOverrideSeed)
		{
			value = VariantUtils.CreateFrom(in UseOverrideSeed);
			return true;
		}
		if (name == PropertyName.OverrideSeed)
		{
			value = VariantUtils.CreateFrom(in OverrideSeed);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Bool, PropertyName.RunForUninitializedChunks, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.RunForEntitySpawn, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.UseOverrideSeed, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.OverrideSeed, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.RunForUninitializedChunks, Variant.From(in RunForUninitializedChunks));
		info.AddProperty(PropertyName.RunForEntitySpawn, Variant.From(in RunForEntitySpawn));
		info.AddProperty(PropertyName.UseOverrideSeed, Variant.From(in UseOverrideSeed));
		info.AddProperty(PropertyName.OverrideSeed, Variant.From(in OverrideSeed));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.RunForUninitializedChunks, out var value))
		{
			RunForUninitializedChunks = value.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.RunForEntitySpawn, out var value2))
		{
			RunForEntitySpawn = value2.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.UseOverrideSeed, out var value3))
		{
			UseOverrideSeed = value3.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.OverrideSeed, out var value4))
		{
			OverrideSeed = value4.As<int>();
		}
	}
}
