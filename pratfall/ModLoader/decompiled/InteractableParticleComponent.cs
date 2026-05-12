using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/InteractableParticleComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class InteractableParticleComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName DelayDestruction = "DelayDestruction";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName InteractableComponent = "InteractableComponent";

		public static readonly StringName Particles = "Particles";

		public static readonly StringName DestroyDelay = "DestroyDelay";

		public static readonly StringName StartEmittingActivation = "StartEmittingActivation";

		public static readonly StringName StopEmittingActivation = "StopEmittingActivation";

		public static readonly StringName DelayDestroyActivation = "DelayDestroyActivation";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[ExportCategory("Mappings")]
	[Export(PropertyHint.None, "")]
	public InteractableComponent InteractableComponent;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D Particles;

	[ExportCategory("Settings")]
	[Export(PropertyHint.None, "")]
	public float DestroyDelay;

	[Export(PropertyHint.None, "")]
	public ActivationStrategy StartEmittingActivation;

	[Export(PropertyHint.None, "")]
	public ActivationStrategy StopEmittingActivation;

	[Export(PropertyHint.None, "")]
	public ActivationStrategy DelayDestroyActivation;

	private JobHandle _delayJob;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		StartEmittingActivation = StartEmittingActivation.Instantiate(Entity, InteractableComponent, delegate
		{
			if (Particles.IsValid())
			{
				Particles.Emitting = true;
			}
		});
		StopEmittingActivation = StopEmittingActivation.Instantiate(Entity, InteractableComponent, delegate
		{
			if (Particles.IsValid())
			{
				Particles.Emitting = false;
			}
		});
		DelayDestroyActivation = DelayDestroyActivation.Instantiate(Entity, InteractableComponent, delegate
		{
			if (this.IsValid())
			{
				DelayDestruction();
			}
		});
	}

	public void OnDestroy()
	{
		StartEmittingActivation.CleanupIfNotNull();
		StopEmittingActivation.CleanupIfNotNull();
		DelayDestroyActivation.CleanupIfNotNull();
	}

	private void DelayDestruction()
	{
		if (!(DestroyDelay > 0f) || _delayJob.IsValid() || !Particles.IsValid())
		{
			return;
		}
		if (LevelManager.GetActiveWorldRoot(out var worldRoot))
		{
			Particles.Reparent(worldRoot);
		}
		_delayJob = WaitJob.Create(delegate
		{
			if (Particles.IsValid())
			{
				Particles.QueueFree();
			}
		}, DestroyDelay);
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
			new MethodInfo(MethodName.DelayDestruction, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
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
		if (method == MethodName.DelayDestruction && args.Count == 0)
		{
			DelayDestruction();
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
		if (method == MethodName.DelayDestruction)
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
		if (name == PropertyName.Particles)
		{
			Particles = VariantUtils.ConvertTo<GpuParticles3D>(in value);
			return true;
		}
		if (name == PropertyName.DestroyDelay)
		{
			DestroyDelay = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.StartEmittingActivation)
		{
			StartEmittingActivation = VariantUtils.ConvertTo<ActivationStrategy>(in value);
			return true;
		}
		if (name == PropertyName.StopEmittingActivation)
		{
			StopEmittingActivation = VariantUtils.ConvertTo<ActivationStrategy>(in value);
			return true;
		}
		if (name == PropertyName.DelayDestroyActivation)
		{
			DelayDestroyActivation = VariantUtils.ConvertTo<ActivationStrategy>(in value);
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
		if (name == PropertyName.Particles)
		{
			value = VariantUtils.CreateFrom(in Particles);
			return true;
		}
		if (name == PropertyName.DestroyDelay)
		{
			value = VariantUtils.CreateFrom(in DestroyDelay);
			return true;
		}
		if (name == PropertyName.StartEmittingActivation)
		{
			value = VariantUtils.CreateFrom(in StartEmittingActivation);
			return true;
		}
		if (name == PropertyName.StopEmittingActivation)
		{
			value = VariantUtils.CreateFrom(in StopEmittingActivation);
			return true;
		}
		if (name == PropertyName.DelayDestroyActivation)
		{
			value = VariantUtils.CreateFrom(in DelayDestroyActivation);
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
			new PropertyInfo(Variant.Type.Object, PropertyName.Particles, PropertyHint.NodeType, "GPUParticles3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Nil, "Settings", PropertyHint.None, "", PropertyUsageFlags.Category, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.DestroyDelay, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.StartEmittingActivation, PropertyHint.ResourceType, "ActivationStrategy", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.StopEmittingActivation, PropertyHint.ResourceType, "ActivationStrategy", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.DelayDestroyActivation, PropertyHint.ResourceType, "ActivationStrategy", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.InteractableComponent, Variant.From(in InteractableComponent));
		info.AddProperty(PropertyName.Particles, Variant.From(in Particles));
		info.AddProperty(PropertyName.DestroyDelay, Variant.From(in DestroyDelay));
		info.AddProperty(PropertyName.StartEmittingActivation, Variant.From(in StartEmittingActivation));
		info.AddProperty(PropertyName.StopEmittingActivation, Variant.From(in StopEmittingActivation));
		info.AddProperty(PropertyName.DelayDestroyActivation, Variant.From(in DelayDestroyActivation));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.InteractableComponent, out var value))
		{
			InteractableComponent = value.As<InteractableComponent>();
		}
		if (info.TryGetProperty(PropertyName.Particles, out var value2))
		{
			Particles = value2.As<GpuParticles3D>();
		}
		if (info.TryGetProperty(PropertyName.DestroyDelay, out var value3))
		{
			DestroyDelay = value3.As<float>();
		}
		if (info.TryGetProperty(PropertyName.StartEmittingActivation, out var value4))
		{
			StartEmittingActivation = value4.As<ActivationStrategy>();
		}
		if (info.TryGetProperty(PropertyName.StopEmittingActivation, out var value5))
		{
			StopEmittingActivation = value5.As<ActivationStrategy>();
		}
		if (info.TryGetProperty(PropertyName.DelayDestroyActivation, out var value6))
		{
			DelayDestroyActivation = value6.As<ActivationStrategy>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.InteractableParticleComponent;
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
