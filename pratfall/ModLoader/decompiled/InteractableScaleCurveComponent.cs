using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/InteractableScaleCurveComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class InteractableScaleCurveComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName StartAnimation = "StartAnimation";

		public static readonly StringName ApplyScale = "ApplyScale";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName InteractableComponent = "InteractableComponent";

		public static readonly StringName TargetNode3D = "TargetNode3D";

		public static readonly StringName ScaleCurveX = "ScaleCurveX";

		public static readonly StringName ScaleCurveY = "ScaleCurveY";

		public static readonly StringName ScaleCurveZ = "ScaleCurveZ";

		public static readonly StringName Duration = "Duration";

		public static readonly StringName Sound = "Sound";

		public static readonly StringName ResetScaleOnCancel = "ResetScaleOnCancel";

		public static readonly StringName StartScaleActivation = "StartScaleActivation";

		public static readonly StringName CancelScaleActivation = "CancelScaleActivation";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[ExportCategory("Mappings")]
	[Export(PropertyHint.None, "")]
	public InteractableComponent InteractableComponent;

	[Export(PropertyHint.None, "")]
	public Node3D TargetNode3D;

	[Export(PropertyHint.None, "")]
	public Curve ScaleCurveX;

	[Export(PropertyHint.None, "")]
	public Curve ScaleCurveY;

	[Export(PropertyHint.None, "")]
	public Curve ScaleCurveZ;

	[Export(PropertyHint.None, "")]
	public float Duration = 1f;

	[Export(PropertyHint.None, "")]
	public AudioClip Sound;

	[Export(PropertyHint.None, "")]
	public bool ResetScaleOnCancel;

	[ExportCategory("Settings")]
	[Export(PropertyHint.None, "")]
	public ActivationStrategy StartScaleActivation;

	[Export(PropertyHint.None, "")]
	public ActivationStrategy CancelScaleActivation;

	private JobHandle _job;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		StartScaleActivation = StartScaleActivation.Instantiate(Entity, InteractableComponent, delegate
		{
			StartAnimation();
		});
		CancelScaleActivation = CancelScaleActivation.Instantiate(Entity, InteractableComponent, delegate
		{
			Job.Cancel(ref _job);
			if (ResetScaleOnCancel)
			{
				ApplyScale(0f);
			}
		});
	}

	public void OnDestroy()
	{
		StartScaleActivation.CleanupIfNotNull();
		CancelScaleActivation.CleanupIfNotNull();
	}

	private void StartAnimation()
	{
		if (_job.IsValid())
		{
			return;
		}
		if (TargetNode3D.IsValid())
		{
			Sound.Play(TargetNode3D.GlobalPosition);
		}
		_job = LerpJob.Create(delegate(LerpJob j, float p)
		{
			if (TargetNode3D.IsValid())
			{
				ApplyScale(p);
			}
		}, delegate
		{
		}, Duration);
	}

	private void ApplyScale(float p)
	{
		Vector3 scale = default(Vector3);
		scale.X = ScaleCurveX.Sample(p);
		if (ScaleCurveY.IsValid())
		{
			scale.Y = ScaleCurveY.Sample(p);
		}
		else
		{
			scale.Y = scale.X;
		}
		if (ScaleCurveZ.IsValid())
		{
			scale.Z = ScaleCurveZ.Sample(p);
		}
		else
		{
			scale.Z = scale.X;
		}
		scale.X = Mathf.Max(1E-05f, scale.X);
		scale.Y = Mathf.Max(1E-05f, scale.Y);
		scale.Z = Mathf.Max(1E-05f, scale.Z);
		if (scale.IsFinite())
		{
			TargetNode3D.Scale = scale;
		}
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
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.StartAnimation, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ApplyScale, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "p", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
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
		if (method == MethodName.StartAnimation && args.Count == 0)
		{
			StartAnimation();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ApplyScale && args.Count == 1)
		{
			ApplyScale(VariantUtils.ConvertTo<float>(in args[0]));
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
		if (method == MethodName.StartAnimation)
		{
			return true;
		}
		if (method == MethodName.ApplyScale)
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
		if (name == PropertyName.TargetNode3D)
		{
			TargetNode3D = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.ScaleCurveX)
		{
			ScaleCurveX = VariantUtils.ConvertTo<Curve>(in value);
			return true;
		}
		if (name == PropertyName.ScaleCurveY)
		{
			ScaleCurveY = VariantUtils.ConvertTo<Curve>(in value);
			return true;
		}
		if (name == PropertyName.ScaleCurveZ)
		{
			ScaleCurveZ = VariantUtils.ConvertTo<Curve>(in value);
			return true;
		}
		if (name == PropertyName.Duration)
		{
			Duration = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.Sound)
		{
			Sound = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.ResetScaleOnCancel)
		{
			ResetScaleOnCancel = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.StartScaleActivation)
		{
			StartScaleActivation = VariantUtils.ConvertTo<ActivationStrategy>(in value);
			return true;
		}
		if (name == PropertyName.CancelScaleActivation)
		{
			CancelScaleActivation = VariantUtils.ConvertTo<ActivationStrategy>(in value);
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
		if (name == PropertyName.TargetNode3D)
		{
			value = VariantUtils.CreateFrom(in TargetNode3D);
			return true;
		}
		if (name == PropertyName.ScaleCurveX)
		{
			value = VariantUtils.CreateFrom(in ScaleCurveX);
			return true;
		}
		if (name == PropertyName.ScaleCurveY)
		{
			value = VariantUtils.CreateFrom(in ScaleCurveY);
			return true;
		}
		if (name == PropertyName.ScaleCurveZ)
		{
			value = VariantUtils.CreateFrom(in ScaleCurveZ);
			return true;
		}
		if (name == PropertyName.Duration)
		{
			value = VariantUtils.CreateFrom(in Duration);
			return true;
		}
		if (name == PropertyName.Sound)
		{
			value = VariantUtils.CreateFrom(in Sound);
			return true;
		}
		if (name == PropertyName.ResetScaleOnCancel)
		{
			value = VariantUtils.CreateFrom(in ResetScaleOnCancel);
			return true;
		}
		if (name == PropertyName.StartScaleActivation)
		{
			value = VariantUtils.CreateFrom(in StartScaleActivation);
			return true;
		}
		if (name == PropertyName.CancelScaleActivation)
		{
			value = VariantUtils.CreateFrom(in CancelScaleActivation);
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
			new PropertyInfo(Variant.Type.Object, PropertyName.TargetNode3D, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ScaleCurveX, PropertyHint.ResourceType, "Curve", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ScaleCurveY, PropertyHint.ResourceType, "Curve", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ScaleCurveZ, PropertyHint.ResourceType, "Curve", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.Duration, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Sound, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.ResetScaleOnCancel, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Nil, "Settings", PropertyHint.None, "", PropertyUsageFlags.Category, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.StartScaleActivation, PropertyHint.ResourceType, "ActivationStrategy", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.CancelScaleActivation, PropertyHint.ResourceType, "ActivationStrategy", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.InteractableComponent, Variant.From(in InteractableComponent));
		info.AddProperty(PropertyName.TargetNode3D, Variant.From(in TargetNode3D));
		info.AddProperty(PropertyName.ScaleCurveX, Variant.From(in ScaleCurveX));
		info.AddProperty(PropertyName.ScaleCurveY, Variant.From(in ScaleCurveY));
		info.AddProperty(PropertyName.ScaleCurveZ, Variant.From(in ScaleCurveZ));
		info.AddProperty(PropertyName.Duration, Variant.From(in Duration));
		info.AddProperty(PropertyName.Sound, Variant.From(in Sound));
		info.AddProperty(PropertyName.ResetScaleOnCancel, Variant.From(in ResetScaleOnCancel));
		info.AddProperty(PropertyName.StartScaleActivation, Variant.From(in StartScaleActivation));
		info.AddProperty(PropertyName.CancelScaleActivation, Variant.From(in CancelScaleActivation));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.InteractableComponent, out var value))
		{
			InteractableComponent = value.As<InteractableComponent>();
		}
		if (info.TryGetProperty(PropertyName.TargetNode3D, out var value2))
		{
			TargetNode3D = value2.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.ScaleCurveX, out var value3))
		{
			ScaleCurveX = value3.As<Curve>();
		}
		if (info.TryGetProperty(PropertyName.ScaleCurveY, out var value4))
		{
			ScaleCurveY = value4.As<Curve>();
		}
		if (info.TryGetProperty(PropertyName.ScaleCurveZ, out var value5))
		{
			ScaleCurveZ = value5.As<Curve>();
		}
		if (info.TryGetProperty(PropertyName.Duration, out var value6))
		{
			Duration = value6.As<float>();
		}
		if (info.TryGetProperty(PropertyName.Sound, out var value7))
		{
			Sound = value7.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.ResetScaleOnCancel, out var value8))
		{
			ResetScaleOnCancel = value8.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.StartScaleActivation, out var value9))
		{
			StartScaleActivation = value9.As<ActivationStrategy>();
		}
		if (info.TryGetProperty(PropertyName.CancelScaleActivation, out var value10))
		{
			CancelScaleActivation = value10.As<ActivationStrategy>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.InteractableScaleCurveComponent;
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
