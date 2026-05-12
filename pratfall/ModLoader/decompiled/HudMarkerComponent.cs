using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/HudMarkerComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class HudMarkerComponent : Node3D, IComponent, ILifecycleHandler
{
	public new class MethodName : Node3D.MethodName
	{
		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName OnUpdate = "OnUpdate";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node3D.PropertyName
	{
		public static readonly StringName Control = "Control";

		public static readonly StringName Enabled = "Enabled";

		public static readonly StringName ShowOffScreenAtBorder = "ShowOffScreenAtBorder";

		public static readonly StringName MaxDistance = "MaxDistance";

		public static readonly StringName MinDistance = "MinDistance";

		public static readonly StringName ShowDistance = "ShowDistance";

		public static readonly StringName DistanceLabelBox = "DistanceLabelBox";

		public static readonly StringName DistanceLabel = "DistanceLabel";

		public static readonly StringName MinDistanceToShowLabel = "MinDistanceToShowLabel";

		public static readonly StringName _lastDistance = "_lastDistance";
	}

	public new class SignalName : Node3D.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public Control Control;

	[Export(PropertyHint.None, "")]
	public bool Enabled = true;

	[Export(PropertyHint.None, "")]
	public bool ShowOffScreenAtBorder = true;

	[Export(PropertyHint.None, "")]
	public float MaxDistance = -1f;

	[Export(PropertyHint.None, "")]
	public float MinDistance = -1f;

	[Export(PropertyHint.None, "")]
	public bool ShowDistance;

	[Export(PropertyHint.None, "")]
	public Control DistanceLabelBox;

	[Export(PropertyHint.None, "")]
	public Label DistanceLabel;

	[Export(PropertyHint.None, "")]
	public float MinDistanceToShowLabel = 100f;

	private int _lastDistance = -1;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		NodeInstanceRegistry.Instance.RegisterNode(this);
	}

	public void OnDestroy()
	{
		NodeInstanceRegistry.Instance.UnregisterNode(this);
	}

	public void OnUpdate(double delta)
	{
		if (!ShowDistance || !Enabled || !Control.Visible || !Player.LocalPlayer.IsValid())
		{
			return;
		}
		float num = GetEntity<Node3D>().GlobalPosition.DistanceTo(Player.LocalPlayer.GlobalPosition);
		if (num > MinDistanceToShowLabel)
		{
			DistanceLabelBox.Visible = false;
			return;
		}
		DistanceLabelBox.Visible = true;
		int num2 = Helper.ConvertMetersToUserUnits(num);
		if (num2 != _lastDistance)
		{
			_lastDistance = num2;
			if (SettingsManager.Current.General.UseMetricUnits)
			{
				DistanceLabel.Text = $"{num2}m";
			}
			else
			{
				DistanceLabel.Text = $"{num2}ft";
			}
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
		if (method == MethodName.OnStart && args.Count == 0)
		{
			OnStart();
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
		if (method == MethodName.OnStart)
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
		if (name == PropertyName.Control)
		{
			Control = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.Enabled)
		{
			Enabled = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.ShowOffScreenAtBorder)
		{
			ShowOffScreenAtBorder = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.MaxDistance)
		{
			MaxDistance = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.MinDistance)
		{
			MinDistance = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.ShowDistance)
		{
			ShowDistance = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.DistanceLabelBox)
		{
			DistanceLabelBox = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.DistanceLabel)
		{
			DistanceLabel = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == PropertyName.MinDistanceToShowLabel)
		{
			MinDistanceToShowLabel = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._lastDistance)
		{
			_lastDistance = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Control)
		{
			value = VariantUtils.CreateFrom(in Control);
			return true;
		}
		if (name == PropertyName.Enabled)
		{
			value = VariantUtils.CreateFrom(in Enabled);
			return true;
		}
		if (name == PropertyName.ShowOffScreenAtBorder)
		{
			value = VariantUtils.CreateFrom(in ShowOffScreenAtBorder);
			return true;
		}
		if (name == PropertyName.MaxDistance)
		{
			value = VariantUtils.CreateFrom(in MaxDistance);
			return true;
		}
		if (name == PropertyName.MinDistance)
		{
			value = VariantUtils.CreateFrom(in MinDistance);
			return true;
		}
		if (name == PropertyName.ShowDistance)
		{
			value = VariantUtils.CreateFrom(in ShowDistance);
			return true;
		}
		if (name == PropertyName.DistanceLabelBox)
		{
			value = VariantUtils.CreateFrom(in DistanceLabelBox);
			return true;
		}
		if (name == PropertyName.DistanceLabel)
		{
			value = VariantUtils.CreateFrom(in DistanceLabel);
			return true;
		}
		if (name == PropertyName.MinDistanceToShowLabel)
		{
			value = VariantUtils.CreateFrom(in MinDistanceToShowLabel);
			return true;
		}
		if (name == PropertyName._lastDistance)
		{
			value = VariantUtils.CreateFrom(in _lastDistance);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.Control, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.Enabled, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.ShowOffScreenAtBorder, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.MaxDistance, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.MinDistance, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.ShowDistance, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.DistanceLabelBox, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.DistanceLabel, PropertyHint.NodeType, "Label", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.MinDistanceToShowLabel, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName._lastDistance, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Control, Variant.From(in Control));
		info.AddProperty(PropertyName.Enabled, Variant.From(in Enabled));
		info.AddProperty(PropertyName.ShowOffScreenAtBorder, Variant.From(in ShowOffScreenAtBorder));
		info.AddProperty(PropertyName.MaxDistance, Variant.From(in MaxDistance));
		info.AddProperty(PropertyName.MinDistance, Variant.From(in MinDistance));
		info.AddProperty(PropertyName.ShowDistance, Variant.From(in ShowDistance));
		info.AddProperty(PropertyName.DistanceLabelBox, Variant.From(in DistanceLabelBox));
		info.AddProperty(PropertyName.DistanceLabel, Variant.From(in DistanceLabel));
		info.AddProperty(PropertyName.MinDistanceToShowLabel, Variant.From(in MinDistanceToShowLabel));
		info.AddProperty(PropertyName._lastDistance, Variant.From(in _lastDistance));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Control, out var value))
		{
			Control = value.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.Enabled, out var value2))
		{
			Enabled = value2.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.ShowOffScreenAtBorder, out var value3))
		{
			ShowOffScreenAtBorder = value3.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.MaxDistance, out var value4))
		{
			MaxDistance = value4.As<float>();
		}
		if (info.TryGetProperty(PropertyName.MinDistance, out var value5))
		{
			MinDistance = value5.As<float>();
		}
		if (info.TryGetProperty(PropertyName.ShowDistance, out var value6))
		{
			ShowDistance = value6.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.DistanceLabelBox, out var value7))
		{
			DistanceLabelBox = value7.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.DistanceLabel, out var value8))
		{
			DistanceLabel = value8.As<Label>();
		}
		if (info.TryGetProperty(PropertyName.MinDistanceToShowLabel, out var value9))
		{
			MinDistanceToShowLabel = value9.As<float>();
		}
		if (info.TryGetProperty(PropertyName._lastDistance, out var value10))
		{
			_lastDistance = value10.As<int>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.HudMarkerComponent;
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
