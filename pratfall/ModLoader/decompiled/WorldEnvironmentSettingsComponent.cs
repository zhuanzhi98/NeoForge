using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/WorldEnvironmentSettingsComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class WorldEnvironmentSettingsComponent : Node, IComponent
{
	public new class MethodName : Node.MethodName
	{
		public new static readonly StringName _Ready = "_Ready";

		public new static readonly StringName _Notification = "_Notification";

		public static readonly StringName OnBrightnessChanged = "OnBrightnessChanged";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName WorldEnvironment = "WorldEnvironment";

		public static readonly StringName DuplicateEnvironment = "DuplicateEnvironment";

		public static readonly StringName UseBrightnessMultiplier = "UseBrightnessMultiplier";

		public static readonly StringName BrightnessMultiplier = "BrightnessMultiplier";

		public static readonly StringName _defaultBrightness = "_defaultBrightness";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public WorldEnvironment WorldEnvironment;

	[Export(PropertyHint.None, "")]
	public bool DuplicateEnvironment;

	[Export(PropertyHint.None, "")]
	public bool UseBrightnessMultiplier = true;

	[Export(PropertyHint.None, "")]
	public float BrightnessMultiplier = 1f;

	private float _defaultBrightness;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public override void _Ready()
	{
		base._Ready();
		VideoSettings.OnBrightnessChanged = (Action)Delegate.Combine(VideoSettings.OnBrightnessChanged, new Action(OnBrightnessChanged));
		if (DuplicateEnvironment)
		{
			WorldEnvironment.Environment = (Godot.Environment)WorldEnvironment.Environment.Duplicate();
		}
		if (WorldEnvironment.IsValid())
		{
			_defaultBrightness = WorldEnvironment.Environment.AdjustmentBrightness;
		}
		OnBrightnessChanged();
	}

	public override void _Notification(int what)
	{
		if ((long)what == 1)
		{
			VideoSettings.OnBrightnessChanged = (Action)Delegate.Remove(VideoSettings.OnBrightnessChanged, new Action(OnBrightnessChanged));
		}
	}

	private void OnBrightnessChanged()
	{
		if (WorldEnvironment.IsValid() && WorldEnvironment.Environment.IsValid())
		{
			if (UseBrightnessMultiplier)
			{
				float num = 1f + (SettingsManager.Current.Video.Brightness - 1f) * BrightnessMultiplier;
				WorldEnvironment.Environment.AdjustmentBrightness = _defaultBrightness * num;
			}
			else
			{
				WorldEnvironment.Environment.AdjustmentBrightness = _defaultBrightness * SettingsManager.Current.Video.Brightness;
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(3)
		{
			new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Notification, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "what", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.OnBrightnessChanged, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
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
		if (method == MethodName._Notification && args.Count == 1)
		{
			_Notification(VariantUtils.ConvertTo<int>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnBrightnessChanged && args.Count == 0)
		{
			OnBrightnessChanged();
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
		if (method == MethodName._Notification)
		{
			return true;
		}
		if (method == MethodName.OnBrightnessChanged)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.WorldEnvironment)
		{
			WorldEnvironment = VariantUtils.ConvertTo<WorldEnvironment>(in value);
			return true;
		}
		if (name == PropertyName.DuplicateEnvironment)
		{
			DuplicateEnvironment = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.UseBrightnessMultiplier)
		{
			UseBrightnessMultiplier = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.BrightnessMultiplier)
		{
			BrightnessMultiplier = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._defaultBrightness)
		{
			_defaultBrightness = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.WorldEnvironment)
		{
			value = VariantUtils.CreateFrom(in WorldEnvironment);
			return true;
		}
		if (name == PropertyName.DuplicateEnvironment)
		{
			value = VariantUtils.CreateFrom(in DuplicateEnvironment);
			return true;
		}
		if (name == PropertyName.UseBrightnessMultiplier)
		{
			value = VariantUtils.CreateFrom(in UseBrightnessMultiplier);
			return true;
		}
		if (name == PropertyName.BrightnessMultiplier)
		{
			value = VariantUtils.CreateFrom(in BrightnessMultiplier);
			return true;
		}
		if (name == PropertyName._defaultBrightness)
		{
			value = VariantUtils.CreateFrom(in _defaultBrightness);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.WorldEnvironment, PropertyHint.NodeType, "WorldEnvironment", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.DuplicateEnvironment, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.UseBrightnessMultiplier, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.BrightnessMultiplier, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName._defaultBrightness, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.WorldEnvironment, Variant.From(in WorldEnvironment));
		info.AddProperty(PropertyName.DuplicateEnvironment, Variant.From(in DuplicateEnvironment));
		info.AddProperty(PropertyName.UseBrightnessMultiplier, Variant.From(in UseBrightnessMultiplier));
		info.AddProperty(PropertyName.BrightnessMultiplier, Variant.From(in BrightnessMultiplier));
		info.AddProperty(PropertyName._defaultBrightness, Variant.From(in _defaultBrightness));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.WorldEnvironment, out var value))
		{
			WorldEnvironment = value.As<WorldEnvironment>();
		}
		if (info.TryGetProperty(PropertyName.DuplicateEnvironment, out var value2))
		{
			DuplicateEnvironment = value2.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.UseBrightnessMultiplier, out var value3))
		{
			UseBrightnessMultiplier = value3.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.BrightnessMultiplier, out var value4))
		{
			BrightnessMultiplier = value4.As<float>();
		}
		if (info.TryGetProperty(PropertyName._defaultBrightness, out var value5))
		{
			_defaultBrightness = value5.As<float>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.WorldEnvironmentSettingsComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}
}
