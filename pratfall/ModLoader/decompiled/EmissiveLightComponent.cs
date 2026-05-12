using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/EmissiveLightComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class EmissiveLightComponent : Node, IComponent
{
	public new class MethodName : Node.MethodName
	{
		public new static readonly StringName _Ready = "_Ready";

		public new static readonly StringName _Process = "_Process";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName MeshInstance = "MeshInstance";

		public static readonly StringName BlinkSpeed = "BlinkSpeed";

		public static readonly StringName EmissiveColor = "EmissiveColor";

		public static readonly StringName MinIntensity = "MinIntensity";

		public static readonly StringName MaxIntensity = "MaxIntensity";

		public static readonly StringName _material = "_material";

		public static readonly StringName _time = "_time";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public MeshInstance3D MeshInstance;

	[ExportGroup("Settings", "")]
	[Export(PropertyHint.None, "")]
	public float BlinkSpeed = 0.25f;

	[Export(PropertyHint.None, "")]
	public Color EmissiveColor = Colors.Red;

	[Export(PropertyHint.None, "")]
	public float MinIntensity = 0.1f;

	[Export(PropertyHint.None, "")]
	public float MaxIntensity = 1f;

	private StandardMaterial3D _material;

	private double _time;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public override void _Ready()
	{
		base._Ready();
		_material = ((StandardMaterial3D)(MeshInstance.GetSurfaceOverrideMaterial(0)?.Duplicate())) ?? new StandardMaterial3D();
		if (MeshInstance.GetSurfaceOverrideMaterial(0) == null)
		{
			_material.EmissionEnabled = true;
			MeshInstance.SetSurfaceOverrideMaterial(0, _material);
		}
	}

	public override void _Process(double delta)
	{
		_time += delta;
		float num = Mathf.Lerp(MinIntensity, MaxIntensity, (Mathf.Sin((float)_time * BlinkSpeed * (float)Math.PI * 2f) + 1f) / 2f);
		_material.EmissionEnabled = true;
		_material.Set(Constants.EmissionEnergyMultiplierParam, num);
		_material.Set(Constants.EmissionParam, EmissiveColor);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(2)
		{
			new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Process, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName._Ready && args.Count == 0)
		{
			_Ready();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._Process && args.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName._Ready)
		{
			return true;
		}
		if (method == MethodName._Process)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.MeshInstance)
		{
			MeshInstance = VariantUtils.ConvertTo<MeshInstance3D>(in value);
			return true;
		}
		if (name == PropertyName.BlinkSpeed)
		{
			BlinkSpeed = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.EmissiveColor)
		{
			EmissiveColor = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == PropertyName.MinIntensity)
		{
			MinIntensity = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.MaxIntensity)
		{
			MaxIntensity = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._material)
		{
			_material = VariantUtils.ConvertTo<StandardMaterial3D>(in value);
			return true;
		}
		if (name == PropertyName._time)
		{
			_time = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.MeshInstance)
		{
			value = VariantUtils.CreateFrom(in MeshInstance);
			return true;
		}
		if (name == PropertyName.BlinkSpeed)
		{
			value = VariantUtils.CreateFrom(in BlinkSpeed);
			return true;
		}
		if (name == PropertyName.EmissiveColor)
		{
			value = VariantUtils.CreateFrom(in EmissiveColor);
			return true;
		}
		if (name == PropertyName.MinIntensity)
		{
			value = VariantUtils.CreateFrom(in MinIntensity);
			return true;
		}
		if (name == PropertyName.MaxIntensity)
		{
			value = VariantUtils.CreateFrom(in MaxIntensity);
			return true;
		}
		if (name == PropertyName._material)
		{
			value = VariantUtils.CreateFrom(in _material);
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
			new PropertyInfo(Variant.Type.Nil, "Mappings", PropertyHint.None, "", PropertyUsageFlags.Group, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.MeshInstance, PropertyHint.NodeType, "MeshInstance3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Nil, "Settings", PropertyHint.None, "", PropertyUsageFlags.Group, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.BlinkSpeed, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Color, PropertyName.EmissiveColor, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.MinIntensity, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.MaxIntensity, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName._material, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._time, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.MeshInstance, Variant.From(in MeshInstance));
		info.AddProperty(PropertyName.BlinkSpeed, Variant.From(in BlinkSpeed));
		info.AddProperty(PropertyName.EmissiveColor, Variant.From(in EmissiveColor));
		info.AddProperty(PropertyName.MinIntensity, Variant.From(in MinIntensity));
		info.AddProperty(PropertyName.MaxIntensity, Variant.From(in MaxIntensity));
		info.AddProperty(PropertyName._material, Variant.From(in _material));
		info.AddProperty(PropertyName._time, Variant.From(in _time));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.MeshInstance, out var value))
		{
			MeshInstance = value.As<MeshInstance3D>();
		}
		if (info.TryGetProperty(PropertyName.BlinkSpeed, out var value2))
		{
			BlinkSpeed = value2.As<float>();
		}
		if (info.TryGetProperty(PropertyName.EmissiveColor, out var value3))
		{
			EmissiveColor = value3.As<Color>();
		}
		if (info.TryGetProperty(PropertyName.MinIntensity, out var value4))
		{
			MinIntensity = value4.As<float>();
		}
		if (info.TryGetProperty(PropertyName.MaxIntensity, out var value5))
		{
			MaxIntensity = value5.As<float>();
		}
		if (info.TryGetProperty(PropertyName._material, out var value6))
		{
			_material = value6.As<StandardMaterial3D>();
		}
		if (info.TryGetProperty(PropertyName._time, out var value7))
		{
			_time = value7.As<double>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.EmissiveLightComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}
}
