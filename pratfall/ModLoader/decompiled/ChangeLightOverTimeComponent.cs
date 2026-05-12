using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/ChangeLightOverTimeComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class ChangeLightOverTimeComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName StartChange = "StartChange";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName InteractableComponent = "InteractableComponent";

		public static readonly StringName Light = "Light";

		public static readonly StringName StartLightChangeActivation = "StartLightChangeActivation";

		public static readonly StringName TotalTime = "TotalTime";

		public static readonly StringName EnergyMultiCurve = "EnergyMultiCurve";

		public static readonly StringName ColorGradient = "ColorGradient";

		public static readonly StringName OmniRangeMultiCurve = "OmniRangeMultiCurve";

		public static readonly StringName _startEnergy = "_startEnergy";

		public static readonly StringName _startOmniRange = "_startOmniRange";

		public static readonly StringName _omniLight = "_omniLight";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[ExportCategory("Mappings")]
	[Export(PropertyHint.None, "")]
	public InteractableComponent InteractableComponent;

	[Export(PropertyHint.None, "")]
	public Light3D Light;

	[Export(PropertyHint.None, "")]
	public ActivationStrategy StartLightChangeActivation;

	[ExportCategory("Light Settings")]
	[Export(PropertyHint.None, "")]
	public float TotalTime = 1f;

	[Export(PropertyHint.None, "")]
	public Curve EnergyMultiCurve;

	[Export(PropertyHint.None, "")]
	public Gradient ColorGradient;

	[ExportCategory("OmniLight Settings")]
	[Export(PropertyHint.None, "")]
	public Curve OmniRangeMultiCurve;

	private float _startEnergy;

	private float _startOmniRange;

	private OmniLight3D _omniLight;

	private JobHandle _changeJob;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		_startEnergy = Light.LightEnergy;
		if (Light is OmniLight3D omniLight)
		{
			_omniLight = omniLight;
			_startOmniRange = _omniLight.OmniRange;
		}
		StartLightChangeActivation = StartLightChangeActivation.Instantiate(Entity, InteractableComponent, delegate
		{
			StartChange();
		});
	}

	public void OnDestroy()
	{
		StartLightChangeActivation.CleanupIfNotNull();
	}

	private void StartChange()
	{
		if (_changeJob.IsValid())
		{
			return;
		}
		_changeJob = LerpJob.Create(delegate(LerpJob job, float p)
		{
			if (Light.IsValid() && EnergyMultiCurve != null)
			{
				Light.LightEnergy = _startEnergy * EnergyMultiCurve.Sample(p);
			}
			if (Light.IsValid() && ColorGradient != null)
			{
				Light.LightColor = ColorGradient.Sample(p);
			}
			if (_omniLight.IsValid() && OmniRangeMultiCurve != null)
			{
				_omniLight.OmniRange = _startOmniRange * OmniRangeMultiCurve.Sample(p);
			}
		}, delegate
		{
		}, TotalTime);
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
			new MethodInfo(MethodName.StartChange, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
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
		if (method == MethodName.StartChange && args.Count == 0)
		{
			StartChange();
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
		if (method == MethodName.StartChange)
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
		if (name == PropertyName.Light)
		{
			Light = VariantUtils.ConvertTo<Light3D>(in value);
			return true;
		}
		if (name == PropertyName.StartLightChangeActivation)
		{
			StartLightChangeActivation = VariantUtils.ConvertTo<ActivationStrategy>(in value);
			return true;
		}
		if (name == PropertyName.TotalTime)
		{
			TotalTime = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.EnergyMultiCurve)
		{
			EnergyMultiCurve = VariantUtils.ConvertTo<Curve>(in value);
			return true;
		}
		if (name == PropertyName.ColorGradient)
		{
			ColorGradient = VariantUtils.ConvertTo<Gradient>(in value);
			return true;
		}
		if (name == PropertyName.OmniRangeMultiCurve)
		{
			OmniRangeMultiCurve = VariantUtils.ConvertTo<Curve>(in value);
			return true;
		}
		if (name == PropertyName._startEnergy)
		{
			_startEnergy = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._startOmniRange)
		{
			_startOmniRange = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._omniLight)
		{
			_omniLight = VariantUtils.ConvertTo<OmniLight3D>(in value);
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
		if (name == PropertyName.Light)
		{
			value = VariantUtils.CreateFrom(in Light);
			return true;
		}
		if (name == PropertyName.StartLightChangeActivation)
		{
			value = VariantUtils.CreateFrom(in StartLightChangeActivation);
			return true;
		}
		if (name == PropertyName.TotalTime)
		{
			value = VariantUtils.CreateFrom(in TotalTime);
			return true;
		}
		if (name == PropertyName.EnergyMultiCurve)
		{
			value = VariantUtils.CreateFrom(in EnergyMultiCurve);
			return true;
		}
		if (name == PropertyName.ColorGradient)
		{
			value = VariantUtils.CreateFrom(in ColorGradient);
			return true;
		}
		if (name == PropertyName.OmniRangeMultiCurve)
		{
			value = VariantUtils.CreateFrom(in OmniRangeMultiCurve);
			return true;
		}
		if (name == PropertyName._startEnergy)
		{
			value = VariantUtils.CreateFrom(in _startEnergy);
			return true;
		}
		if (name == PropertyName._startOmniRange)
		{
			value = VariantUtils.CreateFrom(in _startOmniRange);
			return true;
		}
		if (name == PropertyName._omniLight)
		{
			value = VariantUtils.CreateFrom(in _omniLight);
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
			new PropertyInfo(Variant.Type.Object, PropertyName.Light, PropertyHint.NodeType, "Light3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.StartLightChangeActivation, PropertyHint.ResourceType, "ActivationStrategy", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Nil, "Light Settings", PropertyHint.None, "", PropertyUsageFlags.Category, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.TotalTime, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.EnergyMultiCurve, PropertyHint.ResourceType, "Curve", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ColorGradient, PropertyHint.ResourceType, "Gradient", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Nil, "OmniLight Settings", PropertyHint.None, "", PropertyUsageFlags.Category, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.OmniRangeMultiCurve, PropertyHint.ResourceType, "Curve", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName._startEnergy, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._startOmniRange, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._omniLight, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.InteractableComponent, Variant.From(in InteractableComponent));
		info.AddProperty(PropertyName.Light, Variant.From(in Light));
		info.AddProperty(PropertyName.StartLightChangeActivation, Variant.From(in StartLightChangeActivation));
		info.AddProperty(PropertyName.TotalTime, Variant.From(in TotalTime));
		info.AddProperty(PropertyName.EnergyMultiCurve, Variant.From(in EnergyMultiCurve));
		info.AddProperty(PropertyName.ColorGradient, Variant.From(in ColorGradient));
		info.AddProperty(PropertyName.OmniRangeMultiCurve, Variant.From(in OmniRangeMultiCurve));
		info.AddProperty(PropertyName._startEnergy, Variant.From(in _startEnergy));
		info.AddProperty(PropertyName._startOmniRange, Variant.From(in _startOmniRange));
		info.AddProperty(PropertyName._omniLight, Variant.From(in _omniLight));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.InteractableComponent, out var value))
		{
			InteractableComponent = value.As<InteractableComponent>();
		}
		if (info.TryGetProperty(PropertyName.Light, out var value2))
		{
			Light = value2.As<Light3D>();
		}
		if (info.TryGetProperty(PropertyName.StartLightChangeActivation, out var value3))
		{
			StartLightChangeActivation = value3.As<ActivationStrategy>();
		}
		if (info.TryGetProperty(PropertyName.TotalTime, out var value4))
		{
			TotalTime = value4.As<float>();
		}
		if (info.TryGetProperty(PropertyName.EnergyMultiCurve, out var value5))
		{
			EnergyMultiCurve = value5.As<Curve>();
		}
		if (info.TryGetProperty(PropertyName.ColorGradient, out var value6))
		{
			ColorGradient = value6.As<Gradient>();
		}
		if (info.TryGetProperty(PropertyName.OmniRangeMultiCurve, out var value7))
		{
			OmniRangeMultiCurve = value7.As<Curve>();
		}
		if (info.TryGetProperty(PropertyName._startEnergy, out var value8))
		{
			_startEnergy = value8.As<float>();
		}
		if (info.TryGetProperty(PropertyName._startOmniRange, out var value9))
		{
			_startOmniRange = value9.As<float>();
		}
		if (info.TryGetProperty(PropertyName._omniLight, out var value10))
		{
			_omniLight = value10.As<OmniLight3D>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.ChangeLightOverTimeComponent;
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
