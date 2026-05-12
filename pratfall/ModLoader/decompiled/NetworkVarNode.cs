using System;
using Godot;

public class NetworkVarNode : NetworkVar<Node>
{
	public NetworkComponent ReferenceNetworkComponent { get; set; }

	public NetworkVarNode(Node value = null)
		: base(value)
	{
	}

	public override NetworkVarType GetVarType()
	{
		return NetworkVarType.Node;
	}

	public override void Serialize(ByteBufferWriter writer)
	{
		NetworkId networkId = ReferenceNetworkComponent?.NetworkId ?? NetworkId.Invalid;
		writer.Write(networkId);
		writer.Write(Network.ComponentManager.GetNetworkPath(_value, networkId));
	}

	public override void Deserialize(ByteBufferReader reader)
	{
		NetworkId networkId = reader.ReadNetworkId();
		if (!ReferenceNetworkComponent.IsValid() || ReferenceNetworkComponent.NetworkId != networkId)
		{
			ReferenceNetworkComponent = Network.ComponentManager.GetNetworkComponent(networkId);
		}
		_stagedValue = Network.ComponentManager.GetNodeFromNetworkPath<Node>(reader.ReadString(), ReferenceNetworkComponent);
	}
}
public class NetworkVarNode<T> : NetworkVarNode where T : Node
{
	public new event Action<T> OnValueChanged;

	public new event Action<T> OnRemoteValueChanged;

	public NetworkVarNode(T value = null)
		: base(value)
	{
	}

	protected override void TriggerOnValueChanged(Node value)
	{
		if (base.IsAlive)
		{
			T obj = _value as T;
			this.OnValueChanged?.Invoke(obj);
		}
	}

	protected override void TriggerAllOnValueChangedActions(Node value)
	{
		if (base.IsAlive)
		{
			T obj = _value as T;
			this.OnValueChanged?.Invoke(obj);
			this.OnRemoteValueChanged?.Invoke(obj);
		}
	}
}
