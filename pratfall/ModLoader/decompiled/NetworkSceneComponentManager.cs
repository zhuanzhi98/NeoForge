using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Godot;

public class NetworkSceneComponentManager
{
	private NetworkComponent[] _componentIndexes = new NetworkComponent[1024];

	private readonly List<NetworkComponent> _networkComponents = new List<NetworkComponent>(256);

	private readonly List<NetworkId> _destroyedComponentIds = new List<NetworkId>(32);

	public static bool IsChangingScenes { get; private set; }

	public void Cleanup()
	{
		IsChangingScenes = false;
		for (int i = 0; i < _componentIndexes.Length; i++)
		{
			_componentIndexes[i] = null;
		}
		_networkComponents.Clear();
		_destroyedComponentIds.Clear();
	}

	public void RegisterNetworkComponent(NetworkComponent networkComponent)
	{
		if (!_networkComponents.Contains(networkComponent) && networkComponent.NetworkId == NetworkId.Invalid)
		{
			INetworkLobbyMember lobbyOwner = Network.LobbyManager.LobbyOwner;
			NetworkId networkId = GenerateNetworkId(networkComponent);
			Network.ComponentManager.GetNetworkComponent(networkId.Id);
			networkComponent.Configure(networkId, lobbyOwner?.Index ?? byte.MaxValue, byte.MaxValue, NetworkComponentType.Scene);
			networkComponent.ChangeAuthorityToServerPlayer(Network.LobbyManager.LobbyOwner);
			networkComponent.EnsureRootNode();
			networkComponent.RootNode.Name = new StringName($"{networkComponent.RootNode.Name}_{networkId.Id.ToString()}");
			_networkComponents.Add(networkComponent);
		}
	}

	public void UnregisterNetworkComponent(NetworkComponent networkComponent)
	{
		int num = _networkComponents.IndexOf(networkComponent);
		if (num >= 0)
		{
			if (!Network.Config.UseHashForSceneNetworkId)
			{
				ushort num2 = (ushort)((uint)networkComponent.NetworkId & 0xFFFF);
				_componentIndexes[num2] = null;
			}
			_networkComponents.RemoveAt(num);
			_destroyedComponentIds.Remove(networkComponent.NetworkId);
		}
	}

	public ReadOnlyCollection<NetworkComponent> GetNetworkComponents()
	{
		return _networkComponents.AsReadOnly();
	}

	public void BeginSceneChange()
	{
		IsChangingScenes = true;
	}

	public void EndSceneChange()
	{
		IsChangingScenes = false;
	}

	public void RegisterDestroyedComponent(NetworkId networkId)
	{
		if (Network.IsReady && !_destroyedComponentIds.Contains(networkId))
		{
			_destroyedComponentIds.Add(networkId);
		}
	}

	public void SendDestroyedComponentIdsEvents()
	{
		foreach (NetworkId destroyedComponentId in _destroyedComponentIds)
		{
			Network.EventManager.SendEvent(destroyedComponentId, 1, NetworkEvent.Empty, NetworkMessageSendOption.Reliable, "NetworkConstants.NETWORK_COMPONENT_DESTROYED_EVENT_ID");
		}
	}

	public List<NetworkId> GetDestroyedComponentIds()
	{
		return _destroyedComponentIds;
	}

	private NetworkId GenerateNetworkId(NetworkComponent networkComponent)
	{
		if (Network.Config.UseHashForSceneNetworkId)
		{
			return NetworkId.CreateSceneNetworkId(NetworkHelper.GetDeterministicSceneStableValue(networkComponent.RootNode));
		}
		ushort networkComponentIndex = GetNetworkComponentIndex(networkComponent);
		return new NetworkId((uint)(0x3E80000 | networkComponentIndex));
	}

	private ushort GetNetworkComponentIndex(NetworkComponent networkComponent)
	{
		for (int i = 0; i < _componentIndexes.Length; i++)
		{
			if (_componentIndexes[i] == null)
			{
				_componentIndexes[i] = networkComponent;
				return (ushort)i;
			}
		}
		Array.Resize(ref _componentIndexes, _componentIndexes.Length * 2);
		return GetNetworkComponentIndex(networkComponent);
	}

	public void GetUsedNetworkComponentIndexes(List<(ushort, NetworkComponent)> indexes)
	{
		indexes.Clear();
		for (int i = 0; i < _componentIndexes.Length; i++)
		{
			if (_componentIndexes[i] != null)
			{
				indexes.Add(((ushort)i, _componentIndexes[i]));
			}
		}
	}
}
