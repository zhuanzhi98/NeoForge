using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[ScriptPath("res://addons/tdd_networking/Network.cs")]
public class Network : Node, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnEnterTree = "OnEnterTree";

		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName Shutdown = "Shutdown";

		public new static readonly StringName _Notification = "_Notification";

		public static readonly StringName OnUpdate = "OnUpdate";

		public static readonly StringName OnPhysicsUpdate = "OnPhysicsUpdate";

		public static readonly StringName SetAcceptNewConnections = "SetAcceptNewConnections";

		public static readonly StringName InvokeDeferred = "InvokeDeferred";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName GameRoot = "GameRoot";

		public static readonly StringName _methodName = "_methodName";
	}

	public new class SignalName : Node.SignalName
	{
	}

	public static Network Instance;

	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public Node GameRoot;

	private readonly StringName _methodName = new StringName("InvokeDeferred");

	public static bool IsReady
	{
		get
		{
			if (LobbyManager != null)
			{
				return LobbyManager.IsInLobby;
			}
			return false;
		}
	}

	public static int DebugLevel { get; set; } = -1;

	public static bool AcceptNewConnections { get; private set; } = true;

	public static bool IsShuttingDown { get; private set; }

	public static NetworkConfig Config { get; private set; }

	public static NetworkSignalBus SignalBus { get; } = new NetworkSignalBus();

	public static NetworkConnectionHandshakeHandler HandshakeHandler { get; } = new NetworkConnectionHandshakeHandler();

	public static NetworkUpdateManager UpdateManager { get; } = new NetworkUpdateManager();

	public static NetworkComponentManager ComponentManager { get; } = new NetworkComponentManager();

	public static NetworkPrefabManager PrefabManager { get; } = new NetworkPrefabManager();

	public static NetworkCacheManager CacheManager { get; } = new NetworkCacheManager();

	public static NetworkSceneComponentManager SceneComponentManager { get; } = new NetworkSceneComponentManager();

	public static NetworkEventManager EventManager { get; } = new NetworkEventManager();

	public static NetworkMessageManager MessageManager { get; } = new NetworkMessageManager();

	public static NetworkStatsManager StatsManager { get; } = new NetworkStatsManager();

	public static NetworkVoiceManager VoiceManager { get; } = new NetworkVoiceManager();

	public static NetworkConnectionManagerBase ConnectionManager { get; private set; }

	public static NetworkLobbyManagerBase LobbyManager { get; private set; }

	public void OnEnterTree()
	{
		Instance = this;
	}

	public void OnReady()
	{
		base.ProcessPriority = int.MinValue;
		base.ProcessPhysicsPriority = int.MaxValue;
		ComponentManager.Prepare();
		VoiceManager.Prepare();
	}

	public void Shutdown(NetworkShutdownReason reason)
	{
		if (!IsShuttingDown)
		{
			IsShuttingDown = true;
			AcceptNewConnections = true;
			HandshakeHandler.Cleanup();
			ComponentManager.Cleanup();
			CacheManager.Cleanup();
			SceneComponentManager.Cleanup();
			UpdateManager.Cleanup();
			EventManager.Cleanup();
			StatsManager.Cleanup();
			VoiceManager.Cleanup();
			ConnectionManager?.Cleanup();
			LobbyManager?.Cleanup();
			IsShuttingDown = false;
			SignalBus.Publish(NetworkSignal.Create(NetworkSignalType.ShutdownComplete, reason));
		}
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	public static void SetupConfig(NetworkConfig config)
	{
		Config = config;
		if (int.TryParse(SystemArguments.GetArgFor("--network-debug-level"), out var result))
		{
			DebugLevel = result;
		}
	}

	public static void SetupPlatform(NetworkConnectionManagerBase connectionManager, NetworkLobbyManagerBase lobbyManager)
	{
		ConnectionManager = connectionManager;
		LobbyManager = lobbyManager;
	}

	public void OnUpdate(double delta)
	{
		ConnectionManager?.Poll();
		LobbyManager?.Update();
	}

	public void OnPhysicsUpdate(double delta)
	{
		ComponentManager.CheckBlockedNetworkIds(delta);
		if (IsReady)
		{
			VoiceManager?.Update(delta);
			UpdateManager.NetworkUpdate(delta);
			ConnectionManager?.Flush();
		}
	}

	public static void SetAcceptNewConnections(bool accept)
	{
		if (AcceptNewConnections != accept)
		{
			AcceptNewConnections = accept;
			LobbyManager?.OnSetAcceptNewConnections(accept);
		}
	}

	public void Schedule(Action action)
	{
		CallDeferred(_methodName, Callable.From(action));
	}

	private void InvokeDeferred(Callable action)
	{
		action.Call();
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(8)
		{
			new MethodInfo(MethodName.OnEnterTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnReady, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.Shutdown, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "reason", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName._Notification, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "what", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.OnUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.OnPhysicsUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SetAcceptNewConnections, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "accept", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.InvokeDeferred, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Callable, "action", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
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
		if (method == MethodName.Shutdown && args.Count == 1)
		{
			Shutdown(VariantUtils.ConvertTo<NetworkShutdownReason>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._Notification && args.Count == 1)
		{
			_Notification(VariantUtils.ConvertTo<int>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnUpdate && args.Count == 1)
		{
			OnUpdate(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnPhysicsUpdate && args.Count == 1)
		{
			OnPhysicsUpdate(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetAcceptNewConnections && args.Count == 1)
		{
			SetAcceptNewConnections(VariantUtils.ConvertTo<bool>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.InvokeDeferred && args.Count == 1)
		{
			InvokeDeferred(VariantUtils.ConvertTo<Callable>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool InvokeGodotClassStaticMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.SetAcceptNewConnections && args.Count == 1)
		{
			SetAcceptNewConnections(VariantUtils.ConvertTo<bool>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		ret = default(godot_variant);
		return false;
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
		if (method == MethodName.Shutdown)
		{
			return true;
		}
		if (method == MethodName._Notification)
		{
			return true;
		}
		if (method == MethodName.OnUpdate)
		{
			return true;
		}
		if (method == MethodName.OnPhysicsUpdate)
		{
			return true;
		}
		if (method == MethodName.SetAcceptNewConnections)
		{
			return true;
		}
		if (method == MethodName.InvokeDeferred)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.GameRoot)
		{
			GameRoot = VariantUtils.ConvertTo<Node>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.GameRoot)
		{
			value = VariantUtils.CreateFrom(in GameRoot);
			return true;
		}
		if (name == PropertyName._methodName)
		{
			value = VariantUtils.CreateFrom(in _methodName);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Nil, "Mappings", PropertyHint.None, "", PropertyUsageFlags.Group, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.GameRoot, PropertyHint.NodeType, "Node", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.StringName, PropertyName._methodName, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.GameRoot, Variant.From(in GameRoot));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.GameRoot, out var value))
		{
			GameRoot = value.As<Node>();
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public LifecycleUpdateType GetUpdateType()
	{
		return LifecycleUpdateType.All;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ProcessNotification(int what)
	{
		LifecycleHelper.ProcessNotification(this, this, what);
	}
}
