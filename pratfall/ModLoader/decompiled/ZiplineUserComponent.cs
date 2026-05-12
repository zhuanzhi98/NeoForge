using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/ZiplineUserComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class ZiplineUserComponent : Node3D, IComponent, ILifecycleHandler
{
	public new class MethodName : Node3D.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName StartZipline = "StartZipline";

		public static readonly StringName IsFreeAtPosition = "IsFreeAtPosition";

		public static readonly StringName StopZipline = "StopZipline";

		public static readonly StringName OnPhysicsUpdate = "OnPhysicsUpdate";

		public static readonly StringName GetProgressPosition = "GetProgressPosition";

		public static readonly StringName DampLinearMovement = "DampLinearMovement";

		public static readonly StringName ClosestProgressOnLine = "ClosestProgressOnLine";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node3D.PropertyName
	{
		public static readonly StringName CurrentZipline = "CurrentZipline";

		public static readonly StringName Anchor = "Anchor";

		public static readonly StringName ZiplineAudioPlayer = "ZiplineAudioPlayer";

		public static readonly StringName Speed = "Speed";

		public static readonly StringName PullForce = "PullForce";

		public static readonly StringName Dampening = "Dampening";

		public static readonly StringName MaxSpeed = "MaxSpeed";

		public static readonly StringName MaxDistanceForProgress = "MaxDistanceForProgress";

		public static readonly StringName ZipParticles = "ZipParticles";

		public static readonly StringName _zipline = "_zipline";

		public static readonly StringName _progress = "_progress";

		public static readonly StringName _anchorOffset = "_anchorOffset";

		public static readonly StringName _length = "_length";

		public static readonly StringName _releasedInteractAction = "_releasedInteractAction";
	}

	public new class SignalName : Node3D.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public Node3D Anchor;

	[Export(PropertyHint.None, "")]
	public AudioStreamPlayer3D ZiplineAudioPlayer;

	[Export(PropertyHint.None, "")]
	public float Speed = 5f;

	[Export(PropertyHint.None, "")]
	public float PullForce = 300f;

	[Export(PropertyHint.None, "")]
	public float Dampening = 10f;

	[Export(PropertyHint.None, "")]
	public float MaxSpeed = 3f;

	[Export(PropertyHint.None, "")]
	public float MaxDistanceForProgress = 3f;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D ZipParticles;

	private NetworkVarBool _isRunning = new NetworkVarBool();

	private ZiplineComponent _zipline;

	private float _progress;

	private Vector3 _anchorOffset;

	private float _length;

	private bool _releasedInteractAction;

	private IEntity __internalEntity;

	public ZiplineComponent CurrentZipline => _zipline;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_isRunning);
		_isRunning.OnValueChanged += delegate(bool b)
		{
			if (b)
			{
				ZiplineAudioPlayer.Play();
			}
			else
			{
				ZiplineAudioPlayer.Stop();
			}
			ZipParticles.Emitting = b;
		};
	}

	public void OnStart()
	{
		RigidBody3D entity = GetEntity<RigidBody3D>();
		_anchorOffset = entity.GlobalPosition - Anchor.GlobalPosition;
		RagdollComponent ragdollComponent = Entity.RagdollComponent;
		ragdollComponent.OnRagdollChanged = (Action<bool>)Delegate.Combine(ragdollComponent.OnRagdollChanged, (Action<bool>)delegate(bool b)
		{
			if (b && _zipline != null)
			{
				StopZipline();
			}
		});
		HitPointsComponent hitPointsComponent = Entity.HitPointsComponent;
		hitPointsComponent.OnHitPointsChange = (Action<ushort, NetworkComponent>)Delegate.Combine(hitPointsComponent.OnHitPointsChange, (Action<ushort, NetworkComponent>)delegate
		{
			if (_zipline != null)
			{
				StopZipline();
			}
		});
	}

	public void StartZipline(ZiplineComponent zipline)
	{
		if (_zipline != null)
		{
			StopZipline();
		}
		_zipline = zipline;
		Entity.FirstPersonMovementComponent.ProcessMovementInput = false;
		Vector3 p = Entity.FirstPersonMovementComponent.Camera.GlobalPosition - Entity.FirstPersonMovementComponent.Camera.GlobalBasis.Z * 1.5f;
		_progress = ClosestProgressOnLine(_zipline.StartPosition.Value, _zipline.EndPosition.Value, p);
		_progress = Mathf.Clamp(_progress, 0f, 1f);
		_length = (_zipline.StartPosition.Value - _zipline.EndPosition.Value).Length();
		_progress *= _length;
		_isRunning.Value = true;
		RigidBody3D entity = GetEntity<RigidBody3D>();
		entity.LinearVelocity = Vector3.Zero;
		entity.GravityScale = 0f;
		Entity.PlayerFallDamageComponent.ResetFallDamage();
		_releasedInteractAction = false;
	}

	private bool IsFreeAtPosition(float progress)
	{
		Vector3 vector = _zipline.StartPosition + (_zipline.EndPosition.Value - _zipline.StartPosition.Value).Normalized() * progress;
		if (PhysicsHelper.RaycastGround(GetWorld3D().DirectSpaceState, vector, vector + _anchorOffset, out var _, out var _, out var _))
		{
			return false;
		}
		return true;
	}

	public void StopZipline()
	{
		_zipline = null;
		Entity.FirstPersonMovementComponent.ProcessMovementInput = true;
		RigidBody3D entity = GetEntity<RigidBody3D>();
		entity.LinearVelocity = Vector3.Zero;
		entity.GravityScale = 1f;
		_isRunning.Value = false;
	}

	public void OnPhysicsUpdate(double delta)
	{
		if (!Entity.NetworkComponent.HasAuthority() || _zipline == null)
		{
			return;
		}
		if (Input.IsActionPressed(InputActions.Jump))
		{
			StopZipline();
			Entity.FirstPersonMovementComponent.Jump();
			return;
		}
		if (Input.IsActionJustPressed(InputActions.Interact))
		{
			if (_releasedInteractAction)
			{
				StopZipline();
				return;
			}
		}
		else
		{
			_releasedInteractAction = true;
		}
		float num = ((!(_zipline.StartPosition.Value.Y <= _zipline.EndPosition.Value.Y)) ? 1 : (-1));
		if (GetProgressPosition(_progress).DistanceTo(Anchor.GlobalPosition) < MaxDistanceForProgress)
		{
			_progress += num * (float)delta * Speed;
		}
		float num2 = _zipline.StartPosition.Value.DistanceTo(_zipline.EndPosition.Value);
		_progress = Mathf.Clamp(_progress, 0f, num2);
		if (_progress >= num2)
		{
			_isRunning.Value = false;
		}
		Vector3 vector = GetProgressPosition(_progress) - Anchor.GlobalPosition;
		float num3 = vector.Length();
		Vector3 force = vector.Normalized() * num3 * num3 * PullForce;
		RigidBody3D entity = GetEntity<RigidBody3D>();
		entity.ApplyCentralForceSafe(force);
		DampLinearMovement(delta);
		if (entity.LinearVelocity.LengthSquared() > MaxSpeed * MaxSpeed)
		{
			entity.LinearVelocity = entity.LinearVelocity.Normalized() * MaxSpeed;
		}
	}

	private Vector3 GetProgressPosition(float p)
	{
		return _zipline.StartPosition + (_zipline.EndPosition.Value - _zipline.StartPosition.Value).Normalized() * p;
	}

	private void DampLinearMovement(double delta)
	{
		RigidBody3D entity = GetEntity<RigidBody3D>();
		Vector3 linearVelocity = entity.LinearVelocity;
		linearVelocity /= 1f + Dampening * (float)delta;
		linearVelocity.Y = entity.LinearVelocity.Y;
		entity.LinearVelocity = linearVelocity;
	}

	public static float ClosestProgressOnLine(Vector3 A, Vector3 B, Vector3 P)
	{
		Vector3 with = B - A;
		float num = with.LengthSquared();
		if (num == 0f)
		{
			return 0f;
		}
		return (P - A).Dot(with) / num;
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
			new MethodInfo(MethodName.OnReady, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.StartZipline, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "zipline", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(MethodName.IsFreeAtPosition, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "progress", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.StopZipline, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnPhysicsUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.GetProgressPosition, new PropertyInfo(Variant.Type.Vector3, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "p", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.DampLinearMovement, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.ClosestProgressOnLine, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "A", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "B", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "P", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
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
		if (method == MethodName.OnStart && args.Count == 0)
		{
			OnStart();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.StartZipline && args.Count == 1)
		{
			StartZipline(VariantUtils.ConvertTo<ZiplineComponent>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.IsFreeAtPosition && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<bool>(IsFreeAtPosition(VariantUtils.ConvertTo<float>(in args[0])));
			return true;
		}
		if (method == MethodName.StopZipline && args.Count == 0)
		{
			StopZipline();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnPhysicsUpdate && args.Count == 1)
		{
			OnPhysicsUpdate(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GetProgressPosition && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<Vector3>(GetProgressPosition(VariantUtils.ConvertTo<float>(in args[0])));
			return true;
		}
		if (method == MethodName.DampLinearMovement && args.Count == 1)
		{
			DampLinearMovement(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ClosestProgressOnLine && args.Count == 3)
		{
			ret = VariantUtils.CreateFrom<float>(ClosestProgressOnLine(VariantUtils.ConvertTo<Vector3>(in args[0]), VariantUtils.ConvertTo<Vector3>(in args[1]), VariantUtils.ConvertTo<Vector3>(in args[2])));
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
		if (method == MethodName.ClosestProgressOnLine && args.Count == 3)
		{
			ret = VariantUtils.CreateFrom<float>(ClosestProgressOnLine(VariantUtils.ConvertTo<Vector3>(in args[0]), VariantUtils.ConvertTo<Vector3>(in args[1]), VariantUtils.ConvertTo<Vector3>(in args[2])));
			return true;
		}
		ret = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName.OnReady)
		{
			return true;
		}
		if (method == MethodName.OnStart)
		{
			return true;
		}
		if (method == MethodName.StartZipline)
		{
			return true;
		}
		if (method == MethodName.IsFreeAtPosition)
		{
			return true;
		}
		if (method == MethodName.StopZipline)
		{
			return true;
		}
		if (method == MethodName.OnPhysicsUpdate)
		{
			return true;
		}
		if (method == MethodName.GetProgressPosition)
		{
			return true;
		}
		if (method == MethodName.DampLinearMovement)
		{
			return true;
		}
		if (method == MethodName.ClosestProgressOnLine)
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
		if (name == PropertyName.Anchor)
		{
			Anchor = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.ZiplineAudioPlayer)
		{
			ZiplineAudioPlayer = VariantUtils.ConvertTo<AudioStreamPlayer3D>(in value);
			return true;
		}
		if (name == PropertyName.Speed)
		{
			Speed = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.PullForce)
		{
			PullForce = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.Dampening)
		{
			Dampening = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.MaxSpeed)
		{
			MaxSpeed = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.MaxDistanceForProgress)
		{
			MaxDistanceForProgress = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.ZipParticles)
		{
			ZipParticles = VariantUtils.ConvertTo<GpuParticles3D>(in value);
			return true;
		}
		if (name == PropertyName._zipline)
		{
			_zipline = VariantUtils.ConvertTo<ZiplineComponent>(in value);
			return true;
		}
		if (name == PropertyName._progress)
		{
			_progress = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._anchorOffset)
		{
			_anchorOffset = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == PropertyName._length)
		{
			_length = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._releasedInteractAction)
		{
			_releasedInteractAction = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.CurrentZipline)
		{
			value = VariantUtils.CreateFrom<ZiplineComponent>(CurrentZipline);
			return true;
		}
		if (name == PropertyName.Anchor)
		{
			value = VariantUtils.CreateFrom(in Anchor);
			return true;
		}
		if (name == PropertyName.ZiplineAudioPlayer)
		{
			value = VariantUtils.CreateFrom(in ZiplineAudioPlayer);
			return true;
		}
		if (name == PropertyName.Speed)
		{
			value = VariantUtils.CreateFrom(in Speed);
			return true;
		}
		if (name == PropertyName.PullForce)
		{
			value = VariantUtils.CreateFrom(in PullForce);
			return true;
		}
		if (name == PropertyName.Dampening)
		{
			value = VariantUtils.CreateFrom(in Dampening);
			return true;
		}
		if (name == PropertyName.MaxSpeed)
		{
			value = VariantUtils.CreateFrom(in MaxSpeed);
			return true;
		}
		if (name == PropertyName.MaxDistanceForProgress)
		{
			value = VariantUtils.CreateFrom(in MaxDistanceForProgress);
			return true;
		}
		if (name == PropertyName.ZipParticles)
		{
			value = VariantUtils.CreateFrom(in ZipParticles);
			return true;
		}
		if (name == PropertyName._zipline)
		{
			value = VariantUtils.CreateFrom(in _zipline);
			return true;
		}
		if (name == PropertyName._progress)
		{
			value = VariantUtils.CreateFrom(in _progress);
			return true;
		}
		if (name == PropertyName._anchorOffset)
		{
			value = VariantUtils.CreateFrom(in _anchorOffset);
			return true;
		}
		if (name == PropertyName._length)
		{
			value = VariantUtils.CreateFrom(in _length);
			return true;
		}
		if (name == PropertyName._releasedInteractAction)
		{
			value = VariantUtils.CreateFrom(in _releasedInteractAction);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.Anchor, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ZiplineAudioPlayer, PropertyHint.NodeType, "AudioStreamPlayer3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.Speed, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.PullForce, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.Dampening, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.MaxSpeed, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.MaxDistanceForProgress, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ZipParticles, PropertyHint.NodeType, "GPUParticles3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.CurrentZipline, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._zipline, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._progress, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, PropertyName._anchorOffset, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._length, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName._releasedInteractAction, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Anchor, Variant.From(in Anchor));
		info.AddProperty(PropertyName.ZiplineAudioPlayer, Variant.From(in ZiplineAudioPlayer));
		info.AddProperty(PropertyName.Speed, Variant.From(in Speed));
		info.AddProperty(PropertyName.PullForce, Variant.From(in PullForce));
		info.AddProperty(PropertyName.Dampening, Variant.From(in Dampening));
		info.AddProperty(PropertyName.MaxSpeed, Variant.From(in MaxSpeed));
		info.AddProperty(PropertyName.MaxDistanceForProgress, Variant.From(in MaxDistanceForProgress));
		info.AddProperty(PropertyName.ZipParticles, Variant.From(in ZipParticles));
		info.AddProperty(PropertyName._zipline, Variant.From(in _zipline));
		info.AddProperty(PropertyName._progress, Variant.From(in _progress));
		info.AddProperty(PropertyName._anchorOffset, Variant.From(in _anchorOffset));
		info.AddProperty(PropertyName._length, Variant.From(in _length));
		info.AddProperty(PropertyName._releasedInteractAction, Variant.From(in _releasedInteractAction));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Anchor, out var value))
		{
			Anchor = value.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.ZiplineAudioPlayer, out var value2))
		{
			ZiplineAudioPlayer = value2.As<AudioStreamPlayer3D>();
		}
		if (info.TryGetProperty(PropertyName.Speed, out var value3))
		{
			Speed = value3.As<float>();
		}
		if (info.TryGetProperty(PropertyName.PullForce, out var value4))
		{
			PullForce = value4.As<float>();
		}
		if (info.TryGetProperty(PropertyName.Dampening, out var value5))
		{
			Dampening = value5.As<float>();
		}
		if (info.TryGetProperty(PropertyName.MaxSpeed, out var value6))
		{
			MaxSpeed = value6.As<float>();
		}
		if (info.TryGetProperty(PropertyName.MaxDistanceForProgress, out var value7))
		{
			MaxDistanceForProgress = value7.As<float>();
		}
		if (info.TryGetProperty(PropertyName.ZipParticles, out var value8))
		{
			ZipParticles = value8.As<GpuParticles3D>();
		}
		if (info.TryGetProperty(PropertyName._zipline, out var value9))
		{
			_zipline = value9.As<ZiplineComponent>();
		}
		if (info.TryGetProperty(PropertyName._progress, out var value10))
		{
			_progress = value10.As<float>();
		}
		if (info.TryGetProperty(PropertyName._anchorOffset, out var value11))
		{
			_anchorOffset = value11.As<Vector3>();
		}
		if (info.TryGetProperty(PropertyName._length, out var value12))
		{
			_length = value12.As<float>();
		}
		if (info.TryGetProperty(PropertyName._releasedInteractAction, out var value13))
		{
			_releasedInteractAction = value13.As<bool>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.ZiplineUserComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public LifecycleUpdateType GetUpdateType()
	{
		return LifecycleUpdateType.PhysicUpdate;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ProcessNotification(int what)
	{
		LifecycleHelper.ProcessNotification(this, this, what);
	}
}
