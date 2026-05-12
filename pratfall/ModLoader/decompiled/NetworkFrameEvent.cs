using System;
using System.Diagnostics.CodeAnalysis;

public struct NetworkFrameEvent
{
	private static readonly ByteBufferReader _reader = new ByteBufferReader(512);

	public NetworkId TargetId;

	public ushort EventId;

	public ReadOnlyMemory<byte> Data;

	public T GetEvent<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)] T>() where T : INetworkEvent, new()
	{
		if (Data.Length == 0)
		{
			return default(T);
		}
		_reader.CopyFrom(Data);
		T result = new T();
		result.Deserialize(_reader);
		return result;
	}

	public void Serialize(ByteBufferWriter writer)
	{
		writer.Write(TargetId);
		writer.Write(EventId);
		writer.WriteBytesAndSize(Data);
	}

	public void Deserialize(ByteBufferReader reader)
	{
		TargetId = reader.ReadNetworkId();
		EventId = reader.ReadUInt16();
		Data = reader.ReadBytesAndSize();
	}
}
