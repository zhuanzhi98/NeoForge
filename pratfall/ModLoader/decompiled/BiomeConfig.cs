using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/procedural/Generators/BiomeConfig.cs")]
public class BiomeConfig : Resource
{
	public new class MethodName : Resource.MethodName
	{
	}

	public new class PropertyName : Resource.PropertyName
	{
		public static readonly StringName Name = "Name";

		public static readonly StringName Generators = "Generators";

		public static readonly StringName NoiseGraph = "NoiseGraph";

		public static readonly StringName Environment = "Environment";

		public static readonly StringName BackgroundTexture = "BackgroundTexture";

		public static readonly StringName BackgroundTextureColor = "BackgroundTextureColor";

		public static readonly StringName FlareLightColor = "FlareLightColor";

		public static readonly StringName AmbientLight = "AmbientLight";

		public static readonly StringName AmbientParticlesScene = "AmbientParticlesScene";

		public static readonly StringName DefaultBiomeMaterial = "DefaultBiomeMaterial";

		public static readonly StringName AllowWormSpawn = "AllowWormSpawn";

		public static readonly StringName MusicType = "MusicType";

		public static readonly StringName CachedNode = "CachedNode";
	}

	public new class SignalName : Resource.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public string Name;

	[Export(PropertyHint.None, "")]
	public ProceduralGenerator[] Generators;

	[Export(PropertyHint.None, "")]
	public NoiseGraphResource NoiseGraph;

	[Export(PropertyHint.None, "")]
	public Environment Environment;

	[Export(PropertyHint.None, "")]
	public Texture2D BackgroundTexture;

	[Export(PropertyHint.None, "")]
	public Color BackgroundTextureColor = Colors.White;

	[Export(PropertyHint.None, "")]
	public Color FlareLightColor = Colors.White;

	[Export(PropertyHint.None, "")]
	public Color AmbientLight = Colors.Black;

	[Export(PropertyHint.None, "")]
	public PackedScene AmbientParticlesScene;

	[Export(PropertyHint.None, "")]
	public MaterialConfig DefaultBiomeMaterial;

	[Export(PropertyHint.None, "")]
	public bool AllowWormSpawn = true;

	[Export(PropertyHint.None, "")]
	public MusicType MusicType;

	public NoiseNodeResource CachedNode;

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.Name)
		{
			Name = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == PropertyName.Generators)
		{
			Generators = VariantUtils.ConvertToSystemArrayOfGodotObject<ProceduralGenerator>(in value);
			return true;
		}
		if (name == PropertyName.NoiseGraph)
		{
			NoiseGraph = VariantUtils.ConvertTo<NoiseGraphResource>(in value);
			return true;
		}
		if (name == PropertyName.Environment)
		{
			Environment = VariantUtils.ConvertTo<Environment>(in value);
			return true;
		}
		if (name == PropertyName.BackgroundTexture)
		{
			BackgroundTexture = VariantUtils.ConvertTo<Texture2D>(in value);
			return true;
		}
		if (name == PropertyName.BackgroundTextureColor)
		{
			BackgroundTextureColor = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == PropertyName.FlareLightColor)
		{
			FlareLightColor = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == PropertyName.AmbientLight)
		{
			AmbientLight = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == PropertyName.AmbientParticlesScene)
		{
			AmbientParticlesScene = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.DefaultBiomeMaterial)
		{
			DefaultBiomeMaterial = VariantUtils.ConvertTo<MaterialConfig>(in value);
			return true;
		}
		if (name == PropertyName.AllowWormSpawn)
		{
			AllowWormSpawn = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.MusicType)
		{
			MusicType = VariantUtils.ConvertTo<MusicType>(in value);
			return true;
		}
		if (name == PropertyName.CachedNode)
		{
			CachedNode = VariantUtils.ConvertTo<NoiseNodeResource>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Name)
		{
			value = VariantUtils.CreateFrom(in Name);
			return true;
		}
		if (name == PropertyName.Generators)
		{
			GodotObject[] generators = Generators;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(generators);
			return true;
		}
		if (name == PropertyName.NoiseGraph)
		{
			value = VariantUtils.CreateFrom(in NoiseGraph);
			return true;
		}
		if (name == PropertyName.Environment)
		{
			value = VariantUtils.CreateFrom(in Environment);
			return true;
		}
		if (name == PropertyName.BackgroundTexture)
		{
			value = VariantUtils.CreateFrom(in BackgroundTexture);
			return true;
		}
		if (name == PropertyName.BackgroundTextureColor)
		{
			value = VariantUtils.CreateFrom(in BackgroundTextureColor);
			return true;
		}
		if (name == PropertyName.FlareLightColor)
		{
			value = VariantUtils.CreateFrom(in FlareLightColor);
			return true;
		}
		if (name == PropertyName.AmbientLight)
		{
			value = VariantUtils.CreateFrom(in AmbientLight);
			return true;
		}
		if (name == PropertyName.AmbientParticlesScene)
		{
			value = VariantUtils.CreateFrom(in AmbientParticlesScene);
			return true;
		}
		if (name == PropertyName.DefaultBiomeMaterial)
		{
			value = VariantUtils.CreateFrom(in DefaultBiomeMaterial);
			return true;
		}
		if (name == PropertyName.AllowWormSpawn)
		{
			value = VariantUtils.CreateFrom(in AllowWormSpawn);
			return true;
		}
		if (name == PropertyName.MusicType)
		{
			value = VariantUtils.CreateFrom(in MusicType);
			return true;
		}
		if (name == PropertyName.CachedNode)
		{
			value = VariantUtils.CreateFrom(in CachedNode);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.String, PropertyName.Name, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Array, PropertyName.Generators, PropertyHint.TypeString, "24/17:ProceduralGenerator", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.NoiseGraph, PropertyHint.ResourceType, "Resource", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Environment, PropertyHint.ResourceType, "Environment", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.BackgroundTexture, PropertyHint.ResourceType, "Texture2D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Color, PropertyName.BackgroundTextureColor, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Color, PropertyName.FlareLightColor, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Color, PropertyName.AmbientLight, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.AmbientParticlesScene, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.DefaultBiomeMaterial, PropertyHint.ResourceType, "MaterialConfig", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.AllowWormSpawn, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.MusicType, PropertyHint.Enum, "None,Menu,CaveBiome1,CaveBiome2,CaveBiome3,CaveBiome4,EndScreen", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.CachedNode, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Name, Variant.From(in Name));
		StringName generators = PropertyName.Generators;
		GodotObject[] generators2 = Generators;
		info.AddProperty(generators, Variant.CreateFrom(generators2));
		info.AddProperty(PropertyName.NoiseGraph, Variant.From(in NoiseGraph));
		info.AddProperty(PropertyName.Environment, Variant.From(in Environment));
		info.AddProperty(PropertyName.BackgroundTexture, Variant.From(in BackgroundTexture));
		info.AddProperty(PropertyName.BackgroundTextureColor, Variant.From(in BackgroundTextureColor));
		info.AddProperty(PropertyName.FlareLightColor, Variant.From(in FlareLightColor));
		info.AddProperty(PropertyName.AmbientLight, Variant.From(in AmbientLight));
		info.AddProperty(PropertyName.AmbientParticlesScene, Variant.From(in AmbientParticlesScene));
		info.AddProperty(PropertyName.DefaultBiomeMaterial, Variant.From(in DefaultBiomeMaterial));
		info.AddProperty(PropertyName.AllowWormSpawn, Variant.From(in AllowWormSpawn));
		info.AddProperty(PropertyName.MusicType, Variant.From(in MusicType));
		info.AddProperty(PropertyName.CachedNode, Variant.From(in CachedNode));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Name, out var value))
		{
			Name = value.As<string>();
		}
		if (info.TryGetProperty(PropertyName.Generators, out var value2))
		{
			Generators = value2.AsGodotObjectArray<ProceduralGenerator>();
		}
		if (info.TryGetProperty(PropertyName.NoiseGraph, out var value3))
		{
			NoiseGraph = value3.As<NoiseGraphResource>();
		}
		if (info.TryGetProperty(PropertyName.Environment, out var value4))
		{
			Environment = value4.As<Environment>();
		}
		if (info.TryGetProperty(PropertyName.BackgroundTexture, out var value5))
		{
			BackgroundTexture = value5.As<Texture2D>();
		}
		if (info.TryGetProperty(PropertyName.BackgroundTextureColor, out var value6))
		{
			BackgroundTextureColor = value6.As<Color>();
		}
		if (info.TryGetProperty(PropertyName.FlareLightColor, out var value7))
		{
			FlareLightColor = value7.As<Color>();
		}
		if (info.TryGetProperty(PropertyName.AmbientLight, out var value8))
		{
			AmbientLight = value8.As<Color>();
		}
		if (info.TryGetProperty(PropertyName.AmbientParticlesScene, out var value9))
		{
			AmbientParticlesScene = value9.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.DefaultBiomeMaterial, out var value10))
		{
			DefaultBiomeMaterial = value10.As<MaterialConfig>();
		}
		if (info.TryGetProperty(PropertyName.AllowWormSpawn, out var value11))
		{
			AllowWormSpawn = value11.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.MusicType, out var value12))
		{
			MusicType = value12.As<MusicType>();
		}
		if (info.TryGetProperty(PropertyName.CachedNode, out var value13))
		{
			CachedNode = value13.As<NoiseNodeResource>();
		}
	}
}
