public class NetworkVarHalf3 : NetworkVar<Half3>
{
	public NetworkVarHalf3(Half3 value = default(Half3))
		: base(value)
	{
	}

	public override NetworkVarType GetVarType()
	{
		return NetworkVarType.Half3;
	}

	public override void Serialize(ByteBufferWriter writer)
	{
		writer.Write(base.Value);
	}

	public override void Deserialize(ByteBufferReader reader)
	{
		_stagedValue = reader.ReadHalf3();
	}
}
