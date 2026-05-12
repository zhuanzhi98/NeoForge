using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[RequireComponent<ContactListenerComponent>]
[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/PlayerMovementSoundComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class PlayerMovementSoundComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName OnJump = "OnJump";

		public static readonly StringName GetGroundHitSound = "GetGroundHitSound";

		public static readonly StringName GetRandomFootstepSound = "GetRandomFootstepSound";

		public static readonly StringName GetGroundFootStepDecalScene = "GetGroundFootStepDecalScene";

		public static readonly StringName PlayFootStepSound = "PlayFootStepSound";

		public static readonly StringName SpawnFootStepDecal = "SpawnFootStepDecal";

		public static readonly StringName OnUpdate = "OnUpdate";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName GroundHitClip = "GroundHitClip";

		public static readonly StringName FootStepDecalScene = "FootStepDecalScene";

		public static readonly StringName FootStepDistance = "FootStepDistance";

		public static readonly StringName EnemyDetectable = "EnemyDetectable";

		public static readonly StringName FootStepSoundClip = "FootStepSoundClip";

		public static readonly StringName FootStepDuration = "FootStepDuration";

		public static readonly StringName SprintMultiplier = "SprintMultiplier";

		public static readonly StringName JumpSoundClip = "JumpSoundClip";

		public static readonly StringName LandAfterJumpSoundClip = "LandAfterJumpSoundClip";

		public static readonly StringName _footstepPool = "_footstepPool";

		public static readonly StringName _lastFootStepPosition = "_lastFootStepPosition";

		public static readonly StringName _wasJumping = "_wasJumping";

		public static readonly StringName _flipFootstepDecal = "_flipFootstepDecal";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[ExportCategory("Ground Hit")]
	[Export(PropertyHint.None, "")]
	public AudioClip GroundHitClip;

	[ExportCategory("Footsteps")]
	[Export(PropertyHint.None, "")]
	public PackedScene FootStepDecalScene;

	[Export(PropertyHint.None, "")]
	public float FootStepDistance = 0.1f;

	[Export(PropertyHint.None, "")]
	public bool EnemyDetectable = true;

	[Export(PropertyHint.None, "")]
	public AudioClip FootStepSoundClip;

	[Export(PropertyHint.None, "")]
	public float FootStepDuration = 15f;

	[Export(PropertyHint.None, "")]
	public float SprintMultiplier = 0.8f;

	[ExportCategory("Jump")]
	[Export(PropertyHint.None, "")]
	public AudioClip JumpSoundClip;

	[Export(PropertyHint.None, "")]
	public AudioClip LandAfterJumpSoundClip;

	private NodePool<Node3D> _footstepPool;

	private Vector3 _lastFootStepPosition;

	private bool _wasJumping;

	private bool _flipFootstepDecal;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		_footstepPool = new NodePool<Node3D>(FootStepDecalScene, 30);
		FirstPersonMovementComponent firstPersonMovementComponent = Entity.FirstPersonMovementComponent;
		firstPersonMovementComponent.OnJump = (Action)Delegate.Combine(firstPersonMovementComponent.OnJump, new Action(OnJump));
	}

	public void OnDestroy()
	{
		if (_footstepPool.IsValid())
		{
			_footstepPool.Destroy();
		}
		FirstPersonMovementComponent firstPersonMovementComponent = Entity.FirstPersonMovementComponent;
		firstPersonMovementComponent.OnJump = (Action)Delegate.Remove(firstPersonMovementComponent.OnJump, new Action(OnJump));
	}

	private void OnJump()
	{
		Node3D entity = GetEntity<Node3D>();
		JumpSoundClip.Play(entity.GlobalPosition);
		_wasJumping = true;
	}

	private AudioClip GetGroundHitSound()
	{
		MaterialConfig currentGroundMaterial = Entity.FirstPersonMovementComponent.CurrentGroundMaterial;
		if (currentGroundMaterial != null && currentGroundMaterial.PlayerGroundHitClip.IsValid())
		{
			return currentGroundMaterial.PlayerGroundHitClip;
		}
		return GroundHitClip;
	}

	private AudioClip GetRandomFootstepSound()
	{
		MaterialConfig currentGroundMaterial = Entity.FirstPersonMovementComponent.CurrentGroundMaterial;
		if (currentGroundMaterial != null && currentGroundMaterial.PlayerFootStepSoundClip.IsValid())
		{
			return currentGroundMaterial.PlayerFootStepSoundClip;
		}
		return FootStepSoundClip;
	}

	private PackedScene GetGroundFootStepDecalScene()
	{
		MaterialConfig currentGroundMaterial = Entity.FirstPersonMovementComponent.CurrentGroundMaterial;
		if (currentGroundMaterial != null && currentGroundMaterial.FootStepDecalScene != null)
		{
			return currentGroundMaterial.FootStepDecalScene;
		}
		return FootStepDecalScene;
	}

	private void PlayFootStepSound()
	{
		RigidBody3DEntity entity = GetEntity<RigidBody3DEntity>();
		if (!Entity.FirstPersonMovementComponent.IsValid() || !entity.Freeze)
		{
			FootStepSoundClip.Play(entity.GlobalPosition);
		}
	}

	private void SpawnFootStepDecal(bool flip)
	{
		if (LevelManager.GetActiveWorldRoot(out var worldRoot))
		{
			RigidBody3DEntity entity = GetEntity<RigidBody3DEntity>();
			Node3D footStep = _footstepPool.Get(worldRoot);
			footStep.GlobalPosition = entity.GlobalPosition;
			footStep.LookAtSafe(entity.GlobalPosition + entity.GlobalBasis.Z, entity.FirstPersonMovementComponent.GroundNormal * ((!flip) ? 1 : (-1)));
			WaitJob.Create(delegate
			{
				_footstepPool.Return(footStep, removeFromParent: true);
			}, FootStepDuration);
		}
	}

	public void OnUpdate(double delta)
	{
		RigidBody3DEntity entity = GetEntity<RigidBody3DEntity>();
		if (!Entity.FirstPersonMovementComponent.IsValid() || (Entity.FirstPersonMovementComponent.IsGrounded && Entity.FirstPersonMovementComponent.HasMovementInput()))
		{
			float num = entity.GlobalPosition.DistanceSquaredTo(_lastFootStepPosition);
			if (Entity.FirstPersonMovementComponent.IsSprinting)
			{
				num *= SprintMultiplier;
			}
			if (num >= FootStepDistance * FootStepDistance)
			{
				_lastFootStepPosition = entity.GlobalPosition;
				PlayFootStepSound();
				SpawnFootStepDecal(_flipFootstepDecal);
				_flipFootstepDecal = !_flipFootstepDecal;
			}
		}
		if (_wasJumping && Entity.FirstPersonMovementComponent.IsGrounded && entity.LinearVelocity.Y <= 0f)
		{
			_wasJumping = false;
			LandAfterJumpSoundClip.Play(entity.GlobalPosition);
		}
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(10)
		{
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnJump, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetGroundHitSound, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetRandomFootstepSound, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetGroundFootStepDecalScene, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("PackedScene"), exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.PlayFootStepSound, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SpawnFootStepDecal, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "flip", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.OnUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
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
		if (method == MethodName.OnJump && args.Count == 0)
		{
			OnJump();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GetGroundHitSound && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<AudioClip>(GetGroundHitSound());
			return true;
		}
		if (method == MethodName.GetRandomFootstepSound && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<AudioClip>(GetRandomFootstepSound());
			return true;
		}
		if (method == MethodName.GetGroundFootStepDecalScene && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<PackedScene>(GetGroundFootStepDecalScene());
			return true;
		}
		if (method == MethodName.PlayFootStepSound && args.Count == 0)
		{
			PlayFootStepSound();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SpawnFootStepDecal && args.Count == 1)
		{
			SpawnFootStepDecal(VariantUtils.ConvertTo<bool>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnUpdate && args.Count == 1)
		{
			OnUpdate(VariantUtils.ConvertTo<double>(in args[0]));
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
		if (method == MethodName.OnStart)
		{
			return true;
		}
		if (method == MethodName.OnDestroy)
		{
			return true;
		}
		if (method == MethodName.OnJump)
		{
			return true;
		}
		if (method == MethodName.GetGroundHitSound)
		{
			return true;
		}
		if (method == MethodName.GetRandomFootstepSound)
		{
			return true;
		}
		if (method == MethodName.GetGroundFootStepDecalScene)
		{
			return true;
		}
		if (method == MethodName.PlayFootStepSound)
		{
			return true;
		}
		if (method == MethodName.SpawnFootStepDecal)
		{
			return true;
		}
		if (method == MethodName.OnUpdate)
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
		if (name == PropertyName.GroundHitClip)
		{
			GroundHitClip = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.FootStepDecalScene)
		{
			FootStepDecalScene = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.FootStepDistance)
		{
			FootStepDistance = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.EnemyDetectable)
		{
			EnemyDetectable = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.FootStepSoundClip)
		{
			FootStepSoundClip = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.FootStepDuration)
		{
			FootStepDuration = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.SprintMultiplier)
		{
			SprintMultiplier = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.JumpSoundClip)
		{
			JumpSoundClip = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.LandAfterJumpSoundClip)
		{
			LandAfterJumpSoundClip = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName._footstepPool)
		{
			_footstepPool = VariantUtils.ConvertTo<NodePool<Node3D>>(in value);
			return true;
		}
		if (name == PropertyName._lastFootStepPosition)
		{
			_lastFootStepPosition = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == PropertyName._wasJumping)
		{
			_wasJumping = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._flipFootstepDecal)
		{
			_flipFootstepDecal = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.GroundHitClip)
		{
			value = VariantUtils.CreateFrom(in GroundHitClip);
			return true;
		}
		if (name == PropertyName.FootStepDecalScene)
		{
			value = VariantUtils.CreateFrom(in FootStepDecalScene);
			return true;
		}
		if (name == PropertyName.FootStepDistance)
		{
			value = VariantUtils.CreateFrom(in FootStepDistance);
			return true;
		}
		if (name == PropertyName.EnemyDetectable)
		{
			value = VariantUtils.CreateFrom(in EnemyDetectable);
			return true;
		}
		if (name == PropertyName.FootStepSoundClip)
		{
			value = VariantUtils.CreateFrom(in FootStepSoundClip);
			return true;
		}
		if (name == PropertyName.FootStepDuration)
		{
			value = VariantUtils.CreateFrom(in FootStepDuration);
			return true;
		}
		if (name == PropertyName.SprintMultiplier)
		{
			value = VariantUtils.CreateFrom(in SprintMultiplier);
			return true;
		}
		if (name == PropertyName.JumpSoundClip)
		{
			value = VariantUtils.CreateFrom(in JumpSoundClip);
			return true;
		}
		if (name == PropertyName.LandAfterJumpSoundClip)
		{
			value = VariantUtils.CreateFrom(in LandAfterJumpSoundClip);
			return true;
		}
		if (name == PropertyName._footstepPool)
		{
			value = VariantUtils.CreateFrom(in _footstepPool);
			return true;
		}
		if (name == PropertyName._lastFootStepPosition)
		{
			value = VariantUtils.CreateFrom(in _lastFootStepPosition);
			return true;
		}
		if (name == PropertyName._wasJumping)
		{
			value = VariantUtils.CreateFrom(in _wasJumping);
			return true;
		}
		if (name == PropertyName._flipFootstepDecal)
		{
			value = VariantUtils.CreateFrom(in _flipFootstepDecal);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Nil, "Ground Hit", PropertyHint.None, "", PropertyUsageFlags.Category, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.GroundHitClip, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Nil, "Footsteps", PropertyHint.None, "", PropertyUsageFlags.Category, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.FootStepDecalScene, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.FootStepDistance, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.EnemyDetectable, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.FootStepSoundClip, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.FootStepDuration, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.SprintMultiplier, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Nil, "Jump", PropertyHint.None, "", PropertyUsageFlags.Category, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.JumpSoundClip, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.LandAfterJumpSoundClip, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName._footstepPool, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, PropertyName._lastFootStepPosition, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName._wasJumping, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName._flipFootstepDecal, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.GroundHitClip, Variant.From(in GroundHitClip));
		info.AddProperty(PropertyName.FootStepDecalScene, Variant.From(in FootStepDecalScene));
		info.AddProperty(PropertyName.FootStepDistance, Variant.From(in FootStepDistance));
		info.AddProperty(PropertyName.EnemyDetectable, Variant.From(in EnemyDetectable));
		info.AddProperty(PropertyName.FootStepSoundClip, Variant.From(in FootStepSoundClip));
		info.AddProperty(PropertyName.FootStepDuration, Variant.From(in FootStepDuration));
		info.AddProperty(PropertyName.SprintMultiplier, Variant.From(in SprintMultiplier));
		info.AddProperty(PropertyName.JumpSoundClip, Variant.From(in JumpSoundClip));
		info.AddProperty(PropertyName.LandAfterJumpSoundClip, Variant.From(in LandAfterJumpSoundClip));
		info.AddProperty(PropertyName._footstepPool, Variant.From(in _footstepPool));
		info.AddProperty(PropertyName._lastFootStepPosition, Variant.From(in _lastFootStepPosition));
		info.AddProperty(PropertyName._wasJumping, Variant.From(in _wasJumping));
		info.AddProperty(PropertyName._flipFootstepDecal, Variant.From(in _flipFootstepDecal));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.GroundHitClip, out var value))
		{
			GroundHitClip = value.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.FootStepDecalScene, out var value2))
		{
			FootStepDecalScene = value2.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.FootStepDistance, out var value3))
		{
			FootStepDistance = value3.As<float>();
		}
		if (info.TryGetProperty(PropertyName.EnemyDetectable, out var value4))
		{
			EnemyDetectable = value4.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.FootStepSoundClip, out var value5))
		{
			FootStepSoundClip = value5.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.FootStepDuration, out var value6))
		{
			FootStepDuration = value6.As<float>();
		}
		if (info.TryGetProperty(PropertyName.SprintMultiplier, out var value7))
		{
			SprintMultiplier = value7.As<float>();
		}
		if (info.TryGetProperty(PropertyName.JumpSoundClip, out var value8))
		{
			JumpSoundClip = value8.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.LandAfterJumpSoundClip, out var value9))
		{
			LandAfterJumpSoundClip = value9.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName._footstepPool, out var value10))
		{
			_footstepPool = value10.As<NodePool<Node3D>>();
		}
		if (info.TryGetProperty(PropertyName._lastFootStepPosition, out var value11))
		{
			_lastFootStepPosition = value11.As<Vector3>();
		}
		if (info.TryGetProperty(PropertyName._wasJumping, out var value12))
		{
			_wasJumping = value12.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._flipFootstepDecal, out var value13))
		{
			_flipFootstepDecal = value13.As<bool>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.PlayerMovementSoundComponent;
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
