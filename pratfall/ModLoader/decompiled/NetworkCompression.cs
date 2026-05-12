using System;
using Godot;

public static class NetworkCompression
{
	private const float MaxByteValue = 255f;

	private const float MaxUshortValue = 65535f;

	public static uint CompressQuaternion(Quaternion q)
	{
		q = q.Normalized();
		int num = 0;
		float num2 = MathF.Abs(q.X);
		float[] array = new float[4] { q.X, q.Y, q.Z, q.W };
		for (int i = 1; i < 4; i++)
		{
			float num3 = MathF.Abs(array[i]);
			if (num3 > num2)
			{
				num2 = num3;
				num = i;
			}
		}
		bool flag = array[num] < 0f;
		Span<float> span = stackalloc float[3];
		int num4 = 0;
		for (int j = 0; j < 4; j++)
		{
			if (j != num)
			{
				span[num4++] = array[j];
			}
		}
		uint num5 = 0u;
		for (int k = 0; k < 3; k++)
		{
			int value = (int)MathF.Round((span[k] + 1f) * 255f);
			value = Math.Clamp(value, 0, 510);
			num5 |= (uint)(value << k * 9);
		}
		num5 |= (flag ? 1u : 0u) << 27;
		return num5 | (uint)(num << 28);
	}

	public static Quaternion DecompressQuaternion(uint compressed)
	{
		int num = (int)((compressed >> 28) & 3);
		bool flag = ((compressed >> 27) & 1) == 1;
		Span<float> span = stackalloc float[3];
		for (int i = 0; i < 3; i++)
		{
			int num2 = (int)((compressed >> i * 9) & 0x1FF);
			span[i] = (float)num2 / 255f - 1f;
		}
		float num3 = 0f;
		for (int j = 0; j < 3; j++)
		{
			num3 += span[j] * span[j];
		}
		float num4 = MathF.Sqrt(MathF.Max(1f - num3, 0f));
		if (flag)
		{
			num4 = 0f - num4;
		}
		Quaternion q = default(Quaternion);
		int num5 = 0;
		for (int k = 0; k < 4; k++)
		{
			if (k == num)
			{
				SetComponent(ref q, k, num4);
			}
			else
			{
				SetComponent(ref q, k, span[num5++]);
			}
		}
		return q.Normalized();
	}

	private static void SetComponent(ref Quaternion q, int index, float value)
	{
		switch (index)
		{
		case 0:
			q.X = value;
			break;
		case 1:
			q.Y = value;
			break;
		case 2:
			q.Z = value;
			break;
		case 3:
			q.W = value;
			break;
		default:
			throw new ArgumentOutOfRangeException("index");
		}
	}

	public static byte EncodeToByte(float value, float max)
	{
		return (byte)Math.Clamp(value / max * 255f, 0f, 255f);
	}

	public static byte EncodeToByte(float value, float min, float max)
	{
		return EncodeToByte(value - min, max - min);
	}

	public static float DecodeFromByte(byte value, float max)
	{
		return (float)(int)value / 255f * max;
	}

	public static float DecodeFromByte(byte value, float min, float max)
	{
		return DecodeFromByte(value, max - min) + min;
	}

	public static ushort EncodeToUshort(float value, float max)
	{
		return (ushort)Math.Clamp(value / max * 65535f, 0f, 65535f);
	}

	public static ushort EncodeToUshort(float value, float min, float max)
	{
		return EncodeToUshort(value - min, max - min);
	}

	public static float DecodeFromUshort(ushort value, float max)
	{
		return (float)(int)value / 65535f * max;
	}

	public static float DecodeFromUshort(ushort value, float min, float max)
	{
		return DecodeFromUshort(value, max - min) + min;
	}

	public static ushort EncodeVelocity(float v, float max = 100f)
	{
		return (ushort)(Math.Clamp(v / max, -1f, 1f) * 32767f + 32768f);
	}

	public static float DecodeVelocity(ushort enc, float max = 100f)
	{
		return ((float)(int)enc - 32768f) / 32767f * max;
	}

	public static (ushort, ushort) EncodeOctahedral(Vector3 n)
	{
		n /= MathF.Abs(n.X) + MathF.Abs(n.Y) + MathF.Abs(n.Z);
		if (n.Z < 0f)
		{
			float x = n.X;
			n.X = (1f - MathF.Abs(n.Y)) * (float)MathF.Sign(x);
			n.Y = (1f - MathF.Abs(x)) * (float)MathF.Sign(n.Y);
		}
		ushort item = (ushort)Math.Clamp(MathF.Round((n.X * 0.5f + 0.5f) * 65535f), 0f, 65535f);
		ushort item2 = (ushort)Math.Clamp(MathF.Round((n.Y * 0.5f + 0.5f) * 65535f), 0f, 65535f);
		return (item, item2);
	}

	public static Vector3 DecodeOctahedral(ushort px, ushort py)
	{
		float x = (float)(int)px / 65535f * 2f - 1f;
		float num = (float)(int)py / 65535f * 2f - 1f;
		Vector3 vector = new Vector3(x, num, 1f - MathF.Abs(x) - MathF.Abs(num));
		if (vector.Z < 0f)
		{
			float x2 = vector.X;
			vector.X = (1f - MathF.Abs(vector.Y)) * (float)MathF.Sign(x2);
			vector.Y = (1f - MathF.Abs(x2)) * (float)MathF.Sign(vector.Y);
		}
		return vector.Normalized();
	}

	public static ulong CompressPosition(Vector3 pos, Vector3 min, Vector3 max)
	{
		uint num = (uint)Math.Clamp((pos.X - min.X) / (max.X - min.X) * 1048575f, 0f, 1048575f);
		uint num2 = (uint)Math.Clamp((pos.Y - min.Y) / (max.Y - min.Y) * 1048575f, 0f, 1048575f);
		uint num3 = (uint)Math.Clamp((pos.Z - min.Z) / (max.Z - min.Z) * 1048575f, 0f, 1048575f);
		return num | ((ulong)num2 << 20) | ((ulong)num3 << 40);
	}

	public static Vector3 DecompressPosition(ulong compressed, Vector3 min, Vector3 max)
	{
		uint num = (uint)(compressed & 0xFFFFF);
		uint num2 = (uint)((compressed >> 20) & 0xFFFFF);
		uint num3 = (uint)((compressed >> 40) & 0xFFFFF);
		return new Vector3(min.X + (float)num / 1048575f * (max.X - min.X), min.Y + (float)num2 / 1048575f * (max.Y - min.Y), min.Z + (float)num3 / 1048575f * (max.Z - min.Z));
	}

	public static ulong CompressVelocity(Vector3 vel, float maxSpeed = 100f)
	{
		ushort num = EncodeVelocity(vel.X, maxSpeed);
		ushort num2 = EncodeVelocity(vel.Y, maxSpeed);
		ushort num3 = EncodeVelocity(vel.Z, maxSpeed);
		return num | ((ulong)num2 << 16) | ((ulong)num3 << 32);
	}

	public static Vector3 DecompressVelocity(ulong compressed, float maxSpeed = 100f)
	{
		ushort enc = (ushort)(compressed & 0xFFFF);
		ushort enc2 = (ushort)((compressed >> 16) & 0xFFFF);
		ushort enc3 = (ushort)((compressed >> 32) & 0xFFFF);
		return new Vector3(DecodeVelocity(enc, maxSpeed), DecodeVelocity(enc2, maxSpeed), DecodeVelocity(enc3, maxSpeed));
	}

	public static uint CompressAngularVelocity(Vector3 angVel, float maxAngularSpeed = 10f)
	{
		uint num = (uint)Math.Clamp((angVel.X / maxAngularSpeed + 1f) * 0.5f * 1023f, 0f, 1023f);
		uint num2 = (uint)Math.Clamp((angVel.Y / maxAngularSpeed + 1f) * 0.5f * 1023f, 0f, 1023f);
		uint num3 = (uint)Math.Clamp((angVel.Z / maxAngularSpeed + 1f) * 0.5f * 1023f, 0f, 1023f);
		return num | (num2 << 10) | (num3 << 20);
	}

	public static Vector3 DecompressAngularVelocity(uint compressed, float maxAngularSpeed = 10f)
	{
		uint num = compressed & 0x3FF;
		uint num2 = (compressed >> 10) & 0x3FF;
		uint num3 = (compressed >> 20) & 0x3FF;
		return new Vector3(((float)num / 1023f * 2f - 1f) * maxAngularSpeed, ((float)num2 / 1023f * 2f - 1f) * maxAngularSpeed, ((float)num3 / 1023f * 2f - 1f) * maxAngularSpeed);
	}
}
