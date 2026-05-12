#define DEBUG
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/RagdollComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class RagdollComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnPhysicsUpdate = "OnPhysicsUpdate";

		public static readonly StringName ApplyImpulseSafe = "ApplyImpulseSafe";

		public static readonly StringName AddAttachmentJoint = "AddAttachmentJoint";

		public static readonly StringName EnableRagdollWithNan = "EnableRagdollWithNan";

		public static readonly StringName EnableRagdollWithNanOtherPlayer = "EnableRagdollWithNanOtherPlayer";

		public static readonly StringName EnableRagdoll = "EnableRagdoll";

		public static readonly StringName ReplaceRagdollScene = "ReplaceRagdollScene";

		public static readonly StringName FindNodeWithName = "FindNodeWithName";

		public static readonly StringName SetRagdollEnabled = "SetRagdollEnabled";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName RagdollRoot = "RagdollRoot";

		public static readonly StringName IsRagdollEnabled = "IsRagdollEnabled";

		public static readonly StringName OriginalBody = "OriginalBody";

		public static readonly StringName BoneSimulator = "BoneSimulator";

		public static readonly StringName Skeleton = "Skeleton";

		public static readonly StringName TargetBone = "TargetBone";

		public static readonly StringName ApplyTorqueBone = "ApplyTorqueBone";

		public static readonly StringName HeadBone = "HeadBone";

		public static readonly StringName TorqueStrength = "TorqueStrength";

		public static readonly StringName RagdollSound = "RagdollSound";

		public static readonly StringName RagdollStandUpCurve = "RagdollStandUpCurve";

		public static readonly StringName RagdollStandUpDuration = "RagdollStandUpDuration";

		public static readonly StringName RagdollScene = "RagdollScene";

		public static readonly StringName TimeOfLastRagdoll = "TimeOfLastRagdoll";

		public static readonly StringName TimeOfLastRagdollReset = "TimeOfLastRagdollReset";

		public static readonly StringName _isRagdollEnabled = "_isRagdollEnabled";

		public static readonly StringName _joint = "_joint";

		public static readonly StringName _initialHeadBoneTransform = "_initialHeadBoneTransform";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public Node3D OriginalBody;

	[Export(PropertyHint.None, "")]
	public PhysicalBoneSimulator3D BoneSimulator;

	[Export(PropertyHint.None, "")]
	public Skeleton3D Skeleton;

	[Export(PropertyHint.None, "")]
	public PhysicalBone3D TargetBone;

	[Export(PropertyHint.None, "")]
	public CustomPhysicalBone3D ApplyTorqueBone;

	[Export(PropertyHint.None, "")]
	public LookAtModifier3D HeadBone;

	[Export(PropertyHint.None, "")]
	public float TorqueStrength = 5f;

	[Export(PropertyHint.None, "")]
	public AudioClip RagdollSound;

	[Export(PropertyHint.None, "")]
	public Curve RagdollStandUpCurve;

	[Export(PropertyHint.None, "")]
	public float RagdollStandUpDuration = 0.3f;

	[Export(PropertyHint.None, "")]
	public PackedScene RagdollScene;

	public ulong TimeOfLastRagdoll;

	public ulong TimeOfLastRagdollReset;

	private static readonly StringName FeedInteractableName = new StringName("FeedInteractable");

	private static readonly StringName ReviveInteractableName = new StringName("ReviveInteractable");

	public Action<bool> OnRagdollChanged;

	private bool _isRagdollEnabled;

	private Generic6DofJoint3D _joint;

	private List<PhysicalBone3D> _physicalBones = new List<PhysicalBone3D>();

	private Transform3D _initialHeadBoneTransform;

	private JobHandle _standUpJob;

	private IEntity __internalEntity;

	public Node3D RagdollRoot => GetParent<Node3D>();

	public bool IsRagdollEnabled => _isRagdollEnabled;

	public List<PhysicalBone3D> PhysicalBones => _physicalBones;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		Helper.IterateChildrenRecursively(Skeleton, (Node bone) => true, delegate(PhysicalBone3D bone)
		{
			_physicalBones.Add(bone);
		});
		_initialHeadBoneTransform = HeadBone.Transform;
		BoneSimulator.Active = true;
		SetRagdollEnabled(enabled: false);
	}

	public void OnPhysicsUpdate(double delta)
	{
	}

	public void ApplyImpulseSafe(Vector3 impulse)
	{
		GetEntity<RigidBody3DEntity>().ApplyCentralImpulseSafe(impulse);
	}

	public Generic6DofJoint3D AddAttachmentJoint(Node3D attachment)
	{
		RigidBody3DEntity entity = GetEntity<RigidBody3DEntity>();
		Generic6DofJoint3D generic6DofJoint3D = new Generic6DofJoint3D();
		generic6DofJoint3D.NodeA = attachment.GetPath();
		generic6DofJoint3D.NodeB = TargetBone.GetPath();
		generic6DofJoint3D.SetFlagX(Generic6DofJoint3D.Flag.EnableAngularLimit, value: false);
		generic6DofJoint3D.SetFlagY(Generic6DofJoint3D.Flag.EnableAngularLimit, value: false);
		generic6DofJoint3D.SetFlagZ(Generic6DofJoint3D.Flag.EnableAngularLimit, value: false);
		entity.AddChild(generic6DofJoint3D, forceReadableName: false, InternalMode.Disabled);
		return generic6DofJoint3D;
	}

	[DebugAction("Player")]
	private void EnableRagdollWithNan()
	{
		SetRagdollEnabled(!_isRagdollEnabled);
		if (_isRagdollEnabled)
		{
			TargetBone.ApplyCentralImpulse(new Vector3(float.NaN, 0f, 0f));
		}
	}

	[DebugAction("Player")]
	private void EnableRagdollWithNanOtherPlayer()
	{
		List<Player> allPlayer = PlayerManager.Instance.GetAllPlayer();
		allPlayer[(allPlayer.IndexOf(Player.LocalPlayer) + 1) % allPlayer.Count].RagdollComponent.EnableRagdollWithNan();
	}

	[DebugAction("Player")]
	private void EnableRagdoll()
	{
		SetRagdollEnabled(!_isRagdollEnabled);
	}

	public void ReplaceRagdollScene()
	{
		Node parent = TargetBone.GetParent();
		Node parent2 = parent.GetParent();
		parent.Free();
		Node3D node3D = (Node3D)RagdollScene.Instantiate(PackedScene.GenEditState.Disabled);
		parent2.AddChild(node3D, forceReadableName: false, InternalMode.Disabled);
		TargetBone = (PhysicalBone3D)node3D.GetChild(0);
		ApplyTorqueBone = (CustomPhysicalBone3D)node3D.GetChild(1);
		BoneSimulator = (PhysicalBoneSimulator3D)node3D;
		_physicalBones.Clear();
		Helper.IterateChildrenRecursively(Skeleton, (Node bone) => true, delegate(PhysicalBone3D bone)
		{
			_physicalBones.Add(bone);
		});
		BoneSimulator.Active = true;
		Entity.InteractableFeedFoodToPlayer.Interactable = (InteractableComponent)FindNodeWithName(FeedInteractableName);
		Entity.InteractableFeedFoodToPlayer.RegisterInteractableCallbacks();
		Entity.PlayerReviveComponent.ReviveInteractable = (InteractableComponent)FindNodeWithName(ReviveInteractableName);
		Entity.PlayerReviveComponent.RegisterInteractableCallbacks();
	}

	private Node FindNodeWithName(StringName name)
	{
		Node target = null;
		Helper.IterateChildrenRecursively(Skeleton, (Node bone) => true, delegate(Node node)
		{
			if (node.Name == name)
			{
				target = node;
			}
		});
		return target;
	}

	public void SetRagdollEnabled(bool enabled, bool force = false, bool applyTorque = true)
	{
		_isRagdollEnabled = enabled;
		RigidBody3DEntity root = GetEntity<RigidBody3DEntity>();
		if (enabled && applyTorque)
		{
			WaitFrameJob.Create(delegate
			{
				if (_isRagdollEnabled && ApplyTorqueBone.IsValid())
				{
					ApplyTorqueBone.ApplyCentralImpulseSafe(-root.GlobalBasis.Z * TorqueStrength);
				}
			}, 1uL);
		}
		if (enabled)
		{
			TimeOfLastRagdoll = Time.GetTicksMsec();
		}
		else
		{
			TimeOfLastRagdollReset = Time.GetTicksMsec();
		}
		if (enabled && !_joint.IsValid())
		{
			Vector3 vector = root.GlobalPosition - TargetBone.GlobalPosition;
			if (vector.IsFinite())
			{
				foreach (PhysicalBone3D physicalBone in _physicalBones)
				{
					physicalBone.GlobalPosition += vector;
				}
			}
			else
			{
				Log.Error($"Error ragdolling\n {root.GlobalPosition} {TargetBone.GlobalPosition} {vector}", null, "C:\\Dev\\pratfall\\Project\\scripts\\gameplay\\components\\RagdollComponent.cs", 176);
			}
			RagdollSound.Play(root.GlobalPosition);
			_joint = AddAttachmentJoint(root);
		}
		Job.Cancel(ref _standUpJob);
		if (enabled)
		{
			BoneSimulator.PhysicalBonesStartSimulation();
			BoneSimulator.Influence = 1f;
			HeadBone.Active = false;
		}
		else if (force)
		{
			foreach (PhysicalBone3D physicalBone2 in _physicalBones)
			{
				physicalBone2.GlobalPosition = Vector3.Zero;
				physicalBone2.LinearVelocity = Vector3.Zero;
				physicalBone2.AngularVelocity = Vector3.Zero;
			}
			BoneSimulator.Influence = 0f;
			if (!_isRagdollEnabled && _joint.IsValid())
			{
				_joint.QueueFree();
				_joint = null;
			}
			BoneSimulator.PhysicalBonesStopSimulation();
			HeadBone.Active = true;
			HeadBone.Transform = _initialHeadBoneTransform;
		}
		else
		{
			_standUpJob = LerpJob.Create(delegate(LerpJob j, float p)
			{
				if (this.IsValid())
				{
					BoneSimulator.Influence = RagdollStandUpCurve.Sample(p);
				}
			}, delegate
			{
				if (this.IsValid())
				{
					if (!_isRagdollEnabled && _joint.IsValid())
					{
						_joint.QueueFree();
						_joint = null;
					}
					BoneSimulator.PhysicalBonesStopSimulation();
					HeadBone.Active = true;
					HeadBone.Transform = _initialHeadBoneTransform;
				}
			}, RagdollStandUpDuration);
		}
		OnRagdollChanged?.Invoke(enabled);
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(11)
		{
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnPhysicsUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.ApplyImpulseSafe, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "impulse", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.AddAttachmentJoint, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Generic6DOFJoint3D"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "attachment", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(MethodName.EnableRagdollWithNan, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.EnableRagdollWithNanOtherPlayer, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.EnableRagdoll, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ReplaceRagdollScene, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.FindNodeWithName, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.StringName, "name", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SetRagdollEnabled, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "enabled", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "force", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "applyTorque", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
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
		if (method == MethodName.OnPhysicsUpdate && args.Count == 1)
		{
			OnPhysicsUpdate(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ApplyImpulseSafe && args.Count == 1)
		{
			ApplyImpulseSafe(VariantUtils.ConvertTo<Vector3>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.AddAttachmentJoint && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<Generic6DofJoint3D>(AddAttachmentJoint(VariantUtils.ConvertTo<Node3D>(in args[0])));
			return true;
		}
		if (method == MethodName.EnableRagdollWithNan && args.Count == 0)
		{
			EnableRagdollWithNan();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.EnableRagdollWithNanOtherPlayer && args.Count == 0)
		{
			EnableRagdollWithNanOtherPlayer();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.EnableRagdoll && args.Count == 0)
		{
			EnableRagdoll();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ReplaceRagdollScene && args.Count == 0)
		{
			ReplaceRagdollScene();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.FindNodeWithName && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<Node>(FindNodeWithName(VariantUtils.ConvertTo<StringName>(in args[0])));
			return true;
		}
		if (method == MethodName.SetRagdollEnabled && args.Count == 3)
		{
			SetRagdollEnabled(VariantUtils.ConvertTo<bool>(in args[0]), VariantUtils.ConvertTo<bool>(in args[1]), VariantUtils.ConvertTo<bool>(in args[2]));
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
		if (method == MethodName.OnPhysicsUpdate)
		{
			return true;
		}
		if (method == MethodName.ApplyImpulseSafe)
		{
			return true;
		}
		if (method == MethodName.AddAttachmentJoint)
		{
			return true;
		}
		if (method == MethodName.EnableRagdollWithNan)
		{
			return true;
		}
		if (method == MethodName.EnableRagdollWithNanOtherPlayer)
		{
			return true;
		}
		if (method == MethodName.EnableRagdoll)
		{
			return true;
		}
		if (method == MethodName.ReplaceRagdollScene)
		{
			return true;
		}
		if (method == MethodName.FindNodeWithName)
		{
			return true;
		}
		if (method == MethodName.SetRagdollEnabled)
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
		if (name == PropertyName.OriginalBody)
		{
			OriginalBody = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.BoneSimulator)
		{
			BoneSimulator = VariantUtils.ConvertTo<PhysicalBoneSimulator3D>(in value);
			return true;
		}
		if (name == PropertyName.Skeleton)
		{
			Skeleton = VariantUtils.ConvertTo<Skeleton3D>(in value);
			return true;
		}
		if (name == PropertyName.TargetBone)
		{
			TargetBone = VariantUtils.ConvertTo<PhysicalBone3D>(in value);
			return true;
		}
		if (name == PropertyName.ApplyTorqueBone)
		{
			ApplyTorqueBone = VariantUtils.ConvertTo<CustomPhysicalBone3D>(in value);
			return true;
		}
		if (name == PropertyName.HeadBone)
		{
			HeadBone = VariantUtils.ConvertTo<LookAtModifier3D>(in value);
			return true;
		}
		if (name == PropertyName.TorqueStrength)
		{
			TorqueStrength = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.RagdollSound)
		{
			RagdollSound = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.RagdollStandUpCurve)
		{
			RagdollStandUpCurve = VariantUtils.ConvertTo<Curve>(in value);
			return true;
		}
		if (name == PropertyName.RagdollStandUpDuration)
		{
			RagdollStandUpDuration = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.RagdollScene)
		{
			RagdollScene = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.TimeOfLastRagdoll)
		{
			TimeOfLastRagdoll = VariantUtils.ConvertTo<ulong>(in value);
			return true;
		}
		if (name == PropertyName.TimeOfLastRagdollReset)
		{
			TimeOfLastRagdollReset = VariantUtils.ConvertTo<ulong>(in value);
			return true;
		}
		if (name == PropertyName._isRagdollEnabled)
		{
			_isRagdollEnabled = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._joint)
		{
			_joint = VariantUtils.ConvertTo<Generic6DofJoint3D>(in value);
			return true;
		}
		if (name == PropertyName._initialHeadBoneTransform)
		{
			_initialHeadBoneTransform = VariantUtils.ConvertTo<Transform3D>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.RagdollRoot)
		{
			value = VariantUtils.CreateFrom<Node3D>(RagdollRoot);
			return true;
		}
		if (name == PropertyName.IsRagdollEnabled)
		{
			value = VariantUtils.CreateFrom<bool>(IsRagdollEnabled);
			return true;
		}
		if (name == PropertyName.OriginalBody)
		{
			value = VariantUtils.CreateFrom(in OriginalBody);
			return true;
		}
		if (name == PropertyName.BoneSimulator)
		{
			value = VariantUtils.CreateFrom(in BoneSimulator);
			return true;
		}
		if (name == PropertyName.Skeleton)
		{
			value = VariantUtils.CreateFrom(in Skeleton);
			return true;
		}
		if (name == PropertyName.TargetBone)
		{
			value = VariantUtils.CreateFrom(in TargetBone);
			return true;
		}
		if (name == PropertyName.ApplyTorqueBone)
		{
			value = VariantUtils.CreateFrom(in ApplyTorqueBone);
			return true;
		}
		if (name == PropertyName.HeadBone)
		{
			value = VariantUtils.CreateFrom(in HeadBone);
			return true;
		}
		if (name == PropertyName.TorqueStrength)
		{
			value = VariantUtils.CreateFrom(in TorqueStrength);
			return true;
		}
		if (name == PropertyName.RagdollSound)
		{
			value = VariantUtils.CreateFrom(in RagdollSound);
			return true;
		}
		if (name == PropertyName.RagdollStandUpCurve)
		{
			value = VariantUtils.CreateFrom(in RagdollStandUpCurve);
			return true;
		}
		if (name == PropertyName.RagdollStandUpDuration)
		{
			value = VariantUtils.CreateFrom(in RagdollStandUpDuration);
			return true;
		}
		if (name == PropertyName.RagdollScene)
		{
			value = VariantUtils.CreateFrom(in RagdollScene);
			return true;
		}
		if (name == PropertyName.TimeOfLastRagdoll)
		{
			value = VariantUtils.CreateFrom(in TimeOfLastRagdoll);
			return true;
		}
		if (name == PropertyName.TimeOfLastRagdollReset)
		{
			value = VariantUtils.CreateFrom(in TimeOfLastRagdollReset);
			return true;
		}
		if (name == PropertyName._isRagdollEnabled)
		{
			value = VariantUtils.CreateFrom(in _isRagdollEnabled);
			return true;
		}
		if (name == PropertyName._joint)
		{
			value = VariantUtils.CreateFrom(in _joint);
			return true;
		}
		if (name == PropertyName._initialHeadBoneTransform)
		{
			value = VariantUtils.CreateFrom(in _initialHeadBoneTransform);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.OriginalBody, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.BoneSimulator, PropertyHint.NodeType, "PhysicalBoneSimulator3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Skeleton, PropertyHint.NodeType, "Skeleton3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.TargetBone, PropertyHint.NodeType, "PhysicalBone3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ApplyTorqueBone, PropertyHint.NodeType, "CustomPhysicalBone3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.HeadBone, PropertyHint.NodeType, "LookAtModifier3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.TorqueStrength, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.RagdollSound, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.RagdollStandUpCurve, PropertyHint.ResourceType, "Curve", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.RagdollStandUpDuration, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.RagdollScene, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.TimeOfLastRagdoll, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName.TimeOfLastRagdollReset, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName.RagdollRoot, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName.IsRagdollEnabled, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName._isRagdollEnabled, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._joint, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Transform3D, PropertyName._initialHeadBoneTransform, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.OriginalBody, Variant.From(in OriginalBody));
		info.AddProperty(PropertyName.BoneSimulator, Variant.From(in BoneSimulator));
		info.AddProperty(PropertyName.Skeleton, Variant.From(in Skeleton));
		info.AddProperty(PropertyName.TargetBone, Variant.From(in TargetBone));
		info.AddProperty(PropertyName.ApplyTorqueBone, Variant.From(in ApplyTorqueBone));
		info.AddProperty(PropertyName.HeadBone, Variant.From(in HeadBone));
		info.AddProperty(PropertyName.TorqueStrength, Variant.From(in TorqueStrength));
		info.AddProperty(PropertyName.RagdollSound, Variant.From(in RagdollSound));
		info.AddProperty(PropertyName.RagdollStandUpCurve, Variant.From(in RagdollStandUpCurve));
		info.AddProperty(PropertyName.RagdollStandUpDuration, Variant.From(in RagdollStandUpDuration));
		info.AddProperty(PropertyName.RagdollScene, Variant.From(in RagdollScene));
		info.AddProperty(PropertyName.TimeOfLastRagdoll, Variant.From(in TimeOfLastRagdoll));
		info.AddProperty(PropertyName.TimeOfLastRagdollReset, Variant.From(in TimeOfLastRagdollReset));
		info.AddProperty(PropertyName._isRagdollEnabled, Variant.From(in _isRagdollEnabled));
		info.AddProperty(PropertyName._joint, Variant.From(in _joint));
		info.AddProperty(PropertyName._initialHeadBoneTransform, Variant.From(in _initialHeadBoneTransform));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.OriginalBody, out var value))
		{
			OriginalBody = value.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.BoneSimulator, out var value2))
		{
			BoneSimulator = value2.As<PhysicalBoneSimulator3D>();
		}
		if (info.TryGetProperty(PropertyName.Skeleton, out var value3))
		{
			Skeleton = value3.As<Skeleton3D>();
		}
		if (info.TryGetProperty(PropertyName.TargetBone, out var value4))
		{
			TargetBone = value4.As<PhysicalBone3D>();
		}
		if (info.TryGetProperty(PropertyName.ApplyTorqueBone, out var value5))
		{
			ApplyTorqueBone = value5.As<CustomPhysicalBone3D>();
		}
		if (info.TryGetProperty(PropertyName.HeadBone, out var value6))
		{
			HeadBone = value6.As<LookAtModifier3D>();
		}
		if (info.TryGetProperty(PropertyName.TorqueStrength, out var value7))
		{
			TorqueStrength = value7.As<float>();
		}
		if (info.TryGetProperty(PropertyName.RagdollSound, out var value8))
		{
			RagdollSound = value8.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.RagdollStandUpCurve, out var value9))
		{
			RagdollStandUpCurve = value9.As<Curve>();
		}
		if (info.TryGetProperty(PropertyName.RagdollStandUpDuration, out var value10))
		{
			RagdollStandUpDuration = value10.As<float>();
		}
		if (info.TryGetProperty(PropertyName.RagdollScene, out var value11))
		{
			RagdollScene = value11.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.TimeOfLastRagdoll, out var value12))
		{
			TimeOfLastRagdoll = value12.As<ulong>();
		}
		if (info.TryGetProperty(PropertyName.TimeOfLastRagdollReset, out var value13))
		{
			TimeOfLastRagdollReset = value13.As<ulong>();
		}
		if (info.TryGetProperty(PropertyName._isRagdollEnabled, out var value14))
		{
			_isRagdollEnabled = value14.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._joint, out var value15))
		{
			_joint = value15.As<Generic6DofJoint3D>();
		}
		if (info.TryGetProperty(PropertyName._initialHeadBoneTransform, out var value16))
		{
			_initialHeadBoneTransform = value16.As<Transform3D>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.RagdollComponent;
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
