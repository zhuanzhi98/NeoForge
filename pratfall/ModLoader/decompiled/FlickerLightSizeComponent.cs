using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/FlickerLightSizeComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class FlickerLightSizeComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public new static readonly StringName _Ready = "_Ready";

		public static readonly StringName OnUpdate = "OnUpdate";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName Light = "Light";

		public static readonly StringName FlickerAmount = "FlickerAmount";

		public static readonly StringName FlickerSpeed = "FlickerSpeed";

		public static readonly StringName RandomFlicker = "RandomFlicker";

		public static readonly StringName _startSize = "_startSize";

		public static readonly StringName _timer = "_timer";

		public static readonly StringName _flickerMulti = "_flickerMulti";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[ExportCategory("Mappings")]
	[Export(PropertyHint.None, "")]
	public Light3D Light;

	[ExportCategory("Settings")]
	[Export(PropertyHint.None, "")]
	public float FlickerAmount = 0.5f;

	[Export(PropertyHint.None, "")]
	public float FlickerSpeed = 5f;

	[Export(PropertyHint.None, "")]
	public float RandomFlicker = 0.5f;

	private float _startSize;

	private float _timer;

	private float _flickerMulti;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public override void _Ready()
	{
		_startSize = Light.LightSize;
	}

	public void OnUpdate(double delta)
	{
		Light.LightSize = _startSize + ((1f + Mathf.Sin(_timer) * 0.5f) * FlickerAmount + GD.Randf() * RandomFlicker) * _startSize;
		_timer += (float)delta * FlickerSpeed;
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
			new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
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
		if (method == MethodName._Ready && args.Count == 0)
		{
			_Ready();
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
		if (method == MethodName._Ready)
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
		if (name == PropertyName.Light)
		{
			Light = VariantUtils.ConvertTo<Light3D>(in value);
			return true;
		}
		if (name == PropertyName.FlickerAmount)
		{
			FlickerAmount = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.FlickerSpeed)
		{
			FlickerSpeed = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.RandomFlicker)
		{
			RandomFlicker = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._startSize)
		{
			_startSize = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._timer)
		{
			_timer = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._flickerMulti)
		{
			_flickerMulti = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Light)
		{
			value = VariantUtils.CreateFrom(in Light);
			return true;
		}
		if (name == PropertyName.FlickerAmount)
		{
			value = VariantUtils.CreateFrom(in FlickerAmount);
			return true;
		}
		if (name == PropertyName.FlickerSpeed)
		{
			value = VariantUtils.CreateFrom(in FlickerSpeed);
			return true;
		}
		if (name == PropertyName.RandomFlicker)
		{
			value = VariantUtils.CreateFrom(in RandomFlicker);
			return true;
		}
		if (name == PropertyName._startSize)
		{
			value = VariantUtils.CreateFrom(in _startSize);
			return true;
		}
		if (name == PropertyName._timer)
		{
			value = VariantUtils.CreateFrom(in _timer);
			return true;
		}
		if (name == PropertyName._flickerMulti)
		{
			value = VariantUtils.CreateFrom(in _flickerMulti);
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
			new PropertyInfo(Variant.Type.Object, PropertyName.Light, PropertyHint.NodeType, "Light3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Nil, "Settings", PropertyHint.None, "", PropertyUsageFlags.Category, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.FlickerAmount, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.FlickerSpeed, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.RandomFlicker, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName._startSize, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._timer, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._flickerMulti, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Light, Variant.From(in Light));
		info.AddProperty(PropertyName.FlickerAmount, Variant.From(in FlickerAmount));
		info.AddProperty(PropertyName.FlickerSpeed, Variant.From(in FlickerSpeed));
		info.AddProperty(PropertyName.RandomFlicker, Variant.From(in RandomFlicker));
		info.AddProperty(PropertyName._startSize, Variant.From(in _startSize));
		info.AddProperty(PropertyName._timer, Variant.From(in _timer));
		info.AddProperty(PropertyName._flickerMulti, Variant.From(in _flickerMulti));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Light, out var value))
		{
			Light = value.As<Light3D>();
		}
		if (info.TryGetProperty(PropertyName.FlickerAmount, out var value2))
		{
			FlickerAmount = value2.As<float>();
		}
		if (info.TryGetProperty(PropertyName.FlickerSpeed, out var value3))
		{
			FlickerSpeed = value3.As<float>();
		}
		if (info.TryGetProperty(PropertyName.RandomFlicker, out var value4))
		{
			RandomFlicker = value4.As<float>();
		}
		if (info.TryGetProperty(PropertyName._startSize, out var value5))
		{
			_startSize = value5.As<float>();
		}
		if (info.TryGetProperty(PropertyName._timer, out var value6))
		{
			_timer = value6.As<float>();
		}
		if (info.TryGetProperty(PropertyName._flickerMulti, out var value7))
		{
			_flickerMulti = value7.As<float>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.FlickerLightSizeComponent;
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
