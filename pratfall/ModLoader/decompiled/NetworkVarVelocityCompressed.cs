using Godot;

public class NetworkVarVelocityCompressed(Vector3 value = default(Vector3)) : NetworkVar<Vector3>(value)
{
	public float MaxSpeed { get; set; } = 100f;

	public override NetworkVarType GetVarType()
	{
		return NetworkVarType.VelocityCompressed;
	}

	public override void Serialize(ByteBufferWriter writer)
	{
		ulong value = NetworkCompression.CompressVelocity(base.Value, MaxSpeed);
		writer.Write(value);
	}

	public override void Deserialize(ByteBufferReader reader)
	{
		ulong compressed = reader.ReadUInt64();
		_stagedValue = NetworkCompression.DecompressVelocity(compressed, MaxSpeed);
	}
}
