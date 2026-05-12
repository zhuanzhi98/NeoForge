using System;

public class NetworkVarHalf : NetworkVar<Half>
{
	public NetworkVarHalf(Half value = default(Half))
		: base(value)
	{
	}

	public override NetworkVarType GetVarType()
	{
		return NetworkVarType.Half;
	}

	public override void Serialize(ByteBufferWriter writer)
	{
		writer.Write(base.Value);
	}

	public override void Deserialize(ByteBufferReader reader)
	{
		_stagedValue = reader.ReadHalf();
	}
}
