using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[RequireComponent<PlayerAnimationComponent>]
[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/PlayerSkeletonComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class PlayerSkeletonComponent : Node3D, IComponent, ILifecycleHandler
{
	public new class MethodName : Node3D.MethodName
	{
		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnUpdate = "OnUpdate";

		public static readonly StringName AlignFootWithGround = "AlignFootWithGround";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node3D.PropertyName
	{
		public static readonly StringName LeftFootPosition = "LeftFootPosition";

		public static readonly StringName LeftFoot = "LeftFoot";

		public static readonly StringName RightFootPosition = "RightFootPosition";

		public static readonly StringName RightFoot = "RightFoot";

		public static readonly StringName GroundCastDistance = "GroundCastDistance";

		public static readonly StringName FootOffset = "FootOffset";

		public static readonly StringName _initialLeftFootBasis = "_initialLeftFootBasis";

		public static readonly StringName _initialRightFootBasis = "_initialRightFootBasis";
	}

	public new class SignalName : Node3D.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public Node3D LeftFootPosition;

	[Export(PropertyHint.None, "")]
	public Node3D LeftFoot;

	[Export(PropertyHint.None, "")]
	public Node3D RightFootPosition;

	[Export(PropertyHint.None, "")]
	public Node3D RightFoot;

	[Export(PropertyHint.None, "")]
	public float GroundCastDistance = 0.5f;

	[Export(PropertyHint.None, "")]
	public Vector3 FootOffset = new Vector3(0f, 0.1f, 0f);

	private Basis _initialLeftFootBasis;

	private Basis _initialRightFootBasis;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
	}

	public void OnUpdate(double delta)
	{
	}

	private void AlignFootWithGround(Node3D footPosition, Node3D foot, Basis initialBasis)
	{
		if (PhysicsHelper.RaycastGround(GetWorld3D().DirectSpaceState, footPosition.GlobalPosition, footPosition.GlobalPosition + Vector3.Down * GroundCastDistance, out var pos, out var normal, out var _))
		{
			foot.GlobalPosition = pos + FootOffset;
			Basis globalBasis = Basis.LookingAt(-footPosition.GlobalBasis.Z, normal);
			globalBasis *= initialBasis;
			foot.GlobalBasis = globalBasis;
		}
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(4)
		{
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.AlignFootWithGround, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "footPosition", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false),
				new PropertyInfo(Variant.Type.Object, "foot", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false),
				new PropertyInfo(Variant.Type.Basis, "initialBasis", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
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
		if (method == MethodName.OnUpdate && args.Count == 1)
		{
			OnUpdate(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.AlignFootWithGround && args.Count == 3)
		{
			AlignFootWithGround(VariantUtils.ConvertTo<Node3D>(in args[0]), VariantUtils.ConvertTo<Node3D>(in args[1]), VariantUtils.ConvertTo<Basis>(in args[2]));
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
		if (method == MethodName.OnUpdate)
		{
			return true;
		}
		if (method == MethodName.AlignFootWithGround)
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
		if (name == PropertyName.LeftFootPosition)
		{
			LeftFootPosition = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.LeftFoot)
		{
			LeftFoot = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.RightFootPosition)
		{
			RightFootPosition = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.RightFoot)
		{
			RightFoot = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.GroundCastDistance)
		{
			GroundCastDistance = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.FootOffset)
		{
			FootOffset = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == PropertyName._initialLeftFootBasis)
		{
			_initialLeftFootBasis = VariantUtils.ConvertTo<Basis>(in value);
			return true;
		}
		if (name == PropertyName._initialRightFootBasis)
		{
			_initialRightFootBasis = VariantUtils.ConvertTo<Basis>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.LeftFootPosition)
		{
			value = VariantUtils.CreateFrom(in LeftFootPosition);
			return true;
		}
		if (name == PropertyName.LeftFoot)
		{
			value = VariantUtils.CreateFrom(in LeftFoot);
			return true;
		}
		if (name == PropertyName.RightFootPosition)
		{
			value = VariantUtils.CreateFrom(in RightFootPosition);
			return true;
		}
		if (name == PropertyName.RightFoot)
		{
			value = VariantUtils.CreateFrom(in RightFoot);
			return true;
		}
		if (name == PropertyName.GroundCastDistance)
		{
			value = VariantUtils.CreateFrom(in GroundCastDistance);
			return true;
		}
		if (name == PropertyName.FootOffset)
		{
			value = VariantUtils.CreateFrom(in FootOffset);
			return true;
		}
		if (name == PropertyName._initialLeftFootBasis)
		{
			value = VariantUtils.CreateFrom(in _initialLeftFootBasis);
			return true;
		}
		if (name == PropertyName._initialRightFootBasis)
		{
			value = VariantUtils.CreateFrom(in _initialRightFootBasis);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.LeftFootPosition, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.LeftFoot, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.RightFootPosition, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.RightFoot, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.GroundCastDistance, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector3, PropertyName.FootOffset, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Basis, PropertyName._initialLeftFootBasis, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Basis, PropertyName._initialRightFootBasis, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.LeftFootPosition, Variant.From(in LeftFootPosition));
		info.AddProperty(PropertyName.LeftFoot, Variant.From(in LeftFoot));
		info.AddProperty(PropertyName.RightFootPosition, Variant.From(in RightFootPosition));
		info.AddProperty(PropertyName.RightFoot, Variant.From(in RightFoot));
		info.AddProperty(PropertyName.GroundCastDistance, Variant.From(in GroundCastDistance));
		info.AddProperty(PropertyName.FootOffset, Variant.From(in FootOffset));
		info.AddProperty(PropertyName._initialLeftFootBasis, Variant.From(in _initialLeftFootBasis));
		info.AddProperty(PropertyName._initialRightFootBasis, Variant.From(in _initialRightFootBasis));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.LeftFootPosition, out var value))
		{
			LeftFootPosition = value.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.LeftFoot, out var value2))
		{
			LeftFoot = value2.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.RightFootPosition, out var value3))
		{
			RightFootPosition = value3.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.RightFoot, out var value4))
		{
			RightFoot = value4.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.GroundCastDistance, out var value5))
		{
			GroundCastDistance = value5.As<float>();
		}
		if (info.TryGetProperty(PropertyName.FootOffset, out var value6))
		{
			FootOffset = value6.As<Vector3>();
		}
		if (info.TryGetProperty(PropertyName._initialLeftFootBasis, out var value7))
		{
			_initialLeftFootBasis = value7.As<Basis>();
		}
		if (info.TryGetProperty(PropertyName._initialRightFootBasis, out var value8))
		{
			_initialRightFootBasis = value8.As<Basis>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.PlayerSkeletonComponent;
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
