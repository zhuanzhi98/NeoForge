#define DEBUG
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Godot;

public class NetworkComponentManager
{
	public delegate Node NetworkSpawnParentCallback();

	private ulong _lastSpawnId;

	private ulong _lastUpdateId;

	private readonly List<NetworkComponent> _networkComponents = new List<NetworkComponent>(256);

	private readonly Dictionary<uint, NetworkComponent> _networkComponentsById = new Dictionary<uint, NetworkComponent>(256);

	private readonly Dictionary<uint, ulong> _blockedNetworkIds = new Dictionary<uint, ulong>(256);

	private readonly List<uint> _tempBlockList = new List<uint>(32);

	private double _passedTimeSinceLastBlockCheck;

	private readonly List<NetworkComponent> _reparentingQueue = new List<NetworkComponent>(64);

	private readonly List<NetworkSpawnData> _spawns = new List<NetworkSpawnData>(64);

	private readonly List<NetworkSpawnData> _tempSpawns = new List<NetworkSpawnData>(64);

	private bool _isSortingRequested;

	public event NetworkSpawnParentCallback OnGetNetworkSpawnParent;

	public void Prepare()
	{
		Network.EventManager.OnNetworkEventReceived += OnOnNetworkEventReceived;
	}

	public void Cleanup()
	{
		_lastSpawnId = 0uL;
		_lastUpdateId = 0uL;
		_blockedNetworkIds.Clear();
		_tempBlockList.Clear();
		_passedTimeSinceLastBlockCheck = 0.0;
		_reparentingQueue.Clear();
		_tempSpawns.Clear();
		_isSortingRequested = false;
		ClearSpawnData();
		DestroyAllNetworkComponents();
	}

	private void OnOnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 1)
		{
			NetworkId networkId = new NetworkId(eventData.GetEvent<NetworkComponentDestroyEvent>().Value);
			NetworkComponent networkComponent = GetNetworkComponent(networkId);
			if (networkComponent.IsValid())
			{
				networkComponent.Destroy();
			}
			Network.CacheManager.ClearCache(networkId);
		}
	}

	public void RegisterNetworkComponent(NetworkComponent networkComponent)
	{
		if (networkComponent.HasAuthority() && networkComponent.ObjectType == NetworkComponentType.Prefab)
		{
			_spawns.Add(new NetworkSpawnData
			{
				NetworkId = networkComponent.NetworkId,
				PrefabIndex = networkComponent.PrefabIndex,
				OwnerIndex = networkComponent.OwnerIndex.Value
			});
		}
		_lastSpawnId++;
		networkComponent.SetSpawnId(_lastSpawnId);
		_networkComponents.Add(networkComponent);
		_networkComponentsById[networkComponent.NetworkId.Id] = networkComponent;
		_isSortingRequested = true;
	}

	public void UnregisterNetworkComponent(NetworkComponent networkComponent)
	{
		_networkComponents.Remove(networkComponent);
		_networkComponentsById[networkComponent.NetworkId.Id] = null;
		if (networkComponent.ObjectType == NetworkComponentType.Prefab)
		{
			_blockedNetworkIds[networkComponent.NetworkId.Id] = Time.GetTicksMsec() + Network.Config.NetworkIdBlockTimeInMs;
			RemoveSpawnData(networkComponent.NetworkId);
		}
	}

	public NetworkId GenerateNetworkId()
	{
		if (Network.LobbyManager.LocalLobbyMember == null)
		{
			Log.Error("Cannot generate NetworkId, lobby member is null", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\components\\NetworkComponentManager.cs", 130);
			return NetworkId.Invalid;
		}
		int num = 0;
		short index = Network.LobbyManager.LocalLobbyMember.Index;
		NetworkId networkId;
		do
		{
			networkId = NetworkId.GenerateRandomNetworkId(index);
			num++;
			if (num >= 100)
			{
				Log.Error($"Failed to generate unique NetworkId after attempts:\n{100}", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\components\\NetworkComponentManager.cs", 149);
				return default(NetworkId);
			}
		}
		while (!IsNetworkIdAvailable(networkId));
		return networkId;
	}

	private bool IsNetworkIdAvailable(NetworkId networkId)
	{
		if (GetNetworkComponent(networkId).IsValid())
		{
			return false;
		}
		if (_blockedNetworkIds.TryGetValue(networkId.Id, out var value))
		{
			if (Time.GetTicksMsec() < value)
			{
				return false;
			}
			_blockedNetworkIds.Remove(networkId.Id);
		}
		return true;
	}

	public void CheckBlockedNetworkIds(double delta)
	{
		_passedTimeSinceLastBlockCheck += delta;
		if (_passedTimeSinceLastBlockCheck < Network.Config.NetworkIdBlockCheckInterval)
		{
			return;
		}
		_passedTimeSinceLastBlockCheck = 0.0;
		if (_blockedNetworkIds.Count == 0)
		{
			return;
		}
		ulong ticksMsec = Time.GetTicksMsec();
		foreach (KeyValuePair<uint, ulong> blockedNetworkId in _blockedNetworkIds)
		{
			if (ticksMsec >= blockedNetworkId.Value)
			{
				_tempBlockList.Add(blockedNetworkId.Key);
			}
		}
		foreach (uint tempBlock in _tempBlockList)
		{
			_blockedNetworkIds.Remove(tempBlock);
		}
		_tempBlockList.Clear();
	}

	public Dictionary<uint, ulong> GetBlockedNetworkIds()
	{
		return _blockedNetworkIds;
	}

	public NetworkSpawnResult SpawnNetworkPrefab(PackedScene prefab, Node parent = null)
	{
		NetworkId networkId = GenerateNetworkId();
		if (!networkId.IsValid())
		{
			return NetworkSpawnResult.Invalid;
		}
		byte index = Network.LobbyManager.LocalLobbyMember.Index;
		int prefabIndex = Network.PrefabManager.GetPrefabIndex(prefab);
		return InternalSpawnNetworkPrefab(prefabIndex, networkId, index, parent);
	}

	public NetworkSpawnResult InternalSpawnNetworkPrefab(int prefabIndex, NetworkId networkId, byte ownerIndex, Node parent = null)
	{
		if (prefabIndex < 0 || prefabIndex >= 255)
		{
			Log.Error($"Invalid prefab index:\n{prefabIndex}", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\components\\NetworkComponentManager.cs", 250);
			return NetworkSpawnResult.Invalid;
		}
		if (GetNetworkComponent(networkId).IsValid())
		{
			return NetworkSpawnResult.Invalid;
		}
		NetworkPrefabInstantiateResult instantiateResult = Network.PrefabManager.InstantiateNetworkPrefab((byte)prefabIndex);
		return ConfigureNetworkPrefabAndAddToTree(prefabIndex, networkId, ownerIndex, instantiateResult, parent);
	}

	public NetworkSpawnResult ConfigureNetworkPrefabAndAddToTree(int prefabIndex, NetworkId networkId, byte ownerIndex, NetworkPrefabInstantiateResult instantiateResult, Node parent = null)
	{
		if (instantiateResult.SpawnedNode.IsValid())
		{
			NetworkComponent networkComponent = null;
			if (instantiateResult.NetworkComponentChildIndex >= 0)
			{
				networkComponent = instantiateResult.SpawnedNode.GetChild<NetworkComponent>(instantiateResult.NetworkComponentChildIndex);
			}
			if (!networkComponent.IsValid())
			{
				networkComponent = instantiateResult.SpawnedNode.FindChildRecursive<NetworkComponent>();
			}
			networkComponent.Configure(networkId, ownerIndex, (byte)prefabIndex, NetworkComponentType.Prefab);
			networkComponent.EnsureRootNode();
			networkComponent.RootNode.Name = new StringName(instantiateResult.PrefabName + "_" + networkId.Id);
			Node node = parent;
			if (!node.IsValid() && this.OnGetNetworkSpawnParent != null)
			{
				node = this.OnGetNetworkSpawnParent();
			}
			if (!node.IsValid())
			{
				node = Network.Instance.GameRoot;
				if (!node.IsValid())
				{
					Log.Error($"Spawn failed, no valid parent found for network prefab:\n{prefabIndex}", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\components\\NetworkComponentManager.cs", 317);
					if (networkComponent.IsValid())
					{
						networkComponent.Destroy();
					}
					return NetworkSpawnResult.Invalid;
				}
			}
			node.AddChild(instantiateResult.SpawnedNode, forceReadableName: false, Node.InternalMode.Disabled);
			return new NetworkSpawnResult(instantiateResult.SpawnedNode, networkComponent);
		}
		Log.Error($"Prefab with id not found:\n{prefabIndex}", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\components\\NetworkComponentManager.cs", 334);
		return NetworkSpawnResult.Invalid;
	}

	public NetworkComponent GetNetworkComponent(NetworkId networkId)
	{
		if (!networkId.IsValid())
		{
			return null;
		}
		return _networkComponentsById.GetValueOrDefault(networkId.Id);
	}

	public bool GetNetworkComponent(NetworkId networkId, out NetworkComponent networkComponent)
	{
		networkComponent = null;
		if (!networkId.IsValid())
		{
			return false;
		}
		if (_networkComponentsById.TryGetValue(networkId.Id, out networkComponent))
		{
			return true;
		}
		return false;
	}

	public List<NetworkComponent> GetNetworkComponents()
	{
		return _networkComponents;
	}

	public int GetNetworkComponentsWithoutOwner(List<NetworkComponent> networkObjects)
	{
		return GetNetworkComponentsForMember(byte.MaxValue, networkObjects);
	}

	public int GetNetworkComponentsForMember(byte memberIndex, List<NetworkComponent> networkObjects)
	{
		int num = 0;
		foreach (NetworkComponent networkComponent in _networkComponents)
		{
			if ((byte)networkComponent.OwnerIndex == memberIndex)
			{
				networkObjects.Add(networkComponent);
				num++;
			}
		}
		return num;
	}

	public void DestroyAllNetworkComponents()
	{
		for (int num = _networkComponents.Count - 1; num >= 0; num--)
		{
			NetworkComponent networkComponent = _networkComponents[num];
			if (networkComponent.IsValid() && networkComponent.RootNode.IsValid())
			{
				if (networkComponent.ObjectType == NetworkComponentType.Scene)
				{
					networkComponent.ChangeAuthorityToServerPlayer(null);
				}
				else
				{
					networkComponent.RootNode.Free();
				}
			}
		}
		_networkComponents.Clear();
		_networkComponentsById.Clear();
	}

	public void SortNetworkComponents()
	{
		if (_isSortingRequested)
		{
			_isSortingRequested = false;
			_networkComponents.Sort(NetworkConstants.NetworkComponentPriorityDescComparer);
		}
	}

	public void MigrateNetworkComponentsOfMember(INetworkLobbyMember member)
	{
		for (int num = _networkComponents.Count - 1; num >= 0; num--)
		{
			NetworkComponent networkComponent = _networkComponents[num];
			if (networkComponent.IsValid() && (byte)networkComponent.OwnerIndex == member.Index)
			{
				if (networkComponent.PlayerMigrationMode == NetworkComponentMigrationMode.Destroy)
				{
					networkComponent.Destroy();
				}
				else
				{
					networkComponent.ChangeAuthorityToServerPlayer(Network.LobbyManager.LobbyOwner);
				}
			}
		}
	}

	public NetworkVarBase GetNetworkVar(NetworkId networkId, byte index)
	{
		NetworkComponent networkComponent = GetNetworkComponent(networkId);
		if (networkComponent.IsValid())
		{
			return networkComponent.GetVar(index);
		}
		return null;
	}

	public NetworkVar<T> GetNetworkVar<T>(NetworkId networkId, byte index)
	{
		NetworkComponent networkComponent = GetNetworkComponent(networkId);
		if (networkComponent.IsValid())
		{
			return networkComponent.GetVar<T>(index);
		}
		return null;
	}

	public void UpdateNetworkVarUpdateId(NetworkVarBase networkVar)
	{
		_lastUpdateId++;
		networkVar.SetLastUpdateId(_lastUpdateId);
	}

	public void ProcessChangeAuthorityMessage(ChangeAuthorityNetworkMessage message, INetworkLobbyMember sender)
	{
		NetworkComponent networkComponent = GetNetworkComponent(message.NetworkId);
		if (networkComponent.IsValid())
		{
			networkComponent.ProcessChangeAuthorityMessage(message, sender);
		}
	}

	public void ProcessChangeAuthorityResponseMessage(ChangeAuthorityResponseNetworkMessage message, INetworkLobbyMember sender)
	{
		NetworkComponent networkComponent = GetNetworkComponent(message.NetworkId);
		if (networkComponent.IsValid())
		{
			networkComponent.ProcessChangeAuthorityResponseMessage(message, sender);
		}
	}

	public List<NetworkSpawnData> GetSpawnData()
	{
		return _spawns;
	}

	public List<NetworkSpawnData> GetFullSpawnData()
	{
		_tempSpawns.Clear();
		foreach (NetworkComponent networkComponent in _networkComponents)
		{
			if (networkComponent.IsValid() && networkComponent.ObjectType == NetworkComponentType.Prefab)
			{
				_tempSpawns.Add(new NetworkSpawnData
				{
					NetworkId = networkComponent.NetworkId,
					PrefabIndex = networkComponent.PrefabIndex,
					OwnerIndex = networkComponent.OwnerIndex.Value
				});
			}
		}
		return _tempSpawns;
	}

	private void RemoveSpawnData(NetworkId networkId)
	{
		for (int num = _spawns.Count - 1; num >= 0; num--)
		{
			if (_spawns[num].NetworkId == networkId)
			{
				_spawns.RemoveAt(num);
			}
		}
	}

	public void ClearSpawnData()
	{
		_spawns.Clear();
	}

	public void ScheduleReparenting(NetworkComponent networkComponent)
	{
		if (!_reparentingQueue.Contains(networkComponent))
		{
			_reparentingQueue.Add(networkComponent);
		}
	}

	public void UpdateReparentingQueue()
	{
		int count = _reparentingQueue.Count;
		if (count == 0)
		{
			return;
		}
		for (int num = count - 1; num >= 0; num--)
		{
			NetworkComponent networkComponent = _reparentingQueue[num];
			if (!networkComponent.IsValid() || networkComponent.ApplyParentChange())
			{
				_reparentingQueue.RemoveAt(num);
			}
		}
	}

	public ReadOnlyCollection<NetworkComponent> GetReparentingQueue()
	{
		return _reparentingQueue.AsReadOnly();
	}

	public string GetNetworkPath(Node node)
	{
		if (!node.IsValid())
		{
			return null;
		}
		return Network.Instance.GameRoot.GetPathTo(node);
	}

	public string GetNetworkPath(Node node, NetworkId referenceNetworkId)
	{
		if (!node.IsValid())
		{
			return null;
		}
		Node referenceNode = GetReferenceNode(referenceNetworkId);
		return referenceNode.IsValid() ? referenceNode.GetPathTo(node) : null;
	}

	public string GetNetworkPath(Node node, NetworkComponent referenceNetworkComponent)
	{
		if (!node.IsValid())
		{
			return null;
		}
		Node referenceNode = GetReferenceNode(referenceNetworkComponent);
		return referenceNode.IsValid() ? referenceNode.GetPathTo(node) : null;
	}

	public T GetNodeFromNetworkPath<T>(string path) where T : Node
	{
		if (path.IsNullOrEmpty())
		{
			return null;
		}
		return Network.Instance.GameRoot.GetNodeOrNull<T>(path);
	}

	public T GetNodeFromNetworkPath<T>(string path, NetworkId referenceNetworkId) where T : Node
	{
		if (path.IsNullOrEmpty())
		{
			return null;
		}
		Node referenceNode = GetReferenceNode(referenceNetworkId);
		if (!referenceNode.IsValid())
		{
			return null;
		}
		return referenceNode.GetNodeOrNull<T>(path);
	}

	public T GetNodeFromNetworkPath<T>(string path, NetworkComponent referenceNetworkComponent) where T : Node
	{
		if (path.IsNullOrEmpty())
		{
			return null;
		}
		Node referenceNode = GetReferenceNode(referenceNetworkComponent);
		if (!referenceNode.IsValid())
		{
			return null;
		}
		return referenceNode.GetNodeOrNull<T>(path);
	}

	private Node GetReferenceNode(NetworkId referenceNetworkId)
	{
		if (!referenceNetworkId.IsValid())
		{
			return null;
		}
		return GetReferenceNode(Network.ComponentManager.GetNetworkComponent(referenceNetworkId));
	}

	private Node GetReferenceNode(NetworkComponent networkComponent)
	{
		if (networkComponent.IsValid())
		{
			return networkComponent.RootNode;
		}
		return null;
	}
}
