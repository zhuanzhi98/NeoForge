using Godot;

public class NetworkVarQuaternionCompressed : NetworkVar<Quaternion>
{
	public NetworkVarQuaternionCompressed(Quaternion value = default(Quaternion))
		: base(value)
	{
	}

	public override NetworkVarType GetVarType()
	{
		return NetworkVarType.QuaternionCompressed;
	}

	public override void Serialize(ByteBufferWriter writer)
	{
		uint value = NetworkCompression.CompressQuaternion(base.Value);
		writer.Write(value);
	}

	public override void Deserialize(ByteBufferReader reader)
	{
		uint compressed = reader.ReadUInt32();
		_stagedValue = NetworkCompression.DecompressQuaternion(compressed);
	}
}
