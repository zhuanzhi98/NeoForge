#define DEBUG
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://addons/tdd_networking/components/NetworkComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class NetworkComponent : Node, IComponent, ILifecycleHandler
{
	public delegate bool AuthorityRequestCallback(byte ownerIndex);

	public delegate void AuthorityChangedCallback(byte newOwnerIndex);

	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnEnterTree = "OnEnterTree";

		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName OnDestroy = "OnDestroy";

		public new static readonly StringName _Notification = "_Notification";

		public static readonly StringName Register = "Register";

		public static readonly StringName SetSpawnId = "SetSpawnId";

		public static readonly StringName Unregister = "Unregister";

		public static readonly StringName OnBeforeSerialize = "OnBeforeSerialize";

		public static readonly StringName OnAfterApply = "OnAfterApply";

		public static readonly StringName ApplyOwnerChange = "ApplyOwnerChange";

		public static readonly StringName ApplyParentChange = "ApplyParentChange";

		public static readonly StringName RegisterOwnerIndex = "RegisterOwnerIndex";

		public static readonly StringName HasAuthority = "HasAuthority";

		public static readonly StringName HasOwner = "HasOwner";

		public static readonly StringName RegisterParentNode = "RegisterParentNode";

		public static readonly StringName UpdateParentNode = "UpdateParentNode";

		public static readonly StringName SendEvent = "SendEvent";

		public static readonly StringName EnsureRootNode = "EnsureRootNode";

		public static readonly StringName Destroy = "Destroy";

		public new static readonly StringName ToString = "ToString";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName SpawnId = "SpawnId";

		public static readonly StringName RootNode = "RootNode";

		public static readonly StringName ObjectType = "ObjectType";

		public static readonly StringName Priority = "Priority";

		public static readonly StringName CanChangeOwner = "CanChangeOwner";

		public static readonly StringName PrefabIndex = "PrefabIndex";

		public static readonly StringName PlayerMigrationMode = "PlayerMigrationMode";

		public static readonly StringName SyncParentNode = "SyncParentNode";

		public static readonly StringName _isRegistered = "_isRegistered";

		public static readonly StringName _ownershipChangeRequested = "_ownershipChangeRequested";

		public static readonly StringName _nextOwnerIndex = "_nextOwnerIndex";

		public static readonly StringName _hasOwnerIndexChangedDuringApplyFrame = "_hasOwnerIndexChangedDuringApplyFrame";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public NetworkComponentMigrationMode PlayerMigrationMode;

	[Export(PropertyHint.None, "")]
	public bool SyncParentNode = true;

	public AuthorityRequestCallback OnAuthorityRequested;

	public AuthorityChangedCallback OnAuthorityChanged;

	public NetworkEventReceived OnNetworkEventReceived;

	private bool _isRegistered;

	private bool _ownershipChangeRequested;

	private byte _nextOwnerIndex;

	private bool _hasOwnerIndexChangedDuringApplyFrame;

	private List<AuthorityChangedCallback> _authorityChangedRequests;

	private IEntity __internalEntity;

	public NetworkId NetworkId { get; private set; } = NetworkId.Invalid;

	public ulong SpawnId { get; private set; }

	public Node RootNode { get; private set; }

	public NetworkComponentType ObjectType { get; private set; }

	[ExportGroup("Settings", "")]
	[Export(PropertyHint.None, "")]
	public int Priority { get; set; }

	public NetworkVarOwnerIndex OwnerIndex { get; } = new NetworkVarOwnerIndex(0);

	public bool CanChangeOwner { get; set; } = true;

	public byte PrefabIndex { get; private set; }

	public NetworkVarString ParentNodePath { get; } = new NetworkVarString();

	public List<NetworkVarBase> Vars { get; } = new List<NetworkVarBase>(8);

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnEnterTree()
	{
		EnsureRootNode();
		if (ObjectType == NetworkComponentType.Unknown)
		{
			Network.SceneComponentManager.RegisterNetworkComponent(this);
		}
		if (IsNodeReady())
		{
			UpdateParentNode();
		}
	}

	public void OnReady()
	{
		RegisterOwnerIndex();
		if (SyncParentNode)
		{
			RegisterParentNode();
		}
	}

	public void OnDestroy()
	{
		Unregister();
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	private void Register()
	{
		if (!_isRegistered)
		{
			_isRegistered = true;
			Network.ComponentManager.RegisterNetworkComponent(this);
		}
	}

	public void SetSpawnId(ulong internalId)
	{
		SpawnId = internalId;
	}

	private void Unregister()
	{
		if (!_isRegistered)
		{
			return;
		}
		_isRegistered = false;
		if (Network.IsShuttingDown)
		{
			return;
		}
		if (HasAuthority() && Network.IsReady)
		{
			Network.EventManager.SendEvent(1, new NetworkComponentDestroyEvent(NetworkId.Id), NetworkMessageSendOption.Reliable, "NetworkConstants.NETWORK_COMPONENT_DESTROYED_EVENT_ID");
		}
		if (ObjectType == NetworkComponentType.Scene)
		{
			Network.SceneComponentManager.RegisterDestroyedComponent(NetworkId);
			Network.SceneComponentManager.UnregisterNetworkComponent(this);
		}
		Network.CacheManager.ClearCache(NetworkId);
		Network.ComponentManager.UnregisterNetworkComponent(this);
		foreach (NetworkVarBase var in Vars)
		{
			var.NetworkComponentReferenceGotDestroyed();
		}
	}

	public void OnBeforeSerialize()
	{
		if (_ownershipChangeRequested)
		{
			OwnerIndex.Value = _nextOwnerIndex;
			_nextOwnerIndex = 0;
			_ownershipChangeRequested = false;
		}
	}

	public void OnAfterApply()
	{
		ApplyOwnerChange();
	}

	private void ApplyOwnerChange()
	{
		if (!_hasOwnerIndexChangedDuringApplyFrame)
		{
			return;
		}
		_hasOwnerIndexChangedDuringApplyFrame = false;
		if (_authorityChangedRequests != null && _authorityChangedRequests.Count > 0)
		{
			foreach (AuthorityChangedCallback authorityChangedRequest in _authorityChangedRequests)
			{
				authorityChangedRequest?.Invoke(OwnerIndex.Value);
			}
			_authorityChangedRequests.Clear();
		}
		OnAuthorityChanged?.Invoke(OwnerIndex.Value);
	}

	public bool ApplyParentChange()
	{
		if (RootNode.IsValid())
		{
			Node nodeFromNetworkPath = Network.ComponentManager.GetNodeFromNetworkPath<Node>(ParentNodePath.Value);
			if (nodeFromNetworkPath.IsValid())
			{
				RootNode.Reparent(nodeFromNetworkPath);
				return true;
			}
		}
		return false;
	}

	private void RegisterOwnerIndex()
	{
		RegisterVar(OwnerIndex);
		OwnerIndex.OnValueChanged += delegate(byte newValue)
		{
			if (Network.UpdateManager.IsApplyingFrame)
			{
				_hasOwnerIndexChangedDuringApplyFrame = true;
			}
			else
			{
				if (_authorityChangedRequests != null && _authorityChangedRequests.Count > 0)
				{
					foreach (AuthorityChangedCallback authorityChangedRequest in _authorityChangedRequests)
					{
						authorityChangedRequest?.Invoke(newValue);
					}
					_authorityChangedRequests.Clear();
				}
				OnAuthorityChanged?.Invoke(newValue);
			}
		};
	}

	public void Configure(NetworkId networkId, byte ownerIndex, byte prefabIndex, NetworkComponentType objectType)
	{
		NetworkId = networkId;
		OwnerIndex.Value = ownerIndex;
		ObjectType = objectType;
		PrefabIndex = prefabIndex;
		Register();
	}

	public void ProcessChangeAuthorityMessage(ChangeAuthorityNetworkMessage message, INetworkLobbyMember sender)
	{
		bool flag = CanChangeOwner;
		if (flag && OnAuthorityRequested != null)
		{
			flag = OnAuthorityRequested(message.OwnerIndex);
		}
		if (flag)
		{
			_nextOwnerIndex = message.OwnerIndex;
			_ownershipChangeRequested = true;
		}
		if (sender != null)
		{
			ChangeAuthorityResponseNetworkMessage message2 = new ChangeAuthorityResponseNetworkMessage
			{
				NetworkId = NetworkId,
				IsApproved = flag
			};
			Network.MessageManager.SendMessageToMember(message2, NetworkMessageSendOption.Reliable, sender);
		}
	}

	public void ProcessChangeAuthorityResponseMessage(ChangeAuthorityResponseNetworkMessage message, INetworkLobbyMember sender)
	{
		if (!message.IsApproved)
		{
			_authorityChangedRequests.Clear();
		}
	}

	public void ChangeAuthorityToServerPlayer(INetworkLobbyMember server)
	{
		if (server != null)
		{
			OwnerIndex.Value = server.Index;
		}
		else
		{
			OwnerIndex.Value = 0;
		}
	}

	public bool HasAuthority()
	{
		if (!Network.IsReady || Network.IsShuttingDown || Network.LobbyManager.LocalLobbyMember == null)
		{
			return true;
		}
		return OwnerIndex.Value == Network.LobbyManager.LocalLobbyMember.Index;
	}

	public bool HasOwner()
	{
		if (!Network.IsReady)
		{
			return true;
		}
		return OwnerIndex.Value != byte.MaxValue;
	}

	public void RequestAuthority(AuthorityChangedCallback onAuthorityChanged = null)
	{
		if (!HasAuthority())
		{
			if (HasOwner())
			{
				ChangeAuthorityNetworkMessage message = new ChangeAuthorityNetworkMessage
				{
					NetworkId = NetworkId,
					OwnerIndex = Network.LobbyManager.LocalLobbyMember.Index
				};
				if (onAuthorityChanged != null)
				{
					if (_authorityChangedRequests == null)
					{
						_authorityChangedRequests = new List<AuthorityChangedCallback>();
					}
					_authorityChangedRequests.Add(onAuthorityChanged);
				}
				Network.MessageManager.SendMessageToMemberIndex(message, NetworkMessageSendOption.Reliable, OwnerIndex.Value);
			}
			else
			{
				OwnerIndex.Value = Network.LobbyManager.LocalLobbyMember.Index;
				onAuthorityChanged?.Invoke(OwnerIndex.Value);
			}
		}
		else
		{
			onAuthorityChanged?.Invoke(OwnerIndex.Value);
		}
	}

	private void RegisterParentNode()
	{
		RegisterVar(ParentNodePath);
		ParentNodePath.OnRemoteValueChanged += delegate
		{
			Network.ComponentManager.ScheduleReparenting(this);
		};
		UpdateParentNode();
	}

	private void UpdateParentNode()
	{
		if (SyncParentNode && HasAuthority())
		{
			ParentNodePath.Value = Network.ComponentManager.GetNetworkPath(RootNode.GetParent());
		}
	}

	public void RegisterVar(NetworkVarBase var, NetworkMessageSendOption sendOption = NetworkMessageSendOption.Reliable)
	{
		byte index = (byte)Vars.Count;
		var.SetNetworkComponentReference(NetworkId, index, sendOption);
		Vars.Add(var);
	}

	public NetworkVarBase GetVar(byte index)
	{
		if (index < Vars.Count)
		{
			return Vars[index];
		}
		Log.Error($"Invalid var index for network component:\n{this} (Index: {index}, Id: {NetworkId}), available indices: {Vars.Count}", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\components\\NetworkComponent.cs", 515);
		return null;
	}

	public NetworkVar<T> GetVar<T>(byte index)
	{
		if (index < Vars.Count)
		{
			return (NetworkVar<T>)Vars[index];
		}
		Log.Error($"Invalid var index for network component:\n{this} (Index: {index}, Id: {NetworkId}), available indices: {Vars.Count}", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\components\\NetworkComponent.cs", 527);
		return null;
	}

	public void SendEvent(ushort eventId, NetworkMessageSendOption sendOption = NetworkMessageSendOption.Reliable, [CallerArgumentExpression("eventId")] string eventIdName = null)
	{
		Network.EventManager.SendEvent(this, eventId, NetworkEvent.Empty, sendOption, eventIdName);
	}

	public void SendEvent<T>(ushort eventId, T networkEvent, NetworkMessageSendOption sendOption = NetworkMessageSendOption.Reliable, [CallerArgumentExpression("eventId")] string eventIdName = null) where T : INetworkEvent
	{
		Network.EventManager.SendEvent(this, eventId, networkEvent, sendOption, eventIdName);
	}

	public void InvokeEventLocallyFromNetwork(NetworkFrameEvent networkEvent)
	{
		OnNetworkEventReceived?.Invoke(networkEvent.EventId, networkEvent);
	}

	public void EnsureRootNode()
	{
		if (!RootNode.IsValid())
		{
			RootNode = Entity as Node;
		}
		UpdateParentNode();
	}

	public void Destroy()
	{
		if (RootNode.IsValid() && !RootNode.IsQueuedForDeletion())
		{
			RootNode.QueueFree();
		}
	}

	public override string ToString()
	{
		if (RootNode.IsValid())
		{
			return RootNode.Name;
		}
		return $"NetworkComponent_{NetworkId}";
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(20)
		{
			new MethodInfo(MethodName.OnEnterTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnReady, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Notification, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "what", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.Register, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SetSpawnId, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "internalId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.Unregister, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnBeforeSerialize, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnAfterApply, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ApplyOwnerChange, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ApplyParentChange, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.RegisterOwnerIndex, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.HasAuthority, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.HasOwner, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.RegisterParentNode, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.UpdateParentNode, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SendEvent, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "eventId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "sendOption", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "eventIdName", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.EnsureRootNode, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.Destroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ToString, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.OnEnterTree && args.Count == 0)
		{
			OnEnterTree();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnReady && args.Count == 0)
		{
			OnReady();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnDestroy && args.Count == 0)
		{
			OnDestroy();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._Notification && args.Count == 1)
		{
			_Notification(VariantUtils.ConvertTo<int>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.Register && args.Count == 0)
		{
			Register();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetSpawnId && args.Count == 1)
		{
			SetSpawnId(VariantUtils.ConvertTo<ulong>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.Unregister && args.Count == 0)
		{
			Unregister();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnBeforeSerialize && args.Count == 0)
		{
			OnBeforeSerialize();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnAfterApply && args.Count == 0)
		{
			OnAfterApply();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ApplyOwnerChange && args.Count == 0)
		{
			ApplyOwnerChange();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ApplyParentChange && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<bool>(ApplyParentChange());
			return true;
		}
		if (method == MethodName.RegisterOwnerIndex && args.Count == 0)
		{
			RegisterOwnerIndex();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.HasAuthority && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<bool>(HasAuthority());
			return true;
		}
		if (method == MethodName.HasOwner && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<bool>(HasOwner());
			return true;
		}
		if (method == MethodName.RegisterParentNode && args.Count == 0)
		{
			RegisterParentNode();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UpdateParentNode && args.Count == 0)
		{
			UpdateParentNode();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SendEvent && args.Count == 3)
		{
			SendEvent(VariantUtils.ConvertTo<ushort>(in args[0]), VariantUtils.ConvertTo<NetworkMessageSendOption>(in args[1]), VariantUtils.ConvertTo<string>(in args[2]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.EnsureRootNode && args.Count == 0)
		{
			EnsureRootNode();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.Destroy && args.Count == 0)
		{
			Destroy();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ToString && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<string>(ToString());
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName.OnEnterTree)
		{
			return true;
		}
		if (method == MethodName.OnReady)
		{
			return true;
		}
		if (method == MethodName.OnDestroy)
		{
			return true;
		}
		if (method == MethodName._Notification)
		{
			return true;
		}
		if (method == MethodName.Register)
		{
			return true;
		}
		if (method == MethodName.SetSpawnId)
		{
			return true;
		}
		if (method == MethodName.Unregister)
		{
			return true;
		}
		if (method == MethodName.OnBeforeSerialize)
		{
			return true;
		}
		if (method == MethodName.OnAfterApply)
		{
			return true;
		}
		if (method == MethodName.ApplyOwnerChange)
		{
			return true;
		}
		if (method == MethodName.ApplyParentChange)
		{
			return true;
		}
		if (method == MethodName.RegisterOwnerIndex)
		{
			return true;
		}
		if (method == MethodName.HasAuthority)
		{
			return true;
		}
		if (method == MethodName.HasOwner)
		{
			return true;
		}
		if (method == MethodName.RegisterParentNode)
		{
			return true;
		}
		if (method == MethodName.UpdateParentNode)
		{
			return true;
		}
		if (method == MethodName.SendEvent)
		{
			return true;
		}
		if (method == MethodName.EnsureRootNode)
		{
			return true;
		}
		if (method == MethodName.Destroy)
		{
			return true;
		}
		if (method == MethodName.ToString)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.SpawnId)
		{
			SpawnId = VariantUtils.ConvertTo<ulong>(in value);
			return true;
		}
		if (name == PropertyName.RootNode)
		{
			RootNode = VariantUtils.ConvertTo<Node>(in value);
			return true;
		}
		if (name == PropertyName.ObjectType)
		{
			ObjectType = VariantUtils.ConvertTo<NetworkComponentType>(in value);
			return true;
		}
		if (name == PropertyName.Priority)
		{
			Priority = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.CanChangeOwner)
		{
			CanChangeOwner = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.PrefabIndex)
		{
			PrefabIndex = VariantUtils.ConvertTo<byte>(in value);
			return true;
		}
		if (name == PropertyName.PlayerMigrationMode)
		{
			PlayerMigrationMode = VariantUtils.ConvertTo<NetworkComponentMigrationMode>(in value);
			return true;
		}
		if (name == PropertyName.SyncParentNode)
		{
			SyncParentNode = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._isRegistered)
		{
			_isRegistered = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._ownershipChangeRequested)
		{
			_ownershipChangeRequested = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._nextOwnerIndex)
		{
			_nextOwnerIndex = VariantUtils.ConvertTo<byte>(in value);
			return true;
		}
		if (name == PropertyName._hasOwnerIndexChangedDuringApplyFrame)
		{
			_hasOwnerIndexChangedDuringApplyFrame = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.SpawnId)
		{
			value = VariantUtils.CreateFrom<ulong>(SpawnId);
			return true;
		}
		if (name == PropertyName.RootNode)
		{
			value = VariantUtils.CreateFrom<Node>(RootNode);
			return true;
		}
		if (name == PropertyName.ObjectType)
		{
			value = VariantUtils.CreateFrom<NetworkComponentType>(ObjectType);
			return true;
		}
		if (name == PropertyName.Priority)
		{
			value = VariantUtils.CreateFrom<int>(Priority);
			return true;
		}
		if (name == PropertyName.CanChangeOwner)
		{
			value = VariantUtils.CreateFrom<bool>(CanChangeOwner);
			return true;
		}
		if (name == PropertyName.PrefabIndex)
		{
			value = VariantUtils.CreateFrom<byte>(PrefabIndex);
			return true;
		}
		if (name == PropertyName.PlayerMigrationMode)
		{
			value = VariantUtils.CreateFrom(in PlayerMigrationMode);
			return true;
		}
		if (name == PropertyName.SyncParentNode)
		{
			value = VariantUtils.CreateFrom(in SyncParentNode);
			return true;
		}
		if (name == PropertyName._isRegistered)
		{
			value = VariantUtils.CreateFrom(in _isRegistered);
			return true;
		}
		if (name == PropertyName._ownershipChangeRequested)
		{
			value = VariantUtils.CreateFrom(in _ownershipChangeRequested);
			return true;
		}
		if (name == PropertyName._nextOwnerIndex)
		{
			value = VariantUtils.CreateFrom(in _nextOwnerIndex);
			return true;
		}
		if (name == PropertyName._hasOwnerIndexChangedDuringApplyFrame)
		{
			value = VariantUtils.CreateFrom(in _hasOwnerIndexChangedDuringApplyFrame);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, PropertyName.SpawnId, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName.RootNode, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName.ObjectType, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Nil, "Settings", PropertyHint.None, "", PropertyUsageFlags.Group, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.Priority, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.PlayerMigrationMode, PropertyHint.Enum, "ChangeOwnerToServer,Destroy", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.SyncParentNode, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.CanChangeOwner, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName.PrefabIndex, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName._isRegistered, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName._ownershipChangeRequested, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName._nextOwnerIndex, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName._hasOwnerIndexChangedDuringApplyFrame, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.SpawnId, Variant.From<ulong>(SpawnId));
		info.AddProperty(PropertyName.RootNode, Variant.From<Node>(RootNode));
		info.AddProperty(PropertyName.ObjectType, Variant.From<NetworkComponentType>(ObjectType));
		info.AddProperty(PropertyName.Priority, Variant.From<int>(Priority));
		info.AddProperty(PropertyName.CanChangeOwner, Variant.From<bool>(CanChangeOwner));
		info.AddProperty(PropertyName.PrefabIndex, Variant.From<byte>(PrefabIndex));
		info.AddProperty(PropertyName.PlayerMigrationMode, Variant.From(in PlayerMigrationMode));
		info.AddProperty(PropertyName.SyncParentNode, Variant.From(in SyncParentNode));
		info.AddProperty(PropertyName._isRegistered, Variant.From(in _isRegistered));
		info.AddProperty(PropertyName._ownershipChangeRequested, Variant.From(in _ownershipChangeRequested));
		info.AddProperty(PropertyName._nextOwnerIndex, Variant.From(in _nextOwnerIndex));
		info.AddProperty(PropertyName._hasOwnerIndexChangedDuringApplyFrame, Variant.From(in _hasOwnerIndexChangedDuringApplyFrame));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.SpawnId, out var value))
		{
			SpawnId = value.As<ulong>();
		}
		if (info.TryGetProperty(PropertyName.RootNode, out var value2))
		{
			RootNode = value2.As<Node>();
		}
		if (info.TryGetProperty(PropertyName.ObjectType, out var value3))
		{
			ObjectType = value3.As<NetworkComponentType>();
		}
		if (info.TryGetProperty(PropertyName.Priority, out var value4))
		{
			Priority = value4.As<int>();
		}
		if (info.TryGetProperty(PropertyName.CanChangeOwner, out var value5))
		{
			CanChangeOwner = value5.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.PrefabIndex, out var value6))
		{
			PrefabIndex = value6.As<byte>();
		}
		if (info.TryGetProperty(PropertyName.PlayerMigrationMode, out var value7))
		{
			PlayerMigrationMode = value7.As<NetworkComponentMigrationMode>();
		}
		if (info.TryGetProperty(PropertyName.SyncParentNode, out var value8))
		{
			SyncParentNode = value8.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._isRegistered, out var value9))
		{
			_isRegistered = value9.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._ownershipChangeRequested, out var value10))
		{
			_ownershipChangeRequested = value10.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._nextOwnerIndex, out var value11))
		{
			_nextOwnerIndex = value11.As<byte>();
		}
		if (info.TryGetProperty(PropertyName._hasOwnerIndexChangedDuringApplyFrame, out var value12))
		{
			_hasOwnerIndexChangedDuringApplyFrame = value12.As<bool>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.NetworkComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public LifecycleUpdateType GetUpdateType()
	{
		return LifecycleUpdateType.None;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ProcessNotification(int what)
	{
		LifecycleHelper.ProcessNotification(this, this, what);
	}
}
