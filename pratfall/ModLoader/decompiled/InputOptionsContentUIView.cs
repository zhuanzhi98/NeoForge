using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.Collections;
using Godot.NativeInterop;

[ScriptPath("res://scripts/ui/options/InputOptionsContentUIView.cs")]
public class InputOptionsContentUIView : OptionsContentUIViewBase
{
	public new class MethodName : OptionsContentUIViewBase.MethodName
	{
		public new static readonly StringName _Ready = "_Ready";

		public new static readonly StringName OnUIUpdate = "OnUIUpdate";

		public new static readonly StringName OnResetCategory = "OnResetCategory";

		public new static readonly StringName UpdateText = "UpdateText";
	}

	public new class PropertyName : OptionsContentUIViewBase.PropertyName
	{
		public static readonly StringName MouseSensitivitySlider = "MouseSensitivitySlider";

		public static readonly StringName GamepadCameraSensitivitySlider = "GamepadCameraSensitivitySlider";

		public static readonly StringName InvertXAxisCarousel = "InvertXAxisCarousel";

		public static readonly StringName InvertYAxisCarousel = "InvertYAxisCarousel";

		public static readonly StringName RemappingRowScene = "RemappingRowScene";

		public static readonly StringName RemappingTable = "RemappingTable";
	}

	public new class SignalName : OptionsContentUIViewBase.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public SliderUIControl MouseSensitivitySlider;

	[Export(PropertyHint.None, "")]
	public SliderUIControl GamepadCameraSensitivitySlider;

	[Export(PropertyHint.None, "")]
	public CarouselUIControl InvertXAxisCarousel;

	[Export(PropertyHint.None, "")]
	public CarouselUIControl InvertYAxisCarousel;

	[Export(PropertyHint.None, "")]
	public PackedScene RemappingRowScene;

	[Export(PropertyHint.None, "")]
	public Control RemappingTable;

	public override void _Ready()
	{
		base._Ready();
		MouseSensitivitySlider.SetValues(10f, 400f, 1f, "F0", "%");
		MouseSensitivitySlider.SetCurrentValue(SettingsManager.Current.Input.MouseSensitivity * 100f);
		MouseSensitivitySlider.SetDefaultValue(SettingsManager.Current.Input.Defaults.MouseSensitivity * 100f);
		SliderUIControl mouseSensitivitySlider = MouseSensitivitySlider;
		mouseSensitivitySlider.OnValueChanged = (Action<float>)Delegate.Combine(mouseSensitivitySlider.OnValueChanged, (Action<float>)delegate(float value)
		{
			SettingsManager.Current.Input.MouseSensitivity = value * 0.01f;
			SettingsManager.Current.Input.Apply();
			SettingsManager.SaveSettings();
		});
		GamepadCameraSensitivitySlider.SetValues(10f, 400f, 1f, "F0", "%");
		GamepadCameraSensitivitySlider.SetCurrentValue(SettingsManager.Current.Input.GamepadCameraSensitivity * 100f);
		GamepadCameraSensitivitySlider.SetDefaultValue(SettingsManager.Current.Input.Defaults.GamepadCameraSensitivity * 100f);
		SliderUIControl gamepadCameraSensitivitySlider = GamepadCameraSensitivitySlider;
		gamepadCameraSensitivitySlider.OnValueChanged = (Action<float>)Delegate.Combine(gamepadCameraSensitivitySlider.OnValueChanged, (Action<float>)delegate(float value)
		{
			SettingsManager.Current.Input.GamepadCameraSensitivity = value * 0.01f;
			SettingsManager.Current.Input.Apply();
			SettingsManager.SaveSettings();
		});
		InvertXAxisCarousel.SetCurrentValue(SettingsManager.Current.Input.InvertXAxis ? 1 : 0);
		InvertXAxisCarousel.SetDefaultValue(SettingsManager.Current.Input.Defaults.InvertXAxis ? 1 : 0);
		CarouselUIControl invertXAxisCarousel = InvertXAxisCarousel;
		invertXAxisCarousel.OnValueChanged = (Action<int>)Delegate.Combine(invertXAxisCarousel.OnValueChanged, (Action<int>)delegate(int index)
		{
			SettingsManager.Current.Input.InvertXAxis = index == 1;
			SettingsManager.Current.Input.Apply();
			SettingsManager.SaveSettings();
		});
		InvertYAxisCarousel.SetCurrentValue(SettingsManager.Current.Input.InvertYAxis ? 1 : 0);
		InvertYAxisCarousel.SetDefaultValue(SettingsManager.Current.Input.Defaults.InvertYAxis ? 1 : 0);
		CarouselUIControl invertYAxisCarousel = InvertYAxisCarousel;
		invertYAxisCarousel.OnValueChanged = (Action<int>)Delegate.Combine(invertYAxisCarousel.OnValueChanged, (Action<int>)delegate(int index)
		{
			SettingsManager.Current.Input.InvertYAxis = index == 1;
			SettingsManager.Current.Input.Apply();
			SettingsManager.SaveSettings();
		});
		foreach (InputSettingsAction cachedActionName in InputActions.CachedActionNames)
		{
			InputRemappingControl inputRemappingControl = (InputRemappingControl)RemappingRowScene.Instantiate(PackedScene.GenEditState.Disabled);
			inputRemappingControl.DisplayName = cachedActionName.DisplayName;
			inputRemappingControl.ActionName = cachedActionName.ActionName;
			RemappingTable.AddChild(inputRemappingControl, forceReadableName: false, InternalMode.Disabled);
		}
	}

	public override void OnUIUpdate(double delta)
	{
		base.OnUIUpdate(delta);
		MouseSensitivitySlider.OnUIUpdate(delta);
		GamepadCameraSensitivitySlider.OnUIUpdate(delta);
		InvertXAxisCarousel.OnUIUpdate(delta);
		InvertYAxisCarousel.OnUIUpdate(delta);
	}

	public override void OnResetCategory()
	{
	}

	protected override void UpdateText()
	{
		MouseSensitivitySlider.Title.Text = Localization.MouseSensitivityText;
		GamepadCameraSensitivitySlider.Title.Text = Localization.GamepadCameraSensitivityText;
		InvertXAxisCarousel.Title.Text = Localization.InvertXAxisText;
		InvertXAxisCarousel.SetValues(new Array<string>
		{
			Localization.OffText,
			Localization.OnText
		});
		InvertYAxisCarousel.Title.Text = Localization.InvertYAxisText;
		InvertYAxisCarousel.SetValues(new Array<string>
		{
			Localization.OffText,
			Localization.OnText
		});
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(4)
		{
			new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnUIUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.OnResetCategory, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.UpdateText, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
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
		if (method == MethodName.OnUIUpdate && args.Count == 1)
		{
			OnUIUpdate(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnResetCategory && args.Count == 0)
		{
			OnResetCategory();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UpdateText && args.Count == 0)
		{
			UpdateText();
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
		if (method == MethodName.OnUIUpdate)
		{
			return true;
		}
		if (method == MethodName.OnResetCategory)
		{
			return true;
		}
		if (method == MethodName.UpdateText)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.MouseSensitivitySlider)
		{
			MouseSensitivitySlider = VariantUtils.ConvertTo<SliderUIControl>(in value);
			return true;
		}
		if (name == PropertyName.GamepadCameraSensitivitySlider)
		{
			GamepadCameraSensitivitySlider = VariantUtils.ConvertTo<SliderUIControl>(in value);
			return true;
		}
		if (name == PropertyName.InvertXAxisCarousel)
		{
			InvertXAxisCarousel = VariantUtils.ConvertTo<CarouselUIControl>(in value);
			return true;
		}
		if (name == PropertyName.InvertYAxisCarousel)
		{
			InvertYAxisCarousel = VariantUtils.ConvertTo<CarouselUIControl>(in value);
			return true;
		}
		if (name == PropertyName.RemappingRowScene)
		{
			RemappingRowScene = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.RemappingTable)
		{
			RemappingTable = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.MouseSensitivitySlider)
		{
			value = VariantUtils.CreateFrom(in MouseSensitivitySlider);
			return true;
		}
		if (name == PropertyName.GamepadCameraSensitivitySlider)
		{
			value = VariantUtils.CreateFrom(in GamepadCameraSensitivitySlider);
			return true;
		}
		if (name == PropertyName.InvertXAxisCarousel)
		{
			value = VariantUtils.CreateFrom(in InvertXAxisCarousel);
			return true;
		}
		if (name == PropertyName.InvertYAxisCarousel)
		{
			value = VariantUtils.CreateFrom(in InvertYAxisCarousel);
			return true;
		}
		if (name == PropertyName.RemappingRowScene)
		{
			value = VariantUtils.CreateFrom(in RemappingRowScene);
			return true;
		}
		if (name == PropertyName.RemappingTable)
		{
			value = VariantUtils.CreateFrom(in RemappingTable);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.MouseSensitivitySlider, PropertyHint.NodeType, "SliderUIControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.GamepadCameraSensitivitySlider, PropertyHint.NodeType, "SliderUIControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.InvertXAxisCarousel, PropertyHint.NodeType, "CarouselUIControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.InvertYAxisCarousel, PropertyHint.NodeType, "CarouselUIControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.RemappingRowScene, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.RemappingTable, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.MouseSensitivitySlider, Variant.From(in MouseSensitivitySlider));
		info.AddProperty(PropertyName.GamepadCameraSensitivitySlider, Variant.From(in GamepadCameraSensitivitySlider));
		info.AddProperty(PropertyName.InvertXAxisCarousel, Variant.From(in InvertXAxisCarousel));
		info.AddProperty(PropertyName.InvertYAxisCarousel, Variant.From(in InvertYAxisCarousel));
		info.AddProperty(PropertyName.RemappingRowScene, Variant.From(in RemappingRowScene));
		info.AddProperty(PropertyName.RemappingTable, Variant.From(in RemappingTable));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.MouseSensitivitySlider, out var value))
		{
			MouseSensitivitySlider = value.As<SliderUIControl>();
		}
		if (info.TryGetProperty(PropertyName.GamepadCameraSensitivitySlider, out var value2))
		{
			GamepadCameraSensitivitySlider = value2.As<SliderUIControl>();
		}
		if (info.TryGetProperty(PropertyName.InvertXAxisCarousel, out var value3))
		{
			InvertXAxisCarousel = value3.As<CarouselUIControl>();
		}
		if (info.TryGetProperty(PropertyName.InvertYAxisCarousel, out var value4))
		{
			InvertYAxisCarousel = value4.As<CarouselUIControl>();
		}
		if (info.TryGetProperty(PropertyName.RemappingRowScene, out var value5))
		{
			RemappingRowScene = value5.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.RemappingTable, out var value6))
		{
			RemappingTable = value6.As<Control>();
		}
	}
}
