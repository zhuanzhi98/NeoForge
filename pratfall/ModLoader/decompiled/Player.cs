#define DEBUG
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[ScriptPath("res://scripts/gameplay/components/Player.cs")]
public class Player : RigidBody3DEntity, ILifecycleHandler
{
	public new class MethodName : RigidBody3DEntity.MethodName
	{
		public new static readonly StringName _EnterTree = "_EnterTree";

		public new static readonly StringName _Ready = "_Ready";

		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnPostLevelLoad = "OnPostLevelLoad";

		public static readonly StringName SetupNetwork = "SetupNetwork";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName OnSettingsSaved = "OnSettingsSaved";

		public static readonly StringName OnHitPointsChange = "OnHitPointsChange";

		public new static readonly StringName _Process = "_Process";

		public new static readonly StringName _PhysicsProcess = "_PhysicsProcess";

		public static readonly StringName UpdateInputJoyLight = "UpdateInputJoyLight";

		public static readonly StringName Teleport = "Teleport";

		public static readonly StringName ResetRagdoll = "ResetRagdoll";

		public static readonly StringName ResetRotation = "ResetRotation";

		public static readonly StringName RequestTeleport = "RequestTeleport";

		public static readonly StringName UpdateHatVisibility = "UpdateHatVisibility";

		public static readonly StringName SetNodesHiddenLocally = "SetNodesHiddenLocally";

		public static readonly StringName HideBodyPartsForLocalPlayer = "HideBodyPartsForLocalPlayer";

		public static readonly StringName GetPlayerName = "GetPlayerName";

		public static readonly StringName GetPlayerId = "GetPlayerId";

		public static readonly StringName IsLocalPlayer = "IsLocalPlayer";

		public static readonly StringName GetColor = "GetColor";

		public static readonly StringName SetColor = "SetColor";

		public static readonly StringName HealthToJoyColor = "HealthToJoyColor";

		public static readonly StringName DrawNearbyChunks = "DrawNearbyChunks";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : RigidBody3DEntity.PropertyName
	{
		public static readonly StringName NodesHiddenLocallyVisiblity = "NodesHiddenLocallyVisiblity";

		public static readonly StringName BodyMesh = "BodyMesh";

		public static readonly StringName Camera = "Camera";

		public static readonly StringName CameraForward = "CameraForward";

		public static readonly StringName OverlayInstances = "OverlayInstances";

		public static readonly StringName Nameplate = "Nameplate";

		public static readonly StringName SpectatorNameplate = "SpectatorNameplate";

		public static readonly StringName NodesHiddenLocally = "NodesHiddenLocally";

		public static readonly StringName HelmetLightSocket = "HelmetLightSocket";

		public static readonly StringName HelmetLight = "HelmetLight";

		public static readonly StringName PlayerHeight = "PlayerHeight";

		public static readonly StringName NameplateSizeMultiplier = "NameplateSizeMultiplier";

		public static readonly StringName AmbientLight = "AmbientLight";

		public static readonly StringName HatSlot = "HatSlot";

		public static readonly StringName _currentColor = "_currentColor";

		public static readonly StringName _originalLightParent = "_originalLightParent";

		public static readonly StringName _originalLightTransform = "_originalLightTransform";

		public static readonly StringName _nodesHiddenLocally = "_nodesHiddenLocally";

		public static readonly StringName _lastFinitePlayerPosition = "_lastFinitePlayerPosition";

		public static readonly StringName _lastFinitePlayerVelocity = "_lastFinitePlayerVelocity";
	}

	public new class SignalName : RigidBody3DEntity.SignalName
	{
	}

	public static Player LocalPlayer;

	[Export(PropertyHint.None, "")]
	public MeshInstance3D BodyMesh;

	[Export(PropertyHint.None, "")]
	public Camera3D Camera;

	[Export(PropertyHint.None, "")]
	public Node3D CameraForward;

	[Export(PropertyHint.None, "")]
	public MeshInstance3D[] OverlayInstances;

	[Export(PropertyHint.None, "")]
	public Label3D Nameplate;

	[Export(PropertyHint.None, "")]
	public Label3D SpectatorNameplate;

	[Export(PropertyHint.None, "")]
	public Node3D[] NodesHiddenLocally;

	[Export(PropertyHint.None, "")]
	public Node3D HelmetLightSocket;

	[Export(PropertyHint.None, "")]
	public Node3D HelmetLight;

	[Export(PropertyHint.None, "")]
	public float PlayerHeight = 1.8f;

	[Export(PropertyHint.None, "")]
	public int NameplateSizeMultiplier = 5;

	[Export(PropertyHint.None, "")]
	public OmniLight3D AmbientLight;

	[Export(PropertyHint.None, "")]
	public Node3D HatSlot;

	public Action<Color> OnPlayerColorChanged;

	public Action<bool> OnNodesHiddenLocally;

	private readonly NetworkVarVector3 _position = new NetworkVarVector3();

	private readonly NetworkVarVector3 _velocity = new NetworkVarVector3();

	private readonly NetworkVarVector3 _rotation = new NetworkVarVector3();

	private readonly NetworkVarByte _color = new NetworkVarByte(0);

	private readonly NetworkVarString _name = new NetworkVarString();

	private Color _currentColor;

	private Node3D _originalLightParent;

	private Transform3D _originalLightTransform;

	private bool _nodesHiddenLocally;

	private Vector3 _lastFinitePlayerPosition;

	private Vector3 _lastFinitePlayerVelocity;

	public INetworkLobbyMember LobbyMember { get; private set; }

	public bool NodesHiddenLocallyVisiblity => _nodesHiddenLocally;

	public override void _EnterTree()
	{
		base._EnterTree();
		_originalLightParent = HelmetLight.GetParentNode3D();
		_originalLightTransform = HelmetLight.Transform;
		if (!base.NetworkComponent.HasAuthority() && Camera.IsValid())
		{
			Camera.ClearCurrent(enableNext: false);
		}
	}

	public override void _Ready()
	{
		base._Ready();
		SettingsManager.OnSettingsSaved = (Action)Delegate.Combine(SettingsManager.OnSettingsSaved, new Action(OnSettingsSaved));
		SetupNetwork();
		if (base.NetworkComponent.HasAuthority())
		{
			LocalPlayer = this;
			_name.Value = Game.Platform.GetUserName();
			MeshInstance3D[] overlayInstances = OverlayInstances;
			for (int i = 0; i < overlayInstances.Length; i++)
			{
				overlayInstances[i].MaterialOverlay = null;
			}
			UpdateInputJoyLight();
		}
		if (SavegameManager.CurrentSavegame != null && IsLocalPlayer())
		{
			SetColor(SavegameManager.CurrentSavegame.PlayerColorIndex, save: false);
		}
		PlayerManager.Instance.RegisterPlayer(this);
		HitPointsComponent hitPointsComponent = base.HitPointsComponent;
		hitPointsComponent.OnHitPointsChange = (Action<ushort, NetworkComponent>)Delegate.Combine(hitPointsComponent.OnHitPointsChange, new Action<ushort, NetworkComponent>(OnHitPointsChange));
		Nameplate.PixelSize /= NameplateSizeMultiplier;
		SpectatorNameplate.PixelSize /= NameplateSizeMultiplier;
		HideBodyPartsForLocalPlayer();
		UpdateNameplateVisibility();
	}

	public void OnStart()
	{
		if (!base.NetworkComponent.HasAuthority())
		{
			HelmetLight.Reparent(HelmetLightSocket);
			HelmetLight.Transform = Transform3D.Identity;
		}
		NetworkComponent networkComponent = base.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
		LevelManager instance = LevelManager.Instance;
		instance.OnPostLevelLoad = (Action)Delegate.Combine(instance.OnPostLevelLoad, new Action(OnPostLevelLoad));
		OnPostLevelLoad();
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 142)
		{
			Teleport(eventData.GetEvent<NetworkEvent<Vector3>>().Value);
		}
		if (eventId == 152)
		{
			ResetRagdoll();
		}
	}

	private void OnPostLevelLoad()
	{
		AmbientLight.Visible = false;
		if (WorldEntity.Instance.IsValid())
		{
			HelmetLight.Visible = !WorldEntity.Instance.IsHub;
			AmbientLight.Visible = IsLocalPlayer() && !WorldEntity.Instance.IsHub;
		}
	}

	private void SetupNetwork()
	{
		LobbyMember = Network.LobbyManager.GetMemberByIndex(base.NetworkComponent.OwnerIndex.Value);
		NetworkComponent networkComponent = base.NetworkComponent;
		networkComponent.OnAuthorityChanged = (NetworkComponent.AuthorityChangedCallback)Delegate.Combine(networkComponent.OnAuthorityChanged, (NetworkComponent.AuthorityChangedCallback)delegate
		{
			LobbyMember = Network.LobbyManager.GetMemberByIndex(base.NetworkComponent.OwnerIndex.Value);
		});
		base.NetworkComponent.RegisterVar(_position, NetworkMessageSendOption.Unreliable);
		base.NetworkComponent.RegisterVar(_velocity, NetworkMessageSendOption.Unreliable);
		base.NetworkComponent.RegisterVar(_rotation, NetworkMessageSendOption.Unreliable);
		base.NetworkComponent.RegisterVar(_color);
		base.NetworkComponent.RegisterVar(_name);
		_position.OnRemoteValueChanged += delegate(Vector3 newValue)
		{
			if (!newValue.IsFinite())
			{
				Log.Error($"player network position is not finite\n:{newValue}", null, "C:\\Dev\\pratfall\\Project\\scripts\\gameplay\\components\\Player.cs", 161);
			}
			else if (base.GlobalPosition.DistanceSquaredTo(newValue) > 0.040000003f)
			{
				base.GlobalPosition = newValue;
				base.LinearVelocity = _velocity.Value;
			}
		};
		_velocity.OnRemoteValueChanged += delegate(Vector3 newValue)
		{
			if (!newValue.IsFinite())
			{
				Log.Error($"player network velocity is not finite\n: {newValue}", null, "C:\\Dev\\pratfall\\Project\\scripts\\gameplay\\components\\Player.cs", 175);
			}
			else if (base.LinearVelocity.DistanceSquaredTo(newValue) > 0.010000001f)
			{
				base.GlobalPosition = _position.Value;
				base.LinearVelocity = newValue;
			}
		};
		_rotation.OnRemoteValueChanged += delegate(Vector3 newValue)
		{
			base.GlobalRotation = newValue;
		};
		_color.OnRemoteValueChanged += delegate(byte newValue)
		{
			SetColor(newValue, save: false);
		};
		_name.OnRemoteValueChanged += delegate(string newValue)
		{
			Nameplate.Text = newValue;
			SpectatorNameplate.Text = newValue;
		};
		SetColor((byte)_color);
	}

	public void OnDestroy()
	{
		SettingsManager.OnSettingsSaved = (Action)Delegate.Remove(SettingsManager.OnSettingsSaved, new Action(OnSettingsSaved));
		PlayerManager.Instance.UnregisterPlayer(this);
		HitPointsComponent hitPointsComponent = base.HitPointsComponent;
		hitPointsComponent.OnHitPointsChange = (Action<ushort, NetworkComponent>)Delegate.Remove(hitPointsComponent.OnHitPointsChange, new Action<ushort, NetworkComponent>(OnHitPointsChange));
		LevelManager instance = LevelManager.Instance;
		instance.OnPostLevelLoad = (Action)Delegate.Remove(instance.OnPostLevelLoad, new Action(OnPostLevelLoad));
		NetworkComponent networkComponent = base.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	private void OnSettingsSaved()
	{
		UpdateNameplateVisibility();
	}

	private void OnHitPointsChange(ushort value, NetworkComponent networkComponent)
	{
		UpdateInputJoyLight();
	}

	public override void _Process(double delta)
	{
		if (base.NetworkComponent.HasAuthority() && !InputManager.IsCursorVisible && Input.IsActionJustPressed(InputActions.TogglePauseMenu) && !PauseMenuUIViewController.Instance.IsVisible())
		{
			PauseMenuUIViewController.Instance.Show();
		}
	}

	public override void _PhysicsProcess(double delta)
	{
		if (base.GlobalPosition.IsFinite())
		{
			_lastFinitePlayerPosition = base.GlobalPosition;
		}
		if (!base.GlobalPosition.IsFinite())
		{
			base.GlobalPosition = _lastFinitePlayerPosition;
			if (base.RagdollComponent.IsRagdollEnabled)
			{
				base.RagdollComponent.SetRagdollEnabled(enabled: false, force: true);
				base.LinearVelocity = Vector3.Zero;
				base.AngularVelocity = Vector3.Zero;
				Node parent = GetParent();
				parent.RemoveChild(this);
				parent.AddChild(this, forceReadableName: false, InternalMode.Disabled);
				base.RagdollComponent.ReplaceRagdollScene();
			}
			else
			{
				base.LinearVelocity = Vector3.Zero;
				base.AngularVelocity = Vector3.Zero;
				Node parent2 = GetParent();
				parent2.RemoveChild(this);
				parent2.AddChild(this, forceReadableName: false, InternalMode.Disabled);
			}
		}
		if (base.LinearVelocity.IsFinite())
		{
			_lastFinitePlayerVelocity = base.LinearVelocity;
		}
		if (!base.LinearVelocity.IsFinite())
		{
			base.LinearVelocity = _lastFinitePlayerVelocity;
		}
		if (base.NetworkComponent.HasAuthority())
		{
			_position.Value = base.GlobalPosition;
			_velocity.Value = base.LinearVelocity;
			_rotation.Value = base.GlobalRotation;
		}
	}

	private void UpdateInputJoyLight()
	{
		if (IsLocalPlayer() && base.HitPointsComponent.IsValid())
		{
			float normalizedHitPoints = base.HitPointsComponent.GetNormalizedHitPoints();
			Input.SetJoyLight(InputManager.LastDeviceId, HealthToJoyColor(normalizedHitPoints));
		}
	}

	public void UpdateNameplateVisibility(NameTagSize? overrideSize = null)
	{
		if (Nameplate.IsValid() && SpectatorNameplate.IsValid())
		{
			NameTagSize nameTagSize = SettingsManager.Current.General.NameTagSize;
			if (overrideSize.HasValue)
			{
				nameTagSize = overrideSize.Value;
			}
			switch (nameTagSize)
			{
			case NameTagSize.Small:
				Nameplate.Visible = true;
				Nameplate.FontSize = 12 * NameplateSizeMultiplier;
				SpectatorNameplate.Visible = true;
				SpectatorNameplate.FontSize = 12 * NameplateSizeMultiplier;
				break;
			case NameTagSize.Medium:
				Nameplate.Visible = true;
				Nameplate.FontSize = 22 * NameplateSizeMultiplier;
				SpectatorNameplate.Visible = true;
				SpectatorNameplate.FontSize = 22 * NameplateSizeMultiplier;
				break;
			case NameTagSize.Large:
				Nameplate.Visible = true;
				Nameplate.FontSize = 32 * NameplateSizeMultiplier;
				SpectatorNameplate.Visible = true;
				SpectatorNameplate.FontSize = 32 * NameplateSizeMultiplier;
				break;
			default:
				Nameplate.Visible = false;
				SpectatorNameplate.Visible = false;
				break;
			}
		}
	}

	public void Teleport(Vector3 position)
	{
		_ = position - base.GlobalPosition;
		base.GlobalPosition = position;
		base.LinearVelocity = Vector3.Zero;
		base.AngularVelocity = Vector3.Zero;
		if (base.RagdollComponent.IsRagdollEnabled)
		{
			if (base.NetworkComponent.HasAuthority())
			{
				base.NetworkComponent.SendEvent(152, default(NetworkEvent), NetworkMessageSendOption.Reliable, "Constants.EventIdResetRagdoll");
			}
			ResetRagdoll();
		}
		ResetPhysicsInterpolation();
	}

	private void ResetRagdoll()
	{
		if (!base.RagdollComponent.IsRagdollEnabled || !base.PlayerUnconsciousComponent.IsUnconscious)
		{
			return;
		}
		base.RagdollComponent.SetRagdollEnabled(enabled: false, force: true);
		WaitJob.Create(delegate
		{
			if (this.IsValid() && !base.RagdollComponent.IsRagdollEnabled && base.PlayerUnconsciousComponent.IsUnconscious)
			{
				base.RagdollComponent.SetRagdollEnabled(enabled: true, force: false, applyTorque: false);
			}
		}, 1.0);
	}

	public void ResetRotation(Vector3 rotation)
	{
		base.GlobalRotation = rotation;
		ResetPhysicsInterpolation();
	}

	public void RequestTeleport(Vector3 position)
	{
		Teleport(position);
		if (!base.NetworkComponent.HasAuthority())
		{
			base.NetworkComponent.SendEvent(142, new NetworkEvent<Vector3>(position), NetworkMessageSendOption.Reliable, "Constants.EventIdTeleport");
		}
	}

	public void UpdateHatVisibility()
	{
		Helper.IterateChildrenRecursively(HatSlot, (Node node) => true, delegate(GeometryInstance3D node)
		{
			node.CastShadow = (GeometryInstance3D.ShadowCastingSetting)(_nodesHiddenLocally ? 3 : 1);
		});
	}

	public void SetNodesHiddenLocally(bool hidden)
	{
		_nodesHiddenLocally = hidden;
		OnNodesHiddenLocally?.Invoke(hidden);
		if (!base.NetworkComponent.HasAuthority())
		{
			return;
		}
		Node3D[] nodesHiddenLocally = NodesHiddenLocally;
		for (int i = 0; i < nodesHiddenLocally.Length; i++)
		{
			if (nodesHiddenLocally[i] is GeometryInstance3D geometryInstance3D)
			{
				geometryInstance3D.CastShadow = (GeometryInstance3D.ShadowCastingSetting)(hidden ? 3 : 1);
			}
		}
		UpdateHatVisibility();
		if (hidden)
		{
			HelmetLight.Reparent(_originalLightParent);
			HelmetLight.Transform = _originalLightTransform;
		}
		else
		{
			HelmetLight.Reparent(HelmetLightSocket);
			HelmetLight.Transform = Transform3D.Identity;
		}
	}

	private void HideBodyPartsForLocalPlayer()
	{
		if (base.NetworkComponent.HasAuthority())
		{
			SetNodesHiddenLocally(hidden: true);
			return;
		}
		Camera.QueueFree();
		Camera = null;
	}

	public string GetPlayerName()
	{
		return _name.Value;
	}

	public byte GetPlayerId()
	{
		if (!base.NetworkComponent.IsValid())
		{
			return 0;
		}
		return base.NetworkComponent.OwnerIndex;
	}

	public bool IsLocalPlayer()
	{
		if (this.IsValid())
		{
			return LocalPlayer == this;
		}
		return false;
	}

	public Color GetColor()
	{
		return _currentColor;
	}

	public void SetColor(int colorIndex, bool save = true)
	{
		if (IsLocalPlayer() && SavegameManager.CurrentSavegame != null)
		{
			SavegameManager.CurrentSavegame.PlayerColorIndex = colorIndex;
			if (_color != null)
			{
				_color.Value = (byte)colorIndex;
			}
			if (save)
			{
				SavegameManager.Save();
			}
		}
		_currentColor = GameController.Instance.PlayerColorsConfig.GetColor(colorIndex);
		OnPlayerColorChanged?.Invoke(_currentColor);
		if (base.PlayerCosmeticsComponent.IsValid())
		{
			base.PlayerCosmeticsComponent.UpdateColors();
		}
	}

	private static Color HealthToJoyColor(float normalizedHealth)
	{
		normalizedHealth = Mathf.Clamp(normalizedHealth, 0f, 1f);
		Color red = Colors.Red;
		Color yellow = Colors.Yellow;
		Color green = Colors.Green;
		if (normalizedHealth <= 0.5f)
		{
			float weight = normalizedHealth / 0.5f;
			return red.Lerp(yellow, weight);
		}
		float weight2 = (normalizedHealth - 0.5f) / 0.5f;
		return yellow.Lerp(green, weight2);
	}

	[DebugAction("Procedural")]
	private void DrawNearbyChunks()
	{
		foreach (Vector3I loadedChunk in base.ChunkLoaderComponent.LoadedChunks)
		{
			ProceduralCaveComponent.Instance.VoxelField.DebugDrawChunk(loadedChunk, Colors.Red, 1000f);
		}
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(26)
		{
			new MethodInfo(MethodName._EnterTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnPostLevelLoad, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SetupNetwork, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnSettingsSaved, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnHitPointsChange, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "value", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Object, "networkComponent", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node"), exported: false)
			}, null),
			new MethodInfo(MethodName._Process, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName._PhysicsProcess, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.UpdateInputJoyLight, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.Teleport, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "position", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.ResetRagdoll, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ResetRotation, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "rotation", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.RequestTeleport, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "position", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.UpdateHatVisibility, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SetNodesHiddenLocally, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "hidden", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.HideBodyPartsForLocalPlayer, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetPlayerName, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetPlayerId, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.IsLocalPlayer, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetColor, new PropertyInfo(Variant.Type.Color, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SetColor, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "colorIndex", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "save", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.HealthToJoyColor, new PropertyInfo(Variant.Type.Color, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "normalizedHealth", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.DrawNearbyChunks, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Notification, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "what", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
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
		if (method == MethodName.OnStart && args.Count == 0)
		{
			OnStart();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnPostLevelLoad && args.Count == 0)
		{
			OnPostLevelLoad();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetupNetwork && args.Count == 0)
		{
			SetupNetwork();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnDestroy && args.Count == 0)
		{
			OnDestroy();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnSettingsSaved && args.Count == 0)
		{
			OnSettingsSaved();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnHitPointsChange && args.Count == 2)
		{
			OnHitPointsChange(VariantUtils.ConvertTo<ushort>(in args[0]), VariantUtils.ConvertTo<NetworkComponent>(in args[1]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._Process && args.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._PhysicsProcess && args.Count == 1)
		{
			_PhysicsProcess(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UpdateInputJoyLight && args.Count == 0)
		{
			UpdateInputJoyLight();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.Teleport && args.Count == 1)
		{
			Teleport(VariantUtils.ConvertTo<Vector3>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ResetRagdoll && args.Count == 0)
		{
			ResetRagdoll();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ResetRotation && args.Count == 1)
		{
			ResetRotation(VariantUtils.ConvertTo<Vector3>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.RequestTeleport && args.Count == 1)
		{
			RequestTeleport(VariantUtils.ConvertTo<Vector3>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UpdateHatVisibility && args.Count == 0)
		{
			UpdateHatVisibility();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetNodesHiddenLocally && args.Count == 1)
		{
			SetNodesHiddenLocally(VariantUtils.ConvertTo<bool>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.HideBodyPartsForLocalPlayer && args.Count == 0)
		{
			HideBodyPartsForLocalPlayer();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GetPlayerName && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<string>(GetPlayerName());
			return true;
		}
		if (method == MethodName.GetPlayerId && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<byte>(GetPlayerId());
			return true;
		}
		if (method == MethodName.IsLocalPlayer && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<bool>(IsLocalPlayer());
			return true;
		}
		if (method == MethodName.GetColor && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<Color>(GetColor());
			return true;
		}
		if (method == MethodName.SetColor && args.Count == 2)
		{
			SetColor(VariantUtils.ConvertTo<int>(in args[0]), VariantUtils.ConvertTo<bool>(in args[1]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.HealthToJoyColor && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<Color>(HealthToJoyColor(VariantUtils.ConvertTo<float>(in args[0])));
			return true;
		}
		if (method == MethodName.DrawNearbyChunks && args.Count == 0)
		{
			DrawNearbyChunks();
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
	internal static bool InvokeGodotClassStaticMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.HealthToJoyColor && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<Color>(HealthToJoyColor(VariantUtils.ConvertTo<float>(in args[0])));
			return true;
		}
		ret = default(godot_variant);
		return false;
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
		if (method == MethodName.OnStart)
		{
			return true;
		}
		if (method == MethodName.OnPostLevelLoad)
		{
			return true;
		}
		if (method == MethodName.SetupNetwork)
		{
			return true;
		}
		if (method == MethodName.OnDestroy)
		{
			return true;
		}
		if (method == MethodName.OnSettingsSaved)
		{
			return true;
		}
		if (method == MethodName.OnHitPointsChange)
		{
			return true;
		}
		if (method == MethodName._Process)
		{
			return true;
		}
		if (method == MethodName._PhysicsProcess)
		{
			return true;
		}
		if (method == MethodName.UpdateInputJoyLight)
		{
			return true;
		}
		if (method == MethodName.Teleport)
		{
			return true;
		}
		if (method == MethodName.ResetRagdoll)
		{
			return true;
		}
		if (method == MethodName.ResetRotation)
		{
			return true;
		}
		if (method == MethodName.RequestTeleport)
		{
			return true;
		}
		if (method == MethodName.UpdateHatVisibility)
		{
			return true;
		}
		if (method == MethodName.SetNodesHiddenLocally)
		{
			return true;
		}
		if (method == MethodName.HideBodyPartsForLocalPlayer)
		{
			return true;
		}
		if (method == MethodName.GetPlayerName)
		{
			return true;
		}
		if (method == MethodName.GetPlayerId)
		{
			return true;
		}
		if (method == MethodName.IsLocalPlayer)
		{
			return true;
		}
		if (method == MethodName.GetColor)
		{
			return true;
		}
		if (method == MethodName.SetColor)
		{
			return true;
		}
		if (method == MethodName.HealthToJoyColor)
		{
			return true;
		}
		if (method == MethodName.DrawNearbyChunks)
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
		if (name == PropertyName.BodyMesh)
		{
			BodyMesh = VariantUtils.ConvertTo<MeshInstance3D>(in value);
			return true;
		}
		if (name == PropertyName.Camera)
		{
			Camera = VariantUtils.ConvertTo<Camera3D>(in value);
			return true;
		}
		if (name == PropertyName.CameraForward)
		{
			CameraForward = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.OverlayInstances)
		{
			OverlayInstances = VariantUtils.ConvertToSystemArrayOfGodotObject<MeshInstance3D>(in value);
			return true;
		}
		if (name == PropertyName.Nameplate)
		{
			Nameplate = VariantUtils.ConvertTo<Label3D>(in value);
			return true;
		}
		if (name == PropertyName.SpectatorNameplate)
		{
			SpectatorNameplate = VariantUtils.ConvertTo<Label3D>(in value);
			return true;
		}
		if (name == PropertyName.NodesHiddenLocally)
		{
			NodesHiddenLocally = VariantUtils.ConvertToSystemArrayOfGodotObject<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.HelmetLightSocket)
		{
			HelmetLightSocket = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.HelmetLight)
		{
			HelmetLight = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.PlayerHeight)
		{
			PlayerHeight = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.NameplateSizeMultiplier)
		{
			NameplateSizeMultiplier = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.AmbientLight)
		{
			AmbientLight = VariantUtils.ConvertTo<OmniLight3D>(in value);
			return true;
		}
		if (name == PropertyName.HatSlot)
		{
			HatSlot = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName._currentColor)
		{
			_currentColor = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == PropertyName._originalLightParent)
		{
			_originalLightParent = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName._originalLightTransform)
		{
			_originalLightTransform = VariantUtils.ConvertTo<Transform3D>(in value);
			return true;
		}
		if (name == PropertyName._nodesHiddenLocally)
		{
			_nodesHiddenLocally = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._lastFinitePlayerPosition)
		{
			_lastFinitePlayerPosition = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == PropertyName._lastFinitePlayerVelocity)
		{
			_lastFinitePlayerVelocity = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.NodesHiddenLocallyVisiblity)
		{
			value = VariantUtils.CreateFrom<bool>(NodesHiddenLocallyVisiblity);
			return true;
		}
		if (name == PropertyName.BodyMesh)
		{
			value = VariantUtils.CreateFrom(in BodyMesh);
			return true;
		}
		if (name == PropertyName.Camera)
		{
			value = VariantUtils.CreateFrom(in Camera);
			return true;
		}
		if (name == PropertyName.CameraForward)
		{
			value = VariantUtils.CreateFrom(in CameraForward);
			return true;
		}
		if (name == PropertyName.OverlayInstances)
		{
			GodotObject[] overlayInstances = OverlayInstances;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(overlayInstances);
			return true;
		}
		if (name == PropertyName.Nameplate)
		{
			value = VariantUtils.CreateFrom(in Nameplate);
			return true;
		}
		if (name == PropertyName.SpectatorNameplate)
		{
			value = VariantUtils.CreateFrom(in SpectatorNameplate);
			return true;
		}
		if (name == PropertyName.NodesHiddenLocally)
		{
			GodotObject[] overlayInstances = NodesHiddenLocally;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(overlayInstances);
			return true;
		}
		if (name == PropertyName.HelmetLightSocket)
		{
			value = VariantUtils.CreateFrom(in HelmetLightSocket);
			return true;
		}
		if (name == PropertyName.HelmetLight)
		{
			value = VariantUtils.CreateFrom(in HelmetLight);
			return true;
		}
		if (name == PropertyName.PlayerHeight)
		{
			value = VariantUtils.CreateFrom(in PlayerHeight);
			return true;
		}
		if (name == PropertyName.NameplateSizeMultiplier)
		{
			value = VariantUtils.CreateFrom(in NameplateSizeMultiplier);
			return true;
		}
		if (name == PropertyName.AmbientLight)
		{
			value = VariantUtils.CreateFrom(in AmbientLight);
			return true;
		}
		if (name == PropertyName.HatSlot)
		{
			value = VariantUtils.CreateFrom(in HatSlot);
			return true;
		}
		if (name == PropertyName._currentColor)
		{
			value = VariantUtils.CreateFrom(in _currentColor);
			return true;
		}
		if (name == PropertyName._originalLightParent)
		{
			value = VariantUtils.CreateFrom(in _originalLightParent);
			return true;
		}
		if (name == PropertyName._originalLightTransform)
		{
			value = VariantUtils.CreateFrom(in _originalLightTransform);
			return true;
		}
		if (name == PropertyName._nodesHiddenLocally)
		{
			value = VariantUtils.CreateFrom(in _nodesHiddenLocally);
			return true;
		}
		if (name == PropertyName._lastFinitePlayerPosition)
		{
			value = VariantUtils.CreateFrom(in _lastFinitePlayerPosition);
			return true;
		}
		if (name == PropertyName._lastFinitePlayerVelocity)
		{
			value = VariantUtils.CreateFrom(in _lastFinitePlayerVelocity);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.BodyMesh, PropertyHint.NodeType, "MeshInstance3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Camera, PropertyHint.NodeType, "Camera3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.CameraForward, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Array, PropertyName.OverlayInstances, PropertyHint.TypeString, "24/34:MeshInstance3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Nameplate, PropertyHint.NodeType, "Label3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.SpectatorNameplate, PropertyHint.NodeType, "Label3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Array, PropertyName.NodesHiddenLocally, PropertyHint.TypeString, "24/34:Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.HelmetLightSocket, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.HelmetLight, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.PlayerHeight, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.NameplateSizeMultiplier, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.AmbientLight, PropertyHint.NodeType, "OmniLight3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.HatSlot, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.NodesHiddenLocallyVisiblity, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Color, PropertyName._currentColor, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._originalLightParent, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Transform3D, PropertyName._originalLightTransform, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName._nodesHiddenLocally, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, PropertyName._lastFinitePlayerPosition, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, PropertyName._lastFinitePlayerVelocity, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.BodyMesh, Variant.From(in BodyMesh));
		info.AddProperty(PropertyName.Camera, Variant.From(in Camera));
		info.AddProperty(PropertyName.CameraForward, Variant.From(in CameraForward));
		StringName overlayInstances = PropertyName.OverlayInstances;
		GodotObject[] overlayInstances2 = OverlayInstances;
		info.AddProperty(overlayInstances, Variant.CreateFrom(overlayInstances2));
		info.AddProperty(PropertyName.Nameplate, Variant.From(in Nameplate));
		info.AddProperty(PropertyName.SpectatorNameplate, Variant.From(in SpectatorNameplate));
		StringName nodesHiddenLocally = PropertyName.NodesHiddenLocally;
		overlayInstances2 = NodesHiddenLocally;
		info.AddProperty(nodesHiddenLocally, Variant.CreateFrom(overlayInstances2));
		info.AddProperty(PropertyName.HelmetLightSocket, Variant.From(in HelmetLightSocket));
		info.AddProperty(PropertyName.HelmetLight, Variant.From(in HelmetLight));
		info.AddProperty(PropertyName.PlayerHeight, Variant.From(in PlayerHeight));
		info.AddProperty(PropertyName.NameplateSizeMultiplier, Variant.From(in NameplateSizeMultiplier));
		info.AddProperty(PropertyName.AmbientLight, Variant.From(in AmbientLight));
		info.AddProperty(PropertyName.HatSlot, Variant.From(in HatSlot));
		info.AddProperty(PropertyName._currentColor, Variant.From(in _currentColor));
		info.AddProperty(PropertyName._originalLightParent, Variant.From(in _originalLightParent));
		info.AddProperty(PropertyName._originalLightTransform, Variant.From(in _originalLightTransform));
		info.AddProperty(PropertyName._nodesHiddenLocally, Variant.From(in _nodesHiddenLocally));
		info.AddProperty(PropertyName._lastFinitePlayerPosition, Variant.From(in _lastFinitePlayerPosition));
		info.AddProperty(PropertyName._lastFinitePlayerVelocity, Variant.From(in _lastFinitePlayerVelocity));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.BodyMesh, out var value))
		{
			BodyMesh = value.As<MeshInstance3D>();
		}
		if (info.TryGetProperty(PropertyName.Camera, out var value2))
		{
			Camera = value2.As<Camera3D>();
		}
		if (info.TryGetProperty(PropertyName.CameraForward, out var value3))
		{
			CameraForward = value3.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.OverlayInstances, out var value4))
		{
			OverlayInstances = value4.AsGodotObjectArray<MeshInstance3D>();
		}
		if (info.TryGetProperty(PropertyName.Nameplate, out var value5))
		{
			Nameplate = value5.As<Label3D>();
		}
		if (info.TryGetProperty(PropertyName.SpectatorNameplate, out var value6))
		{
			SpectatorNameplate = value6.As<Label3D>();
		}
		if (info.TryGetProperty(PropertyName.NodesHiddenLocally, out var value7))
		{
			NodesHiddenLocally = value7.AsGodotObjectArray<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.HelmetLightSocket, out var value8))
		{
			HelmetLightSocket = value8.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.HelmetLight, out var value9))
		{
			HelmetLight = value9.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.PlayerHeight, out var value10))
		{
			PlayerHeight = value10.As<float>();
		}
		if (info.TryGetProperty(PropertyName.NameplateSizeMultiplier, out var value11))
		{
			NameplateSizeMultiplier = value11.As<int>();
		}
		if (info.TryGetProperty(PropertyName.AmbientLight, out var value12))
		{
			AmbientLight = value12.As<OmniLight3D>();
		}
		if (info.TryGetProperty(PropertyName.HatSlot, out var value13))
		{
			HatSlot = value13.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName._currentColor, out var value14))
		{
			_currentColor = value14.As<Color>();
		}
		if (info.TryGetProperty(PropertyName._originalLightParent, out var value15))
		{
			_originalLightParent = value15.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName._originalLightTransform, out var value16))
		{
			_originalLightTransform = value16.As<Transform3D>();
		}
		if (info.TryGetProperty(PropertyName._nodesHiddenLocally, out var value17))
		{
			_nodesHiddenLocally = value17.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._lastFinitePlayerPosition, out var value18))
		{
			_lastFinitePlayerPosition = value18.As<Vector3>();
		}
		if (info.TryGetProperty(PropertyName._lastFinitePlayerVelocity, out var value19))
		{
			_lastFinitePlayerVelocity = value19.As<Vector3>();
		}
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
