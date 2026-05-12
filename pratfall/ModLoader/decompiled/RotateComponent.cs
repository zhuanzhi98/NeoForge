using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/RotateComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class RotateComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName OnUpdate = "OnUpdate";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName InteractableComponent = "InteractableComponent";

		public static readonly StringName AxisSpeed = "AxisSpeed";

		public static readonly StringName Enabled = "Enabled";

		public static readonly StringName NodeToRotate = "NodeToRotate";

		public static readonly StringName ActivationStrategy = "ActivationStrategy";

		public static readonly StringName StopActivationStrategy = "StopActivationStrategy";

		public static readonly StringName _time = "_time";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public InteractableComponent InteractableComponent;

	[Export(PropertyHint.None, "")]
	public Vector3 AxisSpeed = new Vector3(0f, 0f, 0f);

	[Export(PropertyHint.None, "")]
	public bool Enabled;

	[Export(PropertyHint.None, "")]
	public Node3D NodeToRotate;

	[Export(PropertyHint.None, "")]
	public ActivationStrategy ActivationStrategy;

	[Export(PropertyHint.None, "")]
	public ActivationStrategy StopActivationStrategy;

	private float _time;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		ActivationStrategy = ActivationStrategy.Instantiate(Entity, InteractableComponent, delegate
		{
			Enabled = true;
		});
		StopActivationStrategy = StopActivationStrategy.Instantiate(Entity, InteractableComponent, delegate
		{
			Enabled = false;
		});
	}

	public void OnDestroy()
	{
		ActivationStrategy.CleanupIfNotNull();
		StopActivationStrategy.CleanupIfNotNull();
	}

	public void OnUpdate(double delta)
	{
		if (Enabled)
		{
			_time += (float)delta;
			NodeToRotate.RotationDegrees = _time * AxisSpeed;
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
			new MethodInfo(MethodName.OnReady, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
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
		if (method == MethodName.OnReady && args.Count == 0)
		{
			OnReady();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnDestroy && args.Count == 0)
		{
			OnDestroy();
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
		if (method == MethodName.OnReady)
		{
			return true;
		}
		if (method == MethodName.OnDestroy)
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
		if (name == PropertyName.InteractableComponent)
		{
			InteractableComponent = VariantUtils.ConvertTo<InteractableComponent>(in value);
			return true;
		}
		if (name == PropertyName.AxisSpeed)
		{
			AxisSpeed = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == PropertyName.Enabled)
		{
			Enabled = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.NodeToRotate)
		{
			NodeToRotate = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.ActivationStrategy)
		{
			ActivationStrategy = VariantUtils.ConvertTo<ActivationStrategy>(in value);
			return true;
		}
		if (name == PropertyName.StopActivationStrategy)
		{
			StopActivationStrategy = VariantUtils.ConvertTo<ActivationStrategy>(in value);
			return true;
		}
		if (name == PropertyName._time)
		{
			_time = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.InteractableComponent)
		{
			value = VariantUtils.CreateFrom(in InteractableComponent);
			return true;
		}
		if (name == PropertyName.AxisSpeed)
		{
			value = VariantUtils.CreateFrom(in AxisSpeed);
			return true;
		}
		if (name == PropertyName.Enabled)
		{
			value = VariantUtils.CreateFrom(in Enabled);
			return true;
		}
		if (name == PropertyName.NodeToRotate)
		{
			value = VariantUtils.CreateFrom(in NodeToRotate);
			return true;
		}
		if (name == PropertyName.ActivationStrategy)
		{
			value = VariantUtils.CreateFrom(in ActivationStrategy);
			return true;
		}
		if (name == PropertyName.StopActivationStrategy)
		{
			value = VariantUtils.CreateFrom(in StopActivationStrategy);
			return true;
		}
		if (name == PropertyName._time)
		{
			value = VariantUtils.CreateFrom(in _time);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.InteractableComponent, PropertyHint.NodeType, "InteractableComponent", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector3, PropertyName.AxisSpeed, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.Enabled, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.NodeToRotate, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ActivationStrategy, PropertyHint.ResourceType, "ActivationStrategy", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.StopActivationStrategy, PropertyHint.ResourceType, "ActivationStrategy", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName._time, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.InteractableComponent, Variant.From(in InteractableComponent));
		info.AddProperty(PropertyName.AxisSpeed, Variant.From(in AxisSpeed));
		info.AddProperty(PropertyName.Enabled, Variant.From(in Enabled));
		info.AddProperty(PropertyName.NodeToRotate, Variant.From(in NodeToRotate));
		info.AddProperty(PropertyName.ActivationStrategy, Variant.From(in ActivationStrategy));
		info.AddProperty(PropertyName.StopActivationStrategy, Variant.From(in StopActivationStrategy));
		info.AddProperty(PropertyName._time, Variant.From(in _time));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.InteractableComponent, out var value))
		{
			InteractableComponent = value.As<InteractableComponent>();
		}
		if (info.TryGetProperty(PropertyName.AxisSpeed, out var value2))
		{
			AxisSpeed = value2.As<Vector3>();
		}
		if (info.TryGetProperty(PropertyName.Enabled, out var value3))
		{
			Enabled = value3.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.NodeToRotate, out var value4))
		{
			NodeToRotate = value4.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.ActivationStrategy, out var value5))
		{
			ActivationStrategy = value5.As<ActivationStrategy>();
		}
		if (info.TryGetProperty(PropertyName.StopActivationStrategy, out var value6))
		{
			StopActivationStrategy = value6.As<ActivationStrategy>();
		}
		if (info.TryGetProperty(PropertyName._time, out var value7))
		{
			_time = value7.As<float>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.RotateComponent;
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
