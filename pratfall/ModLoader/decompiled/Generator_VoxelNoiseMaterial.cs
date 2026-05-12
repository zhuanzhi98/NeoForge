using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/procedural/Generators/Generator_VoxelNoiseMaterial.cs")]
public class Generator_VoxelNoiseMaterial : ProceduralGenerator
{
	public new class MethodName : ProceduralGenerator.MethodName
	{
	}

	public new class PropertyName : ProceduralGenerator.PropertyName
	{
		public static readonly StringName Material = "Material";

		public static readonly StringName NoiseGraph = "NoiseGraph";

		public static readonly StringName Cut = "Cut";

		public static readonly StringName _masterNoiseNode = "_masterNoiseNode";

		public static readonly StringName _instancedNoiseGraph = "_instancedNoiseGraph";
	}

	public new class SignalName : ProceduralGenerator.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public MaterialConfig Material;

	[Export(PropertyHint.None, "")]
	public NoiseGraphResource NoiseGraph;

	[Export(PropertyHint.None, "")]
	public bool Cut;

	private NoiseNodeResource_Master _masterNoiseNode;

	private NoiseGraphResource _instancedNoiseGraph;

	public override void Setup(VoxelField3D field, BiomeDepthMapping biomeMapping, int seed)
	{
		if (NoiseGraph.IsValid())
		{
			_instancedNoiseGraph = NoiseGraph.CreateDuplicate();
			_masterNoiseNode = _instancedNoiseGraph.GetMasterNode();
			_masterNoiseNode.CacheNodesWithSeed(_instancedNoiseGraph, seed);
		}
	}

	public override void Generate(VoxelField3D field, ChunkSpawnType spawnType, BiomeDepthMapping biomeMapping, Vector3I pos, ref float depth, ref byte materialId)
	{
		if (!_masterNoiseNode.IsValid())
		{
			return;
		}
		float item = _masterNoiseNode.GetValue3D(_instancedNoiseGraph, pos.X, pos.Y, pos.Z, biomeMapping.MinWorldDepth).Item1;
		if (Cut)
		{
			if (depth < 0f - item)
			{
				depth = 0f - item;
				if (Material.IsValid())
				{
					materialId = Material.MaterialId;
				}
			}
		}
		else if (depth > item)
		{
			depth = item;
			if (Material.IsValid())
			{
				materialId = Material.MaterialId;
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.Material)
		{
			Material = VariantUtils.ConvertTo<MaterialConfig>(in value);
			return true;
		}
		if (name == PropertyName.NoiseGraph)
		{
			NoiseGraph = VariantUtils.ConvertTo<NoiseGraphResource>(in value);
			return true;
		}
		if (name == PropertyName.Cut)
		{
			Cut = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._masterNoiseNode)
		{
			_masterNoiseNode = VariantUtils.ConvertTo<NoiseNodeResource_Master>(in value);
			return true;
		}
		if (name == PropertyName._instancedNoiseGraph)
		{
			_instancedNoiseGraph = VariantUtils.ConvertTo<NoiseGraphResource>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Material)
		{
			value = VariantUtils.CreateFrom(in Material);
			return true;
		}
		if (name == PropertyName.NoiseGraph)
		{
			value = VariantUtils.CreateFrom(in NoiseGraph);
			return true;
		}
		if (name == PropertyName.Cut)
		{
			value = VariantUtils.CreateFrom(in Cut);
			return true;
		}
		if (name == PropertyName._masterNoiseNode)
		{
			value = VariantUtils.CreateFrom(in _masterNoiseNode);
			return true;
		}
		if (name == PropertyName._instancedNoiseGraph)
		{
			value = VariantUtils.CreateFrom(in _instancedNoiseGraph);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.Material, PropertyHint.ResourceType, "MaterialConfig", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.NoiseGraph, PropertyHint.ResourceType, "Resource", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.Cut, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName._masterNoiseNode, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._instancedNoiseGraph, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Material, Variant.From(in Material));
		info.AddProperty(PropertyName.NoiseGraph, Variant.From(in NoiseGraph));
		info.AddProperty(PropertyName.Cut, Variant.From(in Cut));
		info.AddProperty(PropertyName._masterNoiseNode, Variant.From(in _masterNoiseNode));
		info.AddProperty(PropertyName._instancedNoiseGraph, Variant.From(in _instancedNoiseGraph));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Material, out var value))
		{
			Material = value.As<MaterialConfig>();
		}
		if (info.TryGetProperty(PropertyName.NoiseGraph, out var value2))
		{
			NoiseGraph = value2.As<NoiseGraphResource>();
		}
		if (info.TryGetProperty(PropertyName.Cut, out var value3))
		{
			Cut = value3.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._masterNoiseNode, out var value4))
		{
			_masterNoiseNode = value4.As<NoiseNodeResource_Master>();
		}
		if (info.TryGetProperty(PropertyName._instancedNoiseGraph, out var value5))
		{
			_instancedNoiseGraph = value5.As<NoiseGraphResource>();
		}
	}
}
