#define DEBUG
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[RequireComponent<PlayerAnimationComponent>]
[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/FirstPersonMovementComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class FirstPersonMovementComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName SetRotation = "SetRotation";

		public static readonly StringName ResetRotation = "ResetRotation";

		public new static readonly StringName _Ready = "_Ready";

		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName AddKnockback = "AddKnockback";

		public static readonly StringName RotateLookRotation = "RotateLookRotation";

		public static readonly StringName SetVerticalRotation = "SetVerticalRotation";

		public static readonly StringName SpawnFreeFlyCamera = "SpawnFreeFlyCamera";

		public new static readonly StringName _PhysicsProcess = "_PhysicsProcess";

		public static readonly StringName IsAllowedToMove = "IsAllowedToMove";

		public static readonly StringName HasMovementInput = "HasMovementInput";

		public new static readonly StringName _Input = "_Input";

		public static readonly StringName SetSitting = "SetSitting";

		public static readonly StringName ProcessLookInput = "ProcessLookInput";

		public static readonly StringName ApplyLookDelta = "ApplyLookDelta";

		public static readonly StringName CheckForBuriedWhenDead = "CheckForBuriedWhenDead";

		public static readonly StringName HandleGravityMovement = "HandleGravityMovement";

		public static readonly StringName DoOneStep = "DoOneStep";

		public static readonly StringName DigPlayerFree = "DigPlayerFree";

		public static readonly StringName GetMovementDirectionInput = "GetMovementDirectionInput";

		public static readonly StringName Jump = "Jump";

		public static readonly StringName DampLinearMovement = "DampLinearMovement";

		public static readonly StringName ApplyMovementForce = "ApplyMovementForce";

		public static readonly StringName HasCayoteTime = "HasCayoteTime";

		public static readonly StringName CheckOnFloor = "CheckOnFloor";

		public static readonly StringName CheatSprintSpeed = "CheatSprintSpeed";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName ProcessMovementInput = "ProcessMovementInput";

		public static readonly StringName ProcessRotationInput = "ProcessRotationInput";

		public static readonly StringName IsGrounded = "IsGrounded";

		public static readonly StringName GroundNormal = "GroundNormal";

		public static readonly StringName CurrentMovementInput = "CurrentMovementInput";

		public static readonly StringName CurrentHeadVerticalRotation = "CurrentHeadVerticalRotation";

		public static readonly StringName FloorCast = "FloorCast";

		public static readonly StringName Head = "Head";

		public static readonly StringName Camera = "Camera";

		public static readonly StringName HeadBone = "HeadBone";

		public static readonly StringName HeadRotationBone = "HeadRotationBone";

		public static readonly StringName BaseSpeed = "BaseSpeed";

		public static readonly StringName SprintSpeed = "SprintSpeed";

		public static readonly StringName MaxMoveSpeed = "MaxMoveSpeed";

		public static readonly StringName MaxSprintSpeed = "MaxSprintSpeed";

		public static readonly StringName MouseSensitivity = "MouseSensitivity";

		public static readonly StringName ControllerLookSensitivity = "ControllerLookSensitivity";

		public static readonly StringName JumpVelocity = "JumpVelocity";

		public static readonly StringName BodyRotationMinAngle = "BodyRotationMinAngle";

		public static readonly StringName BodyRotationSpeed = "BodyRotationSpeed";

		public static readonly StringName LinearDampingUnderWater = "LinearDampingUnderWater";

		public static readonly StringName LinearDampingAboveWater = "LinearDampingAboveWater";

		public static readonly StringName CayoteTime = "CayoteTime";

		public static readonly StringName StandupLerpDuration = "StandupLerpDuration";

		public static readonly StringName MovementCurve = "MovementCurve";

		public static readonly StringName SlopeFrictionMultiplier = "SlopeFrictionMultiplier";

		public static readonly StringName MovementFriction = "MovementFriction";

		public static readonly StringName InputDisabledFriction = "InputDisabledFriction";

		public static readonly StringName AirControlMultiplier = "AirControlMultiplier";

		public static readonly StringName NoMovementInputDrag = "NoMovementInputDrag";

		public static readonly StringName PickaxeDrag = "PickaxeDrag";

		public static readonly StringName IsSprinting = "IsSprinting";

		public static readonly StringName CurrentGroundMaterial = "CurrentGroundMaterial";

		public static readonly StringName AddedSpeed = "AddedSpeed";

		public static readonly StringName _gravity = "_gravity";

		public static readonly StringName _speed = "_speed";

		public static readonly StringName _initialCollisionMask = "_initialCollisionMask";

		public static readonly StringName _initialCollisionLayer = "_initialCollisionLayer";

		public static readonly StringName _sprintToggle = "_sprintToggle";

		public static readonly StringName _isGrounded = "_isGrounded";

		public static readonly StringName _lastOnGroundTime = "_lastOnGroundTime";

		public static readonly StringName _timeSinceLastJump = "_timeSinceLastJump";

		public static readonly StringName _groundNormal = "_groundNormal";

		public static readonly StringName _lastPosition = "_lastPosition";

		public static readonly StringName _currentGroundFriction = "_currentGroundFriction";

		public static readonly StringName _localHeadOffset = "_localHeadOffset";

		public static readonly StringName _timeSinceLastUnconscious = "_timeSinceLastUnconscious";

		public static readonly StringName _movementInputDuration = "_movementInputDuration";

		public static readonly StringName _physicsMaterial = "_physicsMaterial";

		public static readonly StringName _timeOfLastPlayerDigOut = "_timeOfLastPlayerDigOut";

		public static readonly StringName _freeFlyCamera = "_freeFlyCamera";
	}

	public new class SignalName : Node.SignalName
	{
	}

	private const float PhysicsMultiplierScale = 1000f;

	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public RayCast3D FloorCast;

	[Export(PropertyHint.None, "")]
	public Node3D Head;

	[Export(PropertyHint.None, "")]
	public Camera3D Camera;

	[Export(PropertyHint.None, "")]
	public Node3D HeadBone;

	[Export(PropertyHint.None, "")]
	public Node3D HeadRotationBone;

	[ExportGroup("Settings", "")]
	[Export(PropertyHint.None, "")]
	public float BaseSpeed = 100f;

	[Export(PropertyHint.None, "")]
	public float SprintSpeed = 150f;

	[Export(PropertyHint.None, "")]
	public float MaxMoveSpeed = 3f;

	[Export(PropertyHint.None, "")]
	public float MaxSprintSpeed = 4f;

	[Export(PropertyHint.None, "")]
	public float MouseSensitivity = 0.002f;

	[Export(PropertyHint.None, "")]
	public float ControllerLookSensitivity = 2.5f;

	[Export(PropertyHint.None, "")]
	public float JumpVelocity = 5f;

	[Export(PropertyHint.None, "")]
	public float BodyRotationMinAngle = 10f;

	[Export(PropertyHint.None, "")]
	public float BodyRotationSpeed = 50f;

	[Export(PropertyHint.None, "")]
	public float LinearDampingUnderWater = 30f;

	[Export(PropertyHint.None, "")]
	public float LinearDampingAboveWater = 100f;

	[Export(PropertyHint.None, "")]
	public float CayoteTime = 0.3f;

	[Export(PropertyHint.None, "")]
	public float StandupLerpDuration = 0.5f;

	[Export(PropertyHint.None, "")]
	public Curve MovementCurve;

	[Export(PropertyHint.None, "")]
	public float SlopeFrictionMultiplier = 1.5f;

	[Export(PropertyHint.None, "")]
	public float MovementFriction = 0.2f;

	[Export(PropertyHint.None, "")]
	public float InputDisabledFriction = 0.4f;

	[Export(PropertyHint.None, "")]
	public float AirControlMultiplier = 0.5f;

	[Export(PropertyHint.None, "")]
	public float NoMovementInputDrag = 5f;

	[Export(PropertyHint.None, "")]
	public float PickaxeDrag = 15f;

	public bool IsSprinting;

	public MaterialConfig CurrentGroundMaterial;

	public float AddedSpeed;

	public Action OnJump;

	private readonly NetworkVarBool _isSitting = new NetworkVarBool();

	private readonly NetworkVarFloat _headVerticalRotation = new NetworkVarFloat();

	private readonly NetworkVarFloat _horizontalRotation = new NetworkVarFloat(180f);

	private readonly NetworkVarBool _hasMovementInput = new NetworkVarBool();

	private readonly NetworkVarVector3 _movementInput = new NetworkVarVector3();

	private readonly NetworkVarByte _groundMaterialId = new NetworkVarByte(0);

	private readonly NetworkVarBool _hasGroundMaterial = new NetworkVarBool();

	private float _gravity = ProjectSettings.GetSetting("physics/3d/default_gravity").AsSingle();

	private float _speed;

	private uint _initialCollisionMask;

	private uint _initialCollisionLayer;

	private bool _sprintToggle;

	private bool _isGrounded;

	private ulong _lastOnGroundTime;

	private float _timeSinceLastJump;

	private Vector3 _groundNormal;

	private Vector3 _lastPosition;

	private float _currentGroundFriction = 1f;

	private Vector3 _localHeadOffset;

	private float _timeSinceLastUnconscious;

	private float _movementInputDuration;

	private PhysicsMaterial _physicsMaterial;

	private ulong _timeOfLastPlayerDigOut;

	private FreeFlyCamera _freeFlyCamera;

	private IEntity __internalEntity;

	public bool ProcessMovementInput { get; set; } = true;

	public bool ProcessRotationInput { get; set; } = true;

	public bool IsGrounded => _isGrounded;

	public Vector3 GroundNormal => _groundNormal;

	public Vector3 CurrentMovementInput => _movementInput.Value;

	public float CurrentHeadVerticalRotation => _headVerticalRotation.Value;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void SetRotation(Vector2 rotation)
	{
		_headVerticalRotation.Value = rotation.X;
		_horizontalRotation.Value = rotation.Y;
	}

	public void ResetRotation(Vector3 globalRotation)
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			_headVerticalRotation.Value = 0f;
			_horizontalRotation.Value = globalRotation.Y;
		}
	}

	public override void _Ready()
	{
		base._Ready();
		Entity.NetworkComponent.RegisterVar(_isSitting);
		Entity.NetworkComponent.RegisterVar(_hasMovementInput);
		Entity.NetworkComponent.RegisterVar(_headVerticalRotation, NetworkMessageSendOption.Unreliable);
		Entity.NetworkComponent.RegisterVar(_horizontalRotation, NetworkMessageSendOption.Unreliable);
		Entity.NetworkComponent.RegisterVar(_movementInput);
		Entity.NetworkComponent.RegisterVar(_groundMaterialId);
		Entity.NetworkComponent.RegisterVar(_hasGroundMaterial);
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
		_isSitting.OnValueChanged += delegate(bool value)
		{
			GetEntity<RigidBody3D>().Freeze = value;
			Entity.PlayerAnimationComponent.SetSitting(value);
		};
		RigidBody3D entity = GetEntity<RigidBody3D>();
		_physicsMaterial = (PhysicsMaterial)entity.GetPhysicsMaterialOverride().Duplicate();
		entity.SetPhysicsMaterialOverride(_physicsMaterial);
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 129)
		{
			Jump();
		}
		if (eventId == 132)
		{
			DigPlayerFree(eventData.GetEvent<NetworkEvent<Vector3>>().Value);
		}
	}

	public void OnStart()
	{
		RigidBody3D entity = GetEntity<RigidBody3D>();
		_localHeadOffset = Head.GlobalPosition - entity.GlobalPosition;
		_initialCollisionLayer = entity.CollisionLayer;
		_initialCollisionMask = entity.CollisionMask;
		_speed = BaseSpeed;
	}

	public void OnDestroy()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	[DebugAction("Player")]
	[DebugConsoleCommand(null, null)]
	public void AddKnockback(float power = 10f)
	{
		RigidBody3DEntity entity = GetEntity<RigidBody3DEntity>();
		Vector3 vector = default(Vector3);
		vector.X = (float)GD.RandRange(-1.0, 1.0);
		vector.Y = (float)GD.RandRange(0.0, 1.0);
		vector.Z = (float)GD.RandRange(-1.0, 1.0);
		entity.ApplyCentralImpulseSafe(vector.Normalized() * power);
		entity.PlayerUnconsciousComponent.SetUnconsciousFor(3f);
	}

	public void RotateLookRotation(Basis basis)
	{
		float num = Mathf.Atan2(basis.Z.X, basis.Z.Z);
		_horizontalRotation.Value += num;
	}

	public void SetVerticalRotation(float verticalRotation)
	{
		_headVerticalRotation.Value = verticalRotation;
	}

	[DebugAction("Player")]
	public void SpawnFreeFlyCamera()
	{
		_freeFlyCamera = Network.ComponentManager.SpawnNetworkPrefab(DebugMappingManager.Instance.FreeFlyCameraPrefab).RootNode as FreeFlyCamera;
		_freeFlyCamera.GlobalPosition = GetEntity<RigidBody3DEntity>().GlobalPosition + Vector3.Up * 1.5f;
		_freeFlyCamera.CurrentRotation = new Vector2(Camera.GlobalRotationDegrees.X, Camera.GlobalRotationDegrees.Y + 180f);
		ProcessMovementInput = false;
		ProcessRotationInput = false;
		FreeFlyCamera freeFlyCamera = _freeFlyCamera;
		freeFlyCamera.OnDestroyed = (Action)Delegate.Combine(freeFlyCamera.OnDestroyed, (Action)delegate
		{
			ProcessMovementInput = true;
			ProcessRotationInput = true;
		});
	}

	public override void _PhysicsProcess(double delta)
	{
		CheckOnFloor();
		if (Entity.NetworkComponent.HasAuthority() && Debugger.IsAttached && !_freeFlyCamera.IsValid() && Input.IsActionJustPressed(InputActions.DebugToggleFreeflycam))
		{
			SpawnFreeFlyCamera();
		}
		RigidBody3D entity = GetEntity<RigidBody3D>();
		if (Entity.NetworkComponent.HasAuthority())
		{
			if (WorldEntity.Instance.IsValid() && WorldEntity.Instance.IsHub && entity.GlobalPosition.Y < 0.1f)
			{
				entity.GlobalPosition = new Vector3(entity.GlobalPosition.X, 3f, entity.GlobalPosition.Z);
			}
			_hasMovementInput.Value = HasMovementInput();
		}
		Vector2 inputDir = Vector2.Zero;
		if (Entity.NetworkComponent.HasAuthority() && IsAllowedToMove() && ProcessRotationInput)
		{
			inputDir = Input.GetVector(InputActions.MoveLeft, InputActions.MoveRight, InputActions.MoveBackward, InputActions.MoveForward);
			ProcessLookInput(delta);
		}
		HandleGravityMovement(delta, inputDir);
		if (Entity.NetworkComponent.HasAuthority())
		{
			entity.GlobalRotation = new Vector3(entity.GlobalRotation.X, _horizontalRotation, entity.GlobalRotation.Z);
		}
		HeadRotationBone.Rotation = new Vector3(_headVerticalRotation.Value, 0f, 0f);
		if (ProcessRotationInput)
		{
			if (_timeSinceLastUnconscious < 0.5f)
			{
				_timeSinceLastUnconscious += (float)delta;
			}
			float weight = Mathf.Clamp(_timeSinceLastUnconscious / StandupLerpDuration, 0f, 1f);
			Basis target = Basis.FromEuler(new Vector3(_headVerticalRotation.Value, _horizontalRotation, 0f), EulerOrder.Yxz).Orthonormalized();
			Basis basis = Head.GlobalBasis.Orthonormalized().Slerp(target, weight);
			if (basis.GetEuler(EulerOrder.Yxz).IsFinite())
			{
				Head.GlobalRotation = basis.GetEuler(EulerOrder.Yxz);
			}
			Vector3 to = entity.GlobalPosition + Basis.FromEuler(new Vector3(0f, _horizontalRotation, 0f), EulerOrder.Yxz) * _localHeadOffset;
			Vector3 globalPosition = Head.GlobalPosition.Lerp(to, weight);
			if (globalPosition.IsFinite())
			{
				Head.GlobalPosition = globalPosition;
			}
		}
		else
		{
			_timeSinceLastUnconscious = 0f;
			Vector3 globalPosition2 = Head.GlobalPosition.Lerp(HeadBone.GlobalPosition, (float)delta * 2f);
			if (globalPosition2.IsFinite())
			{
				Head.GlobalPosition = globalPosition2;
			}
			Basis basis2 = HeadBone.GlobalTransform.Basis.Orthonormalized();
			Vector3 euler = Head.GlobalBasis.Orthonormalized().GetEuler(EulerOrder.Yxz);
			Vector3 euler2 = basis2.GetEuler(EulerOrder.Yxz);
			float num = (float)delta * 2f;
			float num2 = 1f;
			Vector3 globalRotation = new Vector3(Mathf.LerpAngle(euler.X, euler2.X, num), Mathf.LerpAngle(euler.Y, euler2.Y, num), Mathf.LerpAngle(euler.Z, euler2.Z, num * num2));
			if (globalRotation.IsFinite())
			{
				Head.GlobalRotation = globalRotation;
			}
		}
	}

	private static bool IsAllowedToMove()
	{
		if (!LoadingScreenManager.Instance.IsVisible)
		{
			return !InputManager.IsCursorVisible;
		}
		return false;
	}

	public bool HasMovementInput()
	{
		if (!Entity.NetworkComponent.HasAuthority())
		{
			return _hasMovementInput.Value;
		}
		return Input.GetVector(InputActions.MoveLeft, InputActions.MoveRight, InputActions.MoveBackward, InputActions.MoveForward).LengthSquared() > 0.01f;
	}

	public override void _Input(InputEvent @event)
	{
		if (Entity.NetworkComponent.HasAuthority() && IsAllowedToMove() && @event is InputEventMouseMotion inputEventMouseMotion && ProcessRotationInput)
		{
			Vector2 delta = inputEventMouseMotion.ScreenRelative * MouseSensitivity * SettingsManager.Current.Input.MouseSensitivity;
			if (SettingsManager.Current.Input.InvertXAxis)
			{
				delta.X *= -1f;
			}
			if (SettingsManager.Current.Input.InvertYAxis)
			{
				delta.Y *= -1f;
			}
			ApplyLookDelta(delta);
		}
	}

	public void SetSitting(Node3D snapTransform, bool sitting)
	{
		RigidBody3D entity = GetEntity<RigidBody3D>();
		if (Entity.NetworkComponent.HasAuthority())
		{
			if (sitting)
			{
				entity.GlobalPosition = snapTransform.GlobalPosition;
				entity.GlobalRotation = snapTransform.GlobalRotation;
			}
			else
			{
				entity.GlobalRotationDegrees = new Vector3(0f, entity.GlobalRotationDegrees.Y, entity.GlobalRotationDegrees.Z);
			}
			WaitFrameJob.Create(delegate
			{
				_isSitting.Value = sitting;
			}, 1uL);
		}
	}

	private void ProcessLookInput(double delta)
	{
		Vector2 vector = Input.GetVector(InputActions.LookLeft, InputActions.LookRight, InputActions.LookUp, InputActions.LookDown);
		if (SettingsManager.Current.Input.InvertXAxis)
		{
			vector.X *= -1f;
		}
		if (SettingsManager.Current.Input.InvertYAxis)
		{
			vector.Y *= -1f;
		}
		if (vector.LengthSquared() > 0.0001f)
		{
			ApplyLookDelta(vector * ControllerLookSensitivity * (float)delta * SettingsManager.Current.Input.GamepadCameraSensitivity);
		}
	}

	private void ApplyLookDelta(Vector2 delta)
	{
		_horizontalRotation.Value -= delta.X;
		_headVerticalRotation.Value = Mathf.Clamp(_headVerticalRotation.Value + delta.Y, -1.5607964f, 1.5607964f);
	}

	private void CheckForBuriedWhenDead()
	{
		if (!ProceduralCaveComponent.Instance.IsValid() || ProceduralCaveComponent.Instance.VoxelField == null)
		{
			return;
		}
		byte materialId = 0;
		RigidBody3D entity = GetEntity<RigidBody3D>();
		ProceduralCaveComponent.Instance.VoxelField.RaycastMaterialId(entity.GlobalPosition + Vector3.Up * 0.05f, Vector3.Down * 0.1f, out materialId, out var _, out var _);
		Vector3 position = entity.GlobalPosition + Vector3.Up * (Entity as Player).PlayerHeight * 0.5f;
		VoxelData voxelData = ProceduralCaveComponent.Instance.VoxelField.SampleField(position.X, position.Y, position.Z);
		if (!_isGrounded && voxelData.density < 0f && !Entity.ChunkPhysicsObjectComponent.IsCurrentlyWaitingForLoad)
		{
			entity.LinearVelocity = Vector3.Zero;
			entity.AngularVelocity = Vector3.Zero;
			VoxelChunk3DComponent chunkAtWorldPosition = ProceduralCaveComponent.Instance.VoxelField.GetChunkAtWorldPosition(position);
			if (chunkAtWorldPosition != null && !chunkAtWorldPosition.IsDirtyOrWaiting && Time.GetTicksMsec() - _timeOfLastPlayerDigOut > 1000)
			{
				_timeOfLastPlayerDigOut = Time.GetTicksMsec();
				DigPlayerFree(position);
			}
		}
	}

	private void HandleGravityMovement(double delta, Vector2 inputDir)
	{
		RigidBody3D entity = GetEntity<RigidBody3D>();
		if (_timeSinceLastJump < 10f)
		{
			_timeSinceLastJump += (float)delta;
		}
		if (Entity.NetworkComponent.HasAuthority() && Entity.PlayerUnconsciousComponent.IsValid() && Entity.PlayerUnconsciousComponent.IsUnconscious)
		{
			CheckForBuriedWhenDead();
		}
		if (!ProcessMovementInput)
		{
			_sprintToggle = false;
			_movementInputDuration = 0f;
			if (Entity.NetworkComponent.HasAuthority())
			{
				_movementInput.Value = Vector3.Zero;
			}
			_physicsMaterial.Friction = InputDisabledFriction;
			return;
		}
		float num = 1f;
		float num2 = 1f;
		bool flag = false;
		byte materialId = 0;
		if (!Entity.NetworkComponent.HasAuthority())
		{
			flag = _hasGroundMaterial.Value;
			materialId = _groundMaterialId.Value;
		}
		else if (ProceduralCaveComponent.Instance.IsValid() && ProceduralCaveComponent.Instance.VoxelField != null)
		{
			flag = ProceduralCaveComponent.Instance.VoxelField.RaycastMaterialId(entity.GlobalPosition + Vector3.Up * 0.05f, Vector3.Down * 0.1f, out materialId, out var _, out var _);
			_hasGroundMaterial.Value = flag;
			_groundMaterialId.Value = materialId;
			Vector3 position = entity.GlobalPosition + Vector3.Up * (Entity as Player).PlayerHeight * 0.5f;
			VoxelData voxelData = ProceduralCaveComponent.Instance.VoxelField.SampleField(position.X, position.Y, position.Z);
			if (!_isGrounded && voxelData.density < 0f && !Entity.ChunkPhysicsObjectComponent.IsCurrentlyWaitingForLoad)
			{
				entity.LinearVelocity = Vector3.Zero;
				entity.AngularVelocity = Vector3.Zero;
				VoxelChunk3DComponent chunkAtWorldPosition = ProceduralCaveComponent.Instance.VoxelField.GetChunkAtWorldPosition(position);
				if (chunkAtWorldPosition != null && !chunkAtWorldPosition.IsDirtyOrWaiting && Time.GetTicksMsec() - _timeOfLastPlayerDigOut > 1000)
				{
					_timeOfLastPlayerDigOut = Time.GetTicksMsec();
					DigPlayerFree(position);
				}
			}
		}
		if (_isGrounded)
		{
			if (ProceduralCaveComponent.Instance.IsValid())
			{
				MaterialConfig materialConfig = null;
				if (flag)
				{
					materialConfig = ProceduralCaveComponent.Instance.GetMaterialForId(materialId);
				}
				CurrentGroundMaterial = materialConfig;
				if (flag)
				{
					num = materialConfig.Friction;
					num2 = materialConfig.MovementMultiplier;
				}
			}
			_physicsMaterial.Friction = Mathf.Clamp(_groundNormal.Dot(Vector3.Up) * SlopeFrictionMultiplier, 0f, 1f) * num;
			if ((bool)_hasMovementInput)
			{
				_physicsMaterial.Friction = Mathf.Min(MovementFriction, _physicsMaterial.Friction);
			}
			else
			{
				DampLinearMovement(delta, num * NoMovementInputDrag);
			}
			if (Entity.PlayerPickaxeComponent.IsSwingingPickaxe)
			{
				DampLinearMovement(delta, num * PickaxeDrag);
			}
		}
		else
		{
			_physicsMaterial.Friction = 0f;
		}
		if (!Entity.NetworkComponent.HasAuthority() || !Camera.IsValid())
		{
			return;
		}
		float num3 = MaxMoveSpeed;
		if (HasMovementInput())
		{
			_movementInputDuration += (float)delta;
		}
		else
		{
			_movementInputDuration = 0f;
		}
		if (Input.IsActionJustPressed(InputActions.SprintToggle))
		{
			_sprintToggle = !_sprintToggle;
		}
		if (Input.IsActionPressed(InputActions.Sprint) || _sprintToggle)
		{
			_speed = SprintSpeed;
			num3 = MaxSprintSpeed;
			IsSprinting = true;
		}
		else
		{
			_speed = BaseSpeed;
			IsSprinting = false;
		}
		Vector3 movementDirectionInput = GetMovementDirectionInput(inputDir);
		float num4 = inputDir.Length();
		if (InputManager.LastInputSource == InputSource.Mouse || InputManager.LastInputSource == InputSource.Keyboard)
		{
			num4 = 1f;
		}
		_movementInput.Value = movementDirectionInput;
		if ((_isGrounded || HasCayoteTime()) && IsAllowedToMove() && Input.IsActionJustPressed(InputActions.Jump))
		{
			Jump();
		}
		Vector3 vector = new Vector3(entity.LinearVelocity.X, 0f, entity.LinearVelocity.Z);
		Vector3 force = movementDirectionInput * num4 * _speed * (float)delta * 1000f * num2;
		force *= MovementCurve.Sample(Mathf.Clamp(_movementInputDuration, 0f, 1f));
		if (vector.Length() < num3 * num4)
		{
			ApplyMovementForce(force);
			return;
		}
		float num5 = movementDirectionInput.Dot(vector.Normalized());
		if (num5 < 0f)
		{
			ApplyMovementForce(force);
			return;
		}
		Vector3 vector2 = movementDirectionInput - vector.Normalized() * num5;
		ApplyMovementForce(vector2 * _speed * (float)delta * 1000f);
	}

	public void DoOneStep(float dir)
	{
		RigidBody3DEntity entity = GetEntity<RigidBody3DEntity>();
		Vector3 movementDirectionInput = GetMovementDirectionInput(new Vector2(0f, (!(dir < 0f)) ? 1 : (-1)));
		_movementInput.Value = movementDirectionInput;
		Vector3 impulse = movementDirectionInput * _speed * 1000f * 1f * 0.015f;
		entity.ApplyCentralImpulseSafe(impulse);
	}

	private void DigPlayerFree(Vector3 position)
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			Entity.NetworkComponent.SendEvent(132, new NetworkEvent<Vector3>(position), NetworkMessageSendOption.Reliable, "Constants.EventIdDigPlayerFree");
		}
		if (ProceduralCaveComponent.Instance.IsValid() && ProceduralCaveComponent.Instance.VoxelField != null)
		{
			ProceduralCaveComponent.Instance.VoxelField.AddSphere(position, (Entity as Player).PlayerHeight, null, cut: true);
		}
	}

	public Vector3 GetMovementDirectionInput(Vector2 inputDir)
	{
		Vector3 vector = -Camera.GlobalTransform.Basis.Z.Normalized();
		Vector3 vector2 = Camera.GlobalTransform.Basis.X.Normalized();
		Vector3 vector3 = vector * inputDir.Y + vector2 * inputDir.X;
		vector3.Y = 0f;
		return vector3.Normalized();
	}

	public void Jump()
	{
		if (!CustomGameManager.GetGameSettings(CustomGameSettings.DisableJump, defaultValue: false))
		{
			RigidBody3D entity = GetEntity<RigidBody3D>();
			if (Entity.NetworkComponent.HasAuthority())
			{
				_lastOnGroundTime = 0uL;
				entity.ApplyImpulseSafe(Vector3.Up * JumpVelocity);
				Vector3 linearVelocity = entity.LinearVelocity;
				linearVelocity.Y = JumpVelocity;
				entity.LinearVelocity = linearVelocity;
				_timeSinceLastJump = 0f - CayoteTime;
				Entity.NetworkComponent.SendEvent(129, default(NetworkEvent), NetworkMessageSendOption.Reliable, "Constants.EventIdJump");
			}
			Entity.PlayerAnimationComponent.PlayJump();
			OnJump?.Invoke();
		}
	}

	private void DampLinearMovement(double delta, float damp)
	{
		RigidBody3D entity = GetEntity<RigidBody3D>();
		Vector3 linearVelocity = entity.LinearVelocity;
		linearVelocity /= 1f + damp * (float)delta;
		linearVelocity.Y = entity.LinearVelocity.Y;
		entity.LinearVelocity = linearVelocity;
		if (linearVelocity.IsFinite())
		{
			entity.LinearVelocity = linearVelocity;
			return;
		}
		Log.Error($"Error dampening linear movement of player\n{delta} {damp} {linearVelocity} {entity.LinearVelocity}", null, "C:\\Dev\\pratfall\\Project\\scripts\\gameplay\\components\\FirstPersonMovementComponent.cs", 737);
	}

	private void ApplyMovementForce(Vector3 force)
	{
		RigidBody3D entity = GetEntity<RigidBody3D>();
		if (!force.IsFinite())
		{
			Log.Error($"Error applying movement force to player\n{force}", null, "C:\\Dev\\pratfall\\Project\\scripts\\gameplay\\components\\FirstPersonMovementComponent.cs", 747);
		}
		if (_isGrounded)
		{
			float num = Mathf.Clamp(_groundNormal.Dot(Vector3.Up), 0f, 1f);
			entity.ApplyForceSafe(force * num);
		}
		else
		{
			entity.ApplyForceSafe(force * AirControlMultiplier);
		}
	}

	private bool HasCayoteTime()
	{
		if (_timeSinceLastJump <= CayoteTime)
		{
			return false;
		}
		return (float)(Time.GetTicksMsec() - _lastOnGroundTime) < CayoteTime * 1000f;
	}

	public void CheckOnFloor()
	{
		_groundNormal = FloorCast.GetCollisionNormal();
		_isGrounded = FloorCast.IsColliding();
		if (_isGrounded)
		{
			_lastOnGroundTime = Time.GetTicksMsec();
		}
	}

	[DebugAction("Player")]
	public void CheatSprintSpeed()
	{
		SprintSpeed = 1000f;
		MaxSprintSpeed = 20f;
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(28)
		{
			new MethodInfo(MethodName.SetRotation, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "rotation", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.ResetRotation, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "globalRotation", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.AddKnockback, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "power", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.RotateLookRotation, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Basis, "basis", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SetVerticalRotation, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "verticalRotation", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SpawnFreeFlyCamera, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._PhysicsProcess, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.IsAllowedToMove, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, null, null),
			new MethodInfo(MethodName.HasMovementInput, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Input, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "event", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(MethodName.SetSitting, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "snapTransform", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false),
				new PropertyInfo(Variant.Type.Bool, "sitting", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.ProcessLookInput, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.ApplyLookDelta, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.CheckForBuriedWhenDead, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.HandleGravityMovement, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector2, "inputDir", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.DoOneStep, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dir", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.DigPlayerFree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "position", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.GetMovementDirectionInput, new PropertyInfo(Variant.Type.Vector3, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "inputDir", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.Jump, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.DampLinearMovement, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "damp", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.ApplyMovementForce, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "force", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.HasCayoteTime, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.CheckOnFloor, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.CheatSprintSpeed, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Notification, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "what", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.SetRotation && args.Count == 1)
		{
			SetRotation(VariantUtils.ConvertTo<Vector2>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ResetRotation && args.Count == 1)
		{
			ResetRotation(VariantUtils.ConvertTo<Vector3>(in args[0]));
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
		if (method == MethodName.OnDestroy && args.Count == 0)
		{
			OnDestroy();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.AddKnockback && args.Count == 1)
		{
			AddKnockback(VariantUtils.ConvertTo<float>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.RotateLookRotation && args.Count == 1)
		{
			RotateLookRotation(VariantUtils.ConvertTo<Basis>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetVerticalRotation && args.Count == 1)
		{
			SetVerticalRotation(VariantUtils.ConvertTo<float>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SpawnFreeFlyCamera && args.Count == 0)
		{
			SpawnFreeFlyCamera();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._PhysicsProcess && args.Count == 1)
		{
			_PhysicsProcess(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.IsAllowedToMove && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<bool>(IsAllowedToMove());
			return true;
		}
		if (method == MethodName.HasMovementInput && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<bool>(HasMovementInput());
			return true;
		}
		if (method == MethodName._Input && args.Count == 1)
		{
			_Input(VariantUtils.ConvertTo<InputEvent>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetSitting && args.Count == 2)
		{
			SetSitting(VariantUtils.ConvertTo<Node3D>(in args[0]), VariantUtils.ConvertTo<bool>(in args[1]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ProcessLookInput && args.Count == 1)
		{
			ProcessLookInput(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ApplyLookDelta && args.Count == 1)
		{
			ApplyLookDelta(VariantUtils.ConvertTo<Vector2>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.CheckForBuriedWhenDead && args.Count == 0)
		{
			CheckForBuriedWhenDead();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.HandleGravityMovement && args.Count == 2)
		{
			HandleGravityMovement(VariantUtils.ConvertTo<double>(in args[0]), VariantUtils.ConvertTo<Vector2>(in args[1]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.DoOneStep && args.Count == 1)
		{
			DoOneStep(VariantUtils.ConvertTo<float>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.DigPlayerFree && args.Count == 1)
		{
			DigPlayerFree(VariantUtils.ConvertTo<Vector3>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GetMovementDirectionInput && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<Vector3>(GetMovementDirectionInput(VariantUtils.ConvertTo<Vector2>(in args[0])));
			return true;
		}
		if (method == MethodName.Jump && args.Count == 0)
		{
			Jump();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.DampLinearMovement && args.Count == 2)
		{
			DampLinearMovement(VariantUtils.ConvertTo<double>(in args[0]), VariantUtils.ConvertTo<float>(in args[1]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ApplyMovementForce && args.Count == 1)
		{
			ApplyMovementForce(VariantUtils.ConvertTo<Vector3>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.HasCayoteTime && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<bool>(HasCayoteTime());
			return true;
		}
		if (method == MethodName.CheckOnFloor && args.Count == 0)
		{
			CheckOnFloor();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.CheatSprintSpeed && args.Count == 0)
		{
			CheatSprintSpeed();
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
		if (method == MethodName.IsAllowedToMove && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<bool>(IsAllowedToMove());
			return true;
		}
		ret = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName.SetRotation)
		{
			return true;
		}
		if (method == MethodName.ResetRotation)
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
		if (method == MethodName.OnDestroy)
		{
			return true;
		}
		if (method == MethodName.AddKnockback)
		{
			return true;
		}
		if (method == MethodName.RotateLookRotation)
		{
			return true;
		}
		if (method == MethodName.SetVerticalRotation)
		{
			return true;
		}
		if (method == MethodName.SpawnFreeFlyCamera)
		{
			return true;
		}
		if (method == MethodName._PhysicsProcess)
		{
			return true;
		}
		if (method == MethodName.IsAllowedToMove)
		{
			return true;
		}
		if (method == MethodName.HasMovementInput)
		{
			return true;
		}
		if (method == MethodName._Input)
		{
			return true;
		}
		if (method == MethodName.SetSitting)
		{
			return true;
		}
		if (method == MethodName.ProcessLookInput)
		{
			return true;
		}
		if (method == MethodName.ApplyLookDelta)
		{
			return true;
		}
		if (method == MethodName.CheckForBuriedWhenDead)
		{
			return true;
		}
		if (method == MethodName.HandleGravityMovement)
		{
			return true;
		}
		if (method == MethodName.DoOneStep)
		{
			return true;
		}
		if (method == MethodName.DigPlayerFree)
		{
			return true;
		}
		if (method == MethodName.GetMovementDirectionInput)
		{
			return true;
		}
		if (method == MethodName.Jump)
		{
			return true;
		}
		if (method == MethodName.DampLinearMovement)
		{
			return true;
		}
		if (method == MethodName.ApplyMovementForce)
		{
			return true;
		}
		if (method == MethodName.HasCayoteTime)
		{
			return true;
		}
		if (method == MethodName.CheckOnFloor)
		{
			return true;
		}
		if (method == MethodName.CheatSprintSpeed)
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
		if (name == PropertyName.ProcessMovementInput)
		{
			ProcessMovementInput = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.ProcessRotationInput)
		{
			ProcessRotationInput = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.FloorCast)
		{
			FloorCast = VariantUtils.ConvertTo<RayCast3D>(in value);
			return true;
		}
		if (name == PropertyName.Head)
		{
			Head = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.Camera)
		{
			Camera = VariantUtils.ConvertTo<Camera3D>(in value);
			return true;
		}
		if (name == PropertyName.HeadBone)
		{
			HeadBone = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.HeadRotationBone)
		{
			HeadRotationBone = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.BaseSpeed)
		{
			BaseSpeed = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.SprintSpeed)
		{
			SprintSpeed = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.MaxMoveSpeed)
		{
			MaxMoveSpeed = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.MaxSprintSpeed)
		{
			MaxSprintSpeed = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.MouseSensitivity)
		{
			MouseSensitivity = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.ControllerLookSensitivity)
		{
			ControllerLookSensitivity = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.JumpVelocity)
		{
			JumpVelocity = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.BodyRotationMinAngle)
		{
			BodyRotationMinAngle = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.BodyRotationSpeed)
		{
			BodyRotationSpeed = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.LinearDampingUnderWater)
		{
			LinearDampingUnderWater = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.LinearDampingAboveWater)
		{
			LinearDampingAboveWater = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.CayoteTime)
		{
			CayoteTime = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.StandupLerpDuration)
		{
			StandupLerpDuration = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.MovementCurve)
		{
			MovementCurve = VariantUtils.ConvertTo<Curve>(in value);
			return true;
		}
		if (name == PropertyName.SlopeFrictionMultiplier)
		{
			SlopeFrictionMultiplier = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.MovementFriction)
		{
			MovementFriction = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.InputDisabledFriction)
		{
			InputDisabledFriction = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.AirControlMultiplier)
		{
			AirControlMultiplier = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.NoMovementInputDrag)
		{
			NoMovementInputDrag = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.PickaxeDrag)
		{
			PickaxeDrag = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.IsSprinting)
		{
			IsSprinting = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.CurrentGroundMaterial)
		{
			CurrentGroundMaterial = VariantUtils.ConvertTo<MaterialConfig>(in value);
			return true;
		}
		if (name == PropertyName.AddedSpeed)
		{
			AddedSpeed = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._gravity)
		{
			_gravity = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._speed)
		{
			_speed = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._initialCollisionMask)
		{
			_initialCollisionMask = VariantUtils.ConvertTo<uint>(in value);
			return true;
		}
		if (name == PropertyName._initialCollisionLayer)
		{
			_initialCollisionLayer = VariantUtils.ConvertTo<uint>(in value);
			return true;
		}
		if (name == PropertyName._sprintToggle)
		{
			_sprintToggle = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._isGrounded)
		{
			_isGrounded = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._lastOnGroundTime)
		{
			_lastOnGroundTime = VariantUtils.ConvertTo<ulong>(in value);
			return true;
		}
		if (name == PropertyName._timeSinceLastJump)
		{
			_timeSinceLastJump = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._groundNormal)
		{
			_groundNormal = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == PropertyName._lastPosition)
		{
			_lastPosition = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == PropertyName._currentGroundFriction)
		{
			_currentGroundFriction = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._localHeadOffset)
		{
			_localHeadOffset = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == PropertyName._timeSinceLastUnconscious)
		{
			_timeSinceLastUnconscious = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._movementInputDuration)
		{
			_movementInputDuration = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._physicsMaterial)
		{
			_physicsMaterial = VariantUtils.ConvertTo<PhysicsMaterial>(in value);
			return true;
		}
		if (name == PropertyName._timeOfLastPlayerDigOut)
		{
			_timeOfLastPlayerDigOut = VariantUtils.ConvertTo<ulong>(in value);
			return true;
		}
		if (name == PropertyName._freeFlyCamera)
		{
			_freeFlyCamera = VariantUtils.ConvertTo<FreeFlyCamera>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		bool from;
		if (name == PropertyName.ProcessMovementInput)
		{
			from = ProcessMovementInput;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == PropertyName.ProcessRotationInput)
		{
			from = ProcessRotationInput;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == PropertyName.IsGrounded)
		{
			from = IsGrounded;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		Vector3 from2;
		if (name == PropertyName.GroundNormal)
		{
			from2 = GroundNormal;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == PropertyName.CurrentMovementInput)
		{
			from2 = CurrentMovementInput;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == PropertyName.CurrentHeadVerticalRotation)
		{
			value = VariantUtils.CreateFrom<float>(CurrentHeadVerticalRotation);
			return true;
		}
		if (name == PropertyName.FloorCast)
		{
			value = VariantUtils.CreateFrom(in FloorCast);
			return true;
		}
		if (name == PropertyName.Head)
		{
			value = VariantUtils.CreateFrom(in Head);
			return true;
		}
		if (name == PropertyName.Camera)
		{
			value = VariantUtils.CreateFrom(in Camera);
			return true;
		}
		if (name == PropertyName.HeadBone)
		{
			value = VariantUtils.CreateFrom(in HeadBone);
			return true;
		}
		if (name == PropertyName.HeadRotationBone)
		{
			value = VariantUtils.CreateFrom(in HeadRotationBone);
			return true;
		}
		if (name == PropertyName.BaseSpeed)
		{
			value = VariantUtils.CreateFrom(in BaseSpeed);
			return true;
		}
		if (name == PropertyName.SprintSpeed)
		{
			value = VariantUtils.CreateFrom(in SprintSpeed);
			return true;
		}
		if (name == PropertyName.MaxMoveSpeed)
		{
			value = VariantUtils.CreateFrom(in MaxMoveSpeed);
			return true;
		}
		if (name == PropertyName.MaxSprintSpeed)
		{
			value = VariantUtils.CreateFrom(in MaxSprintSpeed);
			return true;
		}
		if (name == PropertyName.MouseSensitivity)
		{
			value = VariantUtils.CreateFrom(in MouseSensitivity);
			return true;
		}
		if (name == PropertyName.ControllerLookSensitivity)
		{
			value = VariantUtils.CreateFrom(in ControllerLookSensitivity);
			return true;
		}
		if (name == PropertyName.JumpVelocity)
		{
			value = VariantUtils.CreateFrom(in JumpVelocity);
			return true;
		}
		if (name == PropertyName.BodyRotationMinAngle)
		{
			value = VariantUtils.CreateFrom(in BodyRotationMinAngle);
			return true;
		}
		if (name == PropertyName.BodyRotationSpeed)
		{
			value = VariantUtils.CreateFrom(in BodyRotationSpeed);
			return true;
		}
		if (name == PropertyName.LinearDampingUnderWater)
		{
			value = VariantUtils.CreateFrom(in LinearDampingUnderWater);
			return true;
		}
		if (name == PropertyName.LinearDampingAboveWater)
		{
			value = VariantUtils.CreateFrom(in LinearDampingAboveWater);
			return true;
		}
		if (name == PropertyName.CayoteTime)
		{
			value = VariantUtils.CreateFrom(in CayoteTime);
			return true;
		}
		if (name == PropertyName.StandupLerpDuration)
		{
			value = VariantUtils.CreateFrom(in StandupLerpDuration);
			return true;
		}
		if (name == PropertyName.MovementCurve)
		{
			value = VariantUtils.CreateFrom(in MovementCurve);
			return true;
		}
		if (name == PropertyName.SlopeFrictionMultiplier)
		{
			value = VariantUtils.CreateFrom(in SlopeFrictionMultiplier);
			return true;
		}
		if (name == PropertyName.MovementFriction)
		{
			value = VariantUtils.CreateFrom(in MovementFriction);
			return true;
		}
		if (name == PropertyName.InputDisabledFriction)
		{
			value = VariantUtils.CreateFrom(in InputDisabledFriction);
			return true;
		}
		if (name == PropertyName.AirControlMultiplier)
		{
			value = VariantUtils.CreateFrom(in AirControlMultiplier);
			return true;
		}
		if (name == PropertyName.NoMovementInputDrag)
		{
			value = VariantUtils.CreateFrom(in NoMovementInputDrag);
			return true;
		}
		if (name == PropertyName.PickaxeDrag)
		{
			value = VariantUtils.CreateFrom(in PickaxeDrag);
			return true;
		}
		if (name == PropertyName.IsSprinting)
		{
			value = VariantUtils.CreateFrom(in IsSprinting);
			return true;
		}
		if (name == PropertyName.CurrentGroundMaterial)
		{
			value = VariantUtils.CreateFrom(in CurrentGroundMaterial);
			return true;
		}
		if (name == PropertyName.AddedSpeed)
		{
			value = VariantUtils.CreateFrom(in AddedSpeed);
			return true;
		}
		if (name == PropertyName._gravity)
		{
			value = VariantUtils.CreateFrom(in _gravity);
			return true;
		}
		if (name == PropertyName._speed)
		{
			value = VariantUtils.CreateFrom(in _speed);
			return true;
		}
		if (name == PropertyName._initialCollisionMask)
		{
			value = VariantUtils.CreateFrom(in _initialCollisionMask);
			return true;
		}
		if (name == PropertyName._initialCollisionLayer)
		{
			value = VariantUtils.CreateFrom(in _initialCollisionLayer);
			return true;
		}
		if (name == PropertyName._sprintToggle)
		{
			value = VariantUtils.CreateFrom(in _sprintToggle);
			return true;
		}
		if (name == PropertyName._isGrounded)
		{
			value = VariantUtils.CreateFrom(in _isGrounded);
			return true;
		}
		if (name == PropertyName._lastOnGroundTime)
		{
			value = VariantUtils.CreateFrom(in _lastOnGroundTime);
			return true;
		}
		if (name == PropertyName._timeSinceLastJump)
		{
			value = VariantUtils.CreateFrom(in _timeSinceLastJump);
			return true;
		}
		if (name == PropertyName._groundNormal)
		{
			value = VariantUtils.CreateFrom(in _groundNormal);
			return true;
		}
		if (name == PropertyName._lastPosition)
		{
			value = VariantUtils.CreateFrom(in _lastPosition);
			return true;
		}
		if (name == PropertyName._currentGroundFriction)
		{
			value = VariantUtils.CreateFrom(in _currentGroundFriction);
			return true;
		}
		if (name == PropertyName._localHeadOffset)
		{
			value = VariantUtils.CreateFrom(in _localHeadOffset);
			return true;
		}
		if (name == PropertyName._timeSinceLastUnconscious)
		{
			value = VariantUtils.CreateFrom(in _timeSinceLastUnconscious);
			return true;
		}
		if (name == PropertyName._movementInputDuration)
		{
			value = VariantUtils.CreateFrom(in _movementInputDuration);
			return true;
		}
		if (name == PropertyName._physicsMaterial)
		{
			value = VariantUtils.CreateFrom(in _physicsMaterial);
			return true;
		}
		if (name == PropertyName._timeOfLastPlayerDigOut)
		{
			value = VariantUtils.CreateFrom(in _timeOfLastPlayerDigOut);
			return true;
		}
		if (name == PropertyName._freeFlyCamera)
		{
			value = VariantUtils.CreateFrom(in _freeFlyCamera);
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
			new PropertyInfo(Variant.Type.Object, PropertyName.FloorCast, PropertyHint.NodeType, "RayCast3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Head, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Camera, PropertyHint.NodeType, "Camera3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.HeadBone, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.HeadRotationBone, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Nil, "Settings", PropertyHint.None, "", PropertyUsageFlags.Group, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.BaseSpeed, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.SprintSpeed, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.MaxMoveSpeed, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.MaxSprintSpeed, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.MouseSensitivity, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.ControllerLookSensitivity, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.JumpVelocity, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.BodyRotationMinAngle, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.BodyRotationSpeed, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.LinearDampingUnderWater, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.LinearDampingAboveWater, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.CayoteTime, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.StandupLerpDuration, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.MovementCurve, PropertyHint.ResourceType, "Curve", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.SlopeFrictionMultiplier, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.MovementFriction, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.InputDisabledFriction, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.AirControlMultiplier, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.NoMovementInputDrag, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.PickaxeDrag, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.ProcessMovementInput, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName.ProcessRotationInput, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName.IsGrounded, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName.IsSprinting, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, PropertyName.GroundNormal, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName.CurrentGroundMaterial, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName.AddedSpeed, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, PropertyName.CurrentMovementInput, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName.CurrentHeadVerticalRotation, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._gravity, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._speed, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName._initialCollisionMask, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName._initialCollisionLayer, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName._sprintToggle, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName._isGrounded, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName._lastOnGroundTime, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._timeSinceLastJump, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, PropertyName._groundNormal, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, PropertyName._lastPosition, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._currentGroundFriction, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, PropertyName._localHeadOffset, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._timeSinceLastUnconscious, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._movementInputDuration, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._physicsMaterial, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName._timeOfLastPlayerDigOut, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._freeFlyCamera, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.ProcessMovementInput, Variant.From<bool>(ProcessMovementInput));
		info.AddProperty(PropertyName.ProcessRotationInput, Variant.From<bool>(ProcessRotationInput));
		info.AddProperty(PropertyName.FloorCast, Variant.From(in FloorCast));
		info.AddProperty(PropertyName.Head, Variant.From(in Head));
		info.AddProperty(PropertyName.Camera, Variant.From(in Camera));
		info.AddProperty(PropertyName.HeadBone, Variant.From(in HeadBone));
		info.AddProperty(PropertyName.HeadRotationBone, Variant.From(in HeadRotationBone));
		info.AddProperty(PropertyName.BaseSpeed, Variant.From(in BaseSpeed));
		info.AddProperty(PropertyName.SprintSpeed, Variant.From(in SprintSpeed));
		info.AddProperty(PropertyName.MaxMoveSpeed, Variant.From(in MaxMoveSpeed));
		info.AddProperty(PropertyName.MaxSprintSpeed, Variant.From(in MaxSprintSpeed));
		info.AddProperty(PropertyName.MouseSensitivity, Variant.From(in MouseSensitivity));
		info.AddProperty(PropertyName.ControllerLookSensitivity, Variant.From(in ControllerLookSensitivity));
		info.AddProperty(PropertyName.JumpVelocity, Variant.From(in JumpVelocity));
		info.AddProperty(PropertyName.BodyRotationMinAngle, Variant.From(in BodyRotationMinAngle));
		info.AddProperty(PropertyName.BodyRotationSpeed, Variant.From(in BodyRotationSpeed));
		info.AddProperty(PropertyName.LinearDampingUnderWater, Variant.From(in LinearDampingUnderWater));
		info.AddProperty(PropertyName.LinearDampingAboveWater, Variant.From(in LinearDampingAboveWater));
		info.AddProperty(PropertyName.CayoteTime, Variant.From(in CayoteTime));
		info.AddProperty(PropertyName.StandupLerpDuration, Variant.From(in StandupLerpDuration));
		info.AddProperty(PropertyName.MovementCurve, Variant.From(in MovementCurve));
		info.AddProperty(PropertyName.SlopeFrictionMultiplier, Variant.From(in SlopeFrictionMultiplier));
		info.AddProperty(PropertyName.MovementFriction, Variant.From(in MovementFriction));
		info.AddProperty(PropertyName.InputDisabledFriction, Variant.From(in InputDisabledFriction));
		info.AddProperty(PropertyName.AirControlMultiplier, Variant.From(in AirControlMultiplier));
		info.AddProperty(PropertyName.NoMovementInputDrag, Variant.From(in NoMovementInputDrag));
		info.AddProperty(PropertyName.PickaxeDrag, Variant.From(in PickaxeDrag));
		info.AddProperty(PropertyName.IsSprinting, Variant.From(in IsSprinting));
		info.AddProperty(PropertyName.CurrentGroundMaterial, Variant.From(in CurrentGroundMaterial));
		info.AddProperty(PropertyName.AddedSpeed, Variant.From(in AddedSpeed));
		info.AddProperty(PropertyName._gravity, Variant.From(in _gravity));
		info.AddProperty(PropertyName._speed, Variant.From(in _speed));
		info.AddProperty(PropertyName._initialCollisionMask, Variant.From(in _initialCollisionMask));
		info.AddProperty(PropertyName._initialCollisionLayer, Variant.From(in _initialCollisionLayer));
		info.AddProperty(PropertyName._sprintToggle, Variant.From(in _sprintToggle));
		info.AddProperty(PropertyName._isGrounded, Variant.From(in _isGrounded));
		info.AddProperty(PropertyName._lastOnGroundTime, Variant.From(in _lastOnGroundTime));
		info.AddProperty(PropertyName._timeSinceLastJump, Variant.From(in _timeSinceLastJump));
		info.AddProperty(PropertyName._groundNormal, Variant.From(in _groundNormal));
		info.AddProperty(PropertyName._lastPosition, Variant.From(in _lastPosition));
		info.AddProperty(PropertyName._currentGroundFriction, Variant.From(in _currentGroundFriction));
		info.AddProperty(PropertyName._localHeadOffset, Variant.From(in _localHeadOffset));
		info.AddProperty(PropertyName._timeSinceLastUnconscious, Variant.From(in _timeSinceLastUnconscious));
		info.AddProperty(PropertyName._movementInputDuration, Variant.From(in _movementInputDuration));
		info.AddProperty(PropertyName._physicsMaterial, Variant.From(in _physicsMaterial));
		info.AddProperty(PropertyName._timeOfLastPlayerDigOut, Variant.From(in _timeOfLastPlayerDigOut));
		info.AddProperty(PropertyName._freeFlyCamera, Variant.From(in _freeFlyCamera));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.ProcessMovementInput, out var value))
		{
			ProcessMovementInput = value.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.ProcessRotationInput, out var value2))
		{
			ProcessRotationInput = value2.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.FloorCast, out var value3))
		{
			FloorCast = value3.As<RayCast3D>();
		}
		if (info.TryGetProperty(PropertyName.Head, out var value4))
		{
			Head = value4.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.Camera, out var value5))
		{
			Camera = value5.As<Camera3D>();
		}
		if (info.TryGetProperty(PropertyName.HeadBone, out var value6))
		{
			HeadBone = value6.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.HeadRotationBone, out var value7))
		{
			HeadRotationBone = value7.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.BaseSpeed, out var value8))
		{
			BaseSpeed = value8.As<float>();
		}
		if (info.TryGetProperty(PropertyName.SprintSpeed, out var value9))
		{
			SprintSpeed = value9.As<float>();
		}
		if (info.TryGetProperty(PropertyName.MaxMoveSpeed, out var value10))
		{
			MaxMoveSpeed = value10.As<float>();
		}
		if (info.TryGetProperty(PropertyName.MaxSprintSpeed, out var value11))
		{
			MaxSprintSpeed = value11.As<float>();
		}
		if (info.TryGetProperty(PropertyName.MouseSensitivity, out var value12))
		{
			MouseSensitivity = value12.As<float>();
		}
		if (info.TryGetProperty(PropertyName.ControllerLookSensitivity, out var value13))
		{
			ControllerLookSensitivity = value13.As<float>();
		}
		if (info.TryGetProperty(PropertyName.JumpVelocity, out var value14))
		{
			JumpVelocity = value14.As<float>();
		}
		if (info.TryGetProperty(PropertyName.BodyRotationMinAngle, out var value15))
		{
			BodyRotationMinAngle = value15.As<float>();
		}
		if (info.TryGetProperty(PropertyName.BodyRotationSpeed, out var value16))
		{
			BodyRotationSpeed = value16.As<float>();
		}
		if (info.TryGetProperty(PropertyName.LinearDampingUnderWater, out var value17))
		{
			LinearDampingUnderWater = value17.As<float>();
		}
		if (info.TryGetProperty(PropertyName.LinearDampingAboveWater, out var value18))
		{
			LinearDampingAboveWater = value18.As<float>();
		}
		if (info.TryGetProperty(PropertyName.CayoteTime, out var value19))
		{
			CayoteTime = value19.As<float>();
		}
		if (info.TryGetProperty(PropertyName.StandupLerpDuration, out var value20))
		{
			StandupLerpDuration = value20.As<float>();
		}
		if (info.TryGetProperty(PropertyName.MovementCurve, out var value21))
		{
			MovementCurve = value21.As<Curve>();
		}
		if (info.TryGetProperty(PropertyName.SlopeFrictionMultiplier, out var value22))
		{
			SlopeFrictionMultiplier = value22.As<float>();
		}
		if (info.TryGetProperty(PropertyName.MovementFriction, out var value23))
		{
			MovementFriction = value23.As<float>();
		}
		if (info.TryGetProperty(PropertyName.InputDisabledFriction, out var value24))
		{
			InputDisabledFriction = value24.As<float>();
		}
		if (info.TryGetProperty(PropertyName.AirControlMultiplier, out var value25))
		{
			AirControlMultiplier = value25.As<float>();
		}
		if (info.TryGetProperty(PropertyName.NoMovementInputDrag, out var value26))
		{
			NoMovementInputDrag = value26.As<float>();
		}
		if (info.TryGetProperty(PropertyName.PickaxeDrag, out var value27))
		{
			PickaxeDrag = value27.As<float>();
		}
		if (info.TryGetProperty(PropertyName.IsSprinting, out var value28))
		{
			IsSprinting = value28.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.CurrentGroundMaterial, out var value29))
		{
			CurrentGroundMaterial = value29.As<MaterialConfig>();
		}
		if (info.TryGetProperty(PropertyName.AddedSpeed, out var value30))
		{
			AddedSpeed = value30.As<float>();
		}
		if (info.TryGetProperty(PropertyName._gravity, out var value31))
		{
			_gravity = value31.As<float>();
		}
		if (info.TryGetProperty(PropertyName._speed, out var value32))
		{
			_speed = value32.As<float>();
		}
		if (info.TryGetProperty(PropertyName._initialCollisionMask, out var value33))
		{
			_initialCollisionMask = value33.As<uint>();
		}
		if (info.TryGetProperty(PropertyName._initialCollisionLayer, out var value34))
		{
			_initialCollisionLayer = value34.As<uint>();
		}
		if (info.TryGetProperty(PropertyName._sprintToggle, out var value35))
		{
			_sprintToggle = value35.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._isGrounded, out var value36))
		{
			_isGrounded = value36.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._lastOnGroundTime, out var value37))
		{
			_lastOnGroundTime = value37.As<ulong>();
		}
		if (info.TryGetProperty(PropertyName._timeSinceLastJump, out var value38))
		{
			_timeSinceLastJump = value38.As<float>();
		}
		if (info.TryGetProperty(PropertyName._groundNormal, out var value39))
		{
			_groundNormal = value39.As<Vector3>();
		}
		if (info.TryGetProperty(PropertyName._lastPosition, out var value40))
		{
			_lastPosition = value40.As<Vector3>();
		}
		if (info.TryGetProperty(PropertyName._currentGroundFriction, out var value41))
		{
			_currentGroundFriction = value41.As<float>();
		}
		if (info.TryGetProperty(PropertyName._localHeadOffset, out var value42))
		{
			_localHeadOffset = value42.As<Vector3>();
		}
		if (info.TryGetProperty(PropertyName._timeSinceLastUnconscious, out var value43))
		{
			_timeSinceLastUnconscious = value43.As<float>();
		}
		if (info.TryGetProperty(PropertyName._movementInputDuration, out var value44))
		{
			_movementInputDuration = value44.As<float>();
		}
		if (info.TryGetProperty(PropertyName._physicsMaterial, out var value45))
		{
			_physicsMaterial = value45.As<PhysicsMaterial>();
		}
		if (info.TryGetProperty(PropertyName._timeOfLastPlayerDigOut, out var value46))
		{
			_timeOfLastPlayerDigOut = value46.As<ulong>();
		}
		if (info.TryGetProperty(PropertyName._freeFlyCamera, out var value47))
		{
			_freeFlyCamera = value47.As<FreeFlyCamera>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.FirstPersonMovementComponent;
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
