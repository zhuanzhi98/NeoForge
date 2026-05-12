using System.Collections.Generic;
using Godot;

public static class DualContouringQEF
{
	public class QEF
	{
		private readonly float[,] A;

		private readonly float[] b;

		private readonly float?[] fixedValues;

		public QEF(float[,] A, float[] b, float?[] fixedValues)
		{
			this.A = A;
			this.b = b;
			this.fixedValues = fixedValues;
		}

		public float Evaluate(Vector3 x)
		{
			float[] array = new float[3] { x.X, x.Y, x.Z };
			float num = 0f;
			for (int i = 0; i < A.GetLength(0); i++)
			{
				float num2 = 0f;
				for (int j = 0; j < 3; j++)
				{
					num2 += A[i, j] * array[j];
				}
				num += (num2 - b[i]) * (num2 - b[i]);
			}
			return Mathf.Sqrt(num);
		}

		public (float, Vector3) Solve()
		{
			float[,] array = new float[3, 3];
			float[] array2 = new float[3];
			for (int i = 0; i < A.GetLength(0); i++)
			{
				for (int j = 0; j < 3; j++)
				{
					array2[j] += A[i, j] * b[i];
					for (int k = 0; k < 3; k++)
					{
						array[j, k] += A[i, j] * A[i, k];
					}
				}
			}
			Vector3 vector = Solve3x3(array, array2);
			for (int l = 0; l < 3; l++)
			{
				if (fixedValues[l].HasValue)
				{
					if (l == 0)
					{
						vector.X = fixedValues[l].Value;
					}
					if (l == 1)
					{
						vector.Y = fixedValues[l].Value;
					}
					if (l == 2)
					{
						vector.Z = fixedValues[l].Value;
					}
				}
			}
			return (Evaluate(vector), vector);
		}

		public QEF FixAxis(int axis, float value)
		{
			int length = A.GetLength(0);
			int num = 3;
			float[,] array = new float[length, num - 1];
			float[] array2 = new float[length];
			for (int i = 0; i < length; i++)
			{
				array2[i] = b[i] - A[i, axis] * value;
				int num2 = 0;
				for (int j = 0; j < num; j++)
				{
					if (j != axis)
					{
						array[i, num2] = A[i, j];
						num2++;
					}
				}
			}
			float?[] array3 = new float?[3];
			fixedValues.CopyTo(array3, 0);
			array3[axis] = value;
			return new QEF(array, array2, array3);
		}

		public static QEF Make3D(List<Vector3> positions, List<Vector3> normals)
		{
			int count = positions.Count;
			float[,] array = new float[count, 3];
			float[] array2 = new float[count];
			for (int i = 0; i < count; i++)
			{
				Vector3 with = normals[i];
				Vector3 vector = positions[i];
				array[i, 0] = with.X;
				array[i, 1] = with.Y;
				array[i, 2] = with.Z;
				array2[i] = vector.Dot(with);
			}
			return new QEF(array, array2, new float?[3]);
		}

		private static Vector3 Solve3x3(float[,] m, float[] b)
		{
			float num = m[0, 0] * (m[1, 1] * m[2, 2] - m[1, 2] * m[2, 1]) - m[0, 1] * (m[1, 0] * m[2, 2] - m[1, 2] * m[2, 0]) + m[0, 2] * (m[1, 0] * m[2, 1] - m[1, 1] * m[2, 0]);
			if (Mathf.Abs(num) < 1E-06f)
			{
				return Vector3.Zero;
			}
			float num2 = b[0] * (m[1, 1] * m[2, 2] - m[1, 2] * m[2, 1]) - m[0, 1] * (b[1] * m[2, 2] - m[1, 2] * b[2]) + m[0, 2] * (b[1] * m[2, 1] - m[1, 1] * b[2]);
			float num3 = m[0, 0] * (b[1] * m[2, 2] - m[1, 2] * b[2]) - b[0] * (m[1, 0] * m[2, 2] - m[1, 2] * m[2, 0]) + m[0, 2] * (m[1, 0] * b[2] - b[1] * m[2, 0]);
			return new Vector3(z: (m[0, 0] * (m[1, 1] * b[2] - b[1] * m[2, 1]) - m[0, 1] * (m[1, 0] * b[2] - b[1] * m[2, 0]) + b[0] * (m[1, 0] * m[2, 1] - m[1, 1] * m[2, 0])) / num, x: num2 / num, y: num3 / num);
		}
	}

	private static bool SolveLinear3x3(float[,] m, float[] b, out Vector3 xOut)
	{
		float[,] array = new float[3, 4];
		for (int i = 0; i < 3; i++)
		{
			array[i, 0] = m[i, 0];
			array[i, 1] = m[i, 1];
			array[i, 2] = m[i, 2];
			array[i, 3] = b[i];
		}
		for (int j = 0; j < 3; j++)
		{
			int num = j;
			float num2 = Mathf.Abs(array[j, j]);
			for (int k = j + 1; k < 3; k++)
			{
				float num3 = Mathf.Abs(array[k, j]);
				if (num3 > num2)
				{
					num2 = num3;
					num = k;
				}
			}
			if (num2 < 1E-06f)
			{
				xOut = Vector3.Zero;
				return false;
			}
			if (num != j)
			{
				for (int l = j; l < 4; l++)
				{
					float num4 = array[j, l];
					array[j, l] = array[num, l];
					array[num, l] = num4;
				}
			}
			float num5 = array[j, j];
			for (int n = j; n < 4; n++)
			{
				array[j, n] /= num5;
			}
			for (int num6 = j + 1; num6 < 3; num6++)
			{
				float num7 = array[num6, j];
				if (!(Mathf.Abs(num7) < 1E-09f))
				{
					for (int num8 = j; num8 < 4; num8++)
					{
						array[num6, num8] -= num7 * array[j, num8];
					}
				}
			}
		}
		float[] array2 = new float[3];
		for (int num9 = 2; num9 >= 0; num9--)
		{
			float num10 = array[num9, 3];
			for (int num11 = num9 + 1; num11 < 3; num11++)
			{
				num10 -= array[num9, num11] * array2[num11];
			}
			array2[num9] = num10 / array[num9, num9];
		}
		xOut = new Vector3(array2[0], array2[1], array2[2]);
		return true;
	}

	public static Vector3 SolveQEF3D(float x, float y, float z, Vector3[] positions, Vector3[] normals, int changeCount)
	{
		if (changeCount == 0)
		{
			return new Vector3(x + 0.5f, y + 0.5f, z + 0.5f);
		}
		float[,] array = new float[3, 3];
		float[] array2 = new float[3];
		for (int i = 0; i < changeCount; i++)
		{
			Vector3 with = normals[i];
			Vector3 vector = positions[i];
			float[] array3 = new float[3] { with.X, with.Y, with.Z };
			float num = vector.Dot(with);
			for (int j = 0; j < 3; j++)
			{
				array2[j] += array3[j] * num;
				for (int k = 0; k < 3; k++)
				{
					array[j, k] += array3[j] * array3[k];
				}
			}
		}
		if (SolveLinear3x3(array, array2, out var xOut))
		{
			xOut.X = Mathf.Clamp(xOut.X, x, x + 1f);
			xOut.Y = Mathf.Clamp(xOut.Y, y, y + 1f);
			xOut.Z = Mathf.Clamp(xOut.Z, z, z + 1f);
			return xOut;
		}
		Vector3 zero = Vector3.Zero;
		float num2 = 0f;
		for (int l = 0; l < changeCount; l++)
		{
			float num3 = Mathf.Max(0.001f, normals[l].Length());
			zero += positions[l] * num3;
			num2 += num3;
		}
		zero /= num2;
		zero.X = Mathf.Clamp(zero.X, x, x + 1f);
		zero.Y = Mathf.Clamp(zero.Y, y, y + 1f);
		zero.Z = Mathf.Clamp(zero.Z, z, z + 1f);
		return zero;
	}
}
