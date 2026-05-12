public class NetworkVarHalf2 : NetworkVar<Half2>
{
	public NetworkVarHalf2(Half2 value = default(Half2))
		: base(value)
	{
	}

	public override NetworkVarType GetVarType()
	{
		return NetworkVarType.Half2;
	}

	public override void Serialize(ByteBufferWriter writer)
	{
		writer.Write(base.Value);
	}

	public override void Deserialize(ByteBufferReader reader)
	{
		_stagedValue = reader.ReadHalf2();
	}
}
