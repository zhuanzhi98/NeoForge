using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[Tool]
[GlobalClass]
[ScriptPath("res://scripts/stats/StatsRuntimeBehavior_FloatAccumulation.cs")]
public abstract class StatsRuntimeBehavior_FloatAccumulation : StatsRuntimeBehavior
{
	public new class MethodName : StatsRuntimeBehavior.MethodName
	{
		public new static readonly StringName ToString = "ToString";

		public new static readonly StringName CanUnlock = "CanUnlock";

		public static readonly StringName GetEventTag = "GetEventTag";

		public static readonly StringName GetTotalValue = "GetTotalValue";

		public static readonly StringName OnValueAdded = "OnValueAdded";
	}

	public new class PropertyName : StatsRuntimeBehavior.PropertyName
	{
		public static readonly StringName MinTotalValue = "MinTotalValue";
	}

	public new class SignalName : StatsRuntimeBehavior.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public float MinTotalValue = 100f;

	public override string ToString()
	{
		return $"({GetClass()}) {StatsConfig.Name} unlocked: {base.IsUnlocked} value: {GetTotalValue()}";
	}

	protected override bool CanUnlock()
	{
		return GetTotalValue() >= MinTotalValue;
	}

	protected override void OnGameEventReceived(GameplayTag tag, IGameEvent eventData)
	{
		base.OnGameEventReceived(tag, eventData);
		if (CanProgress() && tag.Equals(GetEventTag()) && HasAuthority() && eventData is GameEvent<IEntity, float> gameEvent && gameEvent.Value1 == StatsRuntimeComponent.Entity)
		{
			OnValueAdded(gameEvent.Value2);
			CheckUnlock();
		}
	}

	protected virtual GameplayTag GetEventTag()
	{
		return null;
	}

	protected virtual float GetTotalValue()
	{
		return 0f;
	}

	protected virtual void OnValueAdded(float value)
	{
	}

	public override bool GetProgress(out float current, out float max)
	{
		current = GetTotalValue();
		max = MinTotalValue;
		return true;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(5)
		{
			new MethodInfo(MethodName.ToString, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.CanUnlock, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetEventTag, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetTotalValue, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnValueAdded, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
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
		if (method == MethodName.GetTotalValue && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<float>(GetTotalValue());
			return true;
		}
		if (method == MethodName.OnValueAdded && args.Count == 1)
		{
			OnValueAdded(VariantUtils.ConvertTo<float>(in args[0]));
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
		if (method == MethodName.GetTotalValue)
		{
			return true;
		}
		if (method == MethodName.OnValueAdded)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.MinTotalValue)
		{
			MinTotalValue = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.MinTotalValue)
		{
			value = VariantUtils.CreateFrom(in MinTotalValue);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, PropertyName.MinTotalValue, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.MinTotalValue, Variant.From(in MinTotalValue));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.MinTotalValue, out var value))
		{
			MinTotalValue = value.As<float>();
		}
	}
}
