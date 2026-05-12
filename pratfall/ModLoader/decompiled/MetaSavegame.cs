using System.Runtime.CompilerServices;
using MemoryPack;
using MemoryPack.Formatters;
using MemoryPack.Internal;

[MemoryPackable(GenerateType.Object)]
public class MetaSavegame : IMemoryPackable<MetaSavegame>, IMemoryPackFormatterRegister, IFixedSizeMemoryPackable
{
	public uint GameVersion { get; set; }

	[Preserve]
	static int IFixedSizeMemoryPackable.Size => 1 + Unsafe.SizeOf<uint>();

	static MetaSavegame()
	{
		MemoryPackFormatterProvider.Register<MetaSavegame>();
	}

	[Preserve]
	static void IMemoryPackFormatterRegister.RegisterFormatter()
	{
		if (!MemoryPackFormatterProvider.IsRegistered<MetaSavegame>())
		{
			MemoryPackFormatterProvider.Register(new MemoryPackableFormatter<MetaSavegame>());
		}
		if (!MemoryPackFormatterProvider.IsRegistered<MetaSavegame[]>())
		{
			MemoryPackFormatterProvider.Register(new ArrayFormatter<MetaSavegame>());
		}
	}

	[Preserve]
	static void IMemoryPackable<MetaSavegame>.Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, scoped ref MetaSavegame? value)
	{
		if (value == null)
		{
			writer.WriteNullObjectHeader();
		}
		else
		{
			writer.WriteUnmanagedWithObjectHeader<uint>(1, value.GameVersion);
		}
	}

	[Preserve]
	static void IMemoryPackable<MetaSavegame>.Deserialize(ref MemoryPackReader reader, scoped ref MetaSavegame? value)
	{
		if (!reader.TryReadObjectHeader(out var memberCount))
		{
			value = null;
			return;
		}
		uint value2;
		if (memberCount == 1)
		{
			if (value != null)
			{
				value2 = value.GameVersion;
				reader.ReadUnmanaged<uint>(out value2);
				goto IL_006b;
			}
			reader.ReadUnmanaged<uint>(out value2);
		}
		else
		{
			if (memberCount > 1)
			{
				MemoryPackSerializationException.ThrowInvalidPropertyCount(typeof(MetaSavegame), 1, memberCount);
				return;
			}
			value2 = ((value != null) ? value.GameVersion : 0u);
			if (memberCount != 0)
			{
				reader.ReadUnmanaged<uint>(out value2);
				_ = 1;
			}
			if (value != null)
			{
				goto IL_006b;
			}
		}
		value = new MetaSavegame
		{
			GameVersion = value2
		};
		return;
		IL_006b:
		value.GameVersion = value2;
	}
}
