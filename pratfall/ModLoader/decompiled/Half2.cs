using System;
using System.Runtime.InteropServices;
using Godot;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct Half2 : IEquatable<Half2>
{
	public Half X;

	public Half Y;

	public Half2(Half x, Half y)
	{
		X = x;
		Y = y;
	}

	public Half2(Vector2 v)
	{
		X = (Half)v.X;
		Y = (Half)v.Y;
	}

	public Vector2 ToVector2()
	{
		return new Vector2((float)X, (float)Y);
	}

	public static implicit operator Half2(Vector2 v)
	{
		return new Half2(v);
	}

	public static implicit operator Vector2(Half2 h)
	{
		return h.ToVector2();
	}

	public bool Equals(Half2 other)
	{
		if (X.Equals(other.X))
		{
			return Y.Equals(other.Y);
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj is Half2 other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(X, Y);
	}

	public static bool operator ==(Half2 left, Half2 right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(Half2 left, Half2 right)
	{
		return !left.Equals(right);
	}

	public override string ToString()
	{
		return $"Half2({(float)X:F3}, {(float)Y:F3})";
	}
}
