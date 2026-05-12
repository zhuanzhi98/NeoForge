using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[Tool]
[GlobalClass]
[ScriptPath("res://scripts/stats/StatsRuntimeBehavior_FloatMax.cs")]
public abstract class StatsRuntimeBehavior_FloatMax : StatsRuntimeBehavior
{
	public new class MethodName : StatsRuntimeBehavior.MethodName
	{
		public new static readonly StringName ToString = "ToString";

		public new static readonly StringName CanUnlock = "CanUnlock";

		public static readonly StringName GetEventTag = "GetEventTag";

		public static readonly StringName GetMaxValue = "GetMaxValue";

		public static readonly StringName OnValueChanged = "OnValueChanged";
	}

	public new class PropertyName : StatsRuntimeBehavior.PropertyName
	{
		public static readonly StringName MinValue = "MinValue";
	}

	public new class SignalName : StatsRuntimeBehavior.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public float MinValue = 10f;

	public override string ToString()
	{
		return $"({GetClass()}) {StatsConfig.Name} unlocked: {base.IsUnlocked} value: {GetMaxValue()}";
	}

	protected override bool CanUnlock()
	{
		return GetMaxValue() >= MinValue;
	}

	protected virtual bool IsValidEvent(IGameEvent eventData)
	{
		return true;
	}

	protected override void OnGameEventReceived(GameplayTag tag, IGameEvent eventData)
	{
		base.OnGameEventReceived(tag, eventData);
		if (CanProgress() && tag.Equals(GetEventTag()) && HasAuthority() && IsValidEvent(eventData) && eventData is GameEvent<IEntity, float> gameEvent && gameEvent.Value1 == StatsRuntimeComponent.Entity && GetMaxValue() < gameEvent.Value2)
		{
			OnValueChanged(gameEvent.Value2);
			CheckUnlock();
		}
	}

	protected virtual GameplayTag GetEventTag()
	{
		return null;
	}

	protected virtual float GetMaxValue()
	{
		return 0f;
	}

	protected virtual void OnValueChanged(float value)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(5)
		{
			new MethodInfo(MethodName.ToString, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.CanUnlock, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetEventTag, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetMaxValue, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnValueChanged, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "value", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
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
		if (method == MethodName.GetEventTag && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<GameplayTag>(GetEventTag());
			return true;
		}
		if (method == MethodName.GetMaxValue && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<float>(GetMaxValue());
			return true;
		}
		if (method == MethodName.OnValueChanged && args.Count == 1)
		{
			OnValueChanged(VariantUtils.ConvertTo<float>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName.ToString)
		{
			return true;
		}
		if (method == MethodName.CanUnlock)
		{
			return true;
		}
		if (method == MethodName.GetEventTag)
		{
			return true;
		}
		if (method == MethodName.GetMaxValue)
		{
			return true;
		}
		if (method == MethodName.OnValueChanged)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.MinValue)
		{
			MinValue = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.MinValue)
		{
			value = VariantUtils.CreateFrom(in MinValue);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, PropertyName.MinValue, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.MinValue, Variant.From(in MinValue));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.MinValue, out var value))
		{
			MinValue = value.As<float>();
		}
	}
}
