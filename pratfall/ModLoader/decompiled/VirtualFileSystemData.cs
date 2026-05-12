using System.Collections.Generic;
using MemoryPack;
using MemoryPack.Formatters;
using MemoryPack.Internal;

[MemoryPackable(GenerateType.Object)]
public class VirtualFileSystemData : IMemoryPackable<VirtualFileSystemData>, IMemoryPackFormatterRegister
{
	public Dictionary<string, byte[]> Data = new Dictionary<string, byte[]>(16);

	static VirtualFileSystemData()
	{
		MemoryPackFormatterProvider.Register<VirtualFileSystemData>();
	}

	[Preserve]
	static void IMemoryPackFormatterRegister.RegisterFormatter()
	{
		if (!MemoryPackFormatterProvider.IsRegistered<VirtualFileSystemData>())
		{
			MemoryPackFormatterProvider.Register(new MemoryPackableFormatter<VirtualFileSystemData>());
		}
		if (!MemoryPackFormatterProvider.IsRegistered<VirtualFileSystemData[]>())
		{
			MemoryPackFormatterProvider.Register(new ArrayFormatter<VirtualFileSystemData>());
		}
		if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, byte[]>>())
		{
			MemoryPackFormatterProvider.Register(new DictionaryFormatter<string, byte[]>());
		}
		if (!MemoryPackFormatterProvider.IsRegistered<byte[]>())
		{
			MemoryPackFormatterProvider.Register(new ArrayFormatter<byte>());
		}
	}

	[Preserve]
	static void IMemoryPackable<VirtualFileSystemData>.Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, scoped ref VirtualFileSystemData? value)
	{
		if (value == null)
		{
			writer.WriteNullObjectHeader();
			return;
		}
		writer.WriteObjectHeader(1);
		writer.WriteValue(in value.Data);
	}

	[Preserve]
	static void IMemoryPackable<VirtualFileSystemData>.Deserialize(ref MemoryPackReader reader, scoped ref VirtualFileSystemData? value)
	{
		if (!reader.TryReadObjectHeader(out var memberCount))
		{
			value = null;
			return;
		}
		Dictionary<string, byte[]> value2;
		if (memberCount == 1)
		{
			if (value != null)
			{
				value2 = value.Data;
				reader.ReadValue(ref value2);
				goto IL_006a;
			}
			value2 = reader.ReadValue<Dictionary<string, byte[]>>();
		}
		else
		{
			if (memberCount > 1)
			{
				MemoryPackSerializationException.ThrowInvalidPropertyCount(typeof(VirtualFileSystemData), 1, memberCount);
				return;
			}
			value2 = ((value != null) ? value.Data : null);
			if (memberCount != 0)
			{
				reader.ReadValue(ref value2);
				_ = 1;
			}
			if (value != null)
			{
				goto IL_006a;
			}
		}
		value = new VirtualFileSystemData
		{
			Data = value2
		};
		return;
		IL_006a:
		value.Data = value2;
	}
}
