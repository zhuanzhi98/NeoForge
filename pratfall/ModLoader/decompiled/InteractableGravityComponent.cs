using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/InteractableGravityComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class InteractableGravityComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName OnDestroy = "OnDestroy";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName InteractableComponent = "InteractableComponent";

		public static readonly StringName RigidBody3D = "RigidBody3D";

		public static readonly StringName TargetGravityScale = "TargetGravityScale";

		public static readonly StringName ChangeGravityActivation = "ChangeGravityActivation";

		public static readonly StringName ResetGravityActivation = "ResetGravityActivation";

		public static readonly StringName _startGravityScale = "_startGravityScale";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[ExportCategory("Mappings")]
	[Export(PropertyHint.None, "")]
	public InteractableComponent InteractableComponent;

	[Export(PropertyHint.None, "")]
	public RigidBody3D RigidBody3D;

	[ExportCategory("Settings")]
	[Export(PropertyHint.None, "")]
	public float TargetGravityScale;

	[Export(PropertyHint.None, "")]
	public ActivationStrategy ChangeGravityActivation;

	[Export(PropertyHint.None, "")]
	public ActivationStrategy ResetGravityActivation;

	private float _startGravityScale;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		_startGravityScale = RigidBody3D.GravityScale;
		ChangeGravityActivation = ChangeGravityActivation.Instantiate(Entity, InteractableComponent, delegate
		{
			RigidBody3D.GravityScale = TargetGravityScale;
		});
		ResetGravityActivation = ResetGravityActivation.Instantiate(Entity, InteractableComponent, delegate
		{
			RigidBody3D.GravityScale = _startGravityScale;
		});
	}

	public void OnDestroy()
	{
		ChangeGravityActivation.CleanupIfNotNull();
		ResetGravityActivation.CleanupIfNotNull();
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(3)
		{
			new MethodInfo(MethodName.OnReady, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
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
		if (name == PropertyName.RigidBody3D)
		{
			RigidBody3D = VariantUtils.ConvertTo<RigidBody3D>(in value);
			return true;
		}
		if (name == PropertyName.TargetGravityScale)
		{
			TargetGravityScale = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.ChangeGravityActivation)
		{
			ChangeGravityActivation = VariantUtils.ConvertTo<ActivationStrategy>(in value);
			return true;
		}
		if (name == PropertyName.ResetGravityActivation)
		{
			ResetGravityActivation = VariantUtils.ConvertTo<ActivationStrategy>(in value);
			return true;
		}
		if (name == PropertyName._startGravityScale)
		{
			_startGravityScale = VariantUtils.ConvertTo<float>(in value);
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
		if (name == PropertyName.RigidBody3D)
		{
			value = VariantUtils.CreateFrom(in RigidBody3D);
			return true;
		}
		if (name == PropertyName.TargetGravityScale)
		{
			value = VariantUtils.CreateFrom(in TargetGravityScale);
			return true;
		}
		if (name == PropertyName.ChangeGravityActivation)
		{
			value = VariantUtils.CreateFrom(in ChangeGravityActivation);
			return true;
		}
		if (name == PropertyName.ResetGravityActivation)
		{
			value = VariantUtils.CreateFrom(in ResetGravityActivation);
			return true;
		}
		if (name == PropertyName._startGravityScale)
		{
			value = VariantUtils.CreateFrom(in _startGravityScale);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Nil, "Mappings", PropertyHint.None, "", PropertyUsageFlags.Category, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.InteractableComponent, PropertyHint.NodeType, "InteractableComponent", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.RigidBody3D, PropertyHint.NodeType, "RigidBody3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Nil, "Settings", PropertyHint.None, "", PropertyUsageFlags.Category, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.TargetGravityScale, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ChangeGravityActivation, PropertyHint.ResourceType, "ActivationStrategy", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ResetGravityActivation, PropertyHint.ResourceType, "ActivationStrategy", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName._startGravityScale, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.InteractableComponent, Variant.From(in InteractableComponent));
		info.AddProperty(PropertyName.RigidBody3D, Variant.From(in RigidBody3D));
		info.AddProperty(PropertyName.TargetGravityScale, Variant.From(in TargetGravityScale));
		info.AddProperty(PropertyName.ChangeGravityActivation, Variant.From(in ChangeGravityActivation));
		info.AddProperty(PropertyName.ResetGravityActivation, Variant.From(in ResetGravityActivation));
		info.AddProperty(PropertyName._startGravityScale, Variant.From(in _startGravityScale));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.InteractableComponent, out var value))
		{
			InteractableComponent = value.As<InteractableComponent>();
		}
		if (info.TryGetProperty(PropertyName.RigidBody3D, out var value2))
		{
			RigidBody3D = value2.As<RigidBody3D>();
		}
		if (info.TryGetProperty(PropertyName.TargetGravityScale, out var value3))
		{
			TargetGravityScale = value3.As<float>();
		}
		if (info.TryGetProperty(PropertyName.ChangeGravityActivation, out var value4))
		{
			ChangeGravityActivation = value4.As<ActivationStrategy>();
		}
		if (info.TryGetProperty(PropertyName.ResetGravityActivation, out var value5))
		{
			ResetGravityActivation = value5.As<ActivationStrategy>();
		}
		if (info.TryGetProperty(PropertyName._startGravityScale, out var value6))
		{
			_startGravityScale = value6.As<float>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.InteractableGravityComponent;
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
