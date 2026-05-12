using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.Collections;
using Godot.NativeInterop;

[Tool]
[GlobalClass]
[ScriptPath("res://scripts/gameplay/procedural/BakedMeshSDF.cs")]
public class BakedMeshSDF : Resource
{
	public new class MethodName : Resource.MethodName
	{
		public static readonly StringName Bake = "Bake";

		public static readonly StringName GetVoxelValueAt = "GetVoxelValueAt";

		public static readonly StringName GetVoxel = "GetVoxel";

		public static readonly StringName DistancePointTriangle = "DistancePointTriangle";

		public static readonly StringName PointTriangleDistance = "PointTriangleDistance";

		public static readonly StringName IsPointInsideMesh = "IsPointInsideMesh";

		public static readonly StringName RayIntersectsTriangle2 = "RayIntersectsTriangle2";
	}

	public new class PropertyName : Resource.PropertyName
	{
		public static readonly StringName BakeButton = "BakeButton";

		public static readonly StringName PackedScene = "PackedScene";

		public static readonly StringName Mesh = "Mesh";

		public static readonly StringName Resolution = "Resolution";

		public static readonly StringName MeshScale = "MeshScale";

		public static readonly StringName WorldScale = "WorldScale";

		public static readonly StringName CellSize = "CellSize";

		public static readonly StringName VoxelDimensions = "VoxelDimensions";

		public static readonly StringName Voxels = "Voxels";
	}

	public new class SignalName : Resource.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public PackedScene PackedScene;

	[Export(PropertyHint.None, "")]
	public Mesh Mesh;

	[Export(PropertyHint.None, "")]
	public int Resolution = 10;

	[Export(PropertyHint.None, "")]
	public float MeshScale = 1f;

	[Export(PropertyHint.None, "")]
	public float WorldScale = 1f;

	[Export(PropertyHint.None, "")]
	public Vector3 CellSize = Vector3.One;

	[Export(PropertyHint.None, "")]
	public Vector3I VoxelDimensions;

	[Export(PropertyHint.None, "")]
	public float[] Voxels;

	[ExportToolButton("Bake")]
	public Callable BakeButton => Callable.From(delegate
	{
		Bake();
	});

	public void Bake()
	{
		(Vector3[] vertices, int[] indices) meshData = GetMeshData(Mesh ?? Helper.GetChildOfType<MeshInstance3D>(PackedScene.Instantiate(PackedScene.GenEditState.Disabled)).Mesh);
		Vector3[] item = meshData.vertices;
		int[] item2 = meshData.indices;
		float[,,] array = GenerateSDF(item, item2, Resolution, out CellSize, 0.1f, MeshScale);
		VoxelDimensions = new Vector3I(array.GetLength(0), array.GetLength(1), array.GetLength(2));
		Voxels = new float[VoxelDimensions.X * VoxelDimensions.Y * VoxelDimensions.Z];
		for (int i = 0; i < VoxelDimensions.X; i++)
		{
			for (int j = 0; j < VoxelDimensions.Y; j++)
			{
				for (int k = 0; k < VoxelDimensions.Z; k++)
				{
					int num = i * VoxelDimensions.X * VoxelDimensions.Y + j * VoxelDimensions.Y + k;
					Voxels[num] = array[i, j, k];
				}
			}
		}
	}

	private float GetVoxelValueAt(int x, int y, int z)
	{
		int num = x * VoxelDimensions.X * VoxelDimensions.Y + y * VoxelDimensions.Y + z;
		return Voxels[num];
	}

	public float GetVoxel(float x, float y, float z)
	{
		int x2 = VoxelDimensions.X;
		int y2 = VoxelDimensions.Y;
		int z2 = VoxelDimensions.Z;
		int num = Mathf.Clamp((int)MathF.Floor(x), 0, x2 - 1);
		int num2 = Mathf.Clamp((int)MathF.Floor(y), 0, y2 - 1);
		int num3 = Mathf.Clamp((int)MathF.Floor(z), 0, z2 - 1);
		int x3 = Math.Min(num + 1, x2 - 1);
		int y3 = Math.Min(num2 + 1, y2 - 1);
		int z3 = Math.Min(num3 + 1, z2 - 1);
		float weight = x - (float)num;
		float weight2 = y - (float)num2;
		float weight3 = z - (float)num3;
		float voxelValueAt = GetVoxelValueAt(num, num2, num3);
		float voxelValueAt2 = GetVoxelValueAt(x3, num2, num3);
		float voxelValueAt3 = GetVoxelValueAt(num, y3, num3);
		float voxelValueAt4 = GetVoxelValueAt(x3, y3, num3);
		float voxelValueAt5 = GetVoxelValueAt(num, num2, z3);
		float voxelValueAt6 = GetVoxelValueAt(x3, num2, z3);
		float voxelValueAt7 = GetVoxelValueAt(num, y3, z3);
		float voxelValueAt8 = GetVoxelValueAt(x3, y3, z3);
		float num4 = Mathf.Lerp(voxelValueAt, voxelValueAt2, weight);
		float to = Mathf.Lerp(voxelValueAt3, voxelValueAt4, weight);
		float num5 = Mathf.Lerp(voxelValueAt5, voxelValueAt6, weight);
		float to2 = Mathf.Lerp(voxelValueAt7, voxelValueAt8, weight);
		float num6 = Mathf.Lerp(num4, to, weight2);
		float to3 = Mathf.Lerp(num5, to2, weight2);
		return Mathf.Lerp(num6, to3, weight3);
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

	public static float[,,] GenerateSDF(Vector3[] vertices, int[] indices, int resolution, out Vector3 cellSize, float padding = 0.1f, float scale = 1f)
	{
		Vector3[] array = new Vector3[vertices.Length];
		for (int i = 0; i < vertices.Length; i++)
		{
			array[i] = vertices[i] * scale;
		}
		Vector3 vector = array[0];
		Vector3 vector2 = array[0];
		Vector3[] array2 = array;
		foreach (Vector3 with in array2)
		{
			vector = vector.Min(with);
			vector2 = vector2.Max(with);
		}
		Vector3 vector3 = vector2 - vector;
		vector -= vector3 * padding;
		vector2 += vector3 * padding;
		vector3 = vector2 - vector;
		float[,,] array3 = new float[resolution, resolution, resolution];
		cellSize = vector3 / (resolution - 1);
		for (int k = 0; k < resolution; k++)
		{
			for (int l = 0; l < resolution; l++)
			{
				for (int m = 0; m < resolution; m++)
				{
					Vector3 p = vector + new Vector3(k, l, m) * cellSize;
					float num = float.MaxValue;
					for (int n = 0; n < indices.Length; n += 3)
					{
						Vector3 a = array[indices[n]];
						Vector3 b = array[indices[n + 1]];
						Vector3 c = array[indices[n + 2]];
						float num2 = PointTriangleDistance(p, a, b, c);
						if (num2 < num)
						{
							num = num2;
						}
					}
					bool flag = IsPointInsideMesh(p, array, indices);
					array3[k, l, m] = (flag ? (0f - num) : num);
				}
			}
		}
		return array3;
	}

	private static float PointTriangleDistance(Vector3 p, Vector3 a, Vector3 b, Vector3 c)
	{
		Vector3 vector = b - a;
		Vector3 vector2 = c - a;
		Vector3 with = p - a;
		float num = vector.Dot(with);
		float num2 = vector2.Dot(with);
		if (num <= 0f && num2 <= 0f)
		{
			return (p - a).Length();
		}
		Vector3 with2 = p - b;
		float num3 = vector.Dot(with2);
		float num4 = vector2.Dot(with2);
		if (num3 >= 0f && num4 <= num3)
		{
			return (p - b).Length();
		}
		if (num * num4 - num3 * num2 <= 0f && num >= 0f && num3 <= 0f)
		{
			float num5 = num / (num - num3);
			return (p - (a + num5 * vector)).Length();
		}
		Vector3 with3 = p - c;
		float num6 = vector.Dot(with3);
		float num7 = vector2.Dot(with3);
		if (num7 >= 0f && num6 <= num7)
		{
			return (p - c).Length();
		}
		if (num6 * num2 - num * num7 <= 0f && num2 >= 0f && num7 <= 0f)
		{
			float num8 = num2 / (num2 - num7);
			return (p - (a + num8 * vector2)).Length();
		}
		if (num3 * num7 - num6 * num4 <= 0f && num4 - num3 >= 0f && num6 - num7 >= 0f)
		{
			float num9 = (num4 - num3) / (num4 - num3 + (num6 - num7));
			return (p - (b + num9 * (c - b))).Length();
		}
		Vector3 with4 = vector.Cross(vector2).Normalized();
		return Math.Abs((p - a).Dot(with4));
	}

	private static bool IsPointInsideMesh(Vector3 p, Vector3[] vertices, int[] indices)
	{
		int num = 0;
		Vector3 dir = new Vector3(1f, 0f, 0f);
		for (int i = 0; i < indices.Length; i += 3)
		{
			Vector3 v = vertices[indices[i]];
			Vector3 v2 = vertices[indices[i + 1]];
			Vector3 v3 = vertices[indices[i + 2]];
			if (RayIntersectsTriangle2(p, dir, v, v2, v3))
			{
				num++;
			}
		}
		return num % 2 == 1;
	}

	private static bool RayIntersectsTriangle2(Vector3 orig, Vector3 dir, Vector3 v0, Vector3 v1, Vector3 v2)
	{
		Vector3 with = v1 - v0;
		Vector3 with2 = v2 - v0;
		Vector3 with3 = dir.Cross(with2);
		float num = with.Dot(with3);
		if (num > -1E-06f && num < 1E-06f)
		{
			return false;
		}
		float num2 = 1f / num;
		Vector3 vector = orig - v0;
		float num3 = num2 * vector.Dot(with3);
		if (num3 < 0f || num3 > 1f)
		{
			return false;
		}
		Vector3 with4 = vector.Cross(with);
		float num4 = num2 * dir.Dot(with4);
		if (num4 < 0f || num3 + num4 > 1f)
		{
			return false;
		}
		return num2 * with2.Dot(with4) > 1E-06f;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(7)
		{
			new MethodInfo(MethodName.Bake, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetVoxelValueAt, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "x", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "y", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "z", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.GetVoxel, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "x", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "y", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "z", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.DistancePointTriangle, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "p", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "a", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "b", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "c", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.PointTriangleDistance, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "p", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "a", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "b", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "c", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.IsPointInsideMesh, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "p", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.PackedVector3Array, "vertices", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.PackedInt32Array, "indices", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.RayIntersectsTriangle2, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "orig", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "dir", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "v0", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "v1", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "v2", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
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
		if (method == MethodName.GetVoxelValueAt && args.Count == 3)
		{
			ret = VariantUtils.CreateFrom<float>(GetVoxelValueAt(VariantUtils.ConvertTo<int>(in args[0]), VariantUtils.ConvertTo<int>(in args[1]), VariantUtils.ConvertTo<int>(in args[2])));
			return true;
		}
		if (method == MethodName.GetVoxel && args.Count == 3)
		{
			ret = VariantUtils.CreateFrom<float>(GetVoxel(VariantUtils.ConvertTo<float>(in args[0]), VariantUtils.ConvertTo<float>(in args[1]), VariantUtils.ConvertTo<float>(in args[2])));
			return true;
		}
		if (method == MethodName.DistancePointTriangle && args.Count == 4)
		{
			ret = VariantUtils.CreateFrom<float>(DistancePointTriangle(VariantUtils.ConvertTo<Vector3>(in args[0]), VariantUtils.ConvertTo<Vector3>(in args[1]), VariantUtils.ConvertTo<Vector3>(in args[2]), VariantUtils.ConvertTo<Vector3>(in args[3])));
			return true;
		}
		if (method == MethodName.PointTriangleDistance && args.Count == 4)
		{
			ret = VariantUtils.CreateFrom<float>(PointTriangleDistance(VariantUtils.ConvertTo<Vector3>(in args[0]), VariantUtils.ConvertTo<Vector3>(in args[1]), VariantUtils.ConvertTo<Vector3>(in args[2]), VariantUtils.ConvertTo<Vector3>(in args[3])));
			return true;
		}
		if (method == MethodName.IsPointInsideMesh && args.Count == 3)
		{
			ret = VariantUtils.CreateFrom<bool>(IsPointInsideMesh(VariantUtils.ConvertTo<Vector3>(in args[0]), VariantUtils.ConvertTo<Vector3[]>(in args[1]), VariantUtils.ConvertTo<int[]>(in args[2])));
			return true;
		}
		if (method == MethodName.RayIntersectsTriangle2 && args.Count == 5)
		{
			ret = VariantUtils.CreateFrom<bool>(RayIntersectsTriangle2(VariantUtils.ConvertTo<Vector3>(in args[0]), VariantUtils.ConvertTo<Vector3>(in args[1]), VariantUtils.ConvertTo<Vector3>(in args[2]), VariantUtils.ConvertTo<Vector3>(in args[3]), VariantUtils.ConvertTo<Vector3>(in args[4])));
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool InvokeGodotClassStaticMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.DistancePointTriangle && args.Count == 4)
		{
			ret = VariantUtils.CreateFrom<float>(DistancePointTriangle(VariantUtils.ConvertTo<Vector3>(in args[0]), VariantUtils.ConvertTo<Vector3>(in args[1]), VariantUtils.ConvertTo<Vector3>(in args[2]), VariantUtils.ConvertTo<Vector3>(in args[3])));
			return true;
		}
		if (method == MethodName.PointTriangleDistance && args.Count == 4)
		{
			ret = VariantUtils.CreateFrom<float>(PointTriangleDistance(VariantUtils.ConvertTo<Vector3>(in args[0]), VariantUtils.ConvertTo<Vector3>(in args[1]), VariantUtils.ConvertTo<Vector3>(in args[2]), VariantUtils.ConvertTo<Vector3>(in args[3])));
			return true;
		}
		if (method == MethodName.IsPointInsideMesh && args.Count == 3)
		{
			ret = VariantUtils.CreateFrom<bool>(IsPointInsideMesh(VariantUtils.ConvertTo<Vector3>(in args[0]), VariantUtils.ConvertTo<Vector3[]>(in args[1]), VariantUtils.ConvertTo<int[]>(in args[2])));
			return true;
		}
		if (method == MethodName.RayIntersectsTriangle2 && args.Count == 5)
		{
			ret = VariantUtils.CreateFrom<bool>(RayIntersectsTriangle2(VariantUtils.ConvertTo<Vector3>(in args[0]), VariantUtils.ConvertTo<Vector3>(in args[1]), VariantUtils.ConvertTo<Vector3>(in args[2]), VariantUtils.ConvertTo<Vector3>(in args[3]), VariantUtils.ConvertTo<Vector3>(in args[4])));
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
		if (method == MethodName.GetVoxelValueAt)
		{
			return true;
		}
		if (method == MethodName.GetVoxel)
		{
			return true;
		}
		if (method == MethodName.DistancePointTriangle)
		{
			return true;
		}
		if (method == MethodName.PointTriangleDistance)
		{
			return true;
		}
		if (method == MethodName.IsPointInsideMesh)
		{
			return true;
		}
		if (method == MethodName.RayIntersectsTriangle2)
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
		if (name == PropertyName.Resolution)
		{
			Resolution = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.MeshScale)
		{
			MeshScale = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.WorldScale)
		{
			WorldScale = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.CellSize)
		{
			CellSize = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == PropertyName.VoxelDimensions)
		{
			VoxelDimensions = VariantUtils.ConvertTo<Vector3I>(in value);
			return true;
		}
		if (name == PropertyName.Voxels)
		{
			Voxels = VariantUtils.ConvertTo<float[]>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.BakeButton)
		{
			value = VariantUtils.CreateFrom<Callable>(BakeButton);
			return true;
		}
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
		if (name == PropertyName.Resolution)
		{
			value = VariantUtils.CreateFrom(in Resolution);
			return true;
		}
		if (name == PropertyName.MeshScale)
		{
			value = VariantUtils.CreateFrom(in MeshScale);
			return true;
		}
		if (name == PropertyName.WorldScale)
		{
			value = VariantUtils.CreateFrom(in WorldScale);
			return true;
		}
		if (name == PropertyName.CellSize)
		{
			value = VariantUtils.CreateFrom(in CellSize);
			return true;
		}
		if (name == PropertyName.VoxelDimensions)
		{
			value = VariantUtils.CreateFrom(in VoxelDimensions);
			return true;
		}
		if (name == PropertyName.Voxels)
		{
			value = VariantUtils.CreateFrom(in Voxels);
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
			new PropertyInfo(Variant.Type.Int, PropertyName.Resolution, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.MeshScale, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.WorldScale, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector3, PropertyName.CellSize, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector3I, PropertyName.VoxelDimensions, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.PackedFloat32Array, PropertyName.Voxels, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Callable, PropertyName.BakeButton, PropertyHint.ToolButton, "Bake", PropertyUsageFlags.Editor, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.PackedScene, Variant.From(in PackedScene));
		info.AddProperty(PropertyName.Mesh, Variant.From(in Mesh));
		info.AddProperty(PropertyName.Resolution, Variant.From(in Resolution));
		info.AddProperty(PropertyName.MeshScale, Variant.From(in MeshScale));
		info.AddProperty(PropertyName.WorldScale, Variant.From(in WorldScale));
		info.AddProperty(PropertyName.CellSize, Variant.From(in CellSize));
		info.AddProperty(PropertyName.VoxelDimensions, Variant.From(in VoxelDimensions));
		info.AddProperty(PropertyName.Voxels, Variant.From(in Voxels));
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
		if (info.TryGetProperty(PropertyName.Resolution, out var value3))
		{
			Resolution = value3.As<int>();
		}
		if (info.TryGetProperty(PropertyName.MeshScale, out var value4))
		{
			MeshScale = value4.As<float>();
		}
		if (info.TryGetProperty(PropertyName.WorldScale, out var value5))
		{
			WorldScale = value5.As<float>();
		}
		if (info.TryGetProperty(PropertyName.CellSize, out var value6))
		{
			CellSize = value6.As<Vector3>();
		}
		if (info.TryGetProperty(PropertyName.VoxelDimensions, out var value7))
		{
			VoxelDimensions = value7.As<Vector3I>();
		}
		if (info.TryGetProperty(PropertyName.Voxels, out var value8))
		{
			Voxels = value8.As<float[]>();
		}
	}
}
