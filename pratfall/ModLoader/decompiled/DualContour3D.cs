using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Godot;

public static class DualContour3D
{
	public class Quad
	{
		public int v0;

		public int v1;

		public int v2;

		public int v3;

		public Quad(int v0, int v1, int v2, int v3)
		{
			this.v0 = v0;
			this.v1 = v1;
			this.v2 = v2;
			this.v3 = v3;
		}

		public Quad Swap(bool swap)
		{
			if (swap)
			{
				return new Quad(v0, v3, v2, v1);
			}
			return this;
		}
	}

	private static Vector3[] changes = new Vector3[12];

	private static Vector3[] normals = new Vector3[12];

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static long PackKey(int x, int y, int z)
	{
		return ((long)x << 40) ^ ((long)y << 20) ^ z;
	}

	private static Vector3 Solve3x3(float[,] AtA, float[] Atb, int vx, int vy, int vz, float[] xsol, float[,] a, Vector3[] changes, Vector3[] normals, int changeCount)
	{
		for (int i = 0; i < 3; i++)
		{
			a[i, 0] = AtA[i, 0];
			a[i, 1] = AtA[i, 1];
			a[i, 2] = AtA[i, 2];
			a[i, 3] = Atb[i];
		}
		int num = 0;
		while (true)
		{
			if (num < 3)
			{
				int num2 = num;
				float num3 = MathF.Abs(a[num, num]);
				for (int j = num + 1; j < 3; j++)
				{
					float num4 = MathF.Abs(a[j, num]);
					if (num4 > num3)
					{
						num3 = num4;
						num2 = j;
					}
				}
				if (num3 < 1E-06f)
				{
					break;
				}
				if (num2 != num)
				{
					for (int k = num; k < 4; k++)
					{
						float num5 = a[num, k];
						a[num, k] = a[num2, k];
						a[num2, k] = num5;
					}
				}
				float num6 = a[num, num];
				for (int l = num; l < 4; l++)
				{
					a[num, l] /= num6;
				}
				for (int m = num + 1; m < 3; m++)
				{
					float num7 = a[m, num];
					if (!(MathF.Abs(num7) < 1E-09f))
					{
						for (int n = num; n < 4; n++)
						{
							a[m, n] -= num7 * a[num, n];
						}
					}
				}
				num++;
				continue;
			}
			for (int num8 = 2; num8 >= 0; num8--)
			{
				float num9 = a[num8, 3];
				for (int num10 = num8 + 1; num10 < 3; num10++)
				{
					num9 -= a[num8, num10] * xsol[num10];
				}
				xsol[num8] = num9 / a[num8, num8];
			}
			Vector3 result = new Vector3(xsol[0], xsol[1], xsol[2]);
			result.X = Mathf.Clamp(result.X, vx, (float)vx + 1f);
			result.Y = Mathf.Clamp(result.Y, vy, (float)vy + 1f);
			result.Z = Mathf.Clamp(result.Z, vz, (float)vz + 1f);
			return result;
		}
		Vector3 zero = Vector3.Zero;
		float num11 = 0f;
		for (int num12 = 0; num12 < changeCount; num12++)
		{
			float num13 = MathF.Max(0.001f, normals[num12].Length());
			zero += changes[num12] * num13;
			num11 += num13;
		}
		zero /= num11;
		zero.X = Mathf.Clamp(zero.X, vx, (float)vx + 1f);
		zero.Y = Mathf.Clamp(zero.Y, vy, (float)vy + 1f);
		zero.Z = Mathf.Clamp(zero.Z, vz, (float)vz + 1f);
		return zero;
	}

	public static VoxelData SampleFieldCached(float x, float y, float z, int minX, int minY, int minZ, float[,,] densityCache, byte[,,] materialCache)
	{
		int num = Mathf.FloorToInt(x);
		int num2 = Mathf.FloorToInt(y);
		int num3 = Mathf.FloorToInt(z);
		int num4 = num - (minX - 1);
		int num5 = num2 - (minY - 1);
		int num6 = num3 - (minZ - 1);
		float num7 = x - (float)num;
		float num8 = y - (float)num2;
		float num9 = z - (float)num3;
		float num10 = densityCache[num4, num5, num6];
		float to = densityCache[num4 + 1, num5, num6];
		float num11 = densityCache[num4, num5 + 1, num6];
		float to2 = densityCache[num4 + 1, num5 + 1, num6];
		float num12 = densityCache[num4, num5, num6 + 1];
		float to3 = densityCache[num4 + 1, num5, num6 + 1];
		float num13 = densityCache[num4, num5 + 1, num6 + 1];
		float to4 = densityCache[num4 + 1, num5 + 1, num6 + 1];
		float num14 = Mathf.Lerp(num10, to, num7);
		float num15 = Mathf.Lerp(num12, to3, num7);
		float to5 = Mathf.Lerp(num11, to2, num7);
		float to6 = Mathf.Lerp(num13, to4, num7);
		float num16 = Mathf.Lerp(num14, to5, num8);
		float to7 = Mathf.Lerp(num15, to6, num8);
		float density = Mathf.Lerp(num16, to7, num9);
		int num17 = ((num7 < 0.5f) ? num : (num + 1));
		int num18 = ((num8 < 0.5f) ? num2 : (num2 + 1));
		int num19 = ((num9 < 0.5f) ? num3 : (num3 + 1));
		byte materialId = materialCache[num17 - (minX - 1), num18 - (minY - 1), num19 - (minZ - 1)];
		VoxelData result = new VoxelData();
		result.density = density;
		result.materialId = materialId;
		return result;
	}

	public static Vector3 SampleNormalCached(float x, float y, float z, int minX, int minY, int minZ, float[,,] densityCache, byte[,,] materialCache)
	{
		float num = 0.01f;
		float x2 = SampleFieldCached(x + num, y, z, minX, minY, minZ, densityCache, materialCache).density - SampleFieldCached(x - num, y, z, minX, minY, minZ, densityCache, materialCache).density;
		float y2 = SampleFieldCached(x, y + num, z, minX, minY, minZ, densityCache, materialCache).density - SampleFieldCached(x, y - num, z, minX, minY, minZ, densityCache, materialCache).density;
		float z2 = SampleFieldCached(x, y, z + num, minX, minY, minZ, densityCache, materialCache).density - SampleFieldCached(x, y, z - num, minX, minY, minZ, densityCache, materialCache).density;
		return new Vector3(x2, y2, z2).Normalized();
	}

	public static void DualContour3DUpdateMesh_Partial(ref float[,,] densityCache, ref byte[,,] materialCache, int minX, int minY, int minZ, int maxX, int maxY, int maxZ, Vector3 offset, ref List<Vector3> vertArray, ref Dictionary<long, int> vertIndices, ref List<int> indices, ref List<byte> vertMaterials)
	{
		vertIndices.Clear();
		vertArray.Clear();
		indices.Clear();
		vertMaterials.Clear();
		Vector3[] array = new Vector3[12];
		Vector3[] array2 = new Vector3[12];
		float[,] array3 = new float[3, 3];
		float[] array4 = new float[3];
		float[,] a = new float[3, 4];
		float[] xsol = new float[3];
		for (int i = minX; i < maxX; i++)
		{
			for (int j = minY; j < maxY; j++)
			{
				for (int k = minZ; k < maxZ; k++)
				{
					float density = SampleFieldCached(i, j, k, minX, minY, minZ, densityCache, materialCache).density;
					float density2 = SampleFieldCached(i + 1, j, k, minX, minY, minZ, densityCache, materialCache).density;
					float density3 = SampleFieldCached(i, j + 1, k, minX, minY, minZ, densityCache, materialCache).density;
					float density4 = SampleFieldCached(i + 1, j + 1, k, minX, minY, minZ, densityCache, materialCache).density;
					float density5 = SampleFieldCached(i, j, k + 1, minX, minY, minZ, densityCache, materialCache).density;
					float density6 = SampleFieldCached(i + 1, j, k + 1, minX, minY, minZ, densityCache, materialCache).density;
					float density7 = SampleFieldCached(i, j + 1, k + 1, minX, minY, minZ, densityCache, materialCache).density;
					float density8 = SampleFieldCached(i + 1, j + 1, k + 1, minX, minY, minZ, densityCache, materialCache).density;
					int num = 0;
					if (density > 0f != density5 > 0f)
					{
						array[num++] = new Vector3(i, j, (float)k + density / (density - density5));
					}
					if (density2 > 0f != density6 > 0f)
					{
						array[num++] = new Vector3(i + 1, j, (float)k + density2 / (density2 - density6));
					}
					if (density3 > 0f != density7 > 0f)
					{
						array[num++] = new Vector3(i, j + 1, (float)k + density3 / (density3 - density7));
					}
					if (density4 > 0f != density8 > 0f)
					{
						array[num++] = new Vector3(i + 1, j + 1, (float)k + density4 / (density4 - density8));
					}
					if (density > 0f != density3 > 0f)
					{
						array[num++] = new Vector3(i, (float)j + density / (density - density3), k);
					}
					if (density2 > 0f != density4 > 0f)
					{
						array[num++] = new Vector3(i + 1, (float)j + density2 / (density2 - density4), k);
					}
					if (density5 > 0f != density7 > 0f)
					{
						array[num++] = new Vector3(i, (float)j + density5 / (density5 - density7), k + 1);
					}
					if (density6 > 0f != density8 > 0f)
					{
						array[num++] = new Vector3(i + 1, (float)j + density6 / (density6 - density8), k + 1);
					}
					if (density > 0f != density2 > 0f)
					{
						array[num++] = new Vector3((float)i + density / (density - density2), j, k);
					}
					if (density3 > 0f != density4 > 0f)
					{
						array[num++] = new Vector3((float)i + density3 / (density3 - density4), j + 1, k);
					}
					if (density5 > 0f != density6 > 0f)
					{
						array[num++] = new Vector3((float)i + density5 / (density5 - density6), j, k + 1);
					}
					if (density7 > 0f != density8 > 0f)
					{
						array[num++] = new Vector3((float)i + density7 / (density7 - density8), j + 1, k + 1);
					}
					if (num > 1)
					{
						for (int l = 0; l < num; l++)
						{
							array2[l] = SampleNormalCached(array[l].X, array[l].Y, array[l].Z, minX, minY, minZ, densityCache, materialCache);
						}
						array3[0, 0] = (array3[0, 1] = (array3[0, 2] = (array3[1, 0] = (array3[1, 1] = (array3[1, 2] = (array3[2, 0] = (array3[2, 1] = (array3[2, 2] = 0f))))))));
						array4[0] = (array4[1] = (array4[2] = 0f));
						for (int m = 0; m < num; m++)
						{
							Vector3 vector = array2[m];
							Vector3 vector2 = array[m];
							float num2 = vector2.X * vector.X + vector2.Y * vector.Y + vector2.Z * vector.Z;
							array4[0] += vector.X * num2;
							array4[1] += vector.Y * num2;
							array4[2] += vector.Z * num2;
							array3[0, 0] += vector.X * vector.X;
							array3[0, 1] += vector.X * vector.Y;
							array3[0, 2] += vector.X * vector.Z;
							array3[1, 1] += vector.Y * vector.Y;
							array3[1, 2] += vector.Y * vector.Z;
							array3[2, 2] += vector.Z * vector.Z;
						}
						array3[1, 0] = array3[0, 1];
						array3[2, 0] = array3[0, 2];
						array3[2, 1] = array3[1, 2];
						Vector3 vector3 = Solve3x3(array3, array4, i, j, k, xsol, a, array, array2, num);
						long key = PackKey(i, j, k);
						vertArray.Add(vector3 + offset);
						vertIndices[key] = vertArray.Count - 1;
						vertMaterials.Add(SampleFieldCached(i, j, k, minX, minY, minZ, densityCache, materialCache).materialId);
					}
				}
			}
		}
		for (int n = minX; n < maxX; n++)
		{
			for (int num3 = minY; num3 < maxY; num3++)
			{
				for (int num4 = minZ; num4 < maxZ; num4++)
				{
					long key2 = PackKey(n - 1, num3 - 1, num4);
					long key3 = PackKey(n, num3 - 1, num4);
					long key4 = PackKey(n, num3, num4);
					long key5 = PackKey(n - 1, num3, num4);
					if (vertIndices.ContainsKey(key2))
					{
						bool num5 = SampleFieldCached(n, num3, num4, minX, minY, minZ, densityCache, materialCache).density > 0f;
						bool flag = SampleFieldCached(n, num3, num4 + 1, minX, minY, minZ, densityCache, materialCache).density > 0f;
						if (num5 != flag)
						{
							AddQuad(indices, vertIndices[key2], vertIndices[key3], vertIndices[key4], vertIndices[key5], flag, n, num3, num4);
						}
					}
					key2 = PackKey(n - 1, num3, num4 - 1);
					key3 = PackKey(n, num3, num4 - 1);
					key4 = PackKey(n, num3, num4);
					key5 = PackKey(n - 1, num3, num4);
					if (vertIndices.ContainsKey(key2))
					{
						bool flag2 = SampleFieldCached(n, num3, num4, minX, minY, minZ, densityCache, materialCache).density > 0f;
						bool flag3 = SampleFieldCached(n, num3 + 1, num4, minX, minY, minZ, densityCache, materialCache).density > 0f;
						if (flag2 != flag3)
						{
							AddQuad(indices, vertIndices[key2], vertIndices[key3], vertIndices[key4], vertIndices[key5], flag2, n, num3, num4);
						}
					}
					key2 = PackKey(n, num3 - 1, num4 - 1);
					key3 = PackKey(n, num3, num4 - 1);
					key4 = PackKey(n, num3, num4);
					key5 = PackKey(n, num3 - 1, num4);
					if (vertIndices.ContainsKey(key2))
					{
						bool num6 = SampleFieldCached(n, num3, num4, minX, minY, minZ, densityCache, materialCache).density > 0f;
						bool flag4 = SampleFieldCached(n + 1, num3, num4, minX, minY, minZ, densityCache, materialCache).density > 0f;
						if (num6 != flag4)
						{
							AddQuad(indices, vertIndices[key2], vertIndices[key3], vertIndices[key4], vertIndices[key5], flag4, n, num3, num4);
						}
					}
				}
			}
		}
	}

	public static void DualContour3DUpdateMesh_Finish(List<Vector3> vertArray, Dictionary<long, int> vertIndices, List<int> indices, List<byte> vertMaterials, Action<Mesh, ConcavePolygonShape3D> onFinished)
	{
		int triCount = indices.Count / 3;
		Vector3[] flatVertices = null;
		Vector3[] flatNormals = null;
		Color[] flatColors = null;
		Color[] flatColors2 = null;
		Color[] flatColors3 = null;
		int[] flatIndices = null;
		BudgetWorker.Instance.EnqueueInThread(delegate
		{
			flatVertices = new Vector3[triCount * 3];
			flatNormals = new Vector3[triCount * 3];
			flatColors = new Color[triCount * 3];
			flatColors2 = new Color[triCount * 3];
			flatColors3 = new Color[triCount * 3];
			flatIndices = new int[triCount * 3];
			for (int i = 0; i < triCount; i++)
			{
				int index = indices[i * 3];
				int index2 = indices[i * 3 + 1];
				int index3 = indices[i * 3 + 2];
				Vector3 vector = vertArray[index];
				Vector3 vector2 = vertArray[index2];
				Vector3 vector3 = vertArray[index3];
				Vector3 vector4 = (vector2 - vector).Cross(vector3 - vector).Normalized() * -2f;
				int num = i * 3;
				flatVertices[num] = vector;
				flatVertices[num + 1] = vector2;
				flatVertices[num + 2] = vector3;
				flatNormals[num] = vector4;
				flatNormals[num + 1] = vector4;
				flatNormals[num + 2] = vector4;
				flatIndices[num] = num;
				flatIndices[num + 1] = num + 1;
				flatIndices[num + 2] = num + 2;
				(Color, Color, Color) tuple = ColorFromMaterialId(vertMaterials[index], vertMaterials[index2], vertMaterials[index3]);
				flatColors[num] = tuple.Item1;
				flatColors[num + 1] = tuple.Item2;
				flatColors[num + 2] = tuple.Item3;
				flatColors2[num] = new Color(1f, 0f, 0f);
				flatColors2[num + 1] = new Color(0f, 1f, 0f);
				flatColors2[num + 2] = new Color(0f, 0f, 1f);
				flatColors3[num] = new Color((float)(int)vertMaterials[index] / 255f, 0f, 0f, 0f);
				flatColors3[num + 1] = new Color(0f, (float)(int)vertMaterials[index2] / 255f, 0f, 0f);
				flatColors3[num + 2] = new Color(0f, 0f, (float)(int)vertMaterials[index3] / 255f, 0f);
			}
			SurfaceTool surfaceTool = new SurfaceTool();
			surfaceTool.Begin(Mesh.PrimitiveType.Triangles);
			surfaceTool.SetCustomFormat(0, SurfaceTool.CustomFormat.RgbaFloat);
			surfaceTool.SetCustomFormat(1, SurfaceTool.CustomFormat.RgbaFloat);
			for (int j = 0; j < flatIndices.Length; j++)
			{
				surfaceTool.AddIndex(flatIndices[j]);
			}
			for (int k = 0; k < flatVertices.Length; k++)
			{
				if (flatNormals.Length > k)
				{
					surfaceTool.SetNormal(flatNormals[k]);
				}
				if (flatColors.Length > k)
				{
					surfaceTool.SetColor(flatColors[k]);
				}
				if (flatColors2.Length > k)
				{
					surfaceTool.SetCustom(0, flatColors2[k]);
				}
				if (flatColors3.Length > k)
				{
					surfaceTool.SetCustom(1, flatColors3[k]);
				}
				surfaceTool.AddVertex(flatVertices[k]);
			}
			ArrayMesh mesh = surfaceTool.Commit(null, 0uL);
			ConcavePolygonShape3D shape = new ConcavePolygonShape3D();
			List<Vector3> list = new List<Vector3>();
			for (int l = 0; l < indices.Count; l++)
			{
				list.Add(vertArray[indices[l]]);
			}
			shape.SetFaces(list.ToArray());
			BudgetWorker.Instance.Enqueue(delegate
			{
				onFinished(mesh, shape);
			}, isHighPrio: true);
		});
	}

	private static void AddColorFromMaterialId(Color[] colors, int index, byte materialId, int channel)
	{
		Vector4 vector = ColorFromMaterialId(materialId, channel);
		colors[index] = new Color(vector.X, vector.Y, vector.Z, vector.W);
	}

	public static ushort FloatToHalf(float f)
	{
		int num = BitConverter.SingleToInt32Bits(f);
		uint num2 = (uint)((num >>> 16) & 0x8000);
		uint num3 = (uint)((num >>> 23) & 0xFF);
		uint num4 = (uint)(num & 0x7FFFFF);
		switch (num3)
		{
		case 255u:
			if (num4 != 0)
			{
				return (ushort)(num2 | 0x7FFF);
			}
			return (ushort)(num2 | 0x7C00);
		case 0u:
			return (ushort)num2;
		default:
		{
			int num5 = (int)(num3 - 127 + 15);
			if (num5 >= 31)
			{
				return (ushort)(num2 | 0x7C00);
			}
			if (num5 <= 0)
			{
				if (num5 < -10)
				{
					return (ushort)num2;
				}
				num4 |= 0x800000;
				int num6 = 14 - num5;
				return (ushort)(num2 | (num4 >> num6));
			}
			return (ushort)(num2 | (uint)(num5 << 10) | (num4 >> 13));
		}
		}
	}

	public static Vector4 ColorFromMaterialId(byte materialId, int channel)
	{
		if (channel == 1)
		{
			switch (materialId)
			{
			case 0:
				return new Vector4(1f, 0f, 0f, 0f);
			case 1:
				return new Vector4(0f, 1f, 0f, 0f);
			case 2:
				return new Vector4(0f, 0f, 1f, 0f);
			case 3:
				return new Vector4(0f, 0f, 0f, 1f);
			}
		}
		if (channel == 2)
		{
			switch (materialId)
			{
			case 4:
				return new Vector4(1f, 0f, 0f, 0f);
			case 5:
				return new Vector4(0f, 1f, 0f, 0f);
			case 6:
				return new Vector4(0f, 0f, 1f, 0f);
			case 7:
				return new Vector4(0f, 0f, 0f, 1f);
			}
		}
		if (channel == 3)
		{
			switch (materialId)
			{
			case 8:
				return new Vector4(1f, 0f, 0f, 0f);
			case 9:
				return new Vector4(0f, 1f, 0f, 0f);
			case 10:
				return new Vector4(0f, 0f, 1f, 0f);
			case 11:
				return new Vector4(0f, 0f, 0f, 1f);
			}
		}
		return new Vector4(0f, 0f, 0f, 0f);
	}

	public static (Color, Color, Color) ColorFromMaterialId(byte materialId1, byte materialId2, byte materialId3)
	{
		return (Colors.White, Colors.White, Colors.White);
	}

	private static void AddQuad(List<int> indices, int v0, int v1, int v2, int v3, bool swap, int x, int y, int z)
	{
		_ = indices.Count;
		if (swap)
		{
			indices.Add(v0);
			indices.Add(v3);
			indices.Add(v2);
			indices.Add(v2);
			indices.Add(v1);
			indices.Add(v0);
		}
		else
		{
			indices.Add(v0);
			indices.Add(v1);
			indices.Add(v2);
			indices.Add(v2);
			indices.Add(v3);
			indices.Add(v0);
		}
	}

	public static Vector3? DualContour3DFindBestVertex(Func<float, float, float, VoxelData> f, Func<float, float, float, Vector3> fNormal, int x, int y, int z)
	{
		float[,,] array = new float[2, 2, 2];
		for (int i = 0; i <= 1; i++)
		{
			for (int j = 0; j <= 1; j++)
			{
				for (int k = 0; k <= 1; k++)
				{
					array[i, j, k] = f(x + i, y + j, z + k).density;
				}
			}
		}
		int num = 0;
		for (int l = 0; l <= 1; l++)
		{
			for (int m = 0; m <= 1; m++)
			{
				if (array[l, m, 0] > 0f != array[l, m, 1] > 0f)
				{
					changes[num++] = new Vector3(x + l, y + m, (float)z + Adapt(array[l, m, 0], array[l, m, 1]));
				}
			}
		}
		for (int n = 0; n <= 1; n++)
		{
			for (int num2 = 0; num2 <= 1; num2++)
			{
				if (array[n, 0, num2] > 0f != array[n, 1, num2] > 0f)
				{
					changes[num++] = new Vector3(x + n, (float)y + Adapt(array[n, 0, num2], array[n, 1, num2]), z + num2);
				}
			}
		}
		for (int num3 = 0; num3 <= 1; num3++)
		{
			for (int num4 = 0; num4 <= 1; num4++)
			{
				if (array[0, num3, num4] > 0f != array[1, num3, num4] > 0f)
				{
					changes[num++] = new Vector3((float)x + Adapt(array[0, num3, num4], array[1, num3, num4]), y + num3, z + num4);
				}
			}
		}
		if (num <= 1)
		{
			return null;
		}
		for (int num5 = 0; num5 < num; num5++)
		{
			normals[num5] = fNormal(changes[num5].X, changes[num5].Y, changes[num5].Z).Normalized();
		}
		return DualContouringQEF.SolveQEF3D(x, y, z, changes, normals, num);
	}

	private static float Adapt(float v0, float v1)
	{
		return v0 / (v0 - v1);
	}
}
