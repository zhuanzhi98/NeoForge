using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[Tool]
[GlobalClass]
[ScriptPath("res://scripts/stats/StatsRuntimeBehavior_TimeUntilWin.cs")]
public class StatsRuntimeBehavior_TimeUntilWin : StatsRuntimeBehavior_Bool
{
	public new class MethodName : StatsRuntimeBehavior_Bool.MethodName
	{
		public new static readonly StringName OnReset = "OnReset";

		public new static readonly StringName ToString = "ToString";

		public new static readonly StringName CanUnlock = "CanUnlock";

		public new static readonly StringName OnUpdate = "OnUpdate";
	}

	public new class PropertyName : StatsRuntimeBehavior_Bool.PropertyName
	{
		public static readonly StringName MaxSecondsUntilWin = "MaxSecondsUntilWin";

		public static readonly StringName _duration = "_duration";
	}

	public new class SignalName : StatsRuntimeBehavior_Bool.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public float MaxSecondsUntilWin = 10f;

	private double _duration;

	protected override void OnReset()
	{
		if (StatsRuntimeComponent.Entity.NetworkComponent.HasAuthority())
		{
			_duration = 0.0;
		}
	}

	public override string ToString()
	{
		return $"({GetClass()}) {StatsConfig.Name} unlocked: {base.IsUnlocked} value: {_duration}";
	}

	protected override bool CanUnlock()
	{
		if (base.CanUnlock())
		{
			return _duration <= (double)MaxSecondsUntilWin;
		}
		return false;
	}

	protected override void OnUpdate(double delta)
	{
		_duration += delta;
		base.OnUpdate(delta);
	}

	public override bool GetProgress(out float current, out float max)
	{
		current = (float)_duration;
		max = MaxSecondsUntilWin;
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(4)
		{
			new MethodInfo(MethodName.OnReset, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ToString, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.CanUnlock, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.OnReset && args.Count == 0)
		{
			OnReset();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ToString && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<string>(ToString());
			return true;
		}
		if (method == MethodName.CanUnlock && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<bool>(CanUnlock());
			return true;
		}
		if (method == MethodName.OnUpdate && args.Count == 1)
		{
			OnUpdate(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName.OnReset)
		{
			return true;
		}
		if (method == MethodName.ToString)
		{
			return true;
		}
		if (method == MethodName.CanUnlock)
		{
			return true;
		}
		if (method == MethodName.OnUpdate)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.MaxSecondsUntilWin)
		{
			MaxSecondsUntilWin = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._duration)
		{
			_duration = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.MaxSecondsUntilWin)
		{
			value = VariantUtils.CreateFrom(in MaxSecondsUntilWin);
			return true;
		}
		if (name == PropertyName._duration)
		{
			value = VariantUtils.CreateFrom(in _duration);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, PropertyName.MaxSecondsUntilWin, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName._duration, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.MaxSecondsUntilWin, Variant.From(in MaxSecondsUntilWin));
		info.AddProperty(PropertyName._duration, Variant.From(in _duration));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.MaxSecondsUntilWin, out var value))
		{
			MaxSecondsUntilWin = value.As<float>();
		}
		if (info.TryGetProperty(PropertyName._duration, out var value2))
		{
			_duration = value2.As<double>();
		}
	}
}
