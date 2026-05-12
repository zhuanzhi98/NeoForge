using System;
using System.Text.Json.Serialization;

public struct NetworkId(uint id = 0u)
{
	public static readonly NetworkId Invalid = new NetworkId(0u);

	public const uint SceneObjectMask = 2147483648u;

	public const uint SceneObjectValueMask = 2147483647u;

	public uint Id = id;

	[JsonIgnore]
	public NetworkComponent NetworkComponent
	{
		get
		{
			return Network.ComponentManager.GetNetworkComponent(Id);
		}
		set
		{
			Id = value?.NetworkId ?? Invalid;
		}
	}

	public static NetworkId GenerateRandomNetworkId(short playerId)
	{
		if (playerId <= 0 || playerId == 255)
		{
			return Invalid;
		}
		uint num = (uint)((ushort)playerId << 16);
		if ((num & 0x80000000u) != 0)
		{
			return Invalid;
		}
		uint num2 = (uint)Random.Shared.Next(1, 65536);
		return new NetworkId(num | num2);
	}

	public static NetworkId CreateSceneNetworkId(uint stableValue)
	{
		uint num = stableValue & 0x7FFFFFFF;
		if (num == 0)
		{
			num = 1u;
		}
		return new NetworkId(0x80000000u | num);
	}

	public static bool IsSceneNetworkId(uint id)
	{
		return (id & 0x80000000u) != 0;
	}

	public bool IsValid()
	{
		return Id != Invalid.Id;
	}

	public static bool operator ==(NetworkId left, NetworkId right)
	{
		return left.Id == right.Id;
	}

	public static bool operator !=(NetworkId left, NetworkId right)
	{
		return !(left == right);
	}

	public override bool Equals(object obj)
	{
		if (obj is NetworkId networkId)
		{
			return this == networkId;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return Id.GetHashCode();
	}

	public override string ToString()
	{
		return Id.ToString();
	}

	public static implicit operator NetworkId(uint value)
	{
		return new NetworkId(value);
	}

	public static implicit operator uint(NetworkId networkId)
	{
		return networkId.Id;
	}
}
