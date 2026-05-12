using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/procedural/Generators/Generator_VoxelOverride.cs")]
public class Generator_VoxelOverride : ProceduralGenerator
{
	public new class MethodName : ProceduralGenerator.MethodName
	{
	}

	public new class PropertyName : ProceduralGenerator.PropertyName
	{
		public static readonly StringName NoiseGraph = "NoiseGraph";

		public static readonly StringName ValidRange = "ValidRange";

		public static readonly StringName _instancedNoiseGraph = "_instancedNoiseGraph";

		public static readonly StringName _masterNoiseNode = "_masterNoiseNode";

		public static readonly StringName _seed = "_seed";
	}

	public new class SignalName : ProceduralGenerator.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public NoiseGraphResource NoiseGraph;

	[Export(PropertyHint.None, "")]
	public Vector2 ValidRange = new Vector2(-1f, 1f);

	private NoiseGraphResource _instancedNoiseGraph;

	private NoiseNodeResource_Master _masterNoiseNode;

	protected int _seed;

	public override void Setup(VoxelField3D field, BiomeDepthMapping biomeMapping, int seed)
	{
		_seed = seed;
		if (NoiseGraph.IsValid())
		{
			_instancedNoiseGraph = NoiseGraph.CreateDuplicate();
			_masterNoiseNode = _instancedNoiseGraph.GetMasterNode();
			_masterNoiseNode.CacheNodesWithSeed(_instancedNoiseGraph, seed);
		}
	}

	public override void Generate(VoxelField3D field, ChunkSpawnType spawnType, BiomeDepthMapping biomeMapping, Vector3I pos, ref float depth, ref byte materialId)
	{
		base.Generate(field, spawnType, biomeMapping, pos, ref depth, ref materialId);
		var (num, num2) = _masterNoiseNode.GetValue3D(_instancedNoiseGraph, pos.X, pos.Y, pos.Z, biomeMapping.MinWorldDepth);
		if (num >= ValidRange.X && num <= ValidRange.Y)
		{
			depth = 0f - num;
			materialId = (byte)num2;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.NoiseGraph)
		{
			NoiseGraph = VariantUtils.ConvertTo<NoiseGraphResource>(in value);
			return true;
		}
		if (name == PropertyName.ValidRange)
		{
			ValidRange = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == PropertyName._instancedNoiseGraph)
		{
			_instancedNoiseGraph = VariantUtils.ConvertTo<NoiseGraphResource>(in value);
			return true;
		}
		if (name == PropertyName._masterNoiseNode)
		{
			_masterNoiseNode = VariantUtils.ConvertTo<NoiseNodeResource_Master>(in value);
			return true;
		}
		if (name == PropertyName._seed)
		{
			_seed = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.NoiseGraph)
		{
			value = VariantUtils.CreateFrom(in NoiseGraph);
			return true;
		}
		if (name == PropertyName.ValidRange)
		{
			value = VariantUtils.CreateFrom(in ValidRange);
			return true;
		}
		if (name == PropertyName._instancedNoiseGraph)
		{
			value = VariantUtils.CreateFrom(in _instancedNoiseGraph);
			return true;
		}
		if (name == PropertyName._masterNoiseNode)
		{
			value = VariantUtils.CreateFrom(in _masterNoiseNode);
			return true;
		}
		if (name == PropertyName._seed)
		{
			value = VariantUtils.CreateFrom(in _seed);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.NoiseGraph, PropertyHint.ResourceType, "Resource", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector2, PropertyName.ValidRange, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName._instancedNoiseGraph, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._masterNoiseNode, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName._seed, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.NoiseGraph, Variant.From(in NoiseGraph));
		info.AddProperty(PropertyName.ValidRange, Variant.From(in ValidRange));
		info.AddProperty(PropertyName._instancedNoiseGraph, Variant.From(in _instancedNoiseGraph));
		info.AddProperty(PropertyName._masterNoiseNode, Variant.From(in _masterNoiseNode));
		info.AddProperty(PropertyName._seed, Variant.From(in _seed));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.NoiseGraph, out var value))
		{
			NoiseGraph = value.As<NoiseGraphResource>();
		}
		if (info.TryGetProperty(PropertyName.ValidRange, out var value2))
		{
			ValidRange = value2.As<Vector2>();
		}
		if (info.TryGetProperty(PropertyName._instancedNoiseGraph, out var value3))
		{
			_instancedNoiseGraph = value3.As<NoiseGraphResource>();
		}
		if (info.TryGetProperty(PropertyName._masterNoiseNode, out var value4))
		{
			_masterNoiseNode = value4.As<NoiseNodeResource_Master>();
		}
		if (info.TryGetProperty(PropertyName._seed, out var value5))
		{
			_seed = value5.As<int>();
		}
	}
}
