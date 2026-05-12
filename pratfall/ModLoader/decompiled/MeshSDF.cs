using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading.Tasks;
using Godot;
using Godot.Bridge;
using Godot.Collections;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/procedural/MeshSDF.cs")]
public class MeshSDF : Resource
{
	public new class MethodName : Resource.MethodName
	{
		public static readonly StringName Bake = "Bake";

		public static readonly StringName AssignSigns = "AssignSigns";

		public static readonly StringName GetVoxel = "GetVoxel";

		public static readonly StringName DistanceToMesh = "DistanceToMesh";

		public static readonly StringName IsPointInside = "IsPointInside";

		public static readonly StringName RayIntersectsTriangle = "RayIntersectsTriangle";

		public static readonly StringName SignedDistanceToMesh = "SignedDistanceToMesh";

		public static readonly StringName DistancePointTriangle = "DistancePointTriangle";
	}

	public new class PropertyName : Resource.PropertyName
	{
		public static readonly StringName PackedScene = "PackedScene";

		public static readonly StringName Mesh = "Mesh";

		public static readonly StringName VoxelSize = "VoxelSize";

		public static readonly StringName Scale = "Scale";
	}

	public new class SignalName : Resource.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public PackedScene PackedScene;

	[Export(PropertyHint.None, "")]
	public Mesh Mesh;

	[Export(PropertyHint.None, "")]
	public float VoxelSize = 0.1f;

	[Export(PropertyHint.None, "")]
	public float Scale = 1f;

	public float[,,] Voxels;

	public void Bake()
	{
		if (Voxels != null)
		{
			return;
		}
		Mesh mesh = Mesh ?? Helper.GetChildOfType<MeshInstance3D>(PackedScene.Instantiate(PackedScene.GenEditState.Disabled)).Mesh;
		(Vector3[], int[]) meshData = GetMeshData(mesh);
		Vector3[] vertices = meshData.Item1;
		int[] indices = meshData.Item2;
		(Vector3I, Vector3) tuple = CalculateGridSize(mesh, VoxelSize);
		int x = tuple.Item1.X;
		int sy = tuple.Item1.Y;
		int sz = tuple.Item1.Z;
		Voxels = new float[x, sy, sz];
		Vector3 origin = tuple.Item2;
		float step = VoxelSize;
		Parallel.For(0, x, delegate(int num)
		{
			for (int i = 0; i < sy; i++)
			{
				for (int j = 0; j < sz; j++)
				{
					Vector3 point = origin + new Vector3((float)num * step, (float)i * step, (float)j * step);
					Voxels[num, i, j] = DistanceToMesh(point, vertices, indices);
				}
			}
		});
		float surfaceThreshold = VoxelSize * 2f;
		AssignSigns(tuple.Item1, surfaceThreshold);
	}

	private void AssignSigns(Vector3I gridSize, float surfaceThreshold)
	{
		int sizeX = gridSize.X;
		int sizeY = gridSize.Y;
		int sizeZ = gridSize.Z;
		bool[,,] visited = new bool[sizeX, sizeY, sizeZ];
		Queue<Vector3I> queue = new Queue<Vector3I>();
		for (int i = 0; i < sizeX; i++)
		{
			for (int j = 0; j < sizeY; j++)
			{
				TryEnqueue(i, j, 0);
				TryEnqueue(i, j, sizeZ - 1);
			}
		}
		for (int k = 0; k < sizeX; k++)
		{
			for (int l = 0; l < sizeZ; l++)
			{
				TryEnqueue(k, 0, l);
				TryEnqueue(k, sizeY - 1, l);
			}
		}
		for (int m = 0; m < sizeY; m++)
		{
			for (int n = 0; n < sizeZ; n++)
			{
				TryEnqueue(0, m, n);
				TryEnqueue(sizeX - 1, m, n);
			}
		}
		Vector3I[] array = new Vector3I[6]
		{
			new Vector3I(1, 0, 0),
			new Vector3I(-1, 0, 0),
			new Vector3I(0, 1, 0),
			new Vector3I(0, -1, 0),
			new Vector3I(0, 0, 1),
			new Vector3I(0, 0, -1)
		};
		while (queue.Count > 0)
		{
			Vector3I vector3I = queue.Dequeue();
			Vector3I[] array2 = array;
			foreach (Vector3I vector3I2 in array2)
			{
				Vector3I vector3I3 = vector3I + vector3I2;
				TryEnqueue(vector3I3.X, vector3I3.Y, vector3I3.Z);
			}
		}
		for (int num2 = 0; num2 < sizeX; num2++)
		{
			for (int num3 = 0; num3 < sizeY; num3++)
			{
				for (int num4 = 0; num4 < sizeZ; num4++)
				{
					if (!visited[num2, num3, num4])
					{
						Voxels[num2, num3, num4] = 0f - Voxels[num2, num3, num4];
					}
				}
			}
		}
		void TryEnqueue(int x, int y, int z)
		{
			if (x >= 0 && y >= 0 && z >= 0 && x < sizeX && y < sizeY && z < sizeZ && !visited[x, y, z] && !(Voxels[x, y, z] <= surfaceThreshold))
			{
				visited[x, y, z] = true;
				queue.Enqueue(new Vector3I(x, y, z));
			}
		}
	}

	public float GetVoxel(float x, float y, float z)
	{
		x = x / VoxelSize / Scale;
		y = y / VoxelSize / Scale;
		z = z / VoxelSize / Scale;
		int length = Voxels.GetLength(0);
		int length2 = Voxels.GetLength(1);
		int length3 = Voxels.GetLength(2);
		int num = Mathf.Clamp((int)MathF.Floor(x), 0, length - 1);
		int num2 = Mathf.Clamp((int)MathF.Floor(y), 0, length2 - 1);
		int num3 = Mathf.Clamp((int)MathF.Floor(z), 0, length3 - 1);
		int num4 = Math.Min(num + 1, length - 1);
		int num5 = Math.Min(num2 + 1, length2 - 1);
		int num6 = Math.Min(num3 + 1, length3 - 1);
		float weight = x - (float)num;
		float weight2 = y - (float)num2;
		float weight3 = z - (float)num3;
		float num7 = Voxels[num, num2, num3];
		float to = Voxels[num4, num2, num3];
		float num8 = Voxels[num, num5, num3];
		float to2 = Voxels[num4, num5, num3];
		float num9 = Voxels[num, num2, num6];
		float to3 = Voxels[num4, num2, num6];
		float num10 = Voxels[num, num5, num6];
		float to4 = Voxels[num4, num5, num6];
		float num11 = Mathf.Lerp(num7, to, weight);
		float to5 = Mathf.Lerp(num8, to2, weight);
		float num12 = Mathf.Lerp(num9, to3, weight);
		float to6 = Mathf.Lerp(num10, to4, weight);
		float num13 = Mathf.Lerp(num11, to5, weight2);
		float to7 = Mathf.Lerp(num12, to6, weight2);
		return Mathf.Lerp(num13, to7, weight3);
	}

	private float DistanceToMesh(Vector3 point, Vector3[] vertices, int[] indices)
	{
		float num = float.MaxValue;
		for (int i = 0; i < indices.Length; i += 3)
		{
			Vector3 a = vertices[indices[i]];
			Vector3 b = vertices[indices[i + 1]];
			Vector3 c = vertices[indices[i + 2]];
			float num2 = DistancePointTriangle(point, a, b, c);
			if (num2 < num)
			{
				num = num2;
			}
		}
		return num;
	}

	private bool IsPointInside(Vector3 point, Vector3[] vertices, int[] indices)
	{
		int num = 0;
		Vector3 right = Vector3.Right;
		for (int i = 0; i < indices.Length; i += 3)
		{
			Vector3 a = vertices[indices[i]];
			Vector3 b = vertices[indices[i + 1]];
			Vector3 c = vertices[indices[i + 2]];
			if (RayIntersectsTriangle(point, right, a, b, c))
			{
				num++;
			}
		}
		return num % 2 == 1;
	}

	private static bool RayIntersectsTriangle(Vector3 rayOrigin, Vector3 rayDir, Vector3 a, Vector3 b, Vector3 c)
	{
		Vector3 with = b - a;
		Vector3 with2 = c - a;
		Vector3 with3 = rayDir.Cross(with2);
		float num = with.Dot(with3);
		if (num > -1E-06f && num < 1E-06f)
		{
			return false;
		}
		float num2 = 1f / num;
		Vector3 vector = rayOrigin - a;
		float num3 = vector.Dot(with3) * num2;
		if (num3 < 0f || num3 > 1f)
		{
			return false;
		}
		Vector3 with4 = vector.Cross(with);
		float num4 = rayDir.Dot(with4) * num2;
		if (num4 < 0f || num3 + num4 > 1f)
		{
			return false;
		}
		if (with2.Dot(with4) * num2 > 1E-06f)
		{
			return true;
		}
		return false;
	}

	private float SignedDistanceToMesh(Vector3 point, Vector3[] vertices, int[] indices)
	{
		float num = DistanceToMesh(point, vertices, indices);
		if (!IsPointInside(point, vertices, indices))
		{
			return num;
		}
		return 0f - num;
	}

	private static (Vector3[] vertices, int[] indices) GetMeshData(Mesh mesh)
	{
		Godot.Collections.Array array = mesh.SurfaceGetArrays(0);
		Vector3[] item = (Vector3[])array[0];
		int[] item2 = (int[])array[12];
		return (vertices: item, indices: item2);
	}

	public static (Vector3I gridSize, Vector3 gridOrigin) CalculateGridSize(Mesh mesh, float voxelSize)
	{
		Aabb aabb = mesh.GetAabb();
		Vector3 size = aabb.Size;
		int x = Mathf.Max(1, Mathf.CeilToInt(size.X / voxelSize) + 2);
		int y = Mathf.Max(1, Mathf.CeilToInt(size.Y / voxelSize) + 2);
		int z = Mathf.Max(1, Mathf.CeilToInt(size.Z / voxelSize) + 2);
		float num = 0.5f * voxelSize;
		return new ValueTuple<Vector3I, Vector3>(item2: aabb.Position - new Vector3(num, num, num), item1: new Vector3I(x, y, z));
	}

	private static float DistancePointTriangle(Vector3 p, Vector3 a, Vector3 b, Vector3 c)
	{
		Vector3 vector = b - a;
		Vector3 vector2 = c - a;
		Vector3 with = p - a;
		float num = vector.Dot(with);
		float num2 = vector2.Dot(with);
		if (num <= 0f && num2 <= 0f)
		{
			return p.DistanceTo(a);
		}
		Vector3 with2 = p - b;
		float num3 = vector.Dot(with2);
		float num4 = vector2.Dot(with2);
		if (num3 >= 0f && num4 <= num3)
		{
			return p.DistanceTo(b);
		}
		float num5 = num * num4 - num3 * num2;
		if (num5 <= 0f && num >= 0f && num3 <= 0f)
		{
			float num6 = num / (num - num3);
			Vector3 to = a + num6 * vector;
			return p.DistanceTo(to);
		}
		Vector3 with3 = p - c;
		float num7 = vector.Dot(with3);
		float num8 = vector2.Dot(with3);
		if (num8 >= 0f && num7 <= num8)
		{
			return p.DistanceTo(c);
		}
		float num9 = num7 * num2 - num * num8;
		if (num9 <= 0f && num2 >= 0f && num8 <= 0f)
		{
			float num10 = num2 / (num2 - num8);
			Vector3 to2 = a + num10 * vector2;
			return p.DistanceTo(to2);
		}
		float num11 = num3 * num8 - num7 * num4;
		if (num11 <= 0f && num4 - num3 >= 0f && num7 - num8 >= 0f)
		{
			float num12 = (num4 - num3) / (num4 - num3 + (num7 - num8));
			Vector3 to3 = b + num12 * (c - b);
			return p.DistanceTo(to3);
		}
		float num13 = 1f / (num11 + num9 + num5);
		float num14 = num9 * num13;
		float num15 = num5 * num13;
		Vector3 to4 = a + vector * num14 + vector2 * num15;
		return p.DistanceTo(to4);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(8)
		{
			new MethodInfo(MethodName.Bake, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.AssignSigns, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3I, "gridSize", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "surfaceThreshold", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.GetVoxel, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "x", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "y", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "z", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.DistanceToMesh, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "point", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.PackedVector3Array, "vertices", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.PackedInt32Array, "indices", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.IsPointInside, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "point", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.PackedVector3Array, "vertices", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.PackedInt32Array, "indices", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.RayIntersectsTriangle, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "rayOrigin", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "rayDir", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "a", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "b", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "c", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SignedDistanceToMesh, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "point", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.PackedVector3Array, "vertices", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.PackedInt32Array, "indices", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.DistancePointTriangle, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "p", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "a", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "b", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "c", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.Bake && args.Count == 0)
		{
			Bake();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.AssignSigns && args.Count == 2)
		{
			AssignSigns(VariantUtils.ConvertTo<Vector3I>(in args[0]), VariantUtils.ConvertTo<float>(in args[1]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GetVoxel && args.Count == 3)
		{
			ret = VariantUtils.CreateFrom<float>(GetVoxel(VariantUtils.ConvertTo<float>(in args[0]), VariantUtils.ConvertTo<float>(in args[1]), VariantUtils.ConvertTo<float>(in args[2])));
			return true;
		}
		if (method == MethodName.DistanceToMesh && args.Count == 3)
		{
			ret = VariantUtils.CreateFrom<float>(DistanceToMesh(VariantUtils.ConvertTo<Vector3>(in args[0]), VariantUtils.ConvertTo<Vector3[]>(in args[1]), VariantUtils.ConvertTo<int[]>(in args[2])));
			return true;
		}
		if (method == MethodName.IsPointInside && args.Count == 3)
		{
			ret = VariantUtils.CreateFrom<bool>(IsPointInside(VariantUtils.ConvertTo<Vector3>(in args[0]), VariantUtils.ConvertTo<Vector3[]>(in args[1]), VariantUtils.ConvertTo<int[]>(in args[2])));
			return true;
		}
		if (method == MethodName.RayIntersectsTriangle && args.Count == 5)
		{
			ret = VariantUtils.CreateFrom<bool>(RayIntersectsTriangle(VariantUtils.ConvertTo<Vector3>(in args[0]), VariantUtils.ConvertTo<Vector3>(in args[1]), VariantUtils.ConvertTo<Vector3>(in args[2]), VariantUtils.ConvertTo<Vector3>(in args[3]), VariantUtils.ConvertTo<Vector3>(in args[4])));
			return true;
		}
		if (method == MethodName.SignedDistanceToMesh && args.Count == 3)
		{
			ret = VariantUtils.CreateFrom<float>(SignedDistanceToMesh(VariantUtils.ConvertTo<Vector3>(in args[0]), VariantUtils.ConvertTo<Vector3[]>(in args[1]), VariantUtils.ConvertTo<int[]>(in args[2])));
			return true;
		}
		if (method == MethodName.DistancePointTriangle && args.Count == 4)
		{
			ret = VariantUtils.CreateFrom<float>(DistancePointTriangle(VariantUtils.ConvertTo<Vector3>(in args[0]), VariantUtils.ConvertTo<Vector3>(in args[1]), VariantUtils.ConvertTo<Vector3>(in args[2]), VariantUtils.ConvertTo<Vector3>(in args[3])));
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool InvokeGodotClassStaticMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.RayIntersectsTriangle && args.Count == 5)
		{
			ret = VariantUtils.CreateFrom<bool>(RayIntersectsTriangle(VariantUtils.ConvertTo<Vector3>(in args[0]), VariantUtils.ConvertTo<Vector3>(in args[1]), VariantUtils.ConvertTo<Vector3>(in args[2]), VariantUtils.ConvertTo<Vector3>(in args[3]), VariantUtils.ConvertTo<Vector3>(in args[4])));
			return true;
		}
		if (method == MethodName.DistancePointTriangle && args.Count == 4)
		{
			ret = VariantUtils.CreateFrom<float>(DistancePointTriangle(VariantUtils.ConvertTo<Vector3>(in args[0]), VariantUtils.ConvertTo<Vector3>(in args[1]), VariantUtils.ConvertTo<Vector3>(in args[2]), VariantUtils.ConvertTo<Vector3>(in args[3])));
			return true;
		}
		ret = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName.Bake)
		{
			return true;
		}
		if (method == MethodName.AssignSigns)
		{
			return true;
		}
		if (method == MethodName.GetVoxel)
		{
			return true;
		}
		if (method == MethodName.DistanceToMesh)
		{
			return true;
		}
		if (method == MethodName.IsPointInside)
		{
			return true;
		}
		if (method == MethodName.RayIntersectsTriangle)
		{
			return true;
		}
		if (method == MethodName.SignedDistanceToMesh)
		{
			return true;
		}
		if (method == MethodName.DistancePointTriangle)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.PackedScene)
		{
			PackedScene = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.Mesh)
		{
			Mesh = VariantUtils.ConvertTo<Mesh>(in value);
			return true;
		}
		if (name == PropertyName.VoxelSize)
		{
			VoxelSize = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.Scale)
		{
			Scale = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.PackedScene)
		{
			value = VariantUtils.CreateFrom(in PackedScene);
			return true;
		}
		if (name == PropertyName.Mesh)
		{
			value = VariantUtils.CreateFrom(in Mesh);
			return true;
		}
		if (name == PropertyName.VoxelSize)
		{
			value = VariantUtils.CreateFrom(in VoxelSize);
			return true;
		}
		if (name == PropertyName.Scale)
		{
			value = VariantUtils.CreateFrom(in Scale);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.PackedScene, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Mesh, PropertyHint.ResourceType, "Mesh", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.VoxelSize, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.Scale, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.PackedScene, Variant.From(in PackedScene));
		info.AddProperty(PropertyName.Mesh, Variant.From(in Mesh));
		info.AddProperty(PropertyName.VoxelSize, Variant.From(in VoxelSize));
		info.AddProperty(PropertyName.Scale, Variant.From(in Scale));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.PackedScene, out var value))
		{
			PackedScene = value.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.Mesh, out var value2))
		{
			Mesh = value2.As<Mesh>();
		}
		if (info.TryGetProperty(PropertyName.VoxelSize, out var value3))
		{
			VoxelSize = value3.As<float>();
		}
		if (info.TryGetProperty(PropertyName.Scale, out var value4))
		{
			Scale = value4.As<float>();
		}
	}
}
