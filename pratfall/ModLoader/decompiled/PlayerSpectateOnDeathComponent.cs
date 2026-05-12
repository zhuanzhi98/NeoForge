using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/PlayerSpectateOnDeathComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class PlayerSpectateOnDeathComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName EnableSpectate = "EnableSpectate";

		public static readonly StringName OnUpdate = "OnUpdate";

		public static readonly StringName SetSpectate = "SetSpectate";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName SpectatorCamera = "SpectatorCamera";

		public static readonly StringName SpectatorCameraPrefab = "SpectatorCameraPrefab";

		public static readonly StringName GhostVisual = "GhostVisual";

		public static readonly StringName DurationToBeStillUntilSpectate = "DurationToBeStillUntilSpectate";

		public static readonly StringName Spotlight = "Spotlight";

		public static readonly StringName _spectatorCamera = "_spectatorCamera";

		public static readonly StringName _durationStill = "_durationStill";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public PackedScene SpectatorCameraPrefab;

	[Export(PropertyHint.None, "")]
	public Node3D GhostVisual;

	[Export(PropertyHint.None, "")]
	public float DurationToBeStillUntilSpectate = 1f;

	[Export(PropertyHint.None, "")]
	public Node3D Spotlight;

	private SpectatorCamera _spectatorCamera;

	private float _durationStill;

	private IEntity __internalEntity;

	public SpectatorCamera SpectatorCamera => _spectatorCamera;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		DeathComponent deathComponent = Entity.DeathComponent;
		deathComponent.OnDeath = (Action)Delegate.Combine(deathComponent.OnDeath, (Action)delegate
		{
			SetSpectate(spectate: true);
			GameEventBus.Instance.SendEvent(GameplayTags.Stats_Gameplay_Player_Death, new GameEvent<IEntity>(Entity));
			if (Entity.NetworkComponent.HasAuthority())
			{
				Analytics.Track("Death:Depth", new AnalyticsDepthData((int)Entity.DepthScoreComponent.MaxDepth, PlayerManager.Instance.GetAllPlayer().Count, GameController.Instance.SessionId_Gameplay, GameController.Instance.SessionId_Run, GameModeManager.Instance.GetCurrentModeIndex()));
			}
		});
		DeathComponent deathComponent2 = Entity.DeathComponent;
		deathComponent2.OnResurrect = (Action)Delegate.Combine(deathComponent2.OnResurrect, (Action)delegate
		{
			SetSpectate(spectate: false);
			if (Entity.NetworkComponent.IsValid() && Entity.ChunkLoaderComponent.IsValid())
			{
				Entity.ChunkLoaderComponent.SetVisuallyLoadMesh(load: true);
			}
		});
	}

	[DebugAction("Player")]
	private void EnableSpectate()
	{
		if (_spectatorCamera.IsValid())
		{
			SetSpectate(spectate: false);
			Entity.FirstPersonMovementComponent.ProcessMovementInput = true;
			Entity.FirstPersonMovementComponent.ProcessRotationInput = true;
		}
		else
		{
			SetSpectate(spectate: true);
			Entity.FirstPersonMovementComponent.ProcessMovementInput = false;
			Entity.FirstPersonMovementComponent.ProcessRotationInput = false;
		}
	}

	public void OnUpdate(double delta)
	{
		if (Network.LobbyManager.LobbyMembers.Count <= 1)
		{
			return;
		}
		if (_spectatorCamera.IsValid())
		{
			if (GetEntity<RigidBody3D>().LinearVelocity.LengthSquared() < 0.01f)
			{
				_durationStill += (float)delta;
				if (_durationStill >= DurationToBeStillUntilSpectate && _spectatorCamera.IsValid() && !_spectatorCamera.AllowedToSpectateOtherPlayers)
				{
					_spectatorCamera.AllowedToSpectateOtherPlayers = true;
					PlayerHudController.Instance.SetSpectatorButtonPromptsVisible(isVisible: true);
				}
			}
		}
		else
		{
			_durationStill = 0f;
		}
	}

	public void SetSpectate(bool spectate)
	{
		if (!Entity.NetworkComponent.HasAuthority())
		{
			GhostVisual.Visible = spectate;
		}
		Spotlight.Visible = spectate;
		if (!Entity.NetworkComponent.HasAuthority())
		{
			return;
		}
		if (spectate)
		{
			PlayerHudController.Instance.SetSpectatorButtonPromptsVisible(isVisible: false);
			PlayerHudController.Instance.SetSpectatorMode(isSpectating: true, delegate
			{
				if (Entity is Player player)
				{
					player.SetNodesHiddenLocally(hidden: false);
				}
				if (!_spectatorCamera.IsValid())
				{
					_spectatorCamera = Network.ComponentManager.SpawnNetworkPrefab(SpectatorCameraPrefab).RootNode as SpectatorCamera;
					if (_spectatorCamera.IsValid())
					{
						_spectatorCamera.OwningPlayerNetworkCmp.Value = Entity.NetworkComponent;
						_spectatorCamera.Spectate(Entity.RagdollComponent.RagdollRoot);
					}
				}
			});
			return;
		}
		PlayerHudController.Instance.SetSpectatorMode(isSpectating: false, delegate
		{
			if (Entity is Player player)
			{
				player.SetNodesHiddenLocally(hidden: true);
			}
			if (_spectatorCamera.IsValid())
			{
				_spectatorCamera.QueueFree();
				_spectatorCamera = null;
			}
			PlayerHudController.Instance.SetSpectatorButtonPromptsVisible(isVisible: false);
		});
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(5)
		{
			new MethodInfo(MethodName.OnReady, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.EnableSpectate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SetSpectate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "spectate", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName._Notification, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "what", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.OnReady && args.Count == 0)
		{
			OnReady();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.EnableSpectate && args.Count == 0)
		{
			EnableSpectate();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnUpdate && args.Count == 1)
		{
			OnUpdate(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetSpectate && args.Count == 1)
		{
			SetSpectate(VariantUtils.ConvertTo<bool>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._Notification && args.Count == 1)
		{
			_Notification(VariantUtils.ConvertTo<int>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName.OnReady)
		{
			return true;
		}
		if (method == MethodName.EnableSpectate)
		{
			return true;
		}
		if (method == MethodName.OnUpdate)
		{
			return true;
		}
		if (method == MethodName.SetSpectate)
		{
			return true;
		}
		if (method == MethodName._Notification)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.SpectatorCameraPrefab)
		{
			SpectatorCameraPrefab = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.GhostVisual)
		{
			GhostVisual = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.DurationToBeStillUntilSpectate)
		{
			DurationToBeStillUntilSpectate = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.Spotlight)
		{
			Spotlight = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName._spectatorCamera)
		{
			_spectatorCamera = VariantUtils.ConvertTo<SpectatorCamera>(in value);
			return true;
		}
		if (name == PropertyName._durationStill)
		{
			_durationStill = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.SpectatorCamera)
		{
			value = VariantUtils.CreateFrom<SpectatorCamera>(SpectatorCamera);
			return true;
		}
		if (name == PropertyName.SpectatorCameraPrefab)
		{
			value = VariantUtils.CreateFrom(in SpectatorCameraPrefab);
			return true;
		}
		if (name == PropertyName.GhostVisual)
		{
			value = VariantUtils.CreateFrom(in GhostVisual);
			return true;
		}
		if (name == PropertyName.DurationToBeStillUntilSpectate)
		{
			value = VariantUtils.CreateFrom(in DurationToBeStillUntilSpectate);
			return true;
		}
		if (name == PropertyName.Spotlight)
		{
			value = VariantUtils.CreateFrom(in Spotlight);
			return true;
		}
		if (name == PropertyName._spectatorCamera)
		{
			value = VariantUtils.CreateFrom(in _spectatorCamera);
			return true;
		}
		if (name == PropertyName._durationStill)
		{
			value = VariantUtils.CreateFrom(in _durationStill);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.SpectatorCameraPrefab, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.GhostVisual, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.DurationToBeStillUntilSpectate, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Spotlight, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.SpectatorCamera, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._spectatorCamera, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._durationStill, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.SpectatorCameraPrefab, Variant.From(in SpectatorCameraPrefab));
		info.AddProperty(PropertyName.GhostVisual, Variant.From(in GhostVisual));
		info.AddProperty(PropertyName.DurationToBeStillUntilSpectate, Variant.From(in DurationToBeStillUntilSpectate));
		info.AddProperty(PropertyName.Spotlight, Variant.From(in Spotlight));
		info.AddProperty(PropertyName._spectatorCamera, Variant.From(in _spectatorCamera));
		info.AddProperty(PropertyName._durationStill, Variant.From(in _durationStill));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.SpectatorCameraPrefab, out var value))
		{
			SpectatorCameraPrefab = value.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.GhostVisual, out var value2))
		{
			GhostVisual = value2.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.DurationToBeStillUntilSpectate, out var value3))
		{
			DurationToBeStillUntilSpectate = value3.As<float>();
		}
		if (info.TryGetProperty(PropertyName.Spotlight, out var value4))
		{
			Spotlight = value4.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName._spectatorCamera, out var value5))
		{
			_spectatorCamera = value5.As<SpectatorCamera>();
		}
		if (info.TryGetProperty(PropertyName._durationStill, out var value6))
		{
			_durationStill = value6.As<float>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.PlayerSpectateOnDeathComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public LifecycleUpdateType GetUpdateType()
	{
		return LifecycleUpdateType.Update;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ProcessNotification(int what)
	{
		LifecycleHelper.ProcessNotification(this, this, what);
	}
}
