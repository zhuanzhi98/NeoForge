using System;
using System.Linq;

public class NetworkVarByteArray : NetworkVar<byte[]>
{
	public NetworkVarByteArray(byte[] value = null)
		: base(value)
	{
	}

	public override NetworkVarType GetVarType()
	{
		return NetworkVarType.ByteArray;
	}

	public override void Serialize(ByteBufferWriter writer)
	{
		writer.WriteBytesAndSize(new ReadOnlySpan<byte>(base.Value));
	}

	public override void Deserialize(ByteBufferReader reader)
	{
		ReadOnlyMemory<byte> readOnlyMemory = reader.ReadBytesAndSize();
		if (_stagedValue == null || _stagedValue.Length != readOnlyMemory.Length)
		{
			_stagedValue = new byte[readOnlyMemory.Length];
		}
		readOnlyMemory.CopyTo(_stagedValue);
	}

	protected override bool SetValueIfChanged(byte[] value)
	{
		if (_value == value)
		{
			return false;
		}
		if (value != null && _value != null && Enumerable.SequenceEqual(_value, value))
		{
			return false;
		}
		base.HasUnappliedValueChange = true;
		_value = value;
		return true;
	}
}
