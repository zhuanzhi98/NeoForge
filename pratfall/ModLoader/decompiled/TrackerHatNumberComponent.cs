using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/TrackerHatNumberComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class TrackerHatNumberComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnUpdate = "OnUpdate";

		public static readonly StringName UpdateNumber = "UpdateNumber";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName Label = "Label";

		public static readonly StringName TargetStats = "TargetStats";

		public static readonly StringName TextColors = "TextColors";

		public static readonly StringName _statsRuntimeBehavior = "_statsRuntimeBehavior";

		public static readonly StringName _timer = "_timer";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public Label3D Label;

	[Export(PropertyHint.None, "")]
	public StatsConfig TargetStats;

	[Export(PropertyHint.None, "")]
	public Color[] TextColors;

	private StatsRuntimeBehavior _statsRuntimeBehavior;

	private float _timer;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		UpdateNumber();
	}

	public void OnUpdate(double delta)
	{
		_timer += (float)delta;
		if (_timer > 1f)
		{
			_timer -= 1f;
			UpdateNumber();
		}
	}

	private void UpdateNumber()
	{
		if (!_statsRuntimeBehavior.IsValid())
		{
			_statsRuntimeBehavior = Entity.StatsRuntimeComponent.GetStatsRuntimeBehavior(TargetStats);
		}
		if (_statsRuntimeBehavior.IsValid())
		{
			_statsRuntimeBehavior.GetProgress(out var current, out var _);
			int value = (int)current % 1000;
			int num = (int)current / 1000;
			Color modulate = TextColors[num % TextColors.Length];
			Label.Text = $"{value:000}";
			Label.Modulate = modulate;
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
			new MethodInfo(MethodName.OnUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.UpdateNumber, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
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
		if (method == MethodName.OnUpdate && args.Count == 1)
		{
			OnUpdate(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UpdateNumber && args.Count == 0)
		{
			UpdateNumber();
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
		if (method == MethodName.OnUpdate)
		{
			return true;
		}
		if (method == MethodName.UpdateNumber)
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
		if (name == PropertyName.Label)
		{
			Label = VariantUtils.ConvertTo<Label3D>(in value);
			return true;
		}
		if (name == PropertyName.TargetStats)
		{
			TargetStats = VariantUtils.ConvertTo<StatsConfig>(in value);
			return true;
		}
		if (name == PropertyName.TextColors)
		{
			TextColors = VariantUtils.ConvertTo<Color[]>(in value);
			return true;
		}
		if (name == PropertyName._statsRuntimeBehavior)
		{
			_statsRuntimeBehavior = VariantUtils.ConvertTo<StatsRuntimeBehavior>(in value);
			return true;
		}
		if (name == PropertyName._timer)
		{
			_timer = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Label)
		{
			value = VariantUtils.CreateFrom(in Label);
			return true;
		}
		if (name == PropertyName.TargetStats)
		{
			value = VariantUtils.CreateFrom(in TargetStats);
			return true;
		}
		if (name == PropertyName.TextColors)
		{
			value = VariantUtils.CreateFrom(in TextColors);
			return true;
		}
		if (name == PropertyName._statsRuntimeBehavior)
		{
			value = VariantUtils.CreateFrom(in _statsRuntimeBehavior);
			return true;
		}
		if (name == PropertyName._timer)
		{
			value = VariantUtils.CreateFrom(in _timer);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.Label, PropertyHint.NodeType, "Label3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.TargetStats, PropertyHint.ResourceType, "StatsConfig", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.PackedColorArray, PropertyName.TextColors, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName._statsRuntimeBehavior, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._timer, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Label, Variant.From(in Label));
		info.AddProperty(PropertyName.TargetStats, Variant.From(in TargetStats));
		info.AddProperty(PropertyName.TextColors, Variant.From(in TextColors));
		info.AddProperty(PropertyName._statsRuntimeBehavior, Variant.From(in _statsRuntimeBehavior));
		info.AddProperty(PropertyName._timer, Variant.From(in _timer));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Label, out var value))
		{
			Label = value.As<Label3D>();
		}
		if (info.TryGetProperty(PropertyName.TargetStats, out var value2))
		{
			TargetStats = value2.As<StatsConfig>();
		}
		if (info.TryGetProperty(PropertyName.TextColors, out var value3))
		{
			TextColors = value3.As<Color[]>();
		}
		if (info.TryGetProperty(PropertyName._statsRuntimeBehavior, out var value4))
		{
			_statsRuntimeBehavior = value4.As<StatsRuntimeBehavior>();
		}
		if (info.TryGetProperty(PropertyName._timer, out var value5))
		{
			_timer = value5.As<float>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.TrackerHatNumberComponent;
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
