using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[Tool]
[GlobalClass]
[ScriptPath("res://scripts/stats/StatsRuntimeBehavior_BoolAccumulation.cs")]
public class StatsRuntimeBehavior_BoolAccumulation : StatsRuntimeBehavior
{
	public new class MethodName : StatsRuntimeBehavior.MethodName
	{
		public new static readonly StringName OnStart = "OnStart";

		public new static readonly StringName OnReset = "OnReset";

		public new static readonly StringName ToString = "ToString";

		public new static readonly StringName CanUnlock = "CanUnlock";

		public static readonly StringName GetTotalValue = "GetTotalValue";

		public static readonly StringName OnValueAdded = "OnValueAdded";
	}

	public new class PropertyName : StatsRuntimeBehavior.PropertyName
	{
		public static readonly StringName SaveInIntervals = "SaveInIntervals";

		public static readonly StringName SaveAlways = "SaveAlways";

		public static readonly StringName EventTag = "EventTag";

		public static readonly StringName MinValue = "MinValue";

		public static readonly StringName _lastSaveTime = "_lastSaveTime";
	}

	public new class SignalName : StatsRuntimeBehavior.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public GameplayTag EventTag;

	[Export(PropertyHint.None, "")]
	public int MinValue = 3;

	private double _lastSaveTime;

	protected NetworkVarInt _accumulated = new NetworkVarInt();

	protected virtual bool SaveInIntervals => false;

	protected virtual bool SaveAlways => false;

	protected override void OnStart()
	{
		base.OnStart();
		StatsRuntimeComponent.Entity.NetworkComponent.RegisterVar(_accumulated);
	}

	protected override void OnReset()
	{
		if (StatsRuntimeComponent.Entity.NetworkComponent.HasAuthority())
		{
			_accumulated.Value = 0;
		}
	}

	public override string ToString()
	{
		return $"({GetClass()}) {StatsConfig.Name} unlocked: {base.IsUnlocked} value: {GetTotalValue()}";
	}

	protected override bool CanUnlock()
	{
		return GetTotalValue() >= (float)MinValue;
	}

	protected virtual bool IsValidEvent(IGameEvent eventData)
	{
		return true;
	}

	protected override void OnGameEventReceived(GameplayTag tag, IGameEvent eventData)
	{
		base.OnGameEventReceived(tag, eventData);
		if (!CanProgress() || !tag.Equals(EventTag) || !HasAuthority() || !IsValidEvent(eventData))
		{
			return;
		}
		if (eventData is GameEvent<IEntity> gameEvent)
		{
			if (gameEvent.Value == StatsRuntimeComponent.Entity)
			{
				OnValueAdded(1);
				CheckUnlock();
			}
		}
		else
		{
			OnValueAdded(1);
			CheckUnlock();
		}
	}

	protected virtual float GetTotalValue()
	{
		return _accumulated.Value;
	}

	protected virtual void OnValueAdded(int value)
	{
		_accumulated.Value += value;
		if ((SaveInIntervals || SaveAlways) && StatsRuntimeComponent.Entity.NetworkComponent.HasAuthority() && (SaveAlways || (double)Time.GetTicksMsec() - _lastSaveTime > 60000.0))
		{
			SavegameManager.Save();
			_lastSaveTime = Time.GetTicksMsec();
		}
	}

	public override bool GetProgress(out float current, out float max)
	{
		current = GetTotalValue();
		max = MinValue;
		return true;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(6)
		{
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnReset, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ToString, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.CanUnlock, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetTotalValue, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnValueAdded, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "value", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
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
		if (method == MethodName.GetTotalValue && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<float>(GetTotalValue());
			return true;
		}
		if (method == MethodName.OnValueAdded && args.Count == 1)
		{
			OnValueAdded(VariantUtils.ConvertTo<int>(in args[0]));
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
		if (name == PropertyName.EventTag)
		{
			EventTag = VariantUtils.ConvertTo<GameplayTag>(in value);
			return true;
		}
		if (name == PropertyName.MinValue)
		{
			MinValue = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName._lastSaveTime)
		{
			_lastSaveTime = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		bool from;
		if (name == PropertyName.SaveInIntervals)
		{
			from = SaveInIntervals;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == PropertyName.SaveAlways)
		{
			from = SaveAlways;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == PropertyName.EventTag)
		{
			value = VariantUtils.CreateFrom(in EventTag);
			return true;
		}
		if (name == PropertyName.MinValue)
		{
			value = VariantUtils.CreateFrom(in MinValue);
			return true;
		}
		if (name == PropertyName._lastSaveTime)
		{
			value = VariantUtils.CreateFrom(in _lastSaveTime);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.EventTag, PropertyHint.ResourceType, "GameplayTag", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.MinValue, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName._lastSaveTime, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName.SaveInIntervals, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName.SaveAlways, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.EventTag, Variant.From(in EventTag));
		info.AddProperty(PropertyName.MinValue, Variant.From(in MinValue));
		info.AddProperty(PropertyName._lastSaveTime, Variant.From(in _lastSaveTime));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.EventTag, out var value))
		{
			EventTag = value.As<GameplayTag>();
		}
		if (info.TryGetProperty(PropertyName.MinValue, out var value2))
		{
			MinValue = value2.As<int>();
		}
		if (info.TryGetProperty(PropertyName._lastSaveTime, out var value3))
		{
			_lastSaveTime = value3.As<double>();
		}
	}
}
