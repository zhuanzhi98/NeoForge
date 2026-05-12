using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/procedural/BiomeDepthMapping.cs")]
public class BiomeDepthMapping : Resource
{
	public new class MethodName : Resource.MethodName
	{
	}

	public new class PropertyName : Resource.PropertyName
	{
		public static readonly StringName Depth = "Depth";

		public static readonly StringName Biome = "Biome";

		public static readonly StringName IsMarkedAsBiome = "IsMarkedAsBiome";

		public static readonly StringName ScaleWithCustomGame = "ScaleWithCustomGame";

		public static readonly StringName CountInTotalDepth = "CountInTotalDepth";

		public static readonly StringName DisableInInfiniteMode = "DisableInInfiniteMode";

		public static readonly StringName MinWorldDepth = "MinWorldDepth";

		public static readonly StringName MaxWorldDepth = "MaxWorldDepth";

		public static readonly StringName ModifiedDepth = "ModifiedDepth";
	}

	public new class SignalName : Resource.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public int Depth;

	[Export(PropertyHint.None, "")]
	public BiomeConfig Biome;

	[Export(PropertyHint.None, "")]
	public bool IsMarkedAsBiome = true;

	[Export(PropertyHint.None, "")]
	public bool ScaleWithCustomGame = true;

	[Export(PropertyHint.None, "")]
	public bool CountInTotalDepth = true;

	[Export(PropertyHint.None, "")]
	public bool DisableInInfiniteMode;

	public int MinWorldDepth;

	public int MaxWorldDepth;

	public int ModifiedDepth;

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.Depth)
		{
			Depth = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.Biome)
		{
			Biome = VariantUtils.ConvertTo<BiomeConfig>(in value);
			return true;
		}
		if (name == PropertyName.IsMarkedAsBiome)
		{
			IsMarkedAsBiome = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.ScaleWithCustomGame)
		{
			ScaleWithCustomGame = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.CountInTotalDepth)
		{
			CountInTotalDepth = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.DisableInInfiniteMode)
		{
			DisableInInfiniteMode = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.MinWorldDepth)
		{
			MinWorldDepth = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.MaxWorldDepth)
		{
			MaxWorldDepth = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.ModifiedDepth)
		{
			ModifiedDepth = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Depth)
		{
			value = VariantUtils.CreateFrom(in Depth);
			return true;
		}
		if (name == PropertyName.Biome)
		{
			value = VariantUtils.CreateFrom(in Biome);
			return true;
		}
		if (name == PropertyName.IsMarkedAsBiome)
		{
			value = VariantUtils.CreateFrom(in IsMarkedAsBiome);
			return true;
		}
		if (name == PropertyName.ScaleWithCustomGame)
		{
			value = VariantUtils.CreateFrom(in ScaleWithCustomGame);
			return true;
		}
		if (name == PropertyName.CountInTotalDepth)
		{
			value = VariantUtils.CreateFrom(in CountInTotalDepth);
			return true;
		}
		if (name == PropertyName.DisableInInfiniteMode)
		{
			value = VariantUtils.CreateFrom(in DisableInInfiniteMode);
			return true;
		}
		if (name == PropertyName.MinWorldDepth)
		{
			value = VariantUtils.CreateFrom(in MinWorldDepth);
			return true;
		}
		if (name == PropertyName.MaxWorldDepth)
		{
			value = VariantUtils.CreateFrom(in MaxWorldDepth);
			return true;
		}
		if (name == PropertyName.ModifiedDepth)
		{
			value = VariantUtils.CreateFrom(in ModifiedDepth);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, PropertyName.Depth, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Biome, PropertyHint.ResourceType, "BiomeConfig", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.IsMarkedAsBiome, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.ScaleWithCustomGame, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.CountInTotalDepth, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.DisableInInfiniteMode, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.MinWorldDepth, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName.MaxWorldDepth, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName.ModifiedDepth, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Depth, Variant.From(in Depth));
		info.AddProperty(PropertyName.Biome, Variant.From(in Biome));
		info.AddProperty(PropertyName.IsMarkedAsBiome, Variant.From(in IsMarkedAsBiome));
		info.AddProperty(PropertyName.ScaleWithCustomGame, Variant.From(in ScaleWithCustomGame));
		info.AddProperty(PropertyName.CountInTotalDepth, Variant.From(in CountInTotalDepth));
		info.AddProperty(PropertyName.DisableInInfiniteMode, Variant.From(in DisableInInfiniteMode));
		info.AddProperty(PropertyName.MinWorldDepth, Variant.From(in MinWorldDepth));
		info.AddProperty(PropertyName.MaxWorldDepth, Variant.From(in MaxWorldDepth));
		info.AddProperty(PropertyName.ModifiedDepth, Variant.From(in ModifiedDepth));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Depth, out var value))
		{
			Depth = value.As<int>();
		}
		if (info.TryGetProperty(PropertyName.Biome, out var value2))
		{
			Biome = value2.As<BiomeConfig>();
		}
		if (info.TryGetProperty(PropertyName.IsMarkedAsBiome, out var value3))
		{
			IsMarkedAsBiome = value3.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.ScaleWithCustomGame, out var value4))
		{
			ScaleWithCustomGame = value4.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.CountInTotalDepth, out var value5))
		{
			CountInTotalDepth = value5.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.DisableInInfiniteMode, out var value6))
		{
			DisableInInfiniteMode = value6.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.MinWorldDepth, out var value7))
		{
			MinWorldDepth = value7.As<int>();
		}
		if (info.TryGetProperty(PropertyName.MaxWorldDepth, out var value8))
		{
			MaxWorldDepth = value8.As<int>();
		}
		if (info.TryGetProperty(PropertyName.ModifiedDepth, out var value9))
		{
			ModifiedDepth = value9.As<int>();
		}
	}
}
