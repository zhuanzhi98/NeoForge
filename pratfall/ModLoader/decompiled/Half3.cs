using System;
using System.Runtime.InteropServices;
using Godot;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct Half3 : IEquatable<Half3>
{
	public Half X;

	public Half Y;

	public Half Z;

	public Half3(Half x, Half y, Half z)
	{
		X = x;
		Y = y;
		Z = z;
	}

	public Half3(Vector3 v)
	{
		X = (Half)v.X;
		Y = (Half)v.Y;
		Z = (Half)v.Z;
	}

	public Vector3 ToVector3()
	{
		return new Vector3((float)X, (float)Y, (float)Z);
	}

	public static implicit operator Half3(Vector3 v)
	{
		return new Half3(v);
	}

	public static implicit operator Vector3(Half3 h)
	{
		return h.ToVector3();
	}

	public bool Equals(Half3 other)
	{
		if (X.Equals(other.X) && Y.Equals(other.Y))
		{
			return Z.Equals(other.Z);
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj is Half3 other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(X, Y, Z);
	}

	public static bool operator ==(Half3 left, Half3 right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(Half3 left, Half3 right)
	{
		return !left.Equals(right);
	}

	public override string ToString()
	{
		return $"Half3({(float)X:F3}, {(float)Y:F3}, {(float)Z:F3})";
	}
}
