using System.Diagnostics;
using System.Runtime.CompilerServices;

public struct ProfilerSampleData : ISerializationCallbackReceiver
{
	public int FrameCount;

	public int MethodId;

	public ushort Depth;

	public long Time;

	public long Memory;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Start()
	{
		Time = Stopwatch.GetTimestamp();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Complete()
	{
		long timestamp = Stopwatch.GetTimestamp();
		Time = timestamp - Time;
	}

	public void Serialize(ByteBufferWriter writer)
	{
		writer.Write(FrameCount);
		writer.Write(MethodId);
		writer.Write(Depth);
		writer.Write(Time);
		writer.Write(Memory);
	}

	public void Deserialize(ByteBufferReader reader)
	{
		FrameCount = reader.ReadInt32();
		MethodId = reader.ReadInt32();
		Depth = reader.ReadUInt16();
		Time = reader.ReadInt64();
		Memory = reader.ReadInt64();
	}
}
