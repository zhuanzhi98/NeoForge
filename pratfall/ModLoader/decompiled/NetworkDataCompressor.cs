using System;
using K4os.Compression.LZ4;

public static class NetworkDataCompressor
{
	private const LZ4Level DefaultCompressionLevel = LZ4Level.L00_FAST;

	private const int MinCompressSize = 128;

	public static TrackedArrayPool<byte> ArrayPool { get; } = new TrackedArrayPool<byte>();

	public static bool IsEnabled { get; set; } = true;

	public static byte[] CompressLz4(ReadOnlySpan<byte> input, out int compressedLength, LZ4Level compressionLevel = LZ4Level.L00_FAST)
	{
		int num = LZ4Codec.MaximumOutputSize(input.Length);
		byte[] array = ArrayPool.Rent(num);
		try
		{
			compressedLength = LZ4Codec.Encode(input, array.AsSpan(0, num), compressionLevel);
			return array;
		}
		catch
		{
			ArrayPool.Return(array);
			throw;
		}
	}

	public static byte[] DecompressLz4(ReadOnlySpan<byte> input, int originalLength, out int decompressedLength)
	{
		byte[] array = ArrayPool.Rent(originalLength);
		try
		{
			decompressedLength = LZ4Codec.Decode(input, array.AsSpan(0, originalLength));
			return array;
		}
		catch
		{
			ArrayPool.Return(array);
			throw;
		}
	}

	public static void ReturnBuffer(byte[] buffer)
	{
		if (buffer != null)
		{
			ArrayPool.Return(buffer);
		}
	}

	public static bool ShouldCompress(int dataSize, int minimumSize = 128)
	{
		if (IsEnabled)
		{
			return dataSize >= minimumSize;
		}
		return false;
	}
}
