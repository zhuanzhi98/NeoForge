#define DEBUG
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.Collections;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/ProceduralCaveComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class ProceduralCaveComponent : Node3D, IComponent, ILifecycleHandler
{
	public new class MethodName : Node3D.MethodName
	{
		public static readonly StringName OnEnterTree = "OnEnterTree";

		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName GetBiomeConfigDepths = "GetBiomeConfigDepths";

		public static readonly StringName GetBottomDepth = "GetBottomDepth";

		public static readonly StringName CalculateTotalGenerationDepth = "CalculateTotalGenerationDepth";

		public static readonly StringName ConvertDepthWithCustomGame = "ConvertDepthWithCustomGame";

		public static readonly StringName OnExitTree = "OnExitTree";

		public static readonly StringName InitWorld = "InitWorld";

		public static readonly StringName RunProceduralRecordTest = "RunProceduralRecordTest";

		public static readonly StringName RecordSpawn = "RecordSpawn";

		public static readonly StringName DumpRecordedSpawns = "DumpRecordedSpawns";

		public static readonly StringName GetBiomeForPosition = "GetBiomeForPosition";

		public static readonly StringName GetIndexForDepthPosition = "GetIndexForDepthPosition";

		public static readonly StringName GetBiomeMappingForFirstBiomeConfig = "GetBiomeMappingForFirstBiomeConfig";

		public static readonly StringName GetIndexForBiomeMapping = "GetIndexForBiomeMapping";

		public static readonly StringName GetBiomeMappingForDepthIndex = "GetBiomeMappingForDepthIndex";

		public static readonly StringName GetTotalDepth = "GetTotalDepth";

		public static readonly StringName ReinterpretFloat = "ReinterpretFloat";

		public static readonly StringName GetPositionSeed = "GetPositionSeed";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName OnUpdate = "OnUpdate";

		public static readonly StringName FinalizeSceneLoad = "FinalizeSceneLoad";

		public static readonly StringName GetMaterialForId = "GetMaterialForId";

		public static readonly StringName MarkObjectAsDead = "MarkObjectAsDead";

		public static readonly StringName IsObjectMarkedAsDead = "IsObjectMarkedAsDead";

		public static readonly StringName MarkObjectAsDespawned = "MarkObjectAsDespawned";

		public static readonly StringName DrawVoxelDensities = "DrawVoxelDensities";

		public static readonly StringName SetUpdateMaterialEverySecond = "SetUpdateMaterialEverySecond";

		public static readonly StringName UpdateProceduralMaterial = "UpdateProceduralMaterial";

		public static readonly StringName CreateTexture2DArray = "CreateTexture2DArray";

		public static readonly StringName ToBiome1 = "ToBiome1";

		public static readonly StringName ToBiome1End = "ToBiome1End";

		public static readonly StringName ToBiome2 = "ToBiome2";

		public static readonly StringName ToBiome2End = "ToBiome2End";

		public static readonly StringName ToBiome3 = "ToBiome3";

		public static readonly StringName ToBiome4 = "ToBiome4";

		public static readonly StringName ToBiomeEnd = "ToBiomeEnd";

		public static readonly StringName TeleportToDepth = "TeleportToDepth";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node3D.PropertyName
	{
		public static readonly StringName WorldSeed = "WorldSeed";

		public static readonly StringName Materials = "Materials";

		public static readonly StringName MaterialStone = "MaterialStone";

		public static readonly StringName MaterialRockHard = "MaterialRockHard";

		public static readonly StringName HubBiomeGenerationConfig = "HubBiomeGenerationConfig";

		public static readonly StringName BiomeGenerationConfigs = "BiomeGenerationConfigs";

		public static readonly StringName DefaultInfiniteBiomeConfigs = "DefaultInfiniteBiomeConfigs";

		public static readonly StringName DefaultBiome = "DefaultBiome";

		public static readonly StringName Material = "Material";

		public static readonly StringName ChunkSize = "ChunkSize";

		public static readonly StringName StartCaveRadius = "StartCaveRadius";

		public static readonly StringName SpawnStartCave = "SpawnStartCave";

		public static readonly StringName FinalizeSceneLoadTimeout = "FinalizeSceneLoadTimeout";

		public static readonly StringName _defaultDepthMappingLow = "_defaultDepthMappingLow";

		public static readonly StringName _defaultDepthMappingHigh = "_defaultDepthMappingHigh";

		public static readonly StringName _hasSpawnedStartCave = "_hasSpawnedStartCave";

		public static readonly StringName _updateMaterialEverySecond = "_updateMaterialEverySecond";

		public static readonly StringName _materialUpdateTime = "_materialUpdateTime";

		public static readonly StringName RecordProceduralSpawns = "RecordProceduralSpawns";

		public static readonly StringName _currentBiomeGenerationConfig = "_currentBiomeGenerationConfig";

		public static readonly StringName _didCalculateBottomDepth = "_didCalculateBottomDepth";

		public static readonly StringName _bottomDepth = "_bottomDepth";

		public static readonly StringName _defaultBiomeConfig = "_defaultBiomeConfig";

		public static readonly StringName _biomeLength = "_biomeLength";
	}

	public new class SignalName : Node3D.SignalName
	{
	}

	public static ProceduralCaveComponent Instance;

	[Export(PropertyHint.None, "")]
	public MaterialConfig[] Materials;

	[Export(PropertyHint.None, "")]
	public MaterialConfig MaterialStone;

	[Export(PropertyHint.None, "")]
	public MaterialConfig MaterialRockHard;

	[Export(PropertyHint.None, "")]
	public BiomeGenerationConfig HubBiomeGenerationConfig;

	[Export(PropertyHint.None, "")]
	public BiomeGenerationConfig[] BiomeGenerationConfigs;

	[Export(PropertyHint.None, "")]
	public BiomeConfig[] DefaultInfiniteBiomeConfigs;

	[Export(PropertyHint.None, "")]
	public BiomeConfig DefaultBiome;

	[Export(PropertyHint.None, "")]
	public Material Material;

	[Export(PropertyHint.None, "")]
	public int ChunkSize = 10;

	[Export(PropertyHint.None, "")]
	public int StartCaveRadius = 5;

	[Export(PropertyHint.None, "")]
	public bool SpawnStartCave = true;

	[Export(PropertyHint.None, "")]
	public double FinalizeSceneLoadTimeout = 10.0;

	public VoxelField3D VoxelField;

	private BiomeDepthMapping _defaultDepthMappingLow = new BiomeDepthMapping();

	private BiomeDepthMapping _defaultDepthMappingHigh = new BiomeDepthMapping();

	private bool _hasSpawnedStartCave;

	private readonly HashSet<ulong> _objectsMarkedAsDead = new HashSet<ulong>();

	private readonly HashSet<ulong> _objectsAlive = new HashSet<ulong>();

	private readonly NetworkVarInt _worldSeed = new NetworkVarInt();

	private bool _updateMaterialEverySecond;

	private float _materialUpdateTime;

	private JobHandle _finalizeSceneLoadJob;

	private static int _debugForceNextSeed = -1;

	private static readonly StringName AlbedoParamName = new StringName("x_albedo");

	private static readonly StringName AlbedoWallParamName = new StringName("x_albedo_wall");

	private static readonly StringName EmissionMapParamName = new StringName("x_emission");

	private static readonly StringName NormalMapParamName = new StringName("x_normal_map");

	private static readonly StringName RoughnessParamName = new StringName("x_roughness");

	private static readonly StringName MetaParamName = new StringName("meta");

	public bool RecordProceduralSpawns;

	public ConcurrentDictionary<PackedScene, List<int>> RecordedSpawns = new ConcurrentDictionary<PackedScene, List<int>>();

	private BiomeGenerationConfig _currentBiomeGenerationConfig;

	private bool _didCalculateBottomDepth;

	private float _bottomDepth;

	private BiomeConfig _defaultBiomeConfig;

	private CustomGameSettingsBiomeLength _biomeLength;

	private IEntity __internalEntity;

	public int WorldSeed => _worldSeed.Value;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	private VoxelChunk3DComponent CreateChunk(Material material, int size, Vector3 worldPosition, Vector3I chunkId)
	{
		return new VoxelChunk3DComponent(size, this, VoxelField, worldPosition)
		{
			ChunkID = chunkId,
			Material = material
		};
	}

	public void OnEnterTree()
	{
		Instance = this;
	}

	public void OnReady()
	{
		if (WorldEntity.Instance.IsHub)
		{
			_currentBiomeGenerationConfig = HubBiomeGenerationConfig;
		}
		else
		{
			CustomGameSettingsSingleBiome gameSettings = CustomGameManager.GetGameSettings(CustomGameSettings.SingleBiome, CustomGameSettingsSingleBiome.AllBiomes);
			if (CustomGameManager.IsActive() && gameSettings >= CustomGameSettingsSingleBiome.AllBiomes && (int)gameSettings < BiomeGenerationConfigs.Length)
			{
				_currentBiomeGenerationConfig = BiomeGenerationConfigs[(int)gameSettings];
			}
			else
			{
				_currentBiomeGenerationConfig = GameModeManager.Instance.GetCurrentMode().GetBiomeGenerationConfig();
			}
		}
		Entity.NetworkComponent.RegisterVar(_worldSeed);
		_worldSeed.OnValueChanged += delegate
		{
			InitWorld();
		};
		if (Entity.NetworkComponent.HasAuthority())
		{
			int worldSeed = GameModeManager.Instance.GetCurrentMode().GetWorldSeed();
			_worldSeed.Value = worldSeed;
			if (_debugForceNextSeed != -1)
			{
				_worldSeed.Value = _debugForceNextSeed;
				_debugForceNextSeed = -1;
			}
		}
		_defaultBiomeConfig = DefaultBiome;
		_biomeLength = CustomGameManager.GetGameSettings(CustomGameSettings.BiomeLength, CustomGameSettingsBiomeLength.Default);
		if (_biomeLength == CustomGameSettingsBiomeLength.Infinite)
		{
			CustomGameSettingsSingleBiome gameSettings2 = CustomGameManager.GetGameSettings(CustomGameSettings.SingleBiome, CustomGameSettingsSingleBiome.AllBiomes);
			_defaultBiomeConfig = DefaultInfiniteBiomeConfigs[(int)gameSettings2];
		}
		_defaultDepthMappingLow.Depth = -100;
		_defaultDepthMappingLow.Biome = _defaultBiomeConfig;
		_defaultDepthMappingHigh.Depth = GetTotalDepth(_currentBiomeGenerationConfig.BiomeConfigDepths[_currentBiomeGenerationConfig.BiomeConfigDepths.Length - 1]);
		_defaultDepthMappingHigh.Biome = _defaultBiomeConfig;
		_defaultDepthMappingLow.ModifiedDepth = _defaultDepthMappingLow.Depth;
		_defaultDepthMappingHigh.ModifiedDepth = _defaultDepthMappingHigh.Depth;
		UpdateProceduralMaterial();
	}

	public BiomeDepthMapping[] GetBiomeConfigDepths()
	{
		return _currentBiomeGenerationConfig.BiomeConfigDepths;
	}

	public float GetBottomDepth()
	{
		if (_didCalculateBottomDepth)
		{
			return _bottomDepth;
		}
		float num = 600f;
		if (_currentBiomeGenerationConfig.IsValid())
		{
			num = _currentBiomeGenerationConfig.BottomDepth;
		}
		switch (CustomGameManager.GetGameSettings(CustomGameSettings.BiomeLength, CustomGameSettingsBiomeLength.Default))
		{
		case CustomGameSettingsBiomeLength.Infinite:
			num = 1f;
			break;
		default:
		{
			if (!_currentBiomeGenerationConfig.IsValid())
			{
				break;
			}
			num = 0f;
			BiomeDepthMapping[] biomeConfigDepths = _currentBiomeGenerationConfig.BiomeConfigDepths;
			foreach (BiomeDepthMapping biomeDepthMapping in biomeConfigDepths)
			{
				if (biomeDepthMapping.CountInTotalDepth)
				{
					num += (float)biomeDepthMapping.ModifiedDepth;
				}
			}
			num += _currentBiomeGenerationConfig.DepthOffset;
			break;
		}
		case CustomGameSettingsBiomeLength.Default:
			break;
		}
		_didCalculateBottomDepth = true;
		_bottomDepth = num;
		return num;
	}

	private float CalculateTotalGenerationDepth(float multiplier)
	{
		if (_currentBiomeGenerationConfig.IsValid())
		{
			float num = 0f;
			BiomeDepthMapping[] biomeConfigDepths = _currentBiomeGenerationConfig.BiomeConfigDepths;
			foreach (BiomeDepthMapping biomeDepthMapping in biomeConfigDepths)
			{
				num = ((!biomeDepthMapping.ScaleWithCustomGame) ? (num + (float)biomeDepthMapping.Depth) : (num + (float)biomeDepthMapping.Depth * multiplier));
			}
			return num + _currentBiomeGenerationConfig.DepthOffset;
		}
		return 1f;
	}

	private int ConvertDepthWithCustomGame(int depth)
	{
		return CustomGameManager.GetGameSettings(CustomGameSettings.BiomeLength, CustomGameSettingsBiomeLength.Default) switch
		{
			CustomGameSettingsBiomeLength.Infinite => depth, 
			CustomGameSettingsBiomeLength.VeryShort => (int)((float)depth * CustomGameManager.BiomeLengthMultiplierVeryShort), 
			CustomGameSettingsBiomeLength.Short => (int)((float)depth * CustomGameManager.BiomeLengthMultiplierShort), 
			CustomGameSettingsBiomeLength.Long => (int)((float)depth * CustomGameManager.BiomeLengthMultiplierLong), 
			CustomGameSettingsBiomeLength.VeryLong => (int)((float)depth * CustomGameManager.BiomeLengthMultiplierVeryLong), 
			_ => depth, 
		};
	}

	public void OnExitTree()
	{
		Job.Cancel(ref _finalizeSceneLoadJob);
	}

	private void InitWorld()
	{
		Node3D entity = GetEntity<Node3D>();
		VoxelField = new VoxelField3D(ChunkSize);
		VoxelField.WorldOffset = entity.GlobalPosition;
		VoxelField3D voxelField = VoxelField;
		voxelField.CreateChunk = (Func<Vector3, Vector3I, VoxelChunk3DComponent>)Delegate.Combine(voxelField.CreateChunk, (Func<Vector3, Vector3I, VoxelChunk3DComponent>)((Vector3 worldPos, Vector3I id) => CreateChunk(Material, ChunkSize, worldPos, id)));
		MaterialConfig[] materials = Materials;
		foreach (MaterialConfig materialConfig in materials)
		{
			if (!materialConfig.CanBeReplacedWithOtherMaterial)
			{
				VoxelField.MaterialsThatCannotBeReplaced.Add(materialConfig.MaterialId);
			}
		}
		int num2 = 0;
		BiomeDepthMapping[] biomeConfigDepths = _currentBiomeGenerationConfig.BiomeConfigDepths;
		foreach (BiomeDepthMapping biomeDepthMapping in biomeConfigDepths)
		{
			NoiseNodeResource_Master masterNode = biomeDepthMapping.Biome.NoiseGraph.GetMasterNode();
			masterNode.CacheNodesWithSeed(biomeDepthMapping.Biome.NoiseGraph, WorldSeed);
			biomeDepthMapping.Biome.CachedNode = masterNode;
			int num3 = (biomeDepthMapping.ModifiedDepth = (biomeDepthMapping.ScaleWithCustomGame ? ConvertDepthWithCustomGame(biomeDepthMapping.Depth) : biomeDepthMapping.Depth));
			biomeDepthMapping.MinWorldDepth = num2;
			biomeDepthMapping.MaxWorldDepth = num2 + num3 - 1;
			num2 += num3;
			int worldSeed = WorldSeed;
			ProceduralGenerator[] generators = biomeDepthMapping.Biome.Generators;
			foreach (ProceduralGenerator proceduralGenerator in generators)
			{
				int seed = worldSeed++;
				if (proceduralGenerator.UseOverrideSeed)
				{
					seed = WorldSeed + proceduralGenerator.OverrideSeed;
				}
				proceduralGenerator.Setup(VoxelField, biomeDepthMapping, seed);
			}
		}
	}

	[DebugAction("Procedural")]
	private void RunProceduralRecordTest()
	{
		RecordProceduralSpawns = true;
		int num = 50;
		int num2 = -310;
		for (int i = 0; i < 10; i++)
		{
			RecordedSpawns.Clear();
			_worldSeed.Value = GD.RandRange(-10000, 10000);
			for (int j = -num; j <= num; j++)
			{
				for (int k = -num * 2; k < 0; k++)
				{
					for (int l = -num; l < num; l++)
					{
						InitVoxels(new Vector3I(j, k + num2, l), ChunkSpawnType.Spawn);
					}
				}
			}
			DumpRecordedSpawns();
		}
	}

	public void RecordSpawn(PackedScene scene, Vector3I pos)
	{
		if (RecordedSpawns.TryGetValue(scene, out var list))
		{
			list.Add(pos.Y);
			RecordedSpawns.AddOrUpdate(scene, (PackedScene packedScene) => list, delegate(PackedScene key, List<int> oldValue)
			{
				oldValue.Add(pos.Y);
				return oldValue;
			});
		}
		else
		{
			RecordedSpawns.AddOrUpdate(scene, (PackedScene packedScene) => new List<int> { pos.Y }, delegate(PackedScene key, List<int> oldValue)
			{
				oldValue.Add(pos.Y);
				return oldValue;
			});
		}
	}

	private void DumpRecordedSpawns()
	{
		foreach (KeyValuePair<PackedScene, List<int>> recordedSpawn in RecordedSpawns)
		{
			_ = recordedSpawn;
		}
	}

	public VoxelData InitVoxels(Vector3I pos, ChunkSpawnType type)
	{
		BiomeDepthMapping biomeMappingForDepthIndex = GetBiomeMappingForDepthIndex(GetIndexForDepthPosition(pos));
		(float, float) value3D = biomeMappingForDepthIndex.Biome.CachedNode.GetValue3D(biomeMappingForDepthIndex.Biome.NoiseGraph, pos.X, pos.Y, pos.Z, biomeMappingForDepthIndex.MinWorldDepth);
		float depth = value3D.Item1;
		byte materialId = (byte)value3D.Item2;
		ProceduralGenerator[] generators = biomeMappingForDepthIndex.Biome.Generators;
		foreach (ProceduralGenerator proceduralGenerator in generators)
		{
			bool flag = type == ChunkSpawnType.Spawn;
			if (type == ChunkSpawnType.Unloaded)
			{
				flag = proceduralGenerator.RunForUninitializedChunks;
			}
			if (type == ChunkSpawnType.EntitiesOnly)
			{
				flag = proceduralGenerator.RunForEntitySpawn;
			}
			if (flag)
			{
				proceduralGenerator.Generate(VoxelField, type, biomeMappingForDepthIndex, pos, ref depth, ref materialId);
			}
		}
		VoxelData result = new VoxelData();
		result.density = depth;
		result.materialId = CustomGameManager.ConvertMaterial(materialId);
		return result;
	}

	public void InitVoxels_EntitiesOnly(Vector3I pos, VoxelData voxelData)
	{
		BiomeDepthMapping biomeMappingForDepthIndex = GetBiomeMappingForDepthIndex(GetIndexForDepthPosition(pos));
		ProceduralGenerator[] generators = biomeMappingForDepthIndex.Biome.Generators;
		foreach (ProceduralGenerator proceduralGenerator in generators)
		{
			if (proceduralGenerator.RunForEntitySpawn)
			{
				proceduralGenerator.Generate(VoxelField, ChunkSpawnType.EntitiesOnly, biomeMappingForDepthIndex, pos, ref voxelData.density, ref voxelData.materialId);
			}
		}
	}

	private BiomeConfig GetBiomeForPosition(Vector3I pos)
	{
		int num = 0;
		BiomeDepthMapping[] biomeConfigDepths = _currentBiomeGenerationConfig.BiomeConfigDepths;
		foreach (BiomeDepthMapping biomeDepthMapping in biomeConfigDepths)
		{
			if (pos.Y > num - biomeDepthMapping.ModifiedDepth)
			{
				return biomeDepthMapping.Biome;
			}
			num -= biomeDepthMapping.ModifiedDepth;
		}
		return _defaultBiomeConfig;
	}

	public int GetIndexForDepthPosition(Vector3I pos)
	{
		int num = 0;
		for (int i = 0; i < _currentBiomeGenerationConfig.BiomeConfigDepths.Length; i++)
		{
			BiomeDepthMapping biomeDepthMapping = _currentBiomeGenerationConfig.BiomeConfigDepths[i];
			if (pos.Y > num - biomeDepthMapping.ModifiedDepth)
			{
				return i;
			}
			num -= biomeDepthMapping.ModifiedDepth;
		}
		return 0;
	}

	public BiomeDepthMapping GetBiomeMappingForFirstBiomeConfig(BiomeConfig biomeConfig)
	{
		for (int i = 0; i < _currentBiomeGenerationConfig.BiomeConfigDepths.Length; i++)
		{
			if (_currentBiomeGenerationConfig.BiomeConfigDepths[i].Biome == biomeConfig)
			{
				return _currentBiomeGenerationConfig.BiomeConfigDepths[i];
			}
		}
		return null;
	}

	public int GetIndexForBiomeMapping(BiomeDepthMapping biome)
	{
		for (int i = 0; i < _currentBiomeGenerationConfig.BiomeConfigDepths.Length; i++)
		{
			if (_currentBiomeGenerationConfig.BiomeConfigDepths[i] == biome)
			{
				return i;
			}
		}
		return -1;
	}

	public BiomeDepthMapping GetBiomeMappingForDepthIndex(int index)
	{
		if (index < 0)
		{
			return _defaultDepthMappingLow;
		}
		if (index >= _currentBiomeGenerationConfig.BiomeConfigDepths.Length)
		{
			return _defaultDepthMappingHigh;
		}
		if (_biomeLength == CustomGameSettingsBiomeLength.Infinite)
		{
			return _defaultDepthMappingLow;
		}
		return _currentBiomeGenerationConfig.BiomeConfigDepths[index];
	}

	public int GetTotalDepth(BiomeDepthMapping depthMapping)
	{
		int num = 0;
		BiomeDepthMapping[] biomeConfigDepths = _currentBiomeGenerationConfig.BiomeConfigDepths;
		foreach (BiomeDepthMapping biomeDepthMapping in biomeConfigDepths)
		{
			if (biomeDepthMapping == depthMapping)
			{
				return num;
			}
			num += biomeDepthMapping.ModifiedDepth;
		}
		return num;
	}

	public void SpawnProceduralEntity(Vector3 pos, bool networked, PackedScene scene, Vector3 rotation, Action<Node3D> onSpawned = null)
	{
		if (!pos.IsFinite())
		{
			Log.Error($"Invalid spawn position:\n{pos}", null, "C:\\Dev\\pratfall\\Project\\scripts\\gameplay\\components\\ProceduralCaveComponent.cs", 470);
			onSpawned?.Invoke(null);
			return;
		}
		Vector3I pos2 = pos.RoundToVector3I();
		Pcg32 random = new Pcg32(GetPositionSeed(pos2));
		ulong entityId = GetPositionSeed(pos2);
		if (IsObjectMarkedAsDead(entityId))
		{
			onSpawned?.Invoke(null);
			return;
		}
		WorldEntity.LogOperation($"[SpawnProceduralEntity] {pos} {scene.ResourcePath} {networked} START");
		Action<Node3D, IEntity, bool> setupSpawnedNode = delegate(Node3D n, IEntity e, bool isPooled)
		{
			n.GlobalPosition = VoxelField.WorldOffset + pos;
			n.GlobalRotationDegrees = rotation;
			e.ChunkEntityComponent.ChunkId.Value = VoxelField.GetChunkIdFromWorldPosition(n.GlobalPosition);
			e.ChunkEntityComponent.EntityId.Value = entityId;
			e.ChunkEntityComponent.IsPooled = isPooled;
		};
		if (networked)
		{
			if (!LevelManager.Instance.NetworkComponent.HasAuthority())
			{
				if (scene.IsValid())
				{
					WorldEntity.LogOperation($"[SpawnProceduralEntity] {pos} {scene.ResourcePath} {networked} END");
				}
				onSpawned?.Invoke(null);
				return;
			}
			if (!_objectsAlive.Add(entityId))
			{
				if (scene.IsValid())
				{
					WorldEntity.LogOperation($"[SpawnProceduralEntity] {pos} {scene.ResourcePath} {networked} END");
				}
				onSpawned?.Invoke(null);
				return;
			}
			int networkPrefabIndex = Network.PrefabManager.GetPrefabIndex(scene);
			BudgetWorker.Instance.EnqueueInThread(delegate
			{
				NetworkPrefabInstantiateResult instantiateResult = Network.PrefabManager.InstantiateNetworkPrefab((byte)networkPrefabIndex);
				BudgetWorker.Instance.Enqueue(delegate
				{
					if (Network.LobbyManager != null && Network.LobbyManager.LocalLobbyMember != null)
					{
						NetworkId networkId = Network.ComponentManager.GenerateNetworkId();
						if (networkId.IsValid())
						{
							byte index = Network.LobbyManager.LocalLobbyMember.Index;
							Node3D node3D = Network.ComponentManager.ConfigureNetworkPrefabAndAddToTree(networkPrefabIndex, networkId, index, instantiateResult).RootNode as Node3D;
							setupSpawnedNode(node3D, node3D as IEntity, arg3: false);
							if (scene.IsValid())
							{
								WorldEntity.LogOperation($"[SpawnProceduralEntity] {pos} {scene.ResourcePath} {networked} END");
							}
							onSpawned?.Invoke(node3D);
						}
					}
				});
			});
			return;
		}
		BudgetWorker.Instance.EnqueueInThread(delegate
		{
			Node3D node = (Node3D)scene.Instantiate(PackedScene.GenEditState.Disabled);
			IEntity entity = node as IEntity;
			if (entity.NetworkGroupComponent.IsValid())
			{
				entity.NetworkGroupComponent.Id = random.Next(0, 100000);
			}
			BudgetWorker.Instance.Enqueue(delegate
			{
				if (LevelManager.GetActiveWorldRoot(out var worldRoot))
				{
					worldRoot.AddChild(node, forceReadableName: false, InternalMode.Disabled);
					setupSpawnedNode(node, entity, arg3: false);
					if (scene.IsValid())
					{
						WorldEntity.LogOperation($"[SpawnProceduralEntity] {pos} {scene.ResourcePath} {networked} END");
					}
					onSpawned?.Invoke(node);
				}
				else if (node.IsValid())
				{
					node.QueueFree();
				}
			});
		});
	}

	public static ulong ReinterpretFloat(float f)
	{
		return Unsafe.As<float, uint>(ref f);
	}

	public static ulong GetPositionSeed(Vector3 pos, int seed)
	{
		return ((((((ulong)((0x14650FB0739D0383L ^ seed) * 1099511628211L) ^ ReinterpretFloat(pos.X)) * 1099511628211L) ^ ReinterpretFloat(pos.Y)) * 1099511628211L) ^ ReinterpretFloat(pos.Z)) * 1099511628211L;
	}

	public ulong GetPositionSeed(Vector3I pos)
	{
		return GetPositionSeed(pos, WorldSeed);
	}

	public void OnDestroy()
	{
		if (this.IsValid() && VoxelField != null)
		{
			VoxelField.Destroy();
		}
	}

	public void OnUpdate(double delta)
	{
		if (VoxelField == null)
		{
			return;
		}
		VoxelField.Update(delta);
		if (_hasSpawnedStartCave)
		{
			return;
		}
		_hasSpawnedStartCave = true;
		if (SpawnStartCave)
		{
			ChunkPhysicsObjectComponent.GlobalChunksLoaded = false;
			VoxelField.EnsureChunkAtPositionLoaded(Vector3I.Zero, StartCaveRadius + 2, delegate
			{
				VoxelField.AddSphere(Vector3.Zero, StartCaveRadius + 2, MaterialStone);
				VoxelField.AddSphere(Vector3.Zero, StartCaveRadius, MaterialStone, cut: true);
				VoxelField.AddBox(new Vector3(0f, -2f, 0f), new Vector3(StartCaveRadius, 1f, StartCaveRadius), MaterialStone);
				VoxelField.AddSphere(new Vector3(0f, StartCaveRadius, 0f), 1.5f, null, cut: true);
				VoxelField.ClearInstancedMeshesAtPosition(Vector3.Zero, StartCaveRadius + 2);
				VoxelField.EnsureChunkAreNotDirty(Vector3I.Zero, StartCaveRadius + 2, delegate
				{
					FinalizeSceneLoad();
					ChunkPhysicsObjectComponent.GlobalChunksLoaded = true;
				});
			});
		}
		else
		{
			WaitJob.Create(delegate
			{
				FinalizeSceneLoad();
			}, 1.0);
		}
	}

	private void FinalizeSceneLoad()
	{
		Job.Cancel(ref _finalizeSceneLoadJob);
		double passedTime = 0.0;
		_finalizeSceneLoadJob = Job.Create(delegate(JobHandle _, double delta)
		{
			passedTime += delta;
			byte currentLevelIndex = LevelManager.Instance.CurrentLevelIndex;
			if (LevelManager.Instance.HasEveryPlayerLoadedLevelWithIndex(currentLevelIndex) || passedTime > FinalizeSceneLoadTimeout)
			{
				LoadingScreenManager.Instance.HideLoadingScreen(animated: true);
				Job.Complete(ref _finalizeSceneLoadJob);
				if (!WorldEntity.Instance.IsHub)
				{
					LiveSplitManager.Instance.StartTimer();
					GameModeManager.Instance.OnGameModeStart();
					GameCustomizerUIController.Instance.Hide();
				}
			}
		});
	}

	public MaterialConfig GetMaterialForId(int materialId)
	{
		if (materialId < 0)
		{
			return null;
		}
		MaterialConfig[] materials = Materials;
		foreach (MaterialConfig materialConfig in materials)
		{
			if (materialConfig.MaterialId == materialId)
			{
				return materialConfig;
			}
		}
		return MaterialStone;
	}

	public void MarkObjectAsDead(ulong id)
	{
		_objectsMarkedAsDead.Add(id);
	}

	public bool IsObjectMarkedAsDead(ulong id)
	{
		return _objectsMarkedAsDead.Contains(id);
	}

	public void MarkObjectAsDespawned(ulong id)
	{
		_objectsAlive.Remove(id);
	}

	[DebugAction("Procedural")]
	public void DrawVoxelDensities()
	{
	}

	[DebugAction("Update Material Every Second")]
	public void SetUpdateMaterialEverySecond()
	{
		_updateMaterialEverySecond = true;
	}

	public void UpdateProceduralMaterial()
	{
		try
		{
			List<MaterialConfig> list = new List<MaterialConfig>(Materials);
			list.Sort((MaterialConfig a, MaterialConfig b) => a.MaterialId - b.MaterialId);
			Image image = Image.CreateEmpty(256, 256, useMipmaps: false, Image.Format.Rgbaf);
			Array<Image> array = new Array<Image>();
			Array<Image> array2 = new Array<Image>();
			Array<Image> array3 = new Array<Image>();
			Array<Image> array4 = new Array<Image>();
			Array<Image> array5 = new Array<Image>();
			foreach (MaterialConfig item in list)
			{
				array.Add(item.AlbedoTexture.GetImage());
				array2.Add(item.AlbedoWallTexture.GetImage());
				array3.Add(item.EmissionTexture.GetImage());
				array4.Add(item.NormalTexture.GetImage());
				array5.Add(item.RoughnessTexture.GetImage());
				image.SetPixel(0, item.MaterialId, item.AlbedoColor.SrgbToLinear());
				image.SetPixel(1, item.MaterialId, item.EmissionColor.SrgbToLinear());
				image.SetPixel(2, item.MaterialId, item.BacklightColor.SrgbToLinear());
				image.SetPixel(3, item.MaterialId, new Color(item.AlbedoScale, item.EmissionScale, item.NormalDepth, item.NormalScale));
				image.SetPixel(4, item.MaterialId, new Color(item.RoughnessScale, 0f, 0f));
				image.SetPixel(5, item.MaterialId, new Color(item.NoiseScale.X, item.NoiseScale.Y, item.NoiseScale.Z, item.NoiseScale.W));
				image.SetPixel(6, item.MaterialId, item.NoiseColor);
			}
			ShaderMaterial shaderMaterial = (ShaderMaterial)Material.Duplicate();
			shaderMaterial.SetShaderParameter(AlbedoParamName, CreateTexture2DArray(array));
			shaderMaterial.SetShaderParameter(AlbedoWallParamName, CreateTexture2DArray(array2));
			shaderMaterial.SetShaderParameter(EmissionMapParamName, CreateTexture2DArray(array3));
			shaderMaterial.SetShaderParameter(NormalMapParamName, CreateTexture2DArray(array4));
			shaderMaterial.SetShaderParameter(RoughnessParamName, CreateTexture2DArray(array5));
			ImageTexture imageTexture = ImageTexture.CreateFromImage(image);
			shaderMaterial.SetShaderParameter(MetaParamName, imageTexture);
			Material = shaderMaterial;
		}
		catch
		{
		}
	}

	private Texture2DArray CreateTexture2DArray(Array<Image> textures)
	{
		Texture2DArray texture2DArray = new Texture2DArray();
		texture2DArray.CreateFromImages(textures);
		return texture2DArray;
	}

	[DebugAction("Biome Teleport")]
	public void ToBiome1()
	{
		TeleportToDepth(0, 0);
	}

	[DebugAction("Biome Teleport")]
	public void ToBiome1End()
	{
		TeleportToDepth(490, 0);
	}

	[DebugAction("Biome Teleport")]
	public void ToBiome2()
	{
		TeleportToDepth(530, 0);
	}

	[DebugAction("Biome Teleport")]
	public void ToBiome2End()
	{
		TeleportToDepth(1100, 0);
	}

	[DebugAction("Biome Teleport")]
	public void ToBiome3()
	{
		TeleportToDepth(1130, 0);
	}

	[DebugAction("Biome Teleport")]
	public void ToBiome4()
	{
		TeleportToDepth(1408, 0);
	}

	[DebugAction("Biome Teleport")]
	public void ToBiomeEnd()
	{
		TeleportToDepth(1430, 0);
	}

	public void TeleportToDepth(int depth, int targetX)
	{
		Player.LocalPlayer.GlobalPosition = new Vector3(targetX, -depth, 0f);
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(40)
		{
			new MethodInfo(MethodName.OnEnterTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnReady, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetBiomeConfigDepths, new PropertyInfo(Variant.Type.Array, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetBottomDepth, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.CalculateTotalGenerationDepth, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "multiplier", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.ConvertDepthWithCustomGame, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "depth", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.OnExitTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.InitWorld, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.RunProceduralRecordTest, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.RecordSpawn, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "scene", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("PackedScene"), exported: false),
				new PropertyInfo(Variant.Type.Vector3I, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.DumpRecordedSpawns, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetBiomeForPosition, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3I, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.GetIndexForDepthPosition, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3I, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.GetBiomeMappingForFirstBiomeConfig, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "biomeConfig", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false)
			}, null),
			new MethodInfo(MethodName.GetIndexForBiomeMapping, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "biome", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false)
			}, null),
			new MethodInfo(MethodName.GetBiomeMappingForDepthIndex, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "index", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.GetTotalDepth, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "depthMapping", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false)
			}, null),
			new MethodInfo(MethodName.ReinterpretFloat, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "f", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.GetPositionSeed, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "seed", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.GetPositionSeed, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3I, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.FinalizeSceneLoad, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetMaterialForId, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "materialId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.MarkObjectAsDead, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "id", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.IsObjectMarkedAsDead, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "id", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.MarkObjectAsDespawned, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "id", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.DrawVoxelDensities, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SetUpdateMaterialEverySecond, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.UpdateProceduralMaterial, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.CreateTexture2DArray, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Texture2DArray"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Array, "textures", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.ToBiome1, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ToBiome1End, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ToBiome2, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ToBiome2End, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ToBiome3, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ToBiome4, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ToBiomeEnd, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.TeleportToDepth, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "depth", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "targetX", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName._Notification, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "what", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.OnEnterTree && args.Count == 0)
		{
			OnEnterTree();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnReady && args.Count == 0)
		{
			OnReady();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GetBiomeConfigDepths && args.Count == 0)
		{
			BiomeDepthMapping[] biomeConfigDepths = GetBiomeConfigDepths();
			GodotObject[] array = biomeConfigDepths;
			ret = VariantUtils.CreateFromSystemArrayOfGodotObject(array);
			return true;
		}
		if (method == MethodName.GetBottomDepth && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<float>(GetBottomDepth());
			return true;
		}
		if (method == MethodName.CalculateTotalGenerationDepth && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<float>(CalculateTotalGenerationDepth(VariantUtils.ConvertTo<float>(in args[0])));
			return true;
		}
		if (method == MethodName.ConvertDepthWithCustomGame && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<int>(ConvertDepthWithCustomGame(VariantUtils.ConvertTo<int>(in args[0])));
			return true;
		}
		if (method == MethodName.OnExitTree && args.Count == 0)
		{
			OnExitTree();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.InitWorld && args.Count == 0)
		{
			InitWorld();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.RunProceduralRecordTest && args.Count == 0)
		{
			RunProceduralRecordTest();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.RecordSpawn && args.Count == 2)
		{
			RecordSpawn(VariantUtils.ConvertTo<PackedScene>(in args[0]), VariantUtils.ConvertTo<Vector3I>(in args[1]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.DumpRecordedSpawns && args.Count == 0)
		{
			DumpRecordedSpawns();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GetBiomeForPosition && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<BiomeConfig>(GetBiomeForPosition(VariantUtils.ConvertTo<Vector3I>(in args[0])));
			return true;
		}
		if (method == MethodName.GetIndexForDepthPosition && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<int>(GetIndexForDepthPosition(VariantUtils.ConvertTo<Vector3I>(in args[0])));
			return true;
		}
		if (method == MethodName.GetBiomeMappingForFirstBiomeConfig && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<BiomeDepthMapping>(GetBiomeMappingForFirstBiomeConfig(VariantUtils.ConvertTo<BiomeConfig>(in args[0])));
			return true;
		}
		if (method == MethodName.GetIndexForBiomeMapping && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<int>(GetIndexForBiomeMapping(VariantUtils.ConvertTo<BiomeDepthMapping>(in args[0])));
			return true;
		}
		if (method == MethodName.GetBiomeMappingForDepthIndex && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<BiomeDepthMapping>(GetBiomeMappingForDepthIndex(VariantUtils.ConvertTo<int>(in args[0])));
			return true;
		}
		if (method == MethodName.GetTotalDepth && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<int>(GetTotalDepth(VariantUtils.ConvertTo<BiomeDepthMapping>(in args[0])));
			return true;
		}
		if (method == MethodName.ReinterpretFloat && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<ulong>(ReinterpretFloat(VariantUtils.ConvertTo<float>(in args[0])));
			return true;
		}
		if (method == MethodName.GetPositionSeed && args.Count == 2)
		{
			ret = VariantUtils.CreateFrom<ulong>(GetPositionSeed(VariantUtils.ConvertTo<Vector3>(in args[0]), VariantUtils.ConvertTo<int>(in args[1])));
			return true;
		}
		if (method == MethodName.GetPositionSeed && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<ulong>(GetPositionSeed(VariantUtils.ConvertTo<Vector3I>(in args[0])));
			return true;
		}
		if (method == MethodName.OnDestroy && args.Count == 0)
		{
			OnDestroy();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnUpdate && args.Count == 1)
		{
			OnUpdate(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.FinalizeSceneLoad && args.Count == 0)
		{
			FinalizeSceneLoad();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GetMaterialForId && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<MaterialConfig>(GetMaterialForId(VariantUtils.ConvertTo<int>(in args[0])));
			return true;
		}
		if (method == MethodName.MarkObjectAsDead && args.Count == 1)
		{
			MarkObjectAsDead(VariantUtils.ConvertTo<ulong>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.IsObjectMarkedAsDead && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<bool>(IsObjectMarkedAsDead(VariantUtils.ConvertTo<ulong>(in args[0])));
			return true;
		}
		if (method == MethodName.MarkObjectAsDespawned && args.Count == 1)
		{
			MarkObjectAsDespawned(VariantUtils.ConvertTo<ulong>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.DrawVoxelDensities && args.Count == 0)
		{
			DrawVoxelDensities();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetUpdateMaterialEverySecond && args.Count == 0)
		{
			SetUpdateMaterialEverySecond();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UpdateProceduralMaterial && args.Count == 0)
		{
			UpdateProceduralMaterial();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.CreateTexture2DArray && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<Texture2DArray>(CreateTexture2DArray(VariantUtils.ConvertToArray<Image>(in args[0])));
			return true;
		}
		if (method == MethodName.ToBiome1 && args.Count == 0)
		{
			ToBiome1();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ToBiome1End && args.Count == 0)
		{
			ToBiome1End();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ToBiome2 && args.Count == 0)
		{
			ToBiome2();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ToBiome2End && args.Count == 0)
		{
			ToBiome2End();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ToBiome3 && args.Count == 0)
		{
			ToBiome3();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ToBiome4 && args.Count == 0)
		{
			ToBiome4();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ToBiomeEnd && args.Count == 0)
		{
			ToBiomeEnd();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.TeleportToDepth && args.Count == 2)
		{
			TeleportToDepth(VariantUtils.ConvertTo<int>(in args[0]), VariantUtils.ConvertTo<int>(in args[1]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._Notification && args.Count == 1)
		{
			_Notification(VariantUtils.ConvertTo<int>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool InvokeGodotClassStaticMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.ReinterpretFloat && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<ulong>(ReinterpretFloat(VariantUtils.ConvertTo<float>(in args[0])));
			return true;
		}
		if (method == MethodName.GetPositionSeed && args.Count == 2)
		{
			ret = VariantUtils.CreateFrom<ulong>(GetPositionSeed(VariantUtils.ConvertTo<Vector3>(in args[0]), VariantUtils.ConvertTo<int>(in args[1])));
			return true;
		}
		ret = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName.OnEnterTree)
		{
			return true;
		}
		if (method == MethodName.OnReady)
		{
			return true;
		}
		if (method == MethodName.GetBiomeConfigDepths)
		{
			return true;
		}
		if (method == MethodName.GetBottomDepth)
		{
			return true;
		}
		if (method == MethodName.CalculateTotalGenerationDepth)
		{
			return true;
		}
		if (method == MethodName.ConvertDepthWithCustomGame)
		{
			return true;
		}
		if (method == MethodName.OnExitTree)
		{
			return true;
		}
		if (method == MethodName.InitWorld)
		{
			return true;
		}
		if (method == MethodName.RunProceduralRecordTest)
		{
			return true;
		}
		if (method == MethodName.RecordSpawn)
		{
			return true;
		}
		if (method == MethodName.DumpRecordedSpawns)
		{
			return true;
		}
		if (method == MethodName.GetBiomeForPosition)
		{
			return true;
		}
		if (method == MethodName.GetIndexForDepthPosition)
		{
			return true;
		}
		if (method == MethodName.GetBiomeMappingForFirstBiomeConfig)
		{
			return true;
		}
		if (method == MethodName.GetIndexForBiomeMapping)
		{
			return true;
		}
		if (method == MethodName.GetBiomeMappingForDepthIndex)
		{
			return true;
		}
		if (method == MethodName.GetTotalDepth)
		{
			return true;
		}
		if (method == MethodName.ReinterpretFloat)
		{
			return true;
		}
		if (method == MethodName.GetPositionSeed)
		{
			return true;
		}
		if (method == MethodName.OnDestroy)
		{
			return true;
		}
		if (method == MethodName.OnUpdate)
		{
			return true;
		}
		if (method == MethodName.FinalizeSceneLoad)
		{
			return true;
		}
		if (method == MethodName.GetMaterialForId)
		{
			return true;
		}
		if (method == MethodName.MarkObjectAsDead)
		{
			return true;
		}
		if (method == MethodName.IsObjectMarkedAsDead)
		{
			return true;
		}
		if (method == MethodName.MarkObjectAsDespawned)
		{
			return true;
		}
		if (method == MethodName.DrawVoxelDensities)
		{
			return true;
		}
		if (method == MethodName.SetUpdateMaterialEverySecond)
		{
			return true;
		}
		if (method == MethodName.UpdateProceduralMaterial)
		{
			return true;
		}
		if (method == MethodName.CreateTexture2DArray)
		{
			return true;
		}
		if (method == MethodName.ToBiome1)
		{
			return true;
		}
		if (method == MethodName.ToBiome1End)
		{
			return true;
		}
		if (method == MethodName.ToBiome2)
		{
			return true;
		}
		if (method == MethodName.ToBiome2End)
		{
			return true;
		}
		if (method == MethodName.ToBiome3)
		{
			return true;
		}
		if (method == MethodName.ToBiome4)
		{
			return true;
		}
		if (method == MethodName.ToBiomeEnd)
		{
			return true;
		}
		if (method == MethodName.TeleportToDepth)
		{
			return true;
		}
		if (method == MethodName._Notification)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.Materials)
		{
			Materials = VariantUtils.ConvertToSystemArrayOfGodotObject<MaterialConfig>(in value);
			return true;
		}
		if (name == PropertyName.MaterialStone)
		{
			MaterialStone = VariantUtils.ConvertTo<MaterialConfig>(in value);
			return true;
		}
		if (name == PropertyName.MaterialRockHard)
		{
			MaterialRockHard = VariantUtils.ConvertTo<MaterialConfig>(in value);
			return true;
		}
		if (name == PropertyName.HubBiomeGenerationConfig)
		{
			HubBiomeGenerationConfig = VariantUtils.ConvertTo<BiomeGenerationConfig>(in value);
			return true;
		}
		if (name == PropertyName.BiomeGenerationConfigs)
		{
			BiomeGenerationConfigs = VariantUtils.ConvertToSystemArrayOfGodotObject<BiomeGenerationConfig>(in value);
			return true;
		}
		if (name == PropertyName.DefaultInfiniteBiomeConfigs)
		{
			DefaultInfiniteBiomeConfigs = VariantUtils.ConvertToSystemArrayOfGodotObject<BiomeConfig>(in value);
			return true;
		}
		if (name == PropertyName.DefaultBiome)
		{
			DefaultBiome = VariantUtils.ConvertTo<BiomeConfig>(in value);
			return true;
		}
		if (name == PropertyName.Material)
		{
			Material = VariantUtils.ConvertTo<Material>(in value);
			return true;
		}
		if (name == PropertyName.ChunkSize)
		{
			ChunkSize = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.StartCaveRadius)
		{
			StartCaveRadius = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.SpawnStartCave)
		{
			SpawnStartCave = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.FinalizeSceneLoadTimeout)
		{
			FinalizeSceneLoadTimeout = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == PropertyName._defaultDepthMappingLow)
		{
			_defaultDepthMappingLow = VariantUtils.ConvertTo<BiomeDepthMapping>(in value);
			return true;
		}
		if (name == PropertyName._defaultDepthMappingHigh)
		{
			_defaultDepthMappingHigh = VariantUtils.ConvertTo<BiomeDepthMapping>(in value);
			return true;
		}
		if (name == PropertyName._hasSpawnedStartCave)
		{
			_hasSpawnedStartCave = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._updateMaterialEverySecond)
		{
			_updateMaterialEverySecond = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._materialUpdateTime)
		{
			_materialUpdateTime = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.RecordProceduralSpawns)
		{
			RecordProceduralSpawns = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._currentBiomeGenerationConfig)
		{
			_currentBiomeGenerationConfig = VariantUtils.ConvertTo<BiomeGenerationConfig>(in value);
			return true;
		}
		if (name == PropertyName._didCalculateBottomDepth)
		{
			_didCalculateBottomDepth = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._bottomDepth)
		{
			_bottomDepth = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._defaultBiomeConfig)
		{
			_defaultBiomeConfig = VariantUtils.ConvertTo<BiomeConfig>(in value);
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
		if (name == PropertyName.WorldSeed)
		{
			value = VariantUtils.CreateFrom<int>(WorldSeed);
			return true;
		}
		if (name == PropertyName.Materials)
		{
			GodotObject[] materials = Materials;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(materials);
			return true;
		}
		if (name == PropertyName.MaterialStone)
		{
			value = VariantUtils.CreateFrom(in MaterialStone);
			return true;
		}
		if (name == PropertyName.MaterialRockHard)
		{
			value = VariantUtils.CreateFrom(in MaterialRockHard);
			return true;
		}
		if (name == PropertyName.HubBiomeGenerationConfig)
		{
			value = VariantUtils.CreateFrom(in HubBiomeGenerationConfig);
			return true;
		}
		if (name == PropertyName.BiomeGenerationConfigs)
		{
			GodotObject[] materials = BiomeGenerationConfigs;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(materials);
			return true;
		}
		if (name == PropertyName.DefaultInfiniteBiomeConfigs)
		{
			GodotObject[] materials = DefaultInfiniteBiomeConfigs;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(materials);
			return true;
		}
		if (name == PropertyName.DefaultBiome)
		{
			value = VariantUtils.CreateFrom(in DefaultBiome);
			return true;
		}
		if (name == PropertyName.Material)
		{
			value = VariantUtils.CreateFrom(in Material);
			return true;
		}
		if (name == PropertyName.ChunkSize)
		{
			value = VariantUtils.CreateFrom(in ChunkSize);
			return true;
		}
		if (name == PropertyName.StartCaveRadius)
		{
			value = VariantUtils.CreateFrom(in StartCaveRadius);
			return true;
		}
		if (name == PropertyName.SpawnStartCave)
		{
			value = VariantUtils.CreateFrom(in SpawnStartCave);
			return true;
		}
		if (name == PropertyName.FinalizeSceneLoadTimeout)
		{
			value = VariantUtils.CreateFrom(in FinalizeSceneLoadTimeout);
			return true;
		}
		if (name == PropertyName._defaultDepthMappingLow)
		{
			value = VariantUtils.CreateFrom(in _defaultDepthMappingLow);
			return true;
		}
		if (name == PropertyName._defaultDepthMappingHigh)
		{
			value = VariantUtils.CreateFrom(in _defaultDepthMappingHigh);
			return true;
		}
		if (name == PropertyName._hasSpawnedStartCave)
		{
			value = VariantUtils.CreateFrom(in _hasSpawnedStartCave);
			return true;
		}
		if (name == PropertyName._updateMaterialEverySecond)
		{
			value = VariantUtils.CreateFrom(in _updateMaterialEverySecond);
			return true;
		}
		if (name == PropertyName._materialUpdateTime)
		{
			value = VariantUtils.CreateFrom(in _materialUpdateTime);
			return true;
		}
		if (name == PropertyName.RecordProceduralSpawns)
		{
			value = VariantUtils.CreateFrom(in RecordProceduralSpawns);
			return true;
		}
		if (name == PropertyName._currentBiomeGenerationConfig)
		{
			value = VariantUtils.CreateFrom(in _currentBiomeGenerationConfig);
			return true;
		}
		if (name == PropertyName._didCalculateBottomDepth)
		{
			value = VariantUtils.CreateFrom(in _didCalculateBottomDepth);
			return true;
		}
		if (name == PropertyName._bottomDepth)
		{
			value = VariantUtils.CreateFrom(in _bottomDepth);
			return true;
		}
		if (name == PropertyName._defaultBiomeConfig)
		{
			value = VariantUtils.CreateFrom(in _defaultBiomeConfig);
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
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Array, PropertyName.Materials, PropertyHint.TypeString, "24/17:MaterialConfig", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.MaterialStone, PropertyHint.ResourceType, "MaterialConfig", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.MaterialRockHard, PropertyHint.ResourceType, "MaterialConfig", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.HubBiomeGenerationConfig, PropertyHint.ResourceType, "BiomeGenerationConfig", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Array, PropertyName.BiomeGenerationConfigs, PropertyHint.TypeString, "24/17:BiomeGenerationConfig", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Array, PropertyName.DefaultInfiniteBiomeConfigs, PropertyHint.TypeString, "24/17:BiomeConfig", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.DefaultBiome, PropertyHint.ResourceType, "BiomeConfig", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Material, PropertyHint.ResourceType, "Material", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.ChunkSize, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.StartCaveRadius, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.SpawnStartCave, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.FinalizeSceneLoadTimeout, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.WorldSeed, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._defaultDepthMappingLow, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._defaultDepthMappingHigh, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName._hasSpawnedStartCave, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName._updateMaterialEverySecond, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._materialUpdateTime, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName.RecordProceduralSpawns, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._currentBiomeGenerationConfig, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName._didCalculateBottomDepth, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._bottomDepth, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._defaultBiomeConfig, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName._biomeLength, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		StringName materials = PropertyName.Materials;
		GodotObject[] materials2 = Materials;
		info.AddProperty(materials, Variant.CreateFrom(materials2));
		info.AddProperty(PropertyName.MaterialStone, Variant.From(in MaterialStone));
		info.AddProperty(PropertyName.MaterialRockHard, Variant.From(in MaterialRockHard));
		info.AddProperty(PropertyName.HubBiomeGenerationConfig, Variant.From(in HubBiomeGenerationConfig));
		StringName biomeGenerationConfigs = PropertyName.BiomeGenerationConfigs;
		materials2 = BiomeGenerationConfigs;
		info.AddProperty(biomeGenerationConfigs, Variant.CreateFrom(materials2));
		StringName defaultInfiniteBiomeConfigs = PropertyName.DefaultInfiniteBiomeConfigs;
		materials2 = DefaultInfiniteBiomeConfigs;
		info.AddProperty(defaultInfiniteBiomeConfigs, Variant.CreateFrom(materials2));
		info.AddProperty(PropertyName.DefaultBiome, Variant.From(in DefaultBiome));
		info.AddProperty(PropertyName.Material, Variant.From(in Material));
		info.AddProperty(PropertyName.ChunkSize, Variant.From(in ChunkSize));
		info.AddProperty(PropertyName.StartCaveRadius, Variant.From(in StartCaveRadius));
		info.AddProperty(PropertyName.SpawnStartCave, Variant.From(in SpawnStartCave));
		info.AddProperty(PropertyName.FinalizeSceneLoadTimeout, Variant.From(in FinalizeSceneLoadTimeout));
		info.AddProperty(PropertyName._defaultDepthMappingLow, Variant.From(in _defaultDepthMappingLow));
		info.AddProperty(PropertyName._defaultDepthMappingHigh, Variant.From(in _defaultDepthMappingHigh));
		info.AddProperty(PropertyName._hasSpawnedStartCave, Variant.From(in _hasSpawnedStartCave));
		info.AddProperty(PropertyName._updateMaterialEverySecond, Variant.From(in _updateMaterialEverySecond));
		info.AddProperty(PropertyName._materialUpdateTime, Variant.From(in _materialUpdateTime));
		info.AddProperty(PropertyName.RecordProceduralSpawns, Variant.From(in RecordProceduralSpawns));
		info.AddProperty(PropertyName._currentBiomeGenerationConfig, Variant.From(in _currentBiomeGenerationConfig));
		info.AddProperty(PropertyName._didCalculateBottomDepth, Variant.From(in _didCalculateBottomDepth));
		info.AddProperty(PropertyName._bottomDepth, Variant.From(in _bottomDepth));
		info.AddProperty(PropertyName._defaultBiomeConfig, Variant.From(in _defaultBiomeConfig));
		info.AddProperty(PropertyName._biomeLength, Variant.From(in _biomeLength));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Materials, out var value))
		{
			Materials = value.AsGodotObjectArray<MaterialConfig>();
		}
		if (info.TryGetProperty(PropertyName.MaterialStone, out var value2))
		{
			MaterialStone = value2.As<MaterialConfig>();
		}
		if (info.TryGetProperty(PropertyName.MaterialRockHard, out var value3))
		{
			MaterialRockHard = value3.As<MaterialConfig>();
		}
		if (info.TryGetProperty(PropertyName.HubBiomeGenerationConfig, out var value4))
		{
			HubBiomeGenerationConfig = value4.As<BiomeGenerationConfig>();
		}
		if (info.TryGetProperty(PropertyName.BiomeGenerationConfigs, out var value5))
		{
			BiomeGenerationConfigs = value5.AsGodotObjectArray<BiomeGenerationConfig>();
		}
		if (info.TryGetProperty(PropertyName.DefaultInfiniteBiomeConfigs, out var value6))
		{
			DefaultInfiniteBiomeConfigs = value6.AsGodotObjectArray<BiomeConfig>();
		}
		if (info.TryGetProperty(PropertyName.DefaultBiome, out var value7))
		{
			DefaultBiome = value7.As<BiomeConfig>();
		}
		if (info.TryGetProperty(PropertyName.Material, out var value8))
		{
			Material = value8.As<Material>();
		}
		if (info.TryGetProperty(PropertyName.ChunkSize, out var value9))
		{
			ChunkSize = value9.As<int>();
		}
		if (info.TryGetProperty(PropertyName.StartCaveRadius, out var value10))
		{
			StartCaveRadius = value10.As<int>();
		}
		if (info.TryGetProperty(PropertyName.SpawnStartCave, out var value11))
		{
			SpawnStartCave = value11.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.FinalizeSceneLoadTimeout, out var value12))
		{
			FinalizeSceneLoadTimeout = value12.As<double>();
		}
		if (info.TryGetProperty(PropertyName._defaultDepthMappingLow, out var value13))
		{
			_defaultDepthMappingLow = value13.As<BiomeDepthMapping>();
		}
		if (info.TryGetProperty(PropertyName._defaultDepthMappingHigh, out var value14))
		{
			_defaultDepthMappingHigh = value14.As<BiomeDepthMapping>();
		}
		if (info.TryGetProperty(PropertyName._hasSpawnedStartCave, out var value15))
		{
			_hasSpawnedStartCave = value15.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._updateMaterialEverySecond, out var value16))
		{
			_updateMaterialEverySecond = value16.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._materialUpdateTime, out var value17))
		{
			_materialUpdateTime = value17.As<float>();
		}
		if (info.TryGetProperty(PropertyName.RecordProceduralSpawns, out var value18))
		{
			RecordProceduralSpawns = value18.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._currentBiomeGenerationConfig, out var value19))
		{
			_currentBiomeGenerationConfig = value19.As<BiomeGenerationConfig>();
		}
		if (info.TryGetProperty(PropertyName._didCalculateBottomDepth, out var value20))
		{
			_didCalculateBottomDepth = value20.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._bottomDepth, out var value21))
		{
			_bottomDepth = value21.As<float>();
		}
		if (info.TryGetProperty(PropertyName._defaultBiomeConfig, out var value22))
		{
			_defaultBiomeConfig = value22.As<BiomeConfig>();
		}
		if (info.TryGetProperty(PropertyName._biomeLength, out var value23))
		{
			_biomeLength = value23.As<CustomGameSettingsBiomeLength>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.ProceduralCaveComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public LifecycleUpdateType GetUpdateType()
	{
		return LifecycleUpdateType.Update;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ProcessNotification(int what)
	{
		LifecycleHelper.ProcessNotification(this, this, what);
	}
}
