using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/procedural/Generators/Generator_SpawnObjectCelled.cs")]
public class Generator_SpawnObjectCelled : ProceduralGenerator
{
	public new class MethodName : ProceduralGenerator.MethodName
	{
		public static readonly StringName GetCellIdForPosition = "GetCellIdForPosition";
	}

	public new class PropertyName : ProceduralGenerator.PropertyName
	{
		public static readonly StringName RunOnMainThread = "RunOnMainThread";

		public static readonly StringName ObjectScene = "ObjectScene";

		public static readonly StringName RandomRotationMultiplier = "RandomRotationMultiplier";

		public static readonly StringName DontSpawnInCellFromTop = "DontSpawnInCellFromTop";

		public static readonly StringName DontSpawnInCellFromBottom = "DontSpawnInCellFromBottom";

		public static readonly StringName CellSize = "CellSize";

		public static readonly StringName ValidSpawnAreaInCell = "ValidSpawnAreaInCell";

		public static readonly StringName SpawnChance = "SpawnChance";

		public static readonly StringName _seed = "_seed";

		public static readonly StringName _instancedNoiseGraph = "_instancedNoiseGraph";
	}

	public new class SignalName : ProceduralGenerator.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public PackedScene ObjectScene;

	[Export(PropertyHint.None, "")]
	public Vector3 RandomRotationMultiplier = new Vector3(1f, 1f, 1f);

	[Export(PropertyHint.None, "")]
	public int DontSpawnInCellFromTop = 4;

	[Export(PropertyHint.None, "")]
	public int DontSpawnInCellFromBottom = 1;

	[Export(PropertyHint.None, "")]
	public int CellSize = 32;

	[Export(PropertyHint.None, "")]
	public int ValidSpawnAreaInCell = 5;

	[Export(PropertyHint.None, "")]
	public float SpawnChance = 30f;

	protected int _seed;

	private NoiseGraphResource _instancedNoiseGraph;

	protected virtual bool RunOnMainThread => true;

	public override void Setup(VoxelField3D field, BiomeDepthMapping biomeMapping, int seed)
	{
		_seed = seed;
	}

	public override void Generate(VoxelField3D field, ChunkSpawnType spawnType, BiomeDepthMapping biomeMapping, Vector3I pos, ref float depth, ref byte materialId)
	{
		Vector3I cellIdForPosition = GetCellIdForPosition(pos);
		Vector3I objectPos;
		Vector3 rotation;
		bool cellHasObject = GetCellHasObject(cellIdForPosition, biomeMapping, out objectPos, out rotation);
		if (cellHasObject)
		{
			RunObjectSDF(pos, objectPos, rotation, ref depth);
		}
		if ((spawnType != ChunkSpawnType.EntitiesOnly && spawnType != ChunkSpawnType.Spawn) || !cellHasObject || !(objectPos == pos))
		{
			return;
		}
		BudgetWorker.Instance.Enqueue(delegate
		{
			if (objectPos == pos)
			{
				ProceduralCaveComponent.Instance.SpawnProceduralEntity(pos, networked: false, ObjectScene, rotation);
			}
		});
	}

	protected virtual void RunObjectSDF(Vector3I pos, Vector3I pipePos, Vector3 rotation, ref float depth)
	{
	}

	private bool GetCellHasObject(Vector3I cellId, BiomeDepthMapping biomeMapping, out Vector3I objectPos, out Vector3 objectRotation)
	{
		objectPos = Vector3I.Zero;
		objectRotation = Vector3.Zero;
		int num = (int)Mathf.Floor((float)biomeMapping.MaxWorldDepth / (float)CellSize);
		if (-cellId.Y < DontSpawnInCellFromTop || -cellId.Y > num - DontSpawnInCellFromBottom)
		{
			return false;
		}
		Pcg32 pcg = new Pcg32(ProceduralCaveComponent.GetPositionSeed(cellId, _seed));
		if ((float)pcg.Next(0, 10000) / 100f < SpawnChance)
		{
			objectPos.X = cellId.X * CellSize + CellSize / 2 - ValidSpawnAreaInCell / 2 + pcg.Next(0, ValidSpawnAreaInCell);
			objectPos.Y = cellId.Y * CellSize + CellSize / 2 - ValidSpawnAreaInCell / 2 + pcg.Next(0, ValidSpawnAreaInCell);
			objectPos.Z = cellId.Z * CellSize + CellSize / 2 - ValidSpawnAreaInCell / 2 + pcg.Next(0, ValidSpawnAreaInCell);
			objectRotation.X = (float)pcg.Next(0, 360) * RandomRotationMultiplier.X;
			objectRotation.Y = (float)pcg.Next(0, 360) * RandomRotationMultiplier.Y;
			objectRotation.Z = (float)pcg.Next(0, 360) * RandomRotationMultiplier.Z;
			return true;
		}
		return false;
	}

	private Vector3I GetCellIdForPosition(Vector3 position)
	{
		int x = (int)Mathf.Floor(position.X / (float)CellSize);
		int y = (int)Mathf.Floor(position.Y / (float)CellSize);
		int z = (int)Mathf.Floor(position.Z / (float)CellSize);
		return new Vector3I(x, y, z);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(1)
		{
			new MethodInfo(MethodName.GetCellIdForPosition, new PropertyInfo(Variant.Type.Vector3I, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "position", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.GetCellIdForPosition && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<Vector3I>(GetCellIdForPosition(VariantUtils.ConvertTo<Vector3>(in args[0])));
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName.GetCellIdForPosition)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.ObjectScene)
		{
			ObjectScene = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.RandomRotationMultiplier)
		{
			RandomRotationMultiplier = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == PropertyName.DontSpawnInCellFromTop)
		{
			DontSpawnInCellFromTop = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.DontSpawnInCellFromBottom)
		{
			DontSpawnInCellFromBottom = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.CellSize)
		{
			CellSize = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.ValidSpawnAreaInCell)
		{
			ValidSpawnAreaInCell = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.SpawnChance)
		{
			SpawnChance = VariantUtils.ConvertTo<float>(in value);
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
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.RunOnMainThread)
		{
			value = VariantUtils.CreateFrom<bool>(RunOnMainThread);
			return true;
		}
		if (name == PropertyName.ObjectScene)
		{
			value = VariantUtils.CreateFrom(in ObjectScene);
			return true;
		}
		if (name == PropertyName.RandomRotationMultiplier)
		{
			value = VariantUtils.CreateFrom(in RandomRotationMultiplier);
			return true;
		}
		if (name == PropertyName.DontSpawnInCellFromTop)
		{
			value = VariantUtils.CreateFrom(in DontSpawnInCellFromTop);
			return true;
		}
		if (name == PropertyName.DontSpawnInCellFromBottom)
		{
			value = VariantUtils.CreateFrom(in DontSpawnInCellFromBottom);
			return true;
		}
		if (name == PropertyName.CellSize)
		{
			value = VariantUtils.CreateFrom(in CellSize);
			return true;
		}
		if (name == PropertyName.ValidSpawnAreaInCell)
		{
			value = VariantUtils.CreateFrom(in ValidSpawnAreaInCell);
			return true;
		}
		if (name == PropertyName.SpawnChance)
		{
			value = VariantUtils.CreateFrom(in SpawnChance);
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
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.ObjectScene, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector3, PropertyName.RandomRotationMultiplier, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.DontSpawnInCellFromTop, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.DontSpawnInCellFromBottom, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.CellSize, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.ValidSpawnAreaInCell, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.SpawnChance, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName._seed, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._instancedNoiseGraph, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName.RunOnMainThread, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.ObjectScene, Variant.From(in ObjectScene));
		info.AddProperty(PropertyName.RandomRotationMultiplier, Variant.From(in RandomRotationMultiplier));
		info.AddProperty(PropertyName.DontSpawnInCellFromTop, Variant.From(in DontSpawnInCellFromTop));
		info.AddProperty(PropertyName.DontSpawnInCellFromBottom, Variant.From(in DontSpawnInCellFromBottom));
		info.AddProperty(PropertyName.CellSize, Variant.From(in CellSize));
		info.AddProperty(PropertyName.ValidSpawnAreaInCell, Variant.From(in ValidSpawnAreaInCell));
		info.AddProperty(PropertyName.SpawnChance, Variant.From(in SpawnChance));
		info.AddProperty(PropertyName._seed, Variant.From(in _seed));
		info.AddProperty(PropertyName._instancedNoiseGraph, Variant.From(in _instancedNoiseGraph));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.ObjectScene, out var value))
		{
			ObjectScene = value.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.RandomRotationMultiplier, out var value2))
		{
			RandomRotationMultiplier = value2.As<Vector3>();
		}
		if (info.TryGetProperty(PropertyName.DontSpawnInCellFromTop, out var value3))
		{
			DontSpawnInCellFromTop = value3.As<int>();
		}
		if (info.TryGetProperty(PropertyName.DontSpawnInCellFromBottom, out var value4))
		{
			DontSpawnInCellFromBottom = value4.As<int>();
		}
		if (info.TryGetProperty(PropertyName.CellSize, out var value5))
		{
			CellSize = value5.As<int>();
		}
		if (info.TryGetProperty(PropertyName.ValidSpawnAreaInCell, out var value6))
		{
			ValidSpawnAreaInCell = value6.As<int>();
		}
		if (info.TryGetProperty(PropertyName.SpawnChance, out var value7))
		{
			SpawnChance = value7.As<float>();
		}
		if (info.TryGetProperty(PropertyName._seed, out var value8))
		{
			_seed = value8.As<int>();
		}
		if (info.TryGetProperty(PropertyName._instancedNoiseGraph, out var value9))
		{
			_instancedNoiseGraph = value9.As<NoiseGraphResource>();
		}
	}
}
