using System;
using System.Collections.Generic;
using Godot;

public class VoxelChunk3DComponent
{
	[Export(PropertyHint.None, "")]
	public Material Material;

	[Export(PropertyHint.None, "")]
	public int ChunkSize = 16;

	[Export(PropertyHint.None, "")]
	public Vector3I ChunkID;

	public Func<float, float, float, VoxelData> VoxelFunction;

	public Func<float, float, float, Vector3> VoxelNormalFunction;

	public MeshInstance3D MeshInstance;

	public CollisionShape3D CollisionShape;

	public int ChunkNumber;

	public bool HasBorder = true;

	public bool HasChunkIDAsOffset = true;

	public bool IsCustomChunk;

	public Vector3 GlobalPosition;

	public List<ChunkLoaderComponent> ChunkLoaders = new List<ChunkLoaderComponent>();

	public bool IsImposterLoaded;

	public Action OnLoadQueue;

	public VoxelData[,,] Voxels;

	public bool IsAlive = true;

	private Dictionary<long, int> vertIndices = new Dictionary<long, int>();

	private List<int> _indicesA = new List<int>();

	private List<Vector3> _verticesA = new List<Vector3>();

	private List<byte> _materialsA = new List<byte>();

	private List<int> _indicesB = new List<int>();

	private List<Vector3> _verticesB = new List<Vector3>();

	private List<byte> _materialsB = new List<byte>();

	private bool _safeSwapIsA;

	private bool _updateReady;

	private bool _isFinishing;

	private bool _updateRunning;

	private bool _shouldRender;

	private Node3D _parent;

	private StaticBody3D _staticBody;

	private VoxelField3D _field;

	private bool _isDirty;

	private float[,,] _densityCache;

	private byte[,,] _materialCache;

	public List<Vector3> SafeVertices
	{
		get
		{
			if (!_safeSwapIsA)
			{
				return _verticesB;
			}
			return _verticesA;
		}
	}

	public List<int> SafeIndices
	{
		get
		{
			if (!_safeSwapIsA)
			{
				return _indicesB;
			}
			return _indicesA;
		}
	}

	public List<byte> SafeMaterials
	{
		get
		{
			if (!_safeSwapIsA)
			{
				return _materialsB;
			}
			return _materialsA;
		}
	}

	public bool IsRunningThread => _updateRunning;

	public bool IsRendering => _shouldRender;

	public bool HasCollider
	{
		get
		{
			if (CollisionShape.IsValid())
			{
				return CollisionShape.Shape != null;
			}
			return false;
		}
	}

	public bool IsDirtyOrWaiting
	{
		get
		{
			if (!_isDirty && !_updateReady)
			{
				return _updateRunning;
			}
			return true;
		}
	}

	public VoxelChunk3DComponent(int size, Node3D parent, VoxelField3D field, Vector3 worldPosition)
	{
		_parent = parent;
		_field = field;
		GlobalPosition = worldPosition;
		ChunkSize = size;
		Voxels = new VoxelData[ChunkSize, ChunkSize, ChunkSize];
		for (int i = 0; i < ChunkSize; i++)
		{
			for (int j = 0; j < ChunkSize; j++)
			{
				for (int k = 0; k < ChunkSize; k++)
				{
					Voxels[i, j, k] = new VoxelData
					{
						density = float.MaxValue,
						materialId = 0
					};
				}
			}
		}
		MeshInstance = new MeshInstance3D();
		parent.AddChild(MeshInstance, forceReadableName: false, Node.InternalMode.Disabled);
		MeshInstance.SetLayerMask(2u);
		_staticBody = new StaticBody3D();
		_staticBody.CollisionLayer = 4u;
		parent.AddChild(_staticBody, forceReadableName: false, Node.InternalMode.Disabled);
		CollisionShape = new CollisionShape3D();
		_staticBody.AddChild(CollisionShape, forceReadableName: false, Node.InternalMode.Disabled);
		MeshInstance.GlobalPosition = worldPosition;
		_staticBody.GlobalPosition = worldPosition;
	}

	public void SetDirty()
	{
		if (!_isDirty)
		{
			_isDirty = true;
			_field.ChunksNeedingUpdate.Enqueue(this);
		}
	}

	public void ClearDirty()
	{
		_isDirty = false;
	}

	public bool IsDirty()
	{
		return _isDirty;
	}

	public void SetShouldRender(bool shouldRender)
	{
		_shouldRender = shouldRender;
		SetDirty();
	}

	public void UpdateShouldShowVisually()
	{
		bool shouldShowVisually = GetShouldShowVisually();
		if (!_updateRunning && !_updateReady && !_isFinishing)
		{
			MeshInstance.Visible = shouldShowVisually;
		}
	}

	private bool GetShouldShowVisually()
	{
		foreach (ChunkLoaderComponent chunkLoader in ChunkLoaders)
		{
			if (chunkLoader.VisuallyLoadMeshes)
			{
				return true;
			}
		}
		return false;
	}

	public bool UpdateMeshInThread()
	{
		if (!_updateRunning || _updateReady || _isFinishing)
		{
			return false;
		}
		Vector3I vector3I = (HasChunkIDAsOffset ? (ChunkID * ChunkSize) : Vector3I.Zero);
		int num = (HasBorder ? 1 : 0);
		int num2 = vector3I.X - num;
		int num3 = vector3I.Y - num;
		int num4 = vector3I.Z - num;
		int num5 = vector3I.X + ChunkSize + num;
		int num6 = vector3I.Y + ChunkSize + num;
		int num7 = vector3I.Z + ChunkSize + num;
		if (_densityCache == null)
		{
			_densityCache = new float[num5 - num2 + 3, num6 - num3 + 3, num7 - num4 + 3];
		}
		if (_materialCache == null)
		{
			_materialCache = new byte[num5 - num2 + 3, num6 - num3 + 3, num7 - num4 + 3];
		}
		for (int i = num2 - 1; i <= num5 + 1; i++)
		{
			for (int j = num3 - 1; j <= num6 + 1; j++)
			{
				for (int k = num4 - 1; k <= num7 + 1; k++)
				{
					VoxelData voxelAt = _field.GetVoxelAt(new Vector3I(i, j, k));
					_densityCache[i - (num2 - 1), j - (num3 - 1), k - (num4 - 1)] = voxelAt.density;
					_materialCache[i - (num2 - 1), j - (num3 - 1), k - (num4 - 1)] = voxelAt.materialId;
				}
			}
		}
		if (_safeSwapIsA)
		{
			DualContour3D.DualContour3DUpdateMesh_Partial(ref _densityCache, ref _materialCache, num2, num3, num4, num5, num6, num7, -vector3I, ref _verticesB, ref vertIndices, ref _indicesB, ref _materialsB);
		}
		else
		{
			DualContour3D.DualContour3DUpdateMesh_Partial(ref _densityCache, ref _materialCache, num2, num3, num4, num5, num6, num7, -vector3I, ref _verticesA, ref vertIndices, ref _indicesA, ref _materialsA);
		}
		_updateReady = true;
		_updateRunning = false;
		_field.ChunksNeedingUpdate.Enqueue(this);
		return true;
	}

	public bool Update(double delta)
	{
		if (_updateReady && !_isFinishing)
		{
			_isFinishing = true;
			if (!_shouldRender)
			{
				DisableVisuals();
				_isFinishing = false;
				_updateReady = false;
			}
			else
			{
				WorldEntity.LogOperation($"[CHUNK UPDATE] {ChunkID} START");
				if (_safeSwapIsA)
				{
					DualContour3D.DualContour3DUpdateMesh_Finish(_verticesB, vertIndices, _indicesB, _materialsB, FinishMeshGeneration);
				}
				else
				{
					DualContour3D.DualContour3DUpdateMesh_Finish(_verticesA, vertIndices, _indicesA, _materialsA, FinishMeshGeneration);
				}
			}
		}
		if (IsDirty() && !_isFinishing && !_updateRunning)
		{
			if (_shouldRender)
			{
				_updateReady = false;
				_updateRunning = true;
				_field.ScheduleThreadUpdate(this);
			}
			else
			{
				DisableVisuals();
			}
			ClearDirty();
		}
		return !_isDirty;
	}

	private void FinishMeshGeneration(Mesh mesh, ConcavePolygonShape3D shape)
	{
		if (_parent.IsValid())
		{
			if (mesh.GetSurfaceCount() > 0)
			{
				mesh.SurfaceSetMaterial(0, Material);
			}
			WorldEntity.LogOperation($"[CHUNK UPDATE] {ChunkID} MESH ASSIGN");
			MeshInstance.Mesh = mesh;
			CollisionShape.Shape = shape;
			WorldEntity.LogOperation($"[CHUNK UPDATE] {ChunkID} END");
			MeshInstance.Visible = true;
			MeshInstance.Visible = GetShouldShowVisually();
			_safeSwapIsA = !_safeSwapIsA;
			if (!_staticBody.IsInsideTree())
			{
				_parent.AddChild(_staticBody, forceReadableName: false, Node.InternalMode.Disabled);
			}
			if (!MeshInstance.IsInsideTree())
			{
				_parent.AddChild(MeshInstance, forceReadableName: false, Node.InternalMode.Disabled);
			}
			_isFinishing = false;
			_updateReady = false;
			WorldEntity.LogOperation($"[CHUNK UPDATE] {ChunkID} END END");
		}
	}

	public void Destroy()
	{
		if (MeshInstance != null)
		{
			MeshInstance.QueueFree();
		}
		if (CollisionShape != null)
		{
			CollisionShape.QueueFree();
		}
		if (_staticBody != null)
		{
			_staticBody.QueueFree();
		}
	}

	private void DisableVisuals()
	{
		MeshInstance.Mesh = null;
		CollisionShape.Shape = null;
		if (_staticBody.IsInsideTree())
		{
			_staticBody.GetParent().RemoveChild(_staticBody);
		}
		if (MeshInstance.IsInsideTree())
		{
			MeshInstance.GetParent().RemoveChild(MeshInstance);
		}
		_densityCache = null;
		_materialCache = null;
	}
}
