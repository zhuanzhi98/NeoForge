using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/procedural/Generators/Generator_SpawnObjectBase.cs")]
public abstract class Generator_SpawnObjectBase : ProceduralGenerator
{
	public new class MethodName : ProceduralGenerator.MethodName
	{
		public static readonly StringName GetChance = "GetChance";
	}

	public new class PropertyName : ProceduralGenerator.PropertyName
	{
		public static readonly StringName RunOnMainThread = "RunOnMainThread";

		public static readonly StringName ReadsNormal = "ReadsNormal";

		public static readonly StringName DepthRange = "DepthRange";

		public static readonly StringName MinYDepth = "MinYDepth";

		public static readonly StringName MaxDepthFromBottom = "MaxDepthFromBottom";

		public static readonly StringName NoiseGraph = "NoiseGraph";

		public static readonly StringName Chance = "Chance";

		public static readonly StringName DrawNoiseDebug = "DrawNoiseDebug";

		public static readonly StringName DrawSpawnDebug = "DrawSpawnDebug";

		public static readonly StringName RadiusToSetMaterial = "RadiusToSetMaterial";

		public static readonly StringName MaterialToPlaceAround = "MaterialToPlaceAround";

		public static readonly StringName NormalRestrictionVector = "NormalRestrictionVector";

		public static readonly StringName NormalRestrictionDotRange = "NormalRestrictionDotRange";

		public static readonly StringName _masterNoiseNode = "_masterNoiseNode";

		public static readonly StringName _seed = "_seed";

		public static readonly StringName _instancedNoiseGraph = "_instancedNoiseGraph";

		public static readonly StringName _biomeLength = "_biomeLength";
	}

	public new class SignalName : ProceduralGenerator.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public Vector2 DepthRange = new Vector2(-0.3f, 0f);

	[Export(PropertyHint.None, "")]
	public float MinYDepth = -100000f;

	[Export(PropertyHint.None, "")]
	public float MaxDepthFromBottom = -100000f;

	[Export(PropertyHint.None, "")]
	public NoiseGraphResource NoiseGraph;

	[Export(PropertyHint.None, "")]
	public float Chance = 100f;

	[Export(PropertyHint.None, "")]
	public bool DrawNoiseDebug;

	[Export(PropertyHint.None, "")]
	public bool DrawSpawnDebug;

	[Export(PropertyHint.None, "")]
	public int RadiusToSetMaterial;

	[Export(PropertyHint.None, "")]
	public MaterialConfig MaterialToPlaceAround;

	[Export(PropertyHint.None, "")]
	public Vector3 NormalRestrictionVector = Vector3.Zero;

	[Export(PropertyHint.None, "")]
	public Vector2 NormalRestrictionDotRange = Vector2.Zero;

	private NoiseNodeResource_MasterSelect _masterNoiseNode;

	protected int _seed;

	private NoiseGraphResource _instancedNoiseGraph;

	private CustomGameSettingsBiomeLength _biomeLength;

	protected virtual bool RunOnMainThread => true;

	protected virtual bool ReadsNormal => false;

	public override void Setup(VoxelField3D field, BiomeDepthMapping biomeMapping, int seed)
	{
		_seed = seed;
		if (NoiseGraph.IsValid())
		{
			_instancedNoiseGraph = NoiseGraph.CreateDuplicate();
			_masterNoiseNode = _instancedNoiseGraph.GetMasterNode() as NoiseNodeResource_MasterSelect;
			_masterNoiseNode.CacheNodesWithSeed(_instancedNoiseGraph, seed);
		}
		_biomeLength = CustomGameManager.GetGameSettings(CustomGameSettings.BiomeLength, CustomGameSettingsBiomeLength.Default);
	}

	protected virtual void SpawnObject(VoxelField3D field, ChunkSpawnType spawnType, BiomeDepthMapping biomeMapping, Vector3I pos, float depth, byte materialId, Vector3 normal)
	{
	}

	protected virtual void SpawnObjectInThread(VoxelField3D field, ChunkSpawnType spawnType, BiomeDepthMapping biomeMapping, Vector3I pos, ref float depth, ref byte materialId)
	{
		if (RadiusToSetMaterial > 0)
		{
			materialId = MaterialToPlaceAround.MaterialId;
		}
	}

	private void DrawDebugNoise(VoxelField3D field, Vector3I pos)
	{
	}

	protected virtual bool ShouldQueueOnMainThread(VoxelField3D field, ChunkSpawnType spawnType, BiomeDepthMapping biomeMapping, Vector3I pos, float depth, byte materialId, Vector3 normal)
	{
		return true;
	}

	protected virtual float GetChance()
	{
		return Chance;
	}

	public override void Generate(VoxelField3D field, ChunkSpawnType spawnType, BiomeDepthMapping biomeMapping, Vector3I pos, ref float depth, ref byte materialId)
	{
		float num = -pos.Y - biomeMapping.MinWorldDepth;
		if (num <= MinYDepth || (num >= (float)biomeMapping.ModifiedDepth - MaxDepthFromBottom && _biomeLength != CustomGameSettingsBiomeLength.Infinite))
		{
			return;
		}
		if (DrawNoiseDebug)
		{
			DrawDebugNoise(field, pos);
		}
		if (depth < DepthRange.X || depth > DepthRange.Y)
		{
			return;
		}
		bool flag = (float)new Pcg32(ProceduralCaveComponent.GetPositionSeed(pos, _seed)).Next(0, 10000) / 100f < GetChance();
		if (_masterNoiseNode.IsValid() && !_masterNoiseNode.GetValue3DSelect(_instancedNoiseGraph, pos.X, pos.Y, pos.Z, biomeMapping.MinWorldDepth))
		{
			flag = false;
		}
		Vector3 normal = Vector3.Zero;
		if (flag && !NormalRestrictionVector.IsZeroApprox())
		{
			normal = field.VoxelNormalFunction(pos.X, pos.Y, pos.Z);
			float num2 = normal.Dot(NormalRestrictionVector);
			if (num2 < NormalRestrictionDotRange.X || num2 > NormalRestrictionDotRange.Y)
			{
				flag = false;
			}
		}
		if (!flag)
		{
			return;
		}
		if (ReadsNormal && normal.IsZeroApprox())
		{
			normal = field.VoxelNormalFunction(pos.X, pos.Y, pos.Z);
		}
		SpawnObjectInThread(field, spawnType, biomeMapping, pos, ref depth, ref materialId);
		if (RunOnMainThread && ShouldQueueOnMainThread(field, spawnType, biomeMapping, pos, depth, materialId, normal))
		{
			float depthCopy = depth;
			byte materialIdCopy = materialId;
			BudgetWorker.Instance.Enqueue(delegate
			{
				SpawnObject(field, spawnType, biomeMapping, pos, depthCopy, materialIdCopy, normal);
			});
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(1)
		{
			new MethodInfo(MethodName.GetChance, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.GetChance && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<float>(GetChance());
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName.GetChance)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.DepthRange)
		{
			DepthRange = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == PropertyName.MinYDepth)
		{
			MinYDepth = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.MaxDepthFromBottom)
		{
			MaxDepthFromBottom = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.NoiseGraph)
		{
			NoiseGraph = VariantUtils.ConvertTo<NoiseGraphResource>(in value);
			return true;
		}
		if (name == PropertyName.Chance)
		{
			Chance = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.DrawNoiseDebug)
		{
			DrawNoiseDebug = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.DrawSpawnDebug)
		{
			DrawSpawnDebug = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.RadiusToSetMaterial)
		{
			RadiusToSetMaterial = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.MaterialToPlaceAround)
		{
			MaterialToPlaceAround = VariantUtils.ConvertTo<MaterialConfig>(in value);
			return true;
		}
		if (name == PropertyName.NormalRestrictionVector)
		{
			NormalRestrictionVector = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == PropertyName.NormalRestrictionDotRange)
		{
			NormalRestrictionDotRange = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == PropertyName._masterNoiseNode)
		{
			_masterNoiseNode = VariantUtils.ConvertTo<NoiseNodeResource_MasterSelect>(in value);
			return true;
		}
		if (name == PropertyName._seed)
		{
			_seed = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName._instancedNoiseGraph)
		{
			_instancedNoiseGraph = VariantUtils.ConvertTo<NoiseGraphResource>(in value);
			return true;
		}
		if (name == PropertyName._biomeLength)
		{
			_biomeLength = VariantUtils.ConvertTo<CustomGameSettingsBiomeLength>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		bool from;
		if (name == PropertyName.RunOnMainThread)
		{
			from = RunOnMainThread;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == PropertyName.ReadsNormal)
		{
			from = ReadsNormal;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == PropertyName.DepthRange)
		{
			value = VariantUtils.CreateFrom(in DepthRange);
			return true;
		}
		if (name == PropertyName.MinYDepth)
		{
			value = VariantUtils.CreateFrom(in MinYDepth);
			return true;
		}
		if (name == PropertyName.MaxDepthFromBottom)
		{
			value = VariantUtils.CreateFrom(in MaxDepthFromBottom);
			return true;
		}
		if (name == PropertyName.NoiseGraph)
		{
			value = VariantUtils.CreateFrom(in NoiseGraph);
			return true;
		}
		if (name == PropertyName.Chance)
		{
			value = VariantUtils.CreateFrom(in Chance);
			return true;
		}
		if (name == PropertyName.DrawNoiseDebug)
		{
			value = VariantUtils.CreateFrom(in DrawNoiseDebug);
			return true;
		}
		if (name == PropertyName.DrawSpawnDebug)
		{
			value = VariantUtils.CreateFrom(in DrawSpawnDebug);
			return true;
		}
		if (name == PropertyName.RadiusToSetMaterial)
		{
			value = VariantUtils.CreateFrom(in RadiusToSetMaterial);
			return true;
		}
		if (name == PropertyName.MaterialToPlaceAround)
		{
			value = VariantUtils.CreateFrom(in MaterialToPlaceAround);
			return true;
		}
		if (name == PropertyName.NormalRestrictionVector)
		{
			value = VariantUtils.CreateFrom(in NormalRestrictionVector);
			return true;
		}
		if (name == PropertyName.NormalRestrictionDotRange)
		{
			value = VariantUtils.CreateFrom(in NormalRestrictionDotRange);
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
		if (name == PropertyName._instancedNoiseGraph)
		{
			value = VariantUtils.CreateFrom(in _instancedNoiseGraph);
			return true;
		}
		if (name == PropertyName._biomeLength)
		{
			value = VariantUtils.CreateFrom(in _biomeLength);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Vector2, PropertyName.DepthRange, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.MinYDepth, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.MaxDepthFromBottom, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.NoiseGraph, PropertyHint.ResourceType, "Resource", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.Chance, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.DrawNoiseDebug, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.DrawSpawnDebug, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.RadiusToSetMaterial, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.MaterialToPlaceAround, PropertyHint.ResourceType, "MaterialConfig", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector3, PropertyName.NormalRestrictionVector, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector2, PropertyName.NormalRestrictionDotRange, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName._masterNoiseNode, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName._seed, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._instancedNoiseGraph, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName._biomeLength, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName.RunOnMainThread, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName.ReadsNormal, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.DepthRange, Variant.From(in DepthRange));
		info.AddProperty(PropertyName.MinYDepth, Variant.From(in MinYDepth));
		info.AddProperty(PropertyName.MaxDepthFromBottom, Variant.From(in MaxDepthFromBottom));
		info.AddProperty(PropertyName.NoiseGraph, Variant.From(in NoiseGraph));
		info.AddProperty(PropertyName.Chance, Variant.From(in Chance));
		info.AddProperty(PropertyName.DrawNoiseDebug, Variant.From(in DrawNoiseDebug));
		info.AddProperty(PropertyName.DrawSpawnDebug, Variant.From(in DrawSpawnDebug));
		info.AddProperty(PropertyName.RadiusToSetMaterial, Variant.From(in RadiusToSetMaterial));
		info.AddProperty(PropertyName.MaterialToPlaceAround, Variant.From(in MaterialToPlaceAround));
		info.AddProperty(PropertyName.NormalRestrictionVector, Variant.From(in NormalRestrictionVector));
		info.AddProperty(PropertyName.NormalRestrictionDotRange, Variant.From(in NormalRestrictionDotRange));
		info.AddProperty(PropertyName._masterNoiseNode, Variant.From(in _masterNoiseNode));
		info.AddProperty(PropertyName._seed, Variant.From(in _seed));
		info.AddProperty(PropertyName._instancedNoiseGraph, Variant.From(in _instancedNoiseGraph));
		info.AddProperty(PropertyName._biomeLength, Variant.From(in _biomeLength));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.DepthRange, out var value))
		{
			DepthRange = value.As<Vector2>();
		}
		if (info.TryGetProperty(PropertyName.MinYDepth, out var value2))
		{
			MinYDepth = value2.As<float>();
		}
		if (info.TryGetProperty(PropertyName.MaxDepthFromBottom, out var value3))
		{
			MaxDepthFromBottom = value3.As<float>();
		}
		if (info.TryGetProperty(PropertyName.NoiseGraph, out var value4))
		{
			NoiseGraph = value4.As<NoiseGraphResource>();
		}
		if (info.TryGetProperty(PropertyName.Chance, out var value5))
		{
			Chance = value5.As<float>();
		}
		if (info.TryGetProperty(PropertyName.DrawNoiseDebug, out var value6))
		{
			DrawNoiseDebug = value6.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.DrawSpawnDebug, out var value7))
		{
			DrawSpawnDebug = value7.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.RadiusToSetMaterial, out var value8))
		{
			RadiusToSetMaterial = value8.As<int>();
		}
		if (info.TryGetProperty(PropertyName.MaterialToPlaceAround, out var value9))
		{
			MaterialToPlaceAround = value9.As<MaterialConfig>();
		}
		if (info.TryGetProperty(PropertyName.NormalRestrictionVector, out var value10))
		{
			NormalRestrictionVector = value10.As<Vector3>();
		}
		if (info.TryGetProperty(PropertyName.NormalRestrictionDotRange, out var value11))
		{
			NormalRestrictionDotRange = value11.As<Vector2>();
		}
		if (info.TryGetProperty(PropertyName._masterNoiseNode, out var value12))
		{
			_masterNoiseNode = value12.As<NoiseNodeResource_MasterSelect>();
		}
		if (info.TryGetProperty(PropertyName._seed, out var value13))
		{
			_seed = value13.As<int>();
		}
		if (info.TryGetProperty(PropertyName._instancedNoiseGraph, out var value14))
		{
			_instancedNoiseGraph = value14.As<NoiseGraphResource>();
		}
		if (info.TryGetProperty(PropertyName._biomeLength, out var value15))
		{
			_biomeLength = value15.As<CustomGameSettingsBiomeLength>();
		}
	}
}
