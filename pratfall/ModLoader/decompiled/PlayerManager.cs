using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[ScriptPath("res://scripts/player/PlayerManager.cs")]
public class PlayerManager : Node
{
	public new class MethodName : Node.MethodName
	{
		public new static readonly StringName _EnterTree = "_EnterTree";

		public new static readonly StringName _ExitTree = "_ExitTree";

		public static readonly StringName RegisterPlayer = "RegisterPlayer";

		public static readonly StringName UnregisterPlayer = "UnregisterPlayer";

		public static readonly StringName GetLocalPlayer = "GetLocalPlayer";

		public static readonly StringName GetPlayer = "GetPlayer";

		public static readonly StringName UpdateRichPresence = "UpdateRichPresence";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName _localPlayer = "_localPlayer";
	}

	public new class SignalName : Node.SignalName
	{
	}

	public static PlayerManager Instance;

	public static Action<Player> OnPlayerJoined;

	public static Action<Player> OnPlayerLeft;

	private Player _localPlayer;

	private readonly List<Player> _players = new List<Player>();

	public override void _EnterTree()
	{
		base._EnterTree();
		Instance = this;
		if (Network.LobbyManager.IsSupportingMultiplayer())
		{
			Network.VoiceManager.Enable();
		}
		NetworkLobbyManagerBase lobbyManager = Network.LobbyManager;
		lobbyManager.OnMemberJoined = (Action<INetworkLobbyMember>)Delegate.Combine(lobbyManager.OnMemberJoined, new Action<INetworkLobbyMember>(OnMemberJoined));
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		if (Network.LobbyManager.IsSupportingMultiplayer())
		{
			Network.VoiceManager.Disable();
		}
		NetworkLobbyManagerBase lobbyManager = Network.LobbyManager;
		lobbyManager.OnMemberJoined = (Action<INetworkLobbyMember>)Delegate.Remove(lobbyManager.OnMemberJoined, new Action<INetworkLobbyMember>(OnMemberJoined));
	}

	private void OnMemberJoined(INetworkLobbyMember member)
	{
		if (member != null && member.IsLocal && _localPlayer.IsValid())
		{
			_localPlayer.QueueFree();
		}
	}

	public void RegisterPlayer(Player player)
	{
		_players.Add(player);
		OnPlayerJoined?.Invoke(player);
		UpdateRichPresence();
	}

	public void UnregisterPlayer(Player player)
	{
		_players.Remove(player);
		OnPlayerLeft?.Invoke(player);
		UpdateRichPresence();
	}

	public List<Player> GetAllPlayer()
	{
		return _players;
	}

	public Player GetLocalPlayer()
	{
		return _localPlayer;
	}

	public Player GetPlayer(byte playerId)
	{
		foreach (Player player in _players)
		{
			if (player.GetPlayerId() == playerId)
			{
				return player;
			}
		}
		return null;
	}

	private void UpdateRichPresence()
	{
		Game.Platform.SetRichPresence("steam_player_group_size", (_players.Count <= 1) ? null : _players.Count.ToString());
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(7)
		{
			new MethodInfo(MethodName._EnterTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._ExitTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.RegisterPlayer, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "player", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("RigidBody3D"), exported: false)
			}, null),
			new MethodInfo(MethodName.UnregisterPlayer, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "player", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("RigidBody3D"), exported: false)
			}, null),
			new MethodInfo(MethodName.GetLocalPlayer, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("RigidBody3D"), exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetPlayer, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("RigidBody3D"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "playerId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.UpdateRichPresence, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName._EnterTree && args.Count == 0)
		{
			_EnterTree();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._ExitTree && args.Count == 0)
		{
			_ExitTree();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.RegisterPlayer && args.Count == 1)
		{
			RegisterPlayer(VariantUtils.ConvertTo<Player>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UnregisterPlayer && args.Count == 1)
		{
			UnregisterPlayer(VariantUtils.ConvertTo<Player>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GetLocalPlayer && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<Player>(GetLocalPlayer());
			return true;
		}
		if (method == MethodName.GetPlayer && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<Player>(GetPlayer(VariantUtils.ConvertTo<byte>(in args[0])));
			return true;
		}
		if (method == MethodName.UpdateRichPresence && args.Count == 0)
		{
			UpdateRichPresence();
			ret = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName._EnterTree)
		{
			return true;
		}
		if (method == MethodName._ExitTree)
		{
			return true;
		}
		if (method == MethodName.RegisterPlayer)
		{
			return true;
		}
		if (method == MethodName.UnregisterPlayer)
		{
			return true;
		}
		if (method == MethodName.GetLocalPlayer)
		{
			return true;
		}
		if (method == MethodName.GetPlayer)
		{
			return true;
		}
		if (method == MethodName.UpdateRichPresence)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName._localPlayer)
		{
			_localPlayer = VariantUtils.ConvertTo<Player>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName._localPlayer)
		{
			value = VariantUtils.CreateFrom(in _localPlayer);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName._localPlayer, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName._localPlayer, Variant.From(in _localPlayer));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName._localPlayer, out var value))
		{
			_localPlayer = value.As<Player>();
		}
	}
}
