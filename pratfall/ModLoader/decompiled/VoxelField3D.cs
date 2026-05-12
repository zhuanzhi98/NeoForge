using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using Godot;

public class VoxelField3D
{
	public static double ActionBudgetInFrameTimeScale = 0.20000000298023224;

	public int ChunkSize;

	public float MinDistanceToPlayers = 1f;

	public Vector3 WorldOffset;

	public Func<float, float, float, VoxelData> VoxelFunction;

	public Func<float, float, float, Vector3> VoxelNormalFunction;

	public Action<Vector3I> OnChunkImposterLoaded;

	public HashSet<byte> MaterialsThatCannotBeReplaced = new HashSet<byte>();

	public ConcurrentDictionary<Vector3I, VoxelChunk3DComponent> Chunks = new ConcurrentDictionary<Vector3I, VoxelChunk3DComponent>();

	public Dictionary<Vector3I, VoxelChunk3DComponent> ChunksInLoading = new Dictionary<Vector3I, VoxelChunk3DComponent>();

	public ConcurrentDictionary<Vector3I, VoxelChunk3DComponent> CustomChunks = new ConcurrentDictionary<Vector3I, VoxelChunk3DComponent>();

	public ConcurrentDictionary<int, VoxelChunk3DComponent> ChunkNumberMapping = new ConcurrentDictionary<int, VoxelChunk3DComponent>();

	public ConcurrentDictionary<Vector3I, ConcurrentDictionary<Vector3I, VoxelData>> PreLoadModifiedVoxels = new ConcurrentDictionary<Vector3I, ConcurrentDictionary<Vector3I, VoxelData>>();

	public Dictionary<Vector3I, List<IEntity>> EntityChunkMapping = new Dictionary<Vector3I, List<IEntity>>();

	public Dictionary<Vector3I, List<ChunkInstanceMeshMapping>> InstancedMeshChunkMapping = new Dictionary<Vector3I, List<ChunkInstanceMeshMapping>>();

	public Func<Vector3, Vector3I, VoxelChunk3DComponent> CreateChunk;

	public ConcurrentQueue<VoxelChunk3DComponent> ChunksNeedingUpdate = new ConcurrentQueue<VoxelChunk3DComponent>();

	public ConcurrentDictionary<int, ConcurrentQueue<VoxelChunk3DComponent>> ChunksNeedingThreadUpdate = new ConcurrentDictionary<int, ConcurrentQueue<VoxelChunk3DComponent>>();

	private Dictionary<Vector3I, List<Action<Vector3, VoxelData>>> VoxelChangedNotifications = new Dictionary<Vector3I, List<Action<Vector3, VoxelData>>>();

	private Dictionary<Action<Vector3, VoxelData>, List<Vector3I>> VoxelChangedRegistrations = new Dictionary<Action<Vector3, VoxelData>, List<Vector3I>>();

	private int _threadCount = 4;

	private List<Thread> _updateThreads = new List<Thread>();

	private bool _hasWriteLock;

	private int _threadWriteLock;

	private List<Action> _updateActions = new List<Action>();

	private int _chunkNumber;

	private bool _shutdown;

	private List<Vector3I> _voxelChangedList = new List<Vector3I>();

	private bool _notifyVoxelChanges = true;

	private List<VoxelChunk3DComponent> _chunksToRequeue = new List<VoxelChunk3DComponent>();

	private HashSet<Vector3I> _cachedMaterialChanges = new HashSet<Vector3I>();

	public int GetActionsCount()
	{
		return _updateActions.Count;
	}

	public VoxelField3D(int size)
	{
		ChunkSize = size;
		_threadCount = Mathf.Max(1, System.Environment.ProcessorCount - 1);
		for (int i = 0; i < _threadCount; i++)
		{
			ChunksNeedingThreadUpdate.AddOrUpdate(i, (int key) => new ConcurrentQueue<VoxelChunk3DComponent>(), (int key, ConcurrentQueue<VoxelChunk3DComponent> old) => new ConcurrentQueue<VoxelChunk3DComponent>());
			Thread thread = new Thread(UpdateChunksInThread);
			thread.Priority = ThreadPriority.Lowest;
			thread.IsBackground = true;
			thread.Start(i);
			_updateThreads.Add(thread);
		}
		VoxelFunction = (float x, float y, float z) => SampleField(x, y, z);
		VoxelNormalFunction = delegate(float x, float y, float z)
		{
			float num = 0.01f;
			float x2 = SampleField(x + num, y, z).density - SampleField(x - num, y, z).density;
			float y2 = SampleField(x, y + num, z).density - SampleField(x, y - num, z).density;
			float z2 = SampleField(x, y, z + num).density - SampleField(x, y, z - num).density;
			return new Vector3(x2, y2, z2).Normalized();
		};
	}

	public void AddVoxelChangedNotification(Vector3I pos, int radius, Action<Vector3, VoxelData> callback)
	{
		for (int i = -radius; i <= radius; i++)
		{
			for (int j = -radius; j <= radius; j++)
			{
				for (int k = -radius; k <= radius; k++)
				{
					AddVoxelChangedNotification(pos + new Vector3I(i, j, k), callback);
				}
			}
		}
	}

	public void AddVoxelChangedNotification(Vector3I pos, Action<Vector3, VoxelData> callback)
	{
		pos -= (Vector3I)WorldOffset;
		if (VoxelChangedNotifications.TryGetValue(pos, out var value))
		{
			value.Add(callback);
		}
		else
		{
			VoxelChangedNotifications[pos] = new List<Action<Vector3, VoxelData>> { callback };
		}
		if (VoxelChangedRegistrations.TryGetValue(callback, out var value2))
		{
			value2.Add(pos);
			return;
		}
		VoxelChangedRegistrations[callback] = new List<Vector3I> { pos };
	}

	public void RemoveVoxelChangedNotification(Vector3I pos, Action<Vector3, VoxelData> callback)
	{
		pos -= (Vector3I)WorldOffset;
		if (VoxelChangedNotifications.TryGetValue(pos, out var value))
		{
			value.Remove(callback);
			if (value.Count == 0)
			{
				VoxelChangedNotifications.Remove(pos);
			}
		}
		VoxelChangedRegistrations.Remove(callback);
	}

	public void RemoveVoxelChangedNotification(Action<Vector3, VoxelData> callback)
	{
		if (!VoxelChangedRegistrations.TryGetValue(callback, out var value))
		{
			return;
		}
		foreach (Vector3I item in value)
		{
			if (VoxelChangedNotifications.TryGetValue(item, out var value2))
			{
				value2.Remove(callback);
				if (value2.Count == 0)
				{
					VoxelChangedNotifications.Remove(item);
				}
			}
		}
		VoxelChangedRegistrations.Remove(callback);
	}

	public void ScheduleThreadUpdate(VoxelChunk3DComponent chunk)
	{
		ChunksNeedingThreadUpdate[chunk.ChunkNumber % _threadCount].Enqueue(chunk);
	}

	private void UpdateChunksInThread(object offset)
	{
		while (!_shutdown)
		{
			if (_hasWriteLock && _threadWriteLock == 0)
			{
				Thread.Sleep(10);
				continue;
			}
			Interlocked.Increment(ref _threadWriteLock);
			int num = 0;
			List<VoxelChunk3DComponent> list = new List<VoxelChunk3DComponent>();
			ConcurrentQueue<VoxelChunk3DComponent> concurrentQueue = ChunksNeedingThreadUpdate[(int)offset];
			VoxelChunk3DComponent result;
			while (concurrentQueue.TryDequeue(out result))
			{
				if (result.ChunkNumber % _threadCount == (int)offset)
				{
					if (result.IsRunningThread)
					{
						num++;
					}
					if (!result.IsAlive || !result.UpdateMeshInThread())
					{
						list.Add(result);
					}
				}
			}
			foreach (VoxelChunk3DComponent item in list)
			{
				concurrentQueue.Enqueue(item);
			}
			foreach (KeyValuePair<Vector3I, VoxelChunk3DComponent> customChunk in CustomChunks)
			{
				if (customChunk.Value.ChunkNumber % _threadCount == (int)offset)
				{
					if (customChunk.Value.IsRunningThread)
					{
						num++;
					}
					customChunk.Value.UpdateMeshInThread();
				}
			}
			_ = 0;
			Interlocked.Decrement(ref _threadWriteLock);
			Thread.Sleep(50);
		}
	}

	public void Destroy()
	{
		_shutdown = true;
		for (int i = 0; i < _updateThreads.Count; i++)
		{
			_updateThreads[i].Join();
		}
		foreach (KeyValuePair<Vector3I, VoxelChunk3DComponent> chunk in Chunks)
		{
			chunk.Value.Destroy();
		}
		foreach (VoxelChunk3DComponent value in CustomChunks.Values)
		{
			value.Destroy();
		}
	}

	public void Regenerate()
	{
		foreach (KeyValuePair<Vector3I, VoxelChunk3DComponent> chunk in Chunks)
		{
			for (int i = 0; i < ChunkSize; i++)
			{
				for (int j = 0; j < ChunkSize; j++)
				{
					for (int k = 0; k < ChunkSize; k++)
					{
						Vector3I pos = chunk.Value.ChunkID * ChunkSize + new Vector3I(i, j, k);
						chunk.Value.Voxels[i, j, k] = ProceduralCaveComponent.Instance.InitVoxels(pos, ChunkSpawnType.Spawn);
					}
				}
			}
			chunk.Value.SetDirty();
		}
	}

	public VoxelChunk3DComponent GetChunkWithNumber(int number)
	{
		if (ChunkNumberMapping.TryGetValue(number, out var value))
		{
			return value;
		}
		return null;
	}

	public void Update(double delta)
	{
		_chunksToRequeue.Clear();
		VoxelChunk3DComponent result;
		while (ChunksNeedingUpdate.TryDequeue(out result))
		{
			if (result.IsAlive && !result.Update(delta))
			{
				_chunksToRequeue.Add(result);
			}
		}
		foreach (VoxelChunk3DComponent item in _chunksToRequeue)
		{
			ChunksNeedingUpdate.Enqueue(item);
		}
		double num = ActionBudgetInFrameTimeScale * BudgetWorker.Instance.CurrentTargetDeltaTime * 1000.0;
		if (_updateActions.Count <= 0 || _hasWriteLock || _threadWriteLock != 0)
		{
			return;
		}
		_hasWriteLock = true;
		WorldEntity.LogOperation("[Voxel Update] START");
		ulong ticksMsec = Time.GetTicksMsec();
		for (int i = 0; i < _updateActions.Count; i++)
		{
			_updateActions[i]();
			_updateActions.RemoveAt(i--);
			if ((double)(Time.GetTicksMsec() - ticksMsec) > num)
			{
				break;
			}
		}
		WorldEntity.LogOperation("[Voxel Update] END");
		_hasWriteLock = false;
	}

	private void QueueVoxelChanged(Vector3I pos)
	{
		if (_notifyVoxelChanges)
		{
			HandleVoxelChanged(pos);
		}
	}

	private void HandleVoxelChanged(Vector3I pos)
	{
		if (VoxelChangedNotifications.TryGetValue(pos, out var value))
		{
			for (int i = 0; i < value.Count; i++)
			{
				value[i](pos, GetVoxelAt(pos));
			}
		}
	}

	public VoxelChunk3DComponent AddCustomChunk(VoxelChunk3DComponent chunk, Vector3 worldPos, int size, Func<Vector3I, VoxelData> initVoxels, VoxelData defaultData)
	{
		chunk.HasBorder = true;
		chunk.HasChunkIDAsOffset = false;
		chunk.ChunkID = GetChunkIdFromWorldPosition(worldPos);
		chunk.IsCustomChunk = true;
		chunk.VoxelFunction = (float x, float y, float z) => SampleCustomChunk(chunk, x, y, z, defaultData);
		chunk.VoxelNormalFunction = delegate(float x, float y, float z)
		{
			float num = 0.01f;
			float x2 = SampleCustomChunk(chunk, x + num, y, z, defaultData).density - SampleCustomChunk(chunk, x - num, y, z, defaultData).density;
			float y2 = SampleCustomChunk(chunk, x, y + num, z, defaultData).density - SampleCustomChunk(chunk, x, y - num, z, defaultData).density;
			float z2 = SampleCustomChunk(chunk, x, y, z + num, defaultData).density - SampleCustomChunk(chunk, x, y, z - num, defaultData).density;
			return new Vector3(x2, y2, z2).Normalized();
		};
		chunk.GlobalPosition = worldPos;
		chunk.ChunkNumber = _chunkNumber++;
		_updateActions.Add(delegate
		{
			CustomChunks.AddOrUpdate(chunk.ChunkID, (Vector3I key) => chunk, (Vector3I key, VoxelChunk3DComponent old) => chunk);
			ChunkNumberMapping.AddOrUpdate(chunk.ChunkNumber, (int key) => chunk, (int key, VoxelChunk3DComponent old) => chunk);
			for (int num = 0; num < size; num++)
			{
				for (int num2 = 0; num2 < size; num2++)
				{
					for (int num3 = 0; num3 < size; num3++)
					{
						chunk.Voxels[num, num2, num3] = initVoxels(new Vector3I(num, num2, num3));
					}
				}
			}
			chunk.SetDirty();
		});
		return chunk;
	}

	public VoxelChunk3DComponent LoadChunk(Vector3I pos, bool immediately = false, Action onLoaded = null)
	{
		if (Chunks.TryGetValue(pos, out var value))
		{
			onLoaded?.Invoke();
			return value;
		}
		if (ChunksInLoading.TryGetValue(pos, out value))
		{
			VoxelChunk3DComponent voxelChunk3DComponent = value;
			voxelChunk3DComponent.OnLoadQueue = (Action)Delegate.Combine(voxelChunk3DComponent.OnLoadQueue, onLoaded);
			return value;
		}
		VoxelChunk3DComponent chunk = CreateChunk(WorldOffset + pos * ChunkSize, pos);
		chunk.ChunkSize = ChunkSize;
		chunk.ChunkID = pos;
		chunk.VoxelFunction = VoxelFunction;
		chunk.VoxelNormalFunction = VoxelNormalFunction;
		chunk.ChunkNumber = _chunkNumber++;
		ChunksInLoading[pos] = chunk;
		WorldEntity.LogOperation($"[LoadChunk] START {pos}");
		Action action = delegate
		{
			BudgetWorker.Instance.EnqueueInThread(delegate
			{
				int num = ChunkSize * ChunkSize * ChunkSize;
				for (int i = 0; i < num; i++)
				{
					int num2 = i % ChunkSize;
					int num3 = i / ChunkSize % ChunkSize;
					int num4 = i / (ChunkSize * ChunkSize);
					Vector3I pos2 = chunk.ChunkID * ChunkSize + new Vector3I(num2, num3, num4);
					chunk.Voxels[num2, num3, num4] = ProceduralCaveComponent.Instance.InitVoxels(pos2, ChunkSpawnType.Spawn);
				}
				DeferredManager.Instance.Schedule(delegate
				{
					if (PreLoadModifiedVoxels.TryGetValue(pos, out var value2))
					{
						foreach (KeyValuePair<Vector3I, VoxelData> item in value2)
						{
							chunk.Voxels[item.Key.X, item.Key.Y, item.Key.Z] = item.Value;
						}
						PreLoadModifiedVoxels.Remove(pos, out value2);
					}
					ChunksInLoading.Remove(pos);
					Chunks.AddOrUpdate(chunk.ChunkID, (Vector3I key) => chunk, (Vector3I key, VoxelChunk3DComponent old) => chunk);
					ChunkNumberMapping.AddOrUpdate(chunk.ChunkNumber, (int key) => chunk, (int key, VoxelChunk3DComponent old) => chunk);
					chunk.SetDirty();
					chunk.SetShouldRender(shouldRender: true);
					chunk.OnLoadQueue?.Invoke();
					onLoaded?.Invoke();
					chunk.OnLoadQueue = null;
					WorldEntity.LogOperation($"[LoadChunk] END {pos}");
				});
			});
		};
		if (immediately)
		{
			action();
		}
		else
		{
			_updateActions.Add(action);
		}
		return chunk;
	}

	public int RegisterInstancedMeshOnChunk(Vector3 worldPos, Mesh mesh, Transform3D transform, bool despawnOnChunkUnload = true)
	{
		Vector3I chunkIdFromWorldPosition = GetChunkIdFromWorldPosition(worldPos);
		if (!InstancedMeshChunkMapping.TryGetValue(chunkIdFromWorldPosition, out var value))
		{
			value = new List<ChunkInstanceMeshMapping>();
			InstancedMeshChunkMapping[chunkIdFromWorldPosition] = value;
		}
		int num = InstanceDrawManager.Instance.AddInstance(mesh, transform);
		value.Add(new ChunkInstanceMeshMapping
		{
			Mesh = mesh,
			Index = num,
			Pos = worldPos,
			DespawnOnChunkUnload = despawnOnChunkUnload
		});
		return num;
	}

	public void UnregisterInstancedMeshOnChunk(Vector3 worldPos, int index, Mesh mesh)
	{
		Vector3I chunkIdFromWorldPosition = GetChunkIdFromWorldPosition(worldPos);
		if (!InstancedMeshChunkMapping.TryGetValue(chunkIdFromWorldPosition, out var value))
		{
			return;
		}
		for (int num = value.Count - 1; num >= 0; num--)
		{
			ChunkInstanceMeshMapping chunkInstanceMeshMapping = value[num];
			if (chunkInstanceMeshMapping.Index == index && chunkInstanceMeshMapping.Mesh == mesh)
			{
				InstanceDrawManager.Instance.RemoveInstance(chunkInstanceMeshMapping.Mesh, chunkInstanceMeshMapping.Index);
				value.RemoveAt(num);
			}
		}
	}

	public void ClearInstancedMeshesAtPosition(Vector3 worldPos, float radius)
	{
		Vector3I chunkIdFromWorldPosition = GetChunkIdFromWorldPosition(worldPos - new Vector3(radius, radius, radius));
		Vector3I chunkIdFromWorldPosition2 = GetChunkIdFromWorldPosition(worldPos + new Vector3(radius, radius, radius));
		for (int i = chunkIdFromWorldPosition.X; i <= chunkIdFromWorldPosition2.X; i++)
		{
			for (int j = chunkIdFromWorldPosition.Y; j <= chunkIdFromWorldPosition2.Y; j++)
			{
				for (int k = chunkIdFromWorldPosition.Z; k <= chunkIdFromWorldPosition2.Z; k++)
				{
					if (!InstancedMeshChunkMapping.TryGetValue(new Vector3I(i, j, k), out var value))
					{
						continue;
					}
					for (int num = value.Count - 1; num >= 0; num--)
					{
						ChunkInstanceMeshMapping chunkInstanceMeshMapping = value[num];
						if (chunkInstanceMeshMapping.Pos.DistanceSquaredTo(worldPos) <= radius * radius)
						{
							InstanceDrawManager.Instance.RemoveInstance(chunkInstanceMeshMapping.Mesh, chunkInstanceMeshMapping.Index);
							value.RemoveAt(num);
						}
					}
				}
			}
		}
	}

	public void ClearInstancedMeshOnChunk(Vector3I pos)
	{
		if (!InstancedMeshChunkMapping.TryGetValue(pos, out var value))
		{
			return;
		}
		for (int num = value.Count - 1; num >= 0; num--)
		{
			ChunkInstanceMeshMapping chunkInstanceMeshMapping = value[num];
			if (chunkInstanceMeshMapping.DespawnOnChunkUnload)
			{
				InstanceDrawManager.Instance.RemoveInstance(chunkInstanceMeshMapping.Mesh, chunkInstanceMeshMapping.Index);
				value.RemoveAt(num);
			}
		}
	}

	public void RegisterEntityOnChunk(Vector3I pos, IEntity entity)
	{
		if (EntityChunkMapping.TryGetValue(pos, out var value))
		{
			value.Add(entity);
			return;
		}
		EntityChunkMapping[pos] = new List<IEntity> { entity };
	}

	public void UnregisterEntityOnChunk(Vector3I pos, IEntity entity)
	{
		if (EntityChunkMapping.TryGetValue(pos, out var value))
		{
			value.Remove(entity);
			if (value.Count == 0)
			{
				EntityChunkMapping.Remove(pos);
			}
		}
	}

	public void ClearEntitiesInChunk(Vector3I pos)
	{
		if (!EntityChunkMapping.TryGetValue(pos, out var value))
		{
			return;
		}
		for (int num = value.Count - 1; num >= 0; num--)
		{
			if (!value[num].NetworkComponent.IsValid() || value[num].NetworkComponent.HasAuthority())
			{
				Node3D node = value[num] as Node3D;
				BudgetWorker.Instance.Enqueue(delegate
				{
					bool flag = false;
					if (node is IEntity entity && entity.IsEntityValid() && entity.ChunkEntityComponent.IsValid() && entity.ChunkEntityComponent.IsPooled)
					{
						flag = node.ReturnToPool<Node>();
					}
					if (!flag && node.IsValid())
					{
						node.Free();
					}
				});
			}
			value.RemoveAt(num);
		}
	}

	public void UnloadChunk(Vector3I pos)
	{
		if (Chunks.TryGetValue(pos, out var chunk))
		{
			_updateActions.Add(delegate
			{
				chunk.IsAlive = false;
				Chunks.Remove(chunk.ChunkID, out var _);
			});
		}
		ClearEntitiesInChunk(pos);
		ClearInstancedMeshOnChunk(pos);
	}

	public void AddChunkLoader(Vector3I pos, ChunkLoaderComponent chunkLoader)
	{
		_updateActions.Add(delegate
		{
			if (Chunks.TryGetValue(pos, out var value))
			{
				if (!value.ChunkLoaders.Contains(chunkLoader))
				{
					value.ChunkLoaders.Add(chunkLoader);
					value.UpdateShouldShowVisually();
					if (value.ChunkLoaders.Count == 1)
					{
						SetChunkShouldRender(value, shouldRender: true);
					}
				}
			}
			else
			{
				value = LoadChunk(pos, immediately: true);
				value.ChunkLoaders.Add(chunkLoader);
				value.UpdateShouldShowVisually();
			}
		});
	}

	public void AddChunkImposterLoader(Vector3I pos, ChunkLoaderComponent chunkLoader)
	{
		_updateActions.Add(delegate
		{
			if (Chunks.TryGetValue(pos, out var value) && !value.IsImposterLoaded)
			{
				value.IsImposterLoaded = true;
				OnChunkImposterLoaded?.Invoke(pos);
			}
		});
	}

	public void RemoveChunkLoader(Vector3I pos, ChunkLoaderComponent chunkLoader)
	{
		_updateActions.Add(delegate
		{
			if (Chunks.TryGetValue(pos, out var value))
			{
				value.ChunkLoaders.Remove(chunkLoader);
				value.UpdateShouldShowVisually();
				if (value.ChunkLoaders.Count == 0)
				{
					SetChunkShouldRender(value, shouldRender: false);
				}
			}
		});
	}

	public void SetChunkShouldRender(VoxelChunk3DComponent chunk, bool shouldRender)
	{
		chunk.SetShouldRender(shouldRender);
		if (!shouldRender)
		{
			chunk.IsImposterLoaded = false;
			ClearEntitiesInChunk(chunk.ChunkID);
			ClearInstancedMeshOnChunk(chunk.ChunkID);
			return;
		}
		for (int i = 0; i < ChunkSize; i++)
		{
			for (int j = 0; j < ChunkSize; j++)
			{
				for (int k = 0; k < ChunkSize; k++)
				{
					Vector3I pos = chunk.ChunkID * ChunkSize + new Vector3I(i, j, k);
					VoxelData voxelData = chunk.Voxels[i, j, k];
					ProceduralCaveComponent.Instance.InitVoxels_EntitiesOnly(pos, voxelData);
				}
			}
		}
		chunk.SetDirty();
	}

	public VoxelData GetVoxelAtWorldPosition(Vector3 pos)
	{
		return GetVoxelAt((Vector3I)(pos - WorldOffset));
	}

	public VoxelData GetVoxelAt(Vector3I pos)
	{
		Vector3I chunkIdFromLocalPosition = GetChunkIdFromLocalPosition(pos);
		int num = Mod(pos.X, ChunkSize);
		int num2 = Mod(pos.Y, ChunkSize);
		int num3 = Mod(pos.Z, ChunkSize);
		if (Chunks.TryGetValue(chunkIdFromLocalPosition, out var value))
		{
			return value.Voxels[num, num2, num3];
		}
		if (PreLoadModifiedVoxels.TryGetValue(chunkIdFromLocalPosition, out var value2) && value2.TryGetValue(new Vector3I(num, num2, num3), out var value3))
		{
			return value3;
		}
		return ProceduralCaveComponent.Instance.InitVoxels(pos, ChunkSpawnType.Unloaded);
	}

	private VoxelData GetVoxelAtCustomChunk(VoxelChunk3DComponent chunk, Vector3I pos, VoxelData defaultVoxel = default(VoxelData))
	{
		if (pos.X < 0 || pos.Y < 0 || pos.Z < 0 || pos.X >= chunk.ChunkSize || pos.Y >= chunk.ChunkSize || pos.Z >= chunk.ChunkSize)
		{
			return defaultVoxel;
		}
		return chunk.Voxels[pos.X, pos.Y, pos.Z];
	}

	public void SetVoxelAt(Vector3I pos, VoxelData data)
	{
		_updateActions.Add(delegate
		{
			data.materialId = CustomGameManager.ConvertMaterial(data.materialId);
			Vector3I chunkIdFromLocalPosition = GetChunkIdFromLocalPosition(pos);
			if (Chunks.TryGetValue(chunkIdFromLocalPosition, out var value))
			{
				int num = Mod(pos.X, ChunkSize);
				int num2 = Mod(pos.Y, ChunkSize);
				int num3 = Mod(pos.Z, ChunkSize);
				VoxelData voxel = value.Voxels[num, num2, num3];
				if (IsAllowedToChangeVoxel(voxel))
				{
					value.Voxels[num, num2, num3] = data;
					value.SetDirty();
					QueueVoxelChanged(pos);
					MarkNeighboursDirtyIfNeeded(pos, num, num2, num3);
				}
			}
		});
	}

	private void SetVoxelAtDirectly(Vector3I pos, VoxelData data)
	{
		Vector3I chunkIdFromLocalPosition = GetChunkIdFromLocalPosition(pos);
		int num = Mod(pos.X, ChunkSize);
		int num2 = Mod(pos.Y, ChunkSize);
		int num3 = Mod(pos.Z, ChunkSize);
		if (Chunks.TryGetValue(chunkIdFromLocalPosition, out var value))
		{
			VoxelData voxelData = value.Voxels[num, num2, num3];
			bool num4 = !voxelData.density.ApproximatelyEqual(data.density) || voxelData.materialId != data.materialId;
			value.Voxels[num, num2, num3] = data;
			value.SetDirty();
			if (num4)
			{
				QueueVoxelChanged(pos);
			}
			MarkNeighboursDirtyIfNeeded(pos, num, num2, num3);
			return;
		}
		Vector3I localPos = new Vector3I(num, num2, num3);
		if (PreLoadModifiedVoxels.TryGetValue(chunkIdFromLocalPosition, out var value2))
		{
			value2[localPos] = data;
			return;
		}
		PreLoadModifiedVoxels.AddOrUpdate(chunkIdFromLocalPosition, delegate
		{
			ConcurrentDictionary<Vector3I, VoxelData> concurrentDictionary = new ConcurrentDictionary<Vector3I, VoxelData>();
			concurrentDictionary.AddOrUpdate(localPos, (Vector3I vector3I) => data, (Vector3I vector3I, VoxelData old) => data);
			return concurrentDictionary;
		}, delegate(Vector3I key, ConcurrentDictionary<Vector3I, VoxelData> old)
		{
			old.AddOrUpdate(localPos, (Vector3I vector3I) => data, (Vector3I vector3I, VoxelData voxelData2) => data);
			return old;
		});
	}

	private void MarkNeighboursDirtyIfNeeded(Vector3I pos, int x, int y, int z)
	{
		if (x != 0 && y != 0 && z != 0 && x != ChunkSize - 1 && y != ChunkSize - 1 && z != ChunkSize - 1)
		{
			return;
		}
		Vector3I chunkIdFromLocalPosition = GetChunkIdFromLocalPosition(pos);
		for (int i = -1; i <= 1; i++)
		{
			for (int j = -1; j <= 1; j++)
			{
				for (int k = -1; k <= 1; k++)
				{
					Vector3I chunkIdFromLocalPosition2 = GetChunkIdFromLocalPosition(pos + new Vector3I(i, j, k));
					if (chunkIdFromLocalPosition2 != chunkIdFromLocalPosition && Chunks.TryGetValue(chunkIdFromLocalPosition2, out var value))
					{
						value.SetDirty();
					}
				}
			}
		}
	}

	private void SetVoxelAtDirectlyCustomChunk(VoxelChunk3DComponent chunk, Vector3I pos, VoxelData data)
	{
		if (pos.X >= 0 && pos.Y >= 0 && pos.Z >= 0 && pos.X < chunk.ChunkSize && pos.Y < chunk.ChunkSize && pos.Z < chunk.ChunkSize)
		{
			chunk.Voxels[pos.X, pos.Y, pos.Z] = data;
			chunk.SetDirty();
		}
	}

	private int Mod(int val, int mod)
	{
		return (val % mod + mod) % mod;
	}

	public void EnsureChunkAtPositionLoaded(Vector3I pos, int radius, Action onLoaded = null)
	{
		int queued = 0;
		bool flag = false;
		for (int i = -radius; i <= radius; i++)
		{
			for (int j = -radius; j <= radius; j++)
			{
				for (int k = -radius; k <= radius; k++)
				{
					Vector3I chunkIdFromWorldPosition = GetChunkIdFromWorldPosition(pos + new Vector3I(i, j, k));
					if (Chunks.TryGetValue(chunkIdFromWorldPosition, out var _))
					{
						continue;
					}
					queued++;
					flag = true;
					LoadChunk(chunkIdFromWorldPosition, immediately: false, delegate
					{
						queued--;
						if (queued == 0)
						{
							onLoaded?.Invoke();
						}
					});
				}
			}
		}
		if (!flag)
		{
			onLoaded?.Invoke();
		}
	}

	public void EnsureChunkAreNotDirty(Vector3I pos, int radius, Action onReady)
	{
		Job.Create(delegate(JobHandle j, double d)
		{
			if (_updateActions.Count <= 0)
			{
				for (int i = -radius; i <= radius; i++)
				{
					for (int k = -radius; k <= radius; k++)
					{
						for (int l = -radius; l <= radius; l++)
						{
							Vector3I chunkIdFromWorldPosition = GetChunkIdFromWorldPosition(pos + new Vector3I(i, k, l));
							if (!Chunks.TryGetValue(chunkIdFromWorldPosition, out var value) || value.IsDirtyOrWaiting)
							{
								return;
							}
						}
					}
				}
				for (int m = -radius; m <= radius; m++)
				{
					for (int n = -radius; n <= radius; n++)
					{
						for (int num = -radius; num <= radius; num++)
						{
							Vector3I chunkIdFromWorldPosition2 = GetChunkIdFromWorldPosition(pos + new Vector3I(m, n, num));
							if (!Chunks.TryGetValue(chunkIdFromWorldPosition2, out var value2) || value2.IsDirtyOrWaiting)
							{
								return;
							}
						}
					}
				}
				Job.Complete(ref j);
				onReady?.Invoke();
			}
		});
	}

	public void ChangeMaterialInSphere(Vector3 center, float radius, MaterialConfig material, Func<VoxelData, bool> predicate = null)
	{
		byte materialId = CustomGameManager.ConvertMaterial(material.MaterialId);
		_updateActions.Add(delegate
		{
			WorldEntity.LogOperation($"[ChangeMaterialInSphere] START {center} {radius}");
			Vector3 vector = center - WorldOffset - Vector3.One * 0.5f;
			float num = radius;
			int num2 = (int)MathF.Floor(vector.X - num) - 1;
			int num3 = (int)MathF.Ceiling(vector.X + num) + 1;
			int num4 = (int)MathF.Floor(vector.Y - num) - 1;
			int num5 = (int)MathF.Ceiling(vector.Y + num) + 1;
			int num6 = (int)MathF.Floor(vector.Z - num) - 1;
			int num7 = (int)MathF.Ceiling(vector.Z + num) + 1;
			for (int i = num2; i <= num3; i++)
			{
				for (int j = num4; j <= num5; j++)
				{
					for (int k = num6; k <= num7; k++)
					{
						float num8 = (float)i - vector.X;
						float num9 = (float)j - vector.Y;
						float num10 = (float)k - vector.Z;
						if (!(MathF.Sqrt(num8 * num8 + num9 * num9 + num10 * num10) > radius))
						{
							Vector3I pos = new Vector3I(i, j, k);
							VoxelData voxelAt = GetVoxelAt(pos);
							if (predicate == null || predicate(voxelAt))
							{
								if (material.IsValid() && IsAllowedToChangeVoxel(voxelAt))
								{
									voxelAt.materialId = materialId;
								}
								SetVoxelAtDirectly(pos, voxelAt);
							}
						}
					}
				}
			}
			WorldEntity.LogOperation($"[ChangeMaterialInSphere] END {center} {radius}");
		});
	}

	private bool IsAllowedToChangeVoxel(VoxelData voxel)
	{
		if (voxel.density > 0f)
		{
			return true;
		}
		if (MaterialsThatCannotBeReplaced.Contains(voxel.materialId))
		{
			return false;
		}
		return true;
	}

	public void AddSphere(Vector3 center, float radius, MaterialConfig material = null, bool cut = false, VoxelChunk3DComponent customChunk = null, bool isSetup = false, Func<VoxelData, bool> predicate = null, bool useCustomGameSettings = true)
	{
		byte materialId = 0;
		if (material.IsValid())
		{
			materialId = material.MaterialId;
			if (useCustomGameSettings)
			{
				materialId = CustomGameManager.ConvertMaterial(material.MaterialId);
			}
		}
		_updateActions.Add(delegate
		{
			WorldEntity.LogOperation($"[AddSphere] START {center} {radius}");
			_cachedMaterialChanges.Clear();
			float num = 0.5f;
			bool notifyVoxelChanges = _notifyVoxelChanges;
			if (isSetup)
			{
				_notifyVoxelChanges = false;
			}
			Vector3 vector = center - WorldOffset;
			if (customChunk != null)
			{
				vector += WorldOffset;
			}
			float num2 = radius + num;
			int num3 = (int)MathF.Floor(vector.X - num2) - 1;
			int num4 = (int)MathF.Ceiling(vector.X + num2) + 1;
			int num5 = (int)MathF.Floor(vector.Y - num2) - 1;
			int num6 = (int)MathF.Ceiling(vector.Y + num2) + 1;
			int num7 = (int)MathF.Floor(vector.Z - num2) - 1;
			int num8 = (int)MathF.Ceiling(vector.Z + num2) + 1;
			for (int i = num3; i <= num4; i++)
			{
				for (int j = num5; j <= num6; j++)
				{
					for (int k = num7; k <= num8; k++)
					{
						float num9 = (float)i - vector.X;
						float num10 = (float)j - vector.Y;
						float num11 = (float)k - vector.Z;
						float num12 = MathF.Sqrt(num9 * num9 + num10 * num10 + num11 * num11) - radius;
						Vector3I vector3I = new Vector3I(i, j, k);
						VoxelData voxelData = ((customChunk != null) ? GetVoxelAtCustomChunk(customChunk, vector3I) : GetVoxelAt(vector3I));
						if (predicate == null || predicate(voxelData))
						{
							float density = voxelData.density;
							float num13;
							if (cut)
							{
								float b = 0f - num12;
								num13 = SmoothMax(voxelData.density, b, num);
							}
							else
							{
								num13 = SmoothMin(voxelData.density, num12, num);
							}
							if (num13 != density)
							{
								if (!cut && !IsFreeOfPlayers(vector3I + WorldOffset))
								{
									continue;
								}
								voxelData.density = num13;
								if (material.IsValid())
								{
									if (IsAllowedToChangeVoxel(voxelData))
									{
										voxelData.materialId = materialId;
									}
									if (!cut)
									{
										for (int l = -1; l <= 1; l++)
										{
											for (int m = -1; m <= 1; m++)
											{
												for (int n = -1; n <= 1; n++)
												{
													if (l != 0 || m != 0 || n != 0)
													{
														Vector3I item = vector3I + new Vector3I(l, m, n);
														_cachedMaterialChanges.Add(item);
													}
												}
											}
										}
									}
								}
							}
							if (customChunk != null)
							{
								SetVoxelAtDirectlyCustomChunk(customChunk, vector3I, voxelData);
							}
							else
							{
								SetVoxelAtDirectly(vector3I, voxelData);
							}
						}
					}
				}
			}
			foreach (Vector3I cachedMaterialChange in _cachedMaterialChanges)
			{
				VoxelData voxelAt = GetVoxelAt(cachedMaterialChange);
				if ((predicate == null || predicate(voxelAt)) && IsAllowedToChangeVoxel(voxelAt))
				{
					voxelAt.materialId = materialId;
					SetVoxelAtDirectly(cachedMaterialChange, voxelAt);
				}
			}
			_cachedMaterialChanges.Clear();
			if (isSetup)
			{
				_notifyVoxelChanges = notifyVoxelChanges;
			}
			WorldEntity.LogOperation($"[AddSphere] END {center} {radius}");
		});
	}

	private static float Lerp(float a, float b, float t)
	{
		return a * (1f - t) + b * t;
	}

	private static float Clamp01(float v)
	{
		if (v < 0f)
		{
			return 0f;
		}
		if (v > 1f)
		{
			return 1f;
		}
		return v;
	}

	private static float SmoothMin(float a, float b, float k)
	{
		if (k == 0f)
		{
			return Math.Min(a, b);
		}
		float num = Clamp01(0.5f + 0.5f * (b - a) / k);
		return Lerp(b, a, num) - k * num * (1f - num);
	}

	public static float SmoothMax(float a, float b, float k)
	{
		if (k == 0f)
		{
			return Math.Max(a, b);
		}
		return 0f - SmoothMin(0f - a, 0f - b, k);
	}

	private bool IsFreeOfPlayers(Vector3 pos)
	{
		foreach (Player item in PlayerManager.Instance.GetAllPlayer())
		{
			if ((item.Position + new Vector3(0f, item.PlayerHeight, 0f)).DistanceSquaredTo(pos) <= MinDistanceToPlayers * MinDistanceToPlayers)
			{
				return false;
			}
		}
		return true;
	}

	public void AddBox(Vector3 center, Vector3 halfExtents, MaterialConfig material = null, bool cut = false, bool isSetup = false)
	{
		byte materialId = 0;
		if (material.IsValid())
		{
			materialId = CustomGameManager.ConvertMaterial(material.MaterialId);
		}
		_updateActions.Add(delegate
		{
			WorldEntity.LogOperation($"[AddBox] START {center} {halfExtents}");
			_cachedMaterialChanges.Clear();
			bool notifyVoxelChanges = _notifyVoxelChanges;
			if (isSetup)
			{
				_notifyVoxelChanges = false;
			}
			center -= WorldOffset;
			int num = (int)MathF.Floor(center.X - halfExtents.X) - 1;
			int num2 = (int)MathF.Ceiling(center.X + halfExtents.X) + 1;
			int num3 = (int)MathF.Floor(center.Y - halfExtents.Y) - 1;
			int num4 = (int)MathF.Ceiling(center.Y + halfExtents.Y) + 1;
			int num5 = (int)MathF.Floor(center.Z - halfExtents.Z) - 1;
			int num6 = (int)MathF.Ceiling(center.Z + halfExtents.Z) + 1;
			for (int i = num; i <= num2; i++)
			{
				for (int j = num3; j <= num4; j++)
				{
					for (int k = num5; k <= num6; k++)
					{
						Vector3 vector = new Vector3(MathF.Abs((float)i - center.X) - halfExtents.X, MathF.Abs((float)j - center.Y) - halfExtents.Y, MathF.Abs((float)k - center.Z) - halfExtents.Z);
						float num7 = new Vector3(MathF.Max(vector.X, 0f), MathF.Max(vector.Y, 0f), MathF.Max(vector.Z, 0f)).Length();
						float num8 = MathF.Min(MathF.Max(vector.X, MathF.Max(vector.Y, vector.Z)), 0f);
						float num9 = num7 + num8;
						Vector3I vector3I = new Vector3I(i, j, k);
						VoxelData voxelAt = GetVoxelAt(vector3I);
						float density = voxelAt.density;
						if (cut)
						{
							voxelAt.density = MathF.Max(voxelAt.density, 0f - num9);
						}
						else
						{
							voxelAt.density = MathF.Min(voxelAt.density, num9);
						}
						if (voxelAt.density != density && material.IsValid())
						{
							if (IsAllowedToChangeVoxel(voxelAt))
							{
								voxelAt.materialId = materialId;
							}
							if (!cut)
							{
								for (int l = -1; l <= 1; l++)
								{
									for (int m = -1; m <= 1; m++)
									{
										for (int n = -1; n <= 1; n++)
										{
											if (l != 0 || m != 0 || n != 0)
											{
												Vector3I item = vector3I + new Vector3I(l, m, n);
												_cachedMaterialChanges.Add(item);
											}
										}
									}
								}
							}
						}
						SetVoxelAtDirectly(vector3I, voxelAt);
					}
				}
			}
			foreach (Vector3I cachedMaterialChange in _cachedMaterialChanges)
			{
				VoxelData voxelAt2 = GetVoxelAt(cachedMaterialChange);
				if (IsAllowedToChangeVoxel(voxelAt2))
				{
					voxelAt2.materialId = materialId;
					SetVoxelAtDirectly(cachedMaterialChange, voxelAt2);
				}
			}
			_cachedMaterialChanges.Clear();
			if (isSetup)
			{
				_notifyVoxelChanges = notifyVoxelChanges;
			}
			WorldEntity.LogOperation($"[AddBox] END {center} {halfExtents}");
		});
	}

	public void AddMesh(Vector3 origin, MeshSDF meshSdf, Transform3D transform, MaterialConfig material = null, bool cut = false, VoxelChunk3DComponent customChunk = null, bool isSetup = false)
	{
		byte materialId = 0;
		if (material.IsValid())
		{
			materialId = CustomGameManager.ConvertMaterial(material.MaterialId);
		}
		_updateActions.Add(delegate
		{
			bool notifyVoxelChanges = _notifyVoxelChanges;
			if (isSetup)
			{
				_notifyVoxelChanges = false;
			}
			meshSdf.Bake();
			for (int i = 0; i < meshSdf.Voxels.GetLength(0); i++)
			{
				for (int j = 0; j < meshSdf.Voxels.GetLength(1); j++)
				{
					for (int k = 0; k < meshSdf.Voxels.GetLength(2); k++)
					{
						Vector3 vector = new Vector3(i, j, k) * meshSdf.VoxelSize * meshSdf.Scale;
						Vector3 vector2 = transform * vector + origin;
						Vector3I pos = new Vector3I(Mathf.RoundToInt(vector2.X - WorldOffset.X), Mathf.RoundToInt(vector2.Y - WorldOffset.Y), Mathf.RoundToInt(vector2.Z - WorldOffset.Z));
						float voxel = meshSdf.GetVoxel(i, j, k);
						VoxelData voxelAt = GetVoxelAt(pos);
						if (cut)
						{
							if (voxelAt.density < 0f - voxel)
							{
								voxelAt.density = 0f - voxel;
								if (material.IsValid() && IsAllowedToChangeVoxel(voxelAt))
								{
									voxelAt.materialId = materialId;
								}
							}
						}
						else if (voxelAt.density > voxel)
						{
							voxelAt.density = voxel;
							if (material.IsValid())
							{
								if (IsAllowedToChangeVoxel(voxelAt))
								{
									voxelAt.materialId = materialId;
								}
								SetMaterialNeighboursAt(pos, materialId);
							}
						}
						SetVoxelAtDirectly(pos, voxelAt);
					}
				}
			}
			if (isSetup)
			{
				_notifyVoxelChanges = notifyVoxelChanges;
			}
		});
	}

	public void AddBakedMesh(Vector3 origin, BakedMeshSDF bakedMeshSdf, Transform3D transform, MaterialConfig material = null, bool cut = false, VoxelChunk3DComponent customChunk = null, bool isSetup = false)
	{
		byte materialId = 0;
		if (material.IsValid())
		{
			materialId = CustomGameManager.ConvertMaterial(material.MaterialId);
		}
		_updateActions.Add(delegate
		{
			bool notifyVoxelChanges = _notifyVoxelChanges;
			if (isSetup)
			{
				_notifyVoxelChanges = false;
			}
			Vector3 vector = bakedMeshSdf.VoxelDimensions * bakedMeshSdf.CellSize * bakedMeshSdf.WorldScale;
			Vector3 vector2 = origin;
			Vector3 vector3 = origin + vector;
			Vector3I vector3I = new Vector3I(Mathf.RoundToInt(vector2.X - WorldOffset.X), Mathf.RoundToInt(vector2.Y - WorldOffset.Y), Mathf.RoundToInt(vector2.Z - WorldOffset.Z));
			Vector3I vector3I2 = new Vector3I(Mathf.RoundToInt(vector3.X - WorldOffset.X), Mathf.RoundToInt(vector3.Y - WorldOffset.Y), Mathf.RoundToInt(vector3.Z - WorldOffset.Z));
			for (int i = vector3I.X; i <= vector3I2.X; i++)
			{
				for (int j = vector3I.Y; j <= vector3I2.Y; j++)
				{
					for (int k = vector3I.Z; k <= vector3I2.Z; k++)
					{
						Vector3I vector3I3 = new Vector3I(i, j, k);
						Vector3 vector4 = WorldOffset + vector3I3;
						Vector3 vector5 = transform.Inverse() * (vector4 - origin) / (bakedMeshSdf.WorldScale * bakedMeshSdf.CellSize);
						int num = Mathf.FloorToInt(vector5.X);
						int num2 = Mathf.FloorToInt(vector5.Y);
						int num3 = Mathf.FloorToInt(vector5.Z);
						if (num >= 0 && num < bakedMeshSdf.VoxelDimensions.X && num2 >= 0 && num2 < bakedMeshSdf.VoxelDimensions.Y && num3 >= 0 && num3 < bakedMeshSdf.VoxelDimensions.Z)
						{
							float voxel = bakedMeshSdf.GetVoxel(num, num2, num3);
							VoxelData voxelAt = GetVoxelAt(vector3I3);
							if (cut)
							{
								if (voxelAt.density < 0f - voxel)
								{
									voxelAt.density = 0f - voxel;
									if (material.IsValid())
									{
										voxelAt.materialId = materialId;
									}
								}
							}
							else if (voxelAt.density > voxel)
							{
								voxelAt.density = voxel;
								if (material.IsValid())
								{
									voxelAt.materialId = materialId;
									SetMaterialNeighboursAt(vector3I3, materialId);
								}
							}
							SetVoxelAtDirectly(vector3I3, voxelAt);
						}
					}
				}
			}
			if (isSetup)
			{
				_notifyVoxelChanges = notifyVoxelChanges;
			}
		});
	}

	public void SetMaterialNeighboursAt(Vector3I pos, byte matId, Func<VoxelData, bool> predicate = null)
	{
		for (int i = -1; i <= 1; i++)
		{
			for (int j = -1; j <= 1; j++)
			{
				for (int k = -1; k <= 1; k++)
				{
					if (i != 0 || j != 0 || k != 0)
					{
						VoxelData voxelAt = GetVoxelAt(pos + new Vector3I(i, j, k));
						if (IsAllowedToChangeVoxel(voxelAt))
						{
							voxelAt.materialId = matId;
							SetVoxelAtDirectly(pos + new Vector3I(i, j, k), voxelAt);
						}
					}
				}
			}
		}
	}

	public VoxelChunk3DComponent GetChunkAtWorldPosition(Vector3 position)
	{
		Vector3I chunkIdFromWorldPosition = GetChunkIdFromWorldPosition(position);
		if (Chunks.TryGetValue(chunkIdFromWorldPosition, out var value))
		{
			return value;
		}
		return null;
	}

	public VoxelChunk3DComponent GetChunkWithId(Vector3I chunkId)
	{
		if (Chunks.TryGetValue(chunkId, out var value))
		{
			return value;
		}
		return null;
	}

	public bool IsChunkLoadedAndHasCollider(Vector3I chunkId)
	{
		if (Chunks.TryGetValue(chunkId, out var value))
		{
			return value.HasCollider;
		}
		return false;
	}

	public bool IsChunkLoadedAndShouldRender(Vector3I chunkId)
	{
		if (Chunks.TryGetValue(chunkId, out var value))
		{
			return value.IsRendering;
		}
		return false;
	}

	public Vector3I GetChunkIdFromWorldPosition(Vector3 position)
	{
		Vector3 vector = position - WorldOffset;
		int x = (int)MathF.Floor(vector.X / (float)ChunkSize);
		int y = (int)MathF.Floor(vector.Y / (float)ChunkSize);
		int z = (int)MathF.Floor(vector.Z / (float)ChunkSize);
		return new Vector3I(x, y, z);
	}

	public Vector3I GetChunkIdFromLocalPosition(Vector3 position)
	{
		int x = (int)MathF.Floor(position.X / (float)ChunkSize);
		int y = (int)MathF.Floor(position.Y / (float)ChunkSize);
		int z = (int)MathF.Floor(position.Z / (float)ChunkSize);
		return new Vector3I(x, y, z);
	}

	public byte GetMajorityMaterialAround(Vector3 worldPos)
	{
		int[] array = new int[16];
		for (int i = -1; i <= 1; i++)
		{
			for (int j = -1; j <= 1; j++)
			{
				for (int k = -1; k <= 1; k++)
				{
					array[GetVoxelAtWorldPosition(worldPos + new Vector3I(i, j, k)).materialId]++;
				}
			}
		}
		byte result = 0;
		int num = 0;
		for (int l = 0; l < array.Length; l++)
		{
			if (array[l] > num)
			{
				num = array[l];
				result = (byte)l;
			}
		}
		return result;
	}

	public VoxelData SampleField(float x, float y, float z)
	{
		int num = Mathf.FloorToInt(x);
		int num2 = Mathf.FloorToInt(y);
		int num3 = Mathf.FloorToInt(z);
		int num4 = num + 1;
		int num5 = num2 + 1;
		int num6 = num3 + 1;
		float num7 = x - (float)num;
		float num8 = y - (float)num2;
		float num9 = z - (float)num3;
		float density = GetVoxelAt(new Vector3I(num, num2, num3)).density;
		float density2 = GetVoxelAt(new Vector3I(num, num2, num6)).density;
		float density3 = GetVoxelAt(new Vector3I(num, num5, num3)).density;
		float density4 = GetVoxelAt(new Vector3I(num, num5, num6)).density;
		float density5 = GetVoxelAt(new Vector3I(num4, num2, num3)).density;
		float density6 = GetVoxelAt(new Vector3I(num4, num2, num6)).density;
		float density7 = GetVoxelAt(new Vector3I(num4, num5, num3)).density;
		float density8 = GetVoxelAt(new Vector3I(num4, num5, num6)).density;
		float num10 = Mathf.Lerp(density, density5, num7);
		float num11 = Mathf.Lerp(density2, density6, num7);
		float to = Mathf.Lerp(density3, density7, num7);
		float to2 = Mathf.Lerp(density4, density8, num7);
		float num12 = Mathf.Lerp(num10, to, num8);
		float to3 = Mathf.Lerp(num11, to2, num8);
		float density9 = Mathf.Lerp(num12, to3, num9);
		int x2 = ((num7 < 0.5f) ? num : num4);
		int y2 = ((num8 < 0.5f) ? num2 : num5);
		int z2 = ((num9 < 0.5f) ? num3 : num6);
		byte materialId = GetVoxelAt(new Vector3I(x2, y2, z2)).materialId;
		VoxelData result = new VoxelData();
		result.density = density9;
		result.materialId = materialId;
		return result;
	}

	public VoxelData SampleCustomChunk(VoxelChunk3DComponent chunk, float x, float y, float z, VoxelData defaultData)
	{
		int num = Mathf.FloorToInt(x);
		int num2 = Mathf.FloorToInt(y);
		int num3 = Mathf.FloorToInt(z);
		int x2 = num + 1;
		int y2 = num2 + 1;
		int z2 = num3 + 1;
		float weight = x - (float)num;
		float weight2 = y - (float)num2;
		float weight3 = z - (float)num3;
		float density = GetVoxelAtCustomChunk(chunk, new Vector3I(num, num2, num3), defaultData).density;
		float density2 = GetVoxelAtCustomChunk(chunk, new Vector3I(num, num2, z2), defaultData).density;
		float density3 = GetVoxelAtCustomChunk(chunk, new Vector3I(num, y2, num3), defaultData).density;
		float density4 = GetVoxelAtCustomChunk(chunk, new Vector3I(num, y2, z2), defaultData).density;
		float density5 = GetVoxelAtCustomChunk(chunk, new Vector3I(x2, num2, num3), defaultData).density;
		float density6 = GetVoxelAtCustomChunk(chunk, new Vector3I(x2, num2, z2), defaultData).density;
		float density7 = GetVoxelAtCustomChunk(chunk, new Vector3I(x2, y2, num3), defaultData).density;
		float density8 = GetVoxelAtCustomChunk(chunk, new Vector3I(x2, y2, z2), defaultData).density;
		float num4 = Mathf.Lerp(density, density5, weight);
		float num5 = Mathf.Lerp(density2, density6, weight);
		float to = Mathf.Lerp(density3, density7, weight);
		float to2 = Mathf.Lerp(density4, density8, weight);
		float num6 = Mathf.Lerp(num4, to, weight2);
		float to3 = Mathf.Lerp(num5, to2, weight2);
		float density9 = Mathf.Lerp(num6, to3, weight3);
		VoxelData result = new VoxelData();
		result.density = density9;
		result.materialId = GetVoxelAtCustomChunk(chunk, new Vector3I(num, num2, num3), defaultData).materialId;
		return result;
	}

	public bool RayIntersectsTriangle(Vector3 rayOrigin, Vector3 rayDir, Vector3 v0, Vector3 v1, Vector3 v2, out float t, out float u, out float v, out float w)
	{
		t = (u = (v = (w = 0f)));
		Vector3 with = v1 - v0;
		Vector3 with2 = v2 - v0;
		Vector3 with3 = rayDir.Cross(with2);
		float num = with.Dot(with3);
		if (num > -1E-06f && num < 1E-06f)
		{
			return false;
		}
		float num2 = 1f / num;
		Vector3 vector = rayOrigin - v0;
		u = vector.Dot(with3) * num2;
		if (u < 0f || u > 1f)
		{
			return false;
		}
		Vector3 with4 = vector.Cross(with);
		v = rayDir.Dot(with4) * num2;
		if (v < 0f || u + v > 1f)
		{
			return false;
		}
		t = with2.Dot(with4) * num2;
		if (t <= 1E-06f)
		{
			return false;
		}
		w = 1f - u - v;
		return true;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private bool RayAabb(Vector3 origin, Vector3 dir, Vector3 min, Vector3 max)
	{
		float x = (min.X - origin.X) / dir.X;
		float y = (max.X - origin.X) / dir.X;
		float x2 = MathF.Min(x, y);
		float x3 = MathF.Max(x, y);
		x = (min.Y - origin.Y) / dir.Y;
		y = (max.Y - origin.Y) / dir.Y;
		x2 = MathF.Max(x2, MathF.Min(x, y));
		float x4 = MathF.Min(x3, MathF.Max(x, y));
		x = (min.Z - origin.Z) / dir.Z;
		y = (max.Z - origin.Z) / dir.Z;
		x2 = MathF.Max(x2, MathF.Min(x, y));
		return MathF.Min(x4, MathF.Max(x, y)) >= MathF.Max(x2, 0f);
	}

	private bool GetMaterialIdAtPosition(Vector3 position, Vector3 normal, VoxelChunk3DComponent chunk, out byte materialId, out bool isOutsideOfMesh, out Vector3 faceNormal)
	{
		isOutsideOfMesh = false;
		faceNormal = Vector3.Zero;
		bool result = false;
		byte b = 0;
		byte b2 = 0;
		byte b3 = 0;
		float num = float.MaxValue;
		materialId = 0;
		List<int> safeIndices = chunk.SafeIndices;
		List<Vector3> safeVertices = chunk.SafeVertices;
		List<byte> safeMaterials = chunk.SafeMaterials;
		Vector3 globalPosition = chunk.GlobalPosition;
		for (int i = 0; i < chunk.SafeIndices.Count; i += 3)
		{
			int index = safeIndices[i];
			int index2 = safeIndices[i + 1];
			int index3 = safeIndices[i + 2];
			Vector3 vector = safeVertices[index] + globalPosition;
			Vector3 vector2 = safeVertices[index2] + globalPosition;
			Vector3 vector3 = safeVertices[index3] + globalPosition;
			if (RayAabb(min: new Vector3(Mathf.Min(vector.X, Mathf.Min(vector2.X, vector3.X)), Mathf.Min(vector.Y, Mathf.Min(vector2.Y, vector3.Y)), Mathf.Min(vector.Z, Mathf.Min(vector2.Z, vector3.Z))), max: new Vector3(Mathf.Max(vector.X, Mathf.Max(vector2.X, vector3.X)), Mathf.Max(vector.Y, Mathf.Max(vector2.Y, vector3.Y)), Mathf.Max(vector.Z, Mathf.Max(vector2.Z, vector3.Z))), origin: position, dir: normal) && RayIntersectsTriangle(position, normal, vector, vector2, vector3, out var t, out var u, out var v, out var w) && t < num)
			{
				b = safeMaterials[index];
				b2 = safeMaterials[index2];
				b3 = safeMaterials[index3];
				Vector3 vector4 = (vector2 - vector).Cross(vector3 - vector).Normalized();
				float num2 = normal.Dot(vector4);
				isOutsideOfMesh = num2 > 0f;
				faceNormal = vector4;
				if (u >= v && u >= w)
				{
					materialId = b2;
				}
				else if (v >= u && v >= w)
				{
					materialId = b3;
				}
				else
				{
					materialId = b;
				}
				result = true;
				num = t;
			}
		}
		return result;
	}

	public bool RaycastMaterialId(Vector3 pos, Vector3 normal, out byte materialId)
	{
		VoxelChunk3DComponent chunkAtWorldPosition = GetChunkAtWorldPosition(pos);
		bool isOutsideOfMesh;
		Vector3 faceNormal;
		if (chunkAtWorldPosition != null)
		{
			return GetMaterialIdAtPosition(pos, normal, chunkAtWorldPosition, out materialId, out isOutsideOfMesh, out faceNormal);
		}
		materialId = 0;
		return false;
	}

	public bool RaycastMaterialId(Vector3 pos, Vector3 normal, out byte materialId, out bool isOutsideOfMesh, out Vector3 faceNormal)
	{
		isOutsideOfMesh = false;
		faceNormal = Vector3.Zero;
		VoxelChunk3DComponent chunkAtWorldPosition = GetChunkAtWorldPosition(pos);
		if (chunkAtWorldPosition != null)
		{
			return GetMaterialIdAtPosition(pos, normal, chunkAtWorldPosition, out materialId, out isOutsideOfMesh, out faceNormal);
		}
		materialId = 0;
		return false;
	}

	public void DebugDrawChunk(VoxelChunk3DComponent chunk, Color color, float duration)
	{
	}

	public void DebugDrawChunk(Vector3I chunkId, Color color, float duration)
	{
	}
}
