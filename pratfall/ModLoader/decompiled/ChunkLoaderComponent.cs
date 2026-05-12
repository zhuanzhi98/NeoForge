using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/procedural/ChunkLoaderComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class ChunkLoaderComponent : Node3D, IComponent, ILifecycleHandler
{
	public new class MethodName : Node3D.MethodName
	{
		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName SetVisuallyLoadMesh = "SetVisuallyLoadMesh";

		public static readonly StringName ResetChunks = "ResetChunks";

		public static readonly StringName IsOutsideOfUnloadBounds = "IsOutsideOfUnloadBounds";

		public static readonly StringName UpdateChunksAround = "UpdateChunksAround";

		public static readonly StringName HandleImposterLoad = "HandleImposterLoad";

		public static readonly StringName OnUpdate = "OnUpdate";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node3D.PropertyName
	{
		public static readonly StringName ChunksToLoadLeft = "ChunksToLoadLeft";

		public static readonly StringName ChunksToLoadRight = "ChunksToLoadRight";

		public static readonly StringName ChunksToLoadBack = "ChunksToLoadBack";

		public static readonly StringName ChunksToLoadForward = "ChunksToLoadForward";

		public static readonly StringName ChunksToLoadUp = "ChunksToLoadUp";

		public static readonly StringName ChunksToLoadDown = "ChunksToLoadDown";

		public static readonly StringName ChunkLoad2DDistance = "ChunkLoad2DDistance";

		public static readonly StringName ImposterChunksToLoadLeftRight = "ImposterChunksToLoadLeftRight";

		public static readonly StringName ImposterChunksToLoadBackForward = "ImposterChunksToLoadBackForward";

		public static readonly StringName ImposterChunksToLoadUpDown = "ImposterChunksToLoadUpDown";

		public static readonly StringName DontShowMeshesForOtherClients = "DontShowMeshesForOtherClients";

		public static readonly StringName VisuallyLoadMeshes = "VisuallyLoadMeshes";

		public static readonly StringName _oldChunkPosition = "_oldChunkPosition";
	}

	public new class SignalName : Node3D.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public Vector2I ChunksToLoadLeft = new Vector2I(3, 4);

	[Export(PropertyHint.None, "")]
	public Vector2I ChunksToLoadRight = new Vector2I(3, 4);

	[Export(PropertyHint.None, "")]
	public Vector2I ChunksToLoadBack = new Vector2I(3, 4);

	[Export(PropertyHint.None, "")]
	public Vector2I ChunksToLoadForward = new Vector2I(3, 4);

	[Export(PropertyHint.None, "")]
	public Vector2I ChunksToLoadUp = new Vector2I(2, 3);

	[Export(PropertyHint.None, "")]
	public Vector2I ChunksToLoadDown = new Vector2I(5, 6);

	[Export(PropertyHint.None, "")]
	public float ChunkLoad2DDistance = 3f;

	[Export(PropertyHint.None, "")]
	public Vector2I ImposterChunksToLoadLeftRight = new Vector2I(2, 2);

	[Export(PropertyHint.None, "")]
	public Vector2I ImposterChunksToLoadBackForward = new Vector2I(2, 2);

	[Export(PropertyHint.None, "")]
	public Vector2I ImposterChunksToLoadUpDown = new Vector2I(2, 2);

	[Export(PropertyHint.None, "")]
	public bool DontShowMeshesForOtherClients = true;

	public bool VisuallyLoadMeshes = true;

	private Vector3I _oldChunkPosition = new Vector3I(-10, -10, -10);

	private List<Vector3I> _loadedChunks = new List<Vector3I>();

	private IEntity __internalEntity;

	public List<Vector3I> LoadedChunks => _loadedChunks;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		GameEventBus.OnGameEventReceived += OnGameEventReceived;
		LevelManager instance = LevelManager.Instance;
		instance.OnPostLevelLoad = (Action)Delegate.Combine(instance.OnPostLevelLoad, new Action(ResetChunks));
		if (!Entity.NetworkComponent.HasAuthority() && DontShowMeshesForOtherClients)
		{
			SetVisuallyLoadMesh(load: false);
		}
	}

	public void OnDestroy()
	{
		foreach (Vector3I loadedChunk in _loadedChunks)
		{
			ProceduralCaveComponent.Instance.VoxelField.RemoveChunkLoader(loadedChunk, this);
		}
		_loadedChunks.Clear();
		GameEventBus.OnGameEventReceived -= OnGameEventReceived;
		LevelManager instance = LevelManager.Instance;
		instance.OnPostLevelLoad = (Action)Delegate.Remove(instance.OnPostLevelLoad, new Action(ResetChunks));
	}

	public void SetVisuallyLoadMesh(bool load)
	{
		VisuallyLoadMeshes = load;
		if (!ProceduralCaveComponent.Instance.IsValid() || ProceduralCaveComponent.Instance.VoxelField == null)
		{
			return;
		}
		foreach (Vector3I loadedChunk in LoadedChunks)
		{
			ProceduralCaveComponent.Instance.VoxelField.GetChunkWithId(loadedChunk)?.UpdateShouldShowVisually();
		}
	}

	public void ResetChunks()
	{
		_loadedChunks.Clear();
		_oldChunkPosition += new Vector3I(-10, -10, -10);
	}

	private void OnGameEventReceived(GameplayTag tag, IGameEvent eventData)
	{
		if (tag == GameplayTags.Game_Restart)
		{
			ResetChunks();
		}
	}

	private List<Vector3I> GetLoadedChunksAround(Vector3I pos)
	{
		List<Vector3I> list = new List<Vector3I>();
		for (int i = -ChunksToLoadLeft.X; i <= ChunksToLoadRight.X; i++)
		{
			for (int j = -ChunksToLoadDown.X; j <= ChunksToLoadUp.X; j++)
			{
				for (int k = -ChunksToLoadBack.X; k <= ChunksToLoadForward.X; k++)
				{
					if (!((float)(i * i + k * k) > ChunkLoad2DDistance * ChunkLoad2DDistance))
					{
						list.Add(new Vector3I(pos.X + i, pos.Y + j, pos.Z + k));
					}
				}
			}
		}
		return list;
	}

	private bool IsOutsideOfUnloadBounds(Vector3I chunkPos, Vector3I pos)
	{
		chunkPos -= pos;
		if (chunkPos.X < -ChunksToLoadLeft.Y || chunkPos.X > ChunksToLoadRight.Y)
		{
			return true;
		}
		if (chunkPos.Y < -ChunksToLoadDown.Y || chunkPos.Y > ChunksToLoadUp.Y)
		{
			return true;
		}
		if (chunkPos.Z < -ChunksToLoadBack.Y || chunkPos.Z > ChunksToLoadForward.Y)
		{
			return true;
		}
		return false;
	}

	private void UpdateChunksAround(Vector3 pos)
	{
		if (!ProceduralCaveComponent.Instance.IsValid() || ProceduralCaveComponent.Instance.VoxelField == null)
		{
			return;
		}
		VoxelField3D voxelField = ProceduralCaveComponent.Instance.VoxelField;
		Vector3I chunkIdFromWorldPosition = voxelField.GetChunkIdFromWorldPosition(pos);
		if (!(chunkIdFromWorldPosition != _oldChunkPosition))
		{
			return;
		}
		List<Vector3I> loadedChunksAround = GetLoadedChunksAround(chunkIdFromWorldPosition);
		List<Vector3I> list = new List<Vector3I>();
		foreach (Vector3I loadedChunk in _loadedChunks)
		{
			if (!loadedChunksAround.Contains(loadedChunk) && IsOutsideOfUnloadBounds(loadedChunk, chunkIdFromWorldPosition))
			{
				list.Add(loadedChunk);
			}
		}
		foreach (Vector3I item in list)
		{
			_loadedChunks.Remove(item);
			voxelField.RemoveChunkLoader(item, this);
		}
		foreach (Vector3I item2 in loadedChunksAround)
		{
			if (!_loadedChunks.Contains(item2))
			{
				voxelField.AddChunkLoader(item2, this);
				_loadedChunks.Add(item2);
			}
			HandleImposterLoad(item2, chunkIdFromWorldPosition);
		}
		_oldChunkPosition = chunkIdFromWorldPosition;
	}

	private void HandleImposterLoad(Vector3I chunkPos, Vector3I pos)
	{
		Vector3I pos2 = chunkPos;
		chunkPos -= pos;
		if (chunkPos.X >= -ImposterChunksToLoadLeftRight.X && chunkPos.X <= ImposterChunksToLoadLeftRight.Y && chunkPos.Y >= -ImposterChunksToLoadUpDown.Y && chunkPos.Y <= ImposterChunksToLoadUpDown.X && chunkPos.Z >= -ImposterChunksToLoadBackForward.X && chunkPos.Z <= ImposterChunksToLoadBackForward.Y)
		{
			ProceduralCaveComponent.Instance.VoxelField.AddChunkImposterLoader(pos2, this);
		}
	}

	public void OnUpdate(double delta)
	{
		UpdateChunksAround(base.GlobalPosition);
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(9)
		{
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SetVisuallyLoadMesh, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "load", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.ResetChunks, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.IsOutsideOfUnloadBounds, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3I, "chunkPos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3I, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.UpdateChunksAround, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.HandleImposterLoad, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3I, "chunkPos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3I, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.OnUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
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
		if (method == MethodName.OnStart && args.Count == 0)
		{
			OnStart();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnDestroy && args.Count == 0)
		{
			OnDestroy();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetVisuallyLoadMesh && args.Count == 1)
		{
			SetVisuallyLoadMesh(VariantUtils.ConvertTo<bool>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ResetChunks && args.Count == 0)
		{
			ResetChunks();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.IsOutsideOfUnloadBounds && args.Count == 2)
		{
			ret = VariantUtils.CreateFrom<bool>(IsOutsideOfUnloadBounds(VariantUtils.ConvertTo<Vector3I>(in args[0]), VariantUtils.ConvertTo<Vector3I>(in args[1])));
			return true;
		}
		if (method == MethodName.UpdateChunksAround && args.Count == 1)
		{
			UpdateChunksAround(VariantUtils.ConvertTo<Vector3>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.HandleImposterLoad && args.Count == 2)
		{
			HandleImposterLoad(VariantUtils.ConvertTo<Vector3I>(in args[0]), VariantUtils.ConvertTo<Vector3I>(in args[1]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnUpdate && args.Count == 1)
		{
			OnUpdate(VariantUtils.ConvertTo<double>(in args[0]));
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
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName.OnStart)
		{
			return true;
		}
		if (method == MethodName.OnDestroy)
		{
			return true;
		}
		if (method == MethodName.SetVisuallyLoadMesh)
		{
			return true;
		}
		if (method == MethodName.ResetChunks)
		{
			return true;
		}
		if (method == MethodName.IsOutsideOfUnloadBounds)
		{
			return true;
		}
		if (method == MethodName.UpdateChunksAround)
		{
			return true;
		}
		if (method == MethodName.HandleImposterLoad)
		{
			return true;
		}
		if (method == MethodName.OnUpdate)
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
		if (name == PropertyName.ChunksToLoadLeft)
		{
			ChunksToLoadLeft = VariantUtils.ConvertTo<Vector2I>(in value);
			return true;
		}
		if (name == PropertyName.ChunksToLoadRight)
		{
			ChunksToLoadRight = VariantUtils.ConvertTo<Vector2I>(in value);
			return true;
		}
		if (name == PropertyName.ChunksToLoadBack)
		{
			ChunksToLoadBack = VariantUtils.ConvertTo<Vector2I>(in value);
			return true;
		}
		if (name == PropertyName.ChunksToLoadForward)
		{
			ChunksToLoadForward = VariantUtils.ConvertTo<Vector2I>(in value);
			return true;
		}
		if (name == PropertyName.ChunksToLoadUp)
		{
			ChunksToLoadUp = VariantUtils.ConvertTo<Vector2I>(in value);
			return true;
		}
		if (name == PropertyName.ChunksToLoadDown)
		{
			ChunksToLoadDown = VariantUtils.ConvertTo<Vector2I>(in value);
			return true;
		}
		if (name == PropertyName.ChunkLoad2DDistance)
		{
			ChunkLoad2DDistance = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.ImposterChunksToLoadLeftRight)
		{
			ImposterChunksToLoadLeftRight = VariantUtils.ConvertTo<Vector2I>(in value);
			return true;
		}
		if (name == PropertyName.ImposterChunksToLoadBackForward)
		{
			ImposterChunksToLoadBackForward = VariantUtils.ConvertTo<Vector2I>(in value);
			return true;
		}
		if (name == PropertyName.ImposterChunksToLoadUpDown)
		{
			ImposterChunksToLoadUpDown = VariantUtils.ConvertTo<Vector2I>(in value);
			return true;
		}
		if (name == PropertyName.DontShowMeshesForOtherClients)
		{
			DontShowMeshesForOtherClients = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.VisuallyLoadMeshes)
		{
			VisuallyLoadMeshes = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._oldChunkPosition)
		{
			_oldChunkPosition = VariantUtils.ConvertTo<Vector3I>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.ChunksToLoadLeft)
		{
			value = VariantUtils.CreateFrom(in ChunksToLoadLeft);
			return true;
		}
		if (name == PropertyName.ChunksToLoadRight)
		{
			value = VariantUtils.CreateFrom(in ChunksToLoadRight);
			return true;
		}
		if (name == PropertyName.ChunksToLoadBack)
		{
			value = VariantUtils.CreateFrom(in ChunksToLoadBack);
			return true;
		}
		if (name == PropertyName.ChunksToLoadForward)
		{
			value = VariantUtils.CreateFrom(in ChunksToLoadForward);
			return true;
		}
		if (name == PropertyName.ChunksToLoadUp)
		{
			value = VariantUtils.CreateFrom(in ChunksToLoadUp);
			return true;
		}
		if (name == PropertyName.ChunksToLoadDown)
		{
			value = VariantUtils.CreateFrom(in ChunksToLoadDown);
			return true;
		}
		if (name == PropertyName.ChunkLoad2DDistance)
		{
			value = VariantUtils.CreateFrom(in ChunkLoad2DDistance);
			return true;
		}
		if (name == PropertyName.ImposterChunksToLoadLeftRight)
		{
			value = VariantUtils.CreateFrom(in ImposterChunksToLoadLeftRight);
			return true;
		}
		if (name == PropertyName.ImposterChunksToLoadBackForward)
		{
			value = VariantUtils.CreateFrom(in ImposterChunksToLoadBackForward);
			return true;
		}
		if (name == PropertyName.ImposterChunksToLoadUpDown)
		{
			value = VariantUtils.CreateFrom(in ImposterChunksToLoadUpDown);
			return true;
		}
		if (name == PropertyName.DontShowMeshesForOtherClients)
		{
			value = VariantUtils.CreateFrom(in DontShowMeshesForOtherClients);
			return true;
		}
		if (name == PropertyName.VisuallyLoadMeshes)
		{
			value = VariantUtils.CreateFrom(in VisuallyLoadMeshes);
			return true;
		}
		if (name == PropertyName._oldChunkPosition)
		{
			value = VariantUtils.CreateFrom(in _oldChunkPosition);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Vector2I, PropertyName.ChunksToLoadLeft, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector2I, PropertyName.ChunksToLoadRight, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector2I, PropertyName.ChunksToLoadBack, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector2I, PropertyName.ChunksToLoadForward, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector2I, PropertyName.ChunksToLoadUp, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector2I, PropertyName.ChunksToLoadDown, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.ChunkLoad2DDistance, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector2I, PropertyName.ImposterChunksToLoadLeftRight, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector2I, PropertyName.ImposterChunksToLoadBackForward, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector2I, PropertyName.ImposterChunksToLoadUpDown, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.DontShowMeshesForOtherClients, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.VisuallyLoadMeshes, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3I, PropertyName._oldChunkPosition, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.ChunksToLoadLeft, Variant.From(in ChunksToLoadLeft));
		info.AddProperty(PropertyName.ChunksToLoadRight, Variant.From(in ChunksToLoadRight));
		info.AddProperty(PropertyName.ChunksToLoadBack, Variant.From(in ChunksToLoadBack));
		info.AddProperty(PropertyName.ChunksToLoadForward, Variant.From(in ChunksToLoadForward));
		info.AddProperty(PropertyName.ChunksToLoadUp, Variant.From(in ChunksToLoadUp));
		info.AddProperty(PropertyName.ChunksToLoadDown, Variant.From(in ChunksToLoadDown));
		info.AddProperty(PropertyName.ChunkLoad2DDistance, Variant.From(in ChunkLoad2DDistance));
		info.AddProperty(PropertyName.ImposterChunksToLoadLeftRight, Variant.From(in ImposterChunksToLoadLeftRight));
		info.AddProperty(PropertyName.ImposterChunksToLoadBackForward, Variant.From(in ImposterChunksToLoadBackForward));
		info.AddProperty(PropertyName.ImposterChunksToLoadUpDown, Variant.From(in ImposterChunksToLoadUpDown));
		info.AddProperty(PropertyName.DontShowMeshesForOtherClients, Variant.From(in DontShowMeshesForOtherClients));
		info.AddProperty(PropertyName.VisuallyLoadMeshes, Variant.From(in VisuallyLoadMeshes));
		info.AddProperty(PropertyName._oldChunkPosition, Variant.From(in _oldChunkPosition));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.ChunksToLoadLeft, out var value))
		{
			ChunksToLoadLeft = value.As<Vector2I>();
		}
		if (info.TryGetProperty(PropertyName.ChunksToLoadRight, out var value2))
		{
			ChunksToLoadRight = value2.As<Vector2I>();
		}
		if (info.TryGetProperty(PropertyName.ChunksToLoadBack, out var value3))
		{
			ChunksToLoadBack = value3.As<Vector2I>();
		}
		if (info.TryGetProperty(PropertyName.ChunksToLoadForward, out var value4))
		{
			ChunksToLoadForward = value4.As<Vector2I>();
		}
		if (info.TryGetProperty(PropertyName.ChunksToLoadUp, out var value5))
		{
			ChunksToLoadUp = value5.As<Vector2I>();
		}
		if (info.TryGetProperty(PropertyName.ChunksToLoadDown, out var value6))
		{
			ChunksToLoadDown = value6.As<Vector2I>();
		}
		if (info.TryGetProperty(PropertyName.ChunkLoad2DDistance, out var value7))
		{
			ChunkLoad2DDistance = value7.As<float>();
		}
		if (info.TryGetProperty(PropertyName.ImposterChunksToLoadLeftRight, out var value8))
		{
			ImposterChunksToLoadLeftRight = value8.As<Vector2I>();
		}
		if (info.TryGetProperty(PropertyName.ImposterChunksToLoadBackForward, out var value9))
		{
			ImposterChunksToLoadBackForward = value9.As<Vector2I>();
		}
		if (info.TryGetProperty(PropertyName.ImposterChunksToLoadUpDown, out var value10))
		{
			ImposterChunksToLoadUpDown = value10.As<Vector2I>();
		}
		if (info.TryGetProperty(PropertyName.DontShowMeshesForOtherClients, out var value11))
		{
			DontShowMeshesForOtherClients = value11.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.VisuallyLoadMeshes, out var value12))
		{
			VisuallyLoadMeshes = value12.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._oldChunkPosition, out var value13))
		{
			_oldChunkPosition = value13.As<Vector3I>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.ChunkLoaderComponent;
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
