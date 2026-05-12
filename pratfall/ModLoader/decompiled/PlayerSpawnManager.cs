#define DEBUG
using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.Collections;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/player/PlayerSpawnManager.cs")]
public class PlayerSpawnManager : Node3D
{
	public new class MethodName : Node3D.MethodName
	{
		public new static readonly StringName _EnterTree = "_EnterTree";

		public new static readonly StringName _Ready = "_Ready";

		public new static readonly StringName _Notification = "_Notification";

		public static readonly StringName SpawnLocalPlayer = "SpawnLocalPlayer";

		public static readonly StringName MovePlayerToSpawn = "MovePlayerToSpawn";

		public static readonly StringName GetPlayerSpawn = "GetPlayerSpawn";

		public static readonly StringName GetFallbackSpawnPosition = "GetFallbackSpawnPosition";
	}

	public new class PropertyName : Node3D.PropertyName
	{
		public static readonly StringName PlayerPrefab = "PlayerPrefab";

		public static readonly StringName PlayerSpawns = "PlayerSpawns";
	}

	public new class SignalName : Node3D.SignalName
	{
	}

	public static PlayerSpawnManager Instance;

	public static bool DebugIgnorePlayerSpawn;

	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public PackedScene PlayerPrefab;

	[Export(PropertyHint.None, "")]
	public Array<PlayerSpawn> PlayerSpawns;

	private JobHandle _spawnJob;

	public override void _EnterTree()
	{
		Instance = this;
		base._EnterTree();
	}

	public override void _Ready()
	{
		base._Ready();
		_spawnJob = WaitFrameJob.Create(delegate
		{
			SpawnLocalPlayer();
		}, 1uL);
		LevelManager instance = LevelManager.Instance;
		instance.OnPostLevelLoad = (Action)Delegate.Combine(instance.OnPostLevelLoad, new Action(SpawnLocalPlayer));
	}

	public override void _Notification(int what)
	{
		base._Notification(what);
		if ((long)what == 1)
		{
			Job.Cancel(ref _spawnJob);
			LevelManager instance = LevelManager.Instance;
			instance.OnPostLevelLoad = (Action)Delegate.Remove(instance.OnPostLevelLoad, new Action(SpawnLocalPlayer));
		}
	}

	private void SpawnLocalPlayer()
	{
		if (!this.IsValid() || DebugIgnorePlayerSpawn)
		{
			return;
		}
		byte b = 1;
		if (Network.IsReady)
		{
			INetworkLobbyMember localLobbyMember = Network.LobbyManager.LocalLobbyMember;
			if (localLobbyMember != null)
			{
				b = localLobbyMember.Index;
			}
			else
			{
				Log.Error("No local member found", null, "C:\\Dev\\pratfall\\Project\\scripts\\player\\PlayerSpawnManager.cs", 70);
			}
		}
		Player player = PlayerManager.Instance.GetPlayer(b);
		if (player.IsValid())
		{
			MovePlayerToSpawn(b, player);
			return;
		}
		NetworkSpawnResult networkSpawnResult = Network.ComponentManager.SpawnNetworkPrefab(PlayerPrefab, LevelManager.Instance.PersistentWorldRoot);
		if (networkSpawnResult.IsValid())
		{
			Player player2 = networkSpawnResult.RootNode as Player;
			if (player2.IsValid())
			{
				MovePlayerToSpawn(b, player2);
			}
		}
	}

	private void MovePlayerToSpawn(byte index, Player localPlayer)
	{
		PlayerSpawn playerSpawn = GetPlayerSpawn(index - 1);
		if (!playerSpawn.IsValid())
		{
			playerSpawn = GetPlayerSpawn();
		}
		if (playerSpawn.IsValid())
		{
			localPlayer.Teleport(playerSpawn.GetSpawnPosition());
			localPlayer.ResetRotation(playerSpawn.GetSpawnRotation());
			if (localPlayer.FirstPersonMovementComponent.IsValid())
			{
				localPlayer.FirstPersonMovementComponent.ResetRotation(playerSpawn.GetSpawnRotation());
			}
		}
		else
		{
			localPlayer.Teleport(GetFallbackSpawnPosition());
		}
	}

	private PlayerSpawn GetPlayerSpawn()
	{
		foreach (PlayerSpawn playerSpawn in PlayerSpawns)
		{
			if (playerSpawn.IsValid() && playerSpawn.IsAvailable())
			{
				return playerSpawn;
			}
		}
		return null;
	}

	private PlayerSpawn GetPlayerSpawn(int index)
	{
		if (PlayerSpawns != null && index >= 0 && index < PlayerSpawns.Count)
		{
			return PlayerSpawns[index];
		}
		return null;
	}

	private Vector3 GetFallbackSpawnPosition()
	{
		Vector3 position = base.Position;
		position.Y += 1f;
		return position;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(8)
		{
			new MethodInfo(MethodName._EnterTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Notification, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "what", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SpawnLocalPlayer, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.MovePlayerToSpawn, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "index", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Object, "localPlayer", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("RigidBody3D"), exported: false)
			}, null),
			new MethodInfo(MethodName.GetPlayerSpawn, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetPlayerSpawn, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "index", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.GetFallbackSpawnPosition, new PropertyInfo(Variant.Type.Vector3, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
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
		if (method == MethodName._Ready && args.Count == 0)
		{
			_Ready();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._Notification && args.Count == 1)
		{
			_Notification(VariantUtils.ConvertTo<int>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SpawnLocalPlayer && args.Count == 0)
		{
			SpawnLocalPlayer();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.MovePlayerToSpawn && args.Count == 2)
		{
			MovePlayerToSpawn(VariantUtils.ConvertTo<byte>(in args[0]), VariantUtils.ConvertTo<Player>(in args[1]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GetPlayerSpawn && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<PlayerSpawn>(GetPlayerSpawn());
			return true;
		}
		if (method == MethodName.GetPlayerSpawn && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<PlayerSpawn>(GetPlayerSpawn(VariantUtils.ConvertTo<int>(in args[0])));
			return true;
		}
		if (method == MethodName.GetFallbackSpawnPosition && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<Vector3>(GetFallbackSpawnPosition());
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
		if (method == MethodName._Ready)
		{
			return true;
		}
		if (method == MethodName._Notification)
		{
			return true;
		}
		if (method == MethodName.SpawnLocalPlayer)
		{
			return true;
		}
		if (method == MethodName.MovePlayerToSpawn)
		{
			return true;
		}
		if (method == MethodName.GetPlayerSpawn)
		{
			return true;
		}
		if (method == MethodName.GetFallbackSpawnPosition)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.PlayerPrefab)
		{
			PlayerPrefab = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.PlayerSpawns)
		{
			PlayerSpawns = VariantUtils.ConvertToArray<PlayerSpawn>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.PlayerPrefab)
		{
			value = VariantUtils.CreateFrom(in PlayerPrefab);
			return true;
		}
		if (name == PropertyName.PlayerSpawns)
		{
			value = VariantUtils.CreateFromArray(PlayerSpawns);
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
			new PropertyInfo(Variant.Type.Object, PropertyName.PlayerPrefab, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Array, PropertyName.PlayerSpawns, PropertyHint.TypeString, "24/34:PlayerSpawn", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.PlayerPrefab, Variant.From(in PlayerPrefab));
		info.AddProperty(PropertyName.PlayerSpawns, Variant.CreateFrom(PlayerSpawns));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.PlayerPrefab, out var value))
		{
			PlayerPrefab = value.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.PlayerSpawns, out var value2))
		{
			PlayerSpawns = value2.AsGodotArray<PlayerSpawn>();
		}
	}
}
