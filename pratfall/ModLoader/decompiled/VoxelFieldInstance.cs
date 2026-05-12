using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/procedural/VoxelFieldInstance.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class VoxelFieldInstance : Node3D, IComponent, ILifecycleHandler
{
	public new class MethodName : Node3D.MethodName
	{
		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName UpdateCollider = "UpdateCollider";

		public static readonly StringName GenerateMesh = "GenerateMesh";

		public static readonly StringName AddMesh = "AddMesh";

		public static readonly StringName SetMaterialNeighboursAt = "SetMaterialNeighboursAt";

		public static readonly StringName Mod = "Mod";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node3D.PropertyName
	{
		public static readonly StringName BakedMesh = "BakedMesh";

		public static readonly StringName MeshMaterialConfig = "MeshMaterialConfig";

		public static readonly StringName Material = "Material";

		public static readonly StringName VoxelSize = "VoxelSize";

		public static readonly StringName Resolution = "Resolution";

		public static readonly StringName MeshInstance = "MeshInstance";

		public static readonly StringName CollisionShape = "CollisionShape";

		public static readonly StringName _mesh = "_mesh";

		public static readonly StringName _staticBody = "_staticBody";

		public static readonly StringName _isDirty = "_isDirty";
	}

	public new class SignalName : Node3D.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public BakedMeshSDF BakedMesh;

	[Export(PropertyHint.None, "")]
	public MaterialConfig MeshMaterialConfig;

	[Export(PropertyHint.None, "")]
	public Material Material;

	[Export(PropertyHint.None, "")]
	public int VoxelSize = 16;

	[Export(PropertyHint.None, "")]
	public int Resolution = 1;

	public Func<float, float, float, VoxelData> VoxelFunction;

	public Func<float, float, float, Vector3> VoxelNormalFunction;

	public MeshInstance3D MeshInstance;

	public CollisionShape3D CollisionShape;

	public VoxelData[,,] Voxels;

	private ArrayMesh _mesh;

	private List<Vector3> vertArray = new List<Vector3>();

	private Dictionary<long, int> vertIndices = new Dictionary<long, int>();

	private List<int> indices = new List<int>();

	private List<byte> materials = new List<byte>();

	private StaticBody3D _staticBody;

	private bool _isDirty;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		int num = VoxelSize * Resolution;
		Voxels = new VoxelData[num, num, num];
		for (int i = 0; i < num; i++)
		{
			for (int j = 0; j < num; j++)
			{
				for (int k = 0; k < num; k++)
				{
					Voxels[i, j, k] = new VoxelData
					{
						density = float.MaxValue,
						materialId = 0
					};
				}
			}
		}
		Vector3 vector = BakedMesh.VoxelDimensions * BakedMesh.CellSize * BakedMesh.WorldScale * Resolution;
		AddMesh(Vector3.One * 0.5f * num - vector * 0.5f, BakedMesh, Transform3D.Identity, MeshMaterialConfig);
		VoxelFunction = (float x, float y, float z) => SampleField(x, y, z);
		VoxelNormalFunction = delegate(float x, float y, float z)
		{
			float num2 = 0.005f;
			float x2 = SampleField(x + num2, y, z).density - SampleField(x - num2, y, z).density;
			float y2 = SampleField(x, y + num2, z).density - SampleField(x, y - num2, z).density;
			float z2 = SampleField(x, y, z + num2).density - SampleField(x, y, z - num2).density;
			return new Vector3(x2, y2, z2).Normalized();
		};
		_mesh = new ArrayMesh();
		MeshInstance = new MeshInstance3D();
		MeshInstance.Mesh = _mesh;
		MeshInstance.Scale = 1f / (float)Resolution * Vector3.One;
		AddChild(MeshInstance, forceReadableName: false, InternalMode.Disabled);
		_staticBody = new StaticBody3D();
		_staticBody.CollisionLayer = 4u;
		_staticBody.Scale = 1f / (float)Resolution * Vector3.One;
		AddChild(_staticBody, forceReadableName: false, InternalMode.Disabled);
		CollisionShape = new CollisionShape3D();
		_staticBody.AddChild(CollisionShape, forceReadableName: false, InternalMode.Disabled);
		GenerateMesh();
	}

	private void UpdateCollider()
	{
		ConcavePolygonShape3D concavePolygonShape3D = new ConcavePolygonShape3D();
		List<Vector3> list = new List<Vector3>();
		for (int i = 0; i < indices.Count; i++)
		{
			list.Add(vertArray[indices[i]]);
		}
		concavePolygonShape3D.SetFaces(list.ToArray());
		CollisionShape.Shape = concavePolygonShape3D;
	}

	public void GenerateMesh()
	{
		int num = VoxelSize * Resolution;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = num;
		int num6 = num;
		int num7 = num;
		float[,,] densityCache = new float[num5 - num2 + 3, num6 - num3 + 3, num7 - num4 + 3];
		byte[,,] materialCache = new byte[num5 - num2 + 3, num6 - num3 + 3, num7 - num4 + 3];
		for (int i = num2 - 1; i <= num5 + 1; i++)
		{
			for (int j = num3 - 1; j <= num6 + 1; j++)
			{
				for (int k = num4 - 1; k <= num7 + 1; k++)
				{
					VoxelData voxelAt = GetVoxelAt(new Vector3I(i, j, k));
					densityCache[i - (num2 - 1), j - (num3 - 1), k - (num4 - 1)] = voxelAt.density;
					materialCache[i - (num2 - 1), j - (num3 - 1), k - (num4 - 1)] = voxelAt.materialId;
				}
			}
		}
		DualContour3D.DualContour3DUpdateMesh_Partial(ref densityCache, ref materialCache, 0, 0, 0, num5, num6, num7, -Vector3.One * num * 0.5f, ref vertArray, ref vertIndices, ref indices, ref materials);
		DualContour3D.DualContour3DUpdateMesh_Finish(vertArray, vertIndices, indices, materials, delegate
		{
			if (_mesh.GetSurfaceCount() > 0)
			{
				_mesh.SurfaceSetMaterial(0, Material);
			}
			UpdateCollider();
		});
	}

	private VoxelData GetVoxelAt(Vector3I pos)
	{
		int num = VoxelSize * Resolution;
		if (pos.X >= 0 && pos.X < num && pos.Y >= 0 && pos.Y < num && pos.Z >= 0 && pos.Z < num)
		{
			return Voxels[pos.X, pos.Y, pos.Z];
		}
		VoxelData result = new VoxelData();
		result.density = float.MaxValue;
		result.materialId = 0;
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

	public void AddMesh(Vector3 origin, BakedMeshSDF bakedMeshSdf, Transform3D transform, MaterialConfig material = null, bool cut = false)
	{
		Vector3 vector = bakedMeshSdf.VoxelDimensions * bakedMeshSdf.CellSize * bakedMeshSdf.WorldScale * Resolution;
		Vector3 vector2 = origin;
		Vector3 vector3 = origin + vector;
		Vector3I vector3I = new Vector3I(Mathf.RoundToInt(vector2.X), Mathf.RoundToInt(vector2.Y), Mathf.RoundToInt(vector2.Z));
		Vector3I vector3I2 = new Vector3I(Mathf.RoundToInt(vector3.X), Mathf.RoundToInt(vector3.Y), Mathf.RoundToInt(vector3.Z));
		for (int i = vector3I.X; i <= vector3I2.X; i++)
		{
			for (int j = vector3I.Y; j <= vector3I2.Y; j++)
			{
				for (int k = vector3I.Z; k <= vector3I2.Z; k++)
				{
					Vector3I vector3I3 = new Vector3I(i, j, k);
					float num = 0f;
					int num2 = 0;
					for (int l = 0; l < 3; l++)
					{
						for (int m = 0; m < 3; m++)
						{
							for (int n = 0; n < 3; n++)
							{
								Vector3 vector4 = new Vector3(((float)l + 0.5f) / 3f, ((float)m + 0.5f) / 3f, ((float)n + 0.5f) / 3f);
								Vector3 vector5 = vector3I3 + vector4;
								Vector3 vector6 = transform.Inverse() * (vector5 - origin) / (bakedMeshSdf.WorldScale * bakedMeshSdf.CellSize * Resolution);
								int num3 = Mathf.FloorToInt(vector6.X);
								int num4 = Mathf.FloorToInt(vector6.Y);
								int num5 = Mathf.FloorToInt(vector6.Z);
								if (num3 >= 0 && num3 < bakedMeshSdf.VoxelDimensions.X && num4 >= 0 && num4 < bakedMeshSdf.VoxelDimensions.Y && num5 >= 0 && num5 < bakedMeshSdf.VoxelDimensions.Z)
								{
									num += bakedMeshSdf.GetVoxel(vector6.X, vector6.Y, vector6.Z);
									num2++;
								}
							}
						}
					}
					if (num2 == 0)
					{
						continue;
					}
					float num6 = num / (float)num2;
					VoxelData voxelAt = GetVoxelAt(vector3I3);
					if (cut)
					{
						if (voxelAt.density < 0f - num6)
						{
							voxelAt.density = 0f - num6;
							if (material.IsValid())
							{
								voxelAt.materialId = material.MaterialId;
							}
						}
					}
					else if (voxelAt.density > num6)
					{
						voxelAt.density = num6;
						if (material.IsValid())
						{
							voxelAt.materialId = material.MaterialId;
							SetMaterialNeighboursAt(vector3I3, material.MaterialId);
						}
					}
					SetVoxelAtDirectly(vector3I3, voxelAt);
				}
			}
		}
	}

	private void SetMaterialNeighboursAt(Vector3I pos, byte matId)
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
						voxelAt.materialId = matId;
						SetVoxelAtDirectly(pos + new Vector3I(i, j, k), voxelAt);
					}
				}
			}
		}
	}

	private void SetVoxelAtDirectly(Vector3I pos, VoxelData data)
	{
		int num = VoxelSize * Resolution;
		if (pos.X >= 0 && pos.X < num && pos.Y >= 0 && pos.Y < num && pos.Z >= 0 && pos.Z < num)
		{
			Voxels[pos.X, pos.Y, pos.Z] = data;
		}
	}

	private int Mod(int val, int mod)
	{
		return (val % mod + mod) % mod;
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(7)
		{
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.UpdateCollider, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GenerateMesh, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.AddMesh, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "origin", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Object, "bakedMeshSdf", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false),
				new PropertyInfo(Variant.Type.Transform3D, "transform", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Object, "material", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false),
				new PropertyInfo(Variant.Type.Bool, "cut", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SetMaterialNeighboursAt, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3I, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "matId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.Mod, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "val", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "mod", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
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
		if (method == MethodName.UpdateCollider && args.Count == 0)
		{
			UpdateCollider();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GenerateMesh && args.Count == 0)
		{
			GenerateMesh();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.AddMesh && args.Count == 5)
		{
			AddMesh(VariantUtils.ConvertTo<Vector3>(in args[0]), VariantUtils.ConvertTo<BakedMeshSDF>(in args[1]), VariantUtils.ConvertTo<Transform3D>(in args[2]), VariantUtils.ConvertTo<MaterialConfig>(in args[3]), VariantUtils.ConvertTo<bool>(in args[4]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetMaterialNeighboursAt && args.Count == 2)
		{
			SetMaterialNeighboursAt(VariantUtils.ConvertTo<Vector3I>(in args[0]), VariantUtils.ConvertTo<byte>(in args[1]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.Mod && args.Count == 2)
		{
			ret = VariantUtils.CreateFrom<int>(Mod(VariantUtils.ConvertTo<int>(in args[0]), VariantUtils.ConvertTo<int>(in args[1])));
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
		if (method == MethodName.UpdateCollider)
		{
			return true;
		}
		if (method == MethodName.GenerateMesh)
		{
			return true;
		}
		if (method == MethodName.AddMesh)
		{
			return true;
		}
		if (method == MethodName.SetMaterialNeighboursAt)
		{
			return true;
		}
		if (method == MethodName.Mod)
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
		if (name == PropertyName.BakedMesh)
		{
			BakedMesh = VariantUtils.ConvertTo<BakedMeshSDF>(in value);
			return true;
		}
		if (name == PropertyName.MeshMaterialConfig)
		{
			MeshMaterialConfig = VariantUtils.ConvertTo<MaterialConfig>(in value);
			return true;
		}
		if (name == PropertyName.Material)
		{
			Material = VariantUtils.ConvertTo<Material>(in value);
			return true;
		}
		if (name == PropertyName.VoxelSize)
		{
			VoxelSize = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.Resolution)
		{
			Resolution = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.MeshInstance)
		{
			MeshInstance = VariantUtils.ConvertTo<MeshInstance3D>(in value);
			return true;
		}
		if (name == PropertyName.CollisionShape)
		{
			CollisionShape = VariantUtils.ConvertTo<CollisionShape3D>(in value);
			return true;
		}
		if (name == PropertyName._mesh)
		{
			_mesh = VariantUtils.ConvertTo<ArrayMesh>(in value);
			return true;
		}
		if (name == PropertyName._staticBody)
		{
			_staticBody = VariantUtils.ConvertTo<StaticBody3D>(in value);
			return true;
		}
		if (name == PropertyName._isDirty)
		{
			_isDirty = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.BakedMesh)
		{
			value = VariantUtils.CreateFrom(in BakedMesh);
			return true;
		}
		if (name == PropertyName.MeshMaterialConfig)
		{
			value = VariantUtils.CreateFrom(in MeshMaterialConfig);
			return true;
		}
		if (name == PropertyName.Material)
		{
			value = VariantUtils.CreateFrom(in Material);
			return true;
		}
		if (name == PropertyName.VoxelSize)
		{
			value = VariantUtils.CreateFrom(in VoxelSize);
			return true;
		}
		if (name == PropertyName.Resolution)
		{
			value = VariantUtils.CreateFrom(in Resolution);
			return true;
		}
		if (name == PropertyName.MeshInstance)
		{
			value = VariantUtils.CreateFrom(in MeshInstance);
			return true;
		}
		if (name == PropertyName.CollisionShape)
		{
			value = VariantUtils.CreateFrom(in CollisionShape);
			return true;
		}
		if (name == PropertyName._mesh)
		{
			value = VariantUtils.CreateFrom(in _mesh);
			return true;
		}
		if (name == PropertyName._staticBody)
		{
			value = VariantUtils.CreateFrom(in _staticBody);
			return true;
		}
		if (name == PropertyName._isDirty)
		{
			value = VariantUtils.CreateFrom(in _isDirty);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.BakedMesh, PropertyHint.ResourceType, "BakedMeshSDF", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.MeshMaterialConfig, PropertyHint.ResourceType, "MaterialConfig", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Material, PropertyHint.ResourceType, "Material", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.VoxelSize, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.Resolution, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.MeshInstance, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName.CollisionShape, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._mesh, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._staticBody, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName._isDirty, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.BakedMesh, Variant.From(in BakedMesh));
		info.AddProperty(PropertyName.MeshMaterialConfig, Variant.From(in MeshMaterialConfig));
		info.AddProperty(PropertyName.Material, Variant.From(in Material));
		info.AddProperty(PropertyName.VoxelSize, Variant.From(in VoxelSize));
		info.AddProperty(PropertyName.Resolution, Variant.From(in Resolution));
		info.AddProperty(PropertyName.MeshInstance, Variant.From(in MeshInstance));
		info.AddProperty(PropertyName.CollisionShape, Variant.From(in CollisionShape));
		info.AddProperty(PropertyName._mesh, Variant.From(in _mesh));
		info.AddProperty(PropertyName._staticBody, Variant.From(in _staticBody));
		info.AddProperty(PropertyName._isDirty, Variant.From(in _isDirty));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.BakedMesh, out var value))
		{
			BakedMesh = value.As<BakedMeshSDF>();
		}
		if (info.TryGetProperty(PropertyName.MeshMaterialConfig, out var value2))
		{
			MeshMaterialConfig = value2.As<MaterialConfig>();
		}
		if (info.TryGetProperty(PropertyName.Material, out var value3))
		{
			Material = value3.As<Material>();
		}
		if (info.TryGetProperty(PropertyName.VoxelSize, out var value4))
		{
			VoxelSize = value4.As<int>();
		}
		if (info.TryGetProperty(PropertyName.Resolution, out var value5))
		{
			Resolution = value5.As<int>();
		}
		if (info.TryGetProperty(PropertyName.MeshInstance, out var value6))
		{
			MeshInstance = value6.As<MeshInstance3D>();
		}
		if (info.TryGetProperty(PropertyName.CollisionShape, out var value7))
		{
			CollisionShape = value7.As<CollisionShape3D>();
		}
		if (info.TryGetProperty(PropertyName._mesh, out var value8))
		{
			_mesh = value8.As<ArrayMesh>();
		}
		if (info.TryGetProperty(PropertyName._staticBody, out var value9))
		{
			_staticBody = value9.As<StaticBody3D>();
		}
		if (info.TryGetProperty(PropertyName._isDirty, out var value10))
		{
			_isDirty = value10.As<bool>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.VoxelFieldInstance;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public LifecycleUpdateType GetUpdateType()
	{
		return LifecycleUpdateType.None;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ProcessNotification(int what)
	{
		LifecycleHelper.ProcessNotification(this, this, what);
	}
}
