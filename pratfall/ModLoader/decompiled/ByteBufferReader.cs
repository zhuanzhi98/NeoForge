#define DEBUG
using System;
using System.Runtime.CompilerServices;
using System.Text;
using Godot;

public class ByteBufferReader
{
	private const int MaxStringLength = 32768;

	public readonly ByteBuffer Buffer;

	private readonly Encoding _encoding;

	public uint Position => Buffer.Position;

	public int Length => Buffer.Length;

	public ByteBufferReader(int size)
	{
		Buffer = new ByteBuffer(size);
		_encoding = new UTF8Encoding();
	}

	public void Replace(byte[] buffer)
	{
		Buffer.Replace(buffer);
	}

	public void CopyFrom(ReadOnlySpan<byte> source)
	{
		Buffer.EnsureCapacity(source.Length);
		source.CopyTo(Buffer.Buffer);
		Buffer.SeekZero();
	}

	public void CopyFrom(ReadOnlyMemory<byte> source)
	{
		Buffer.EnsureCapacity(source.Length);
		source.CopyTo(Buffer.Buffer);
		Buffer.SeekZero();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public uint ReadPackedUInt32()
	{
		byte b = ReadByte();
		if (b < 241)
		{
			return b;
		}
		byte b2 = ReadByte();
		if (b >= 241 && b <= 248)
		{
			return (uint)(240 + 256 * (b - 241) + b2);
		}
		byte b3 = ReadByte();
		if (b == 249)
		{
			return (uint)(2288 + 256 * b2 + b3);
		}
		byte b4 = ReadByte();
		if (b == 250)
		{
			return (uint)(b2 + (b3 << 8) + (b4 << 16));
		}
		byte b5 = ReadByte();
		if (b >= 251)
		{
			return (uint)(b2 + (b3 << 8) + (b4 << 16) + (b5 << 24));
		}
		return 0u;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public ulong ReadPackedUInt64()
	{
		byte b = ReadByte();
		if (b < 241)
		{
			return b;
		}
		byte b2 = ReadByte();
		if (b >= 241 && b <= 248)
		{
			return (ulong)(240 + 256 * ((long)b - 241L) + b2);
		}
		byte b3 = ReadByte();
		if (b == 249)
		{
			return (ulong)(2288 + 256L * (long)b2 + b3);
		}
		byte b4 = ReadByte();
		if (b == 250)
		{
			return b2 + ((ulong)b3 << 8) + ((ulong)b4 << 16);
		}
		byte b5 = ReadByte();
		if (b == 251)
		{
			return b2 + ((ulong)b3 << 8) + ((ulong)b4 << 16) + ((ulong)b5 << 24);
		}
		byte b6 = ReadByte();
		if (b == 252)
		{
			return b2 + ((ulong)b3 << 8) + ((ulong)b4 << 16) + ((ulong)b5 << 24) + ((ulong)b6 << 32);
		}
		byte b7 = ReadByte();
		if (b == 253)
		{
			return b2 + ((ulong)b3 << 8) + ((ulong)b4 << 16) + ((ulong)b5 << 24) + ((ulong)b6 << 32) + ((ulong)b7 << 40);
		}
		byte b8 = ReadByte();
		if (b == 254)
		{
			return b2 + ((ulong)b3 << 8) + ((ulong)b4 << 16) + ((ulong)b5 << 24) + ((ulong)b6 << 32) + ((ulong)b7 << 40) + ((ulong)b8 << 48);
		}
		byte b9 = ReadByte();
		if (b == byte.MaxValue)
		{
			return b2 + ((ulong)b3 << 8) + ((ulong)b4 << 16) + ((ulong)b5 << 24) + ((ulong)b6 << 32) + ((ulong)b7 << 40) + ((ulong)b8 << 48) + ((ulong)b9 << 56);
		}
		return 0uL;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public byte ReadByte()
	{
		return Buffer.ReadByte();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public sbyte ReadSByte()
	{
		return (sbyte)Buffer.ReadByte();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public short ReadInt16()
	{
		return (short)(ushort)((ushort)(0 | Buffer.ReadByte()) | (ushort)(Buffer.ReadByte() << 8));
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public ushort ReadUInt16()
	{
		return (ushort)((ushort)(0 | Buffer.ReadByte()) | (ushort)(Buffer.ReadByte() << 8));
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public int ReadInt32()
	{
		return 0 | Buffer.ReadByte() | (Buffer.ReadByte() << 8) | (Buffer.ReadByte() << 16) | (Buffer.ReadByte() << 24);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public uint ReadUInt32()
	{
		return (uint)(0 | Buffer.ReadByte() | (Buffer.ReadByte() << 8) | (Buffer.ReadByte() << 16) | (Buffer.ReadByte() << 24));
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public long ReadInt64()
	{
		long num = 0L;
		ulong num2 = Buffer.ReadByte();
		long num3 = num | (long)num2;
		num2 = (ulong)Buffer.ReadByte() << 8;
		long num4 = num3 | (long)num2;
		num2 = (ulong)Buffer.ReadByte() << 16;
		long num5 = num4 | (long)num2;
		num2 = (ulong)Buffer.ReadByte() << 24;
		long num6 = num5 | (long)num2;
		num2 = (ulong)Buffer.ReadByte() << 32;
		long num7 = num6 | (long)num2;
		num2 = (ulong)Buffer.ReadByte() << 40;
		long num8 = num7 | (long)num2;
		num2 = (ulong)Buffer.ReadByte() << 48;
		long num9 = num8 | (long)num2;
		num2 = (ulong)Buffer.ReadByte() << 56;
		return num9 | (long)num2;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public ulong ReadUInt64()
	{
		long num = 0L;
		ulong num2 = Buffer.ReadByte();
		long num3 = num | (long)num2;
		num2 = (ulong)Buffer.ReadByte() << 8;
		long num4 = num3 | (long)num2;
		num2 = (ulong)Buffer.ReadByte() << 16;
		long num5 = num4 | (long)num2;
		num2 = (ulong)Buffer.ReadByte() << 24;
		long num6 = num5 | (long)num2;
		num2 = (ulong)Buffer.ReadByte() << 32;
		long num7 = num6 | (long)num2;
		num2 = (ulong)Buffer.ReadByte() << 40;
		long num8 = num7 | (long)num2;
		num2 = (ulong)Buffer.ReadByte() << 48;
		long num9 = num8 | (long)num2;
		num2 = (ulong)Buffer.ReadByte() << 56;
		return (ulong)num9 | num2;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public decimal ReadDecimal()
	{
		return new decimal(new int[4]
		{
			ReadInt32(),
			ReadInt32(),
			ReadInt32(),
			ReadInt32()
		});
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public Half ReadHalf()
	{
		return (Half)ReadUInt16();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public float ReadSingle()
	{
		return BitConverter.Int32BitsToSingle(ReadInt32());
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public double ReadDouble()
	{
		return BitConverter.Int64BitsToDouble(ReadInt64());
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public string ReadString(string defaultValue = null)
	{
		ushort num = ReadUInt16();
		if (num == ushort.MaxValue)
		{
			return defaultValue;
		}
		if (num == 0)
		{
			return string.Empty;
		}
		if (num >= 32768)
		{
			Log.Error($"Deserialize(string) invalid length:\n{num}", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\serialization\\ByteBufferReader.cs", 317);
			return defaultValue;
		}
		ReadOnlyMemory<byte> readOnlyMemory = Buffer.ReadBytes(num);
		return _encoding.GetString(readOnlyMemory.Span);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public char ReadChar()
	{
		return (char)Buffer.ReadByte();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool ReadBoolean()
	{
		return Buffer.ReadByte() == 1;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public ReadOnlyMemory<byte> ReadBytes(int count)
	{
		if (count < 0)
		{
			return null;
		}
		return Buffer.ReadBytes(count);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public ReadOnlyMemory<byte> ReadBytesAndSize()
	{
		ushort num = ReadUInt16();
		if (num == 0)
		{
			return default(ReadOnlyMemory<byte>);
		}
		return ReadBytes(num);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public Vector2 ReadVector2()
	{
		return new Vector2(ReadSingle(), ReadSingle());
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public Vector2I ReadVector2I()
	{
		return new Vector2I(ReadInt32(), ReadInt32());
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public Half2 ReadHalf2()
	{
		return new Half2(ReadHalf(), ReadHalf());
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public Vector3I ReadVector3I()
	{
		return new Vector3I(ReadInt32(), ReadInt32(), ReadInt32());
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public Vector3 ReadVector3()
	{
		return new Vector3(ReadSingle(), ReadSingle(), ReadSingle());
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public Half3 ReadHalf3()
	{
		return new Half3(ReadHalf(), ReadHalf(), ReadHalf());
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public Vector4 ReadVector4()
	{
		return new Vector4(ReadSingle(), ReadSingle(), ReadSingle(), ReadSingle());
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public Color ReadColor()
	{
		return new Color(ReadSingle(), ReadSingle(), ReadSingle(), ReadSingle());
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public Quaternion ReadQuaternion()
	{
		return new Quaternion(ReadSingle(), ReadSingle(), ReadSingle(), ReadSingle());
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public NetworkId ReadNetworkId()
	{
		return ReadPackedUInt32();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public NetworkPath ReadNetworkPath()
	{
		NetworkPath result = default(NetworkPath);
		result.Deserialize(this);
		return result;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public T ReadGeneric<T>()
	{
		return ByteBufferReaderCache<T>.Read(this);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void SeekZero()
	{
		Buffer.SeekZero();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void SetPosition(uint position)
	{
		Buffer.SetPosition(position);
	}
}
