using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[Tool]
[GlobalClass]
[ScriptPath("res://scripts/stats/StatsRuntimeBehavior_Bool.cs")]
public class StatsRuntimeBehavior_Bool : StatsRuntimeBehavior
{
	public new class MethodName : StatsRuntimeBehavior.MethodName
	{
		public new static readonly StringName OnStart = "OnStart";

		public new static readonly StringName OnReset = "OnReset";

		public new static readonly StringName ToString = "ToString";

		public new static readonly StringName CanUnlock = "CanUnlock";
	}

	public new class PropertyName : StatsRuntimeBehavior.PropertyName
	{
		public static readonly StringName EventTag = "EventTag";

		public static readonly StringName ToDisqualify = "ToDisqualify";

		public static readonly StringName IsSpecificEntity = "IsSpecificEntity";
	}

	public new class SignalName : StatsRuntimeBehavior.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public GameplayTag EventTag;

	[Export(PropertyHint.None, "")]
	public StatsConfig[] ToDisqualify;

	[Export(PropertyHint.None, "")]
	public bool IsSpecificEntity = true;

	private NetworkVarBool _value = new NetworkVarBool();

	protected override void OnStart()
	{
		base.OnStart();
		StatsRuntimeComponent.Entity.NetworkComponent.RegisterVar(_value);
	}

	protected override void OnReset()
	{
		if (StatsRuntimeComponent.Entity.NetworkComponent.HasAuthority())
		{
			_value.Value = false;
		}
	}

	public override string ToString()
	{
		return $"({GetClass()}) {StatsConfig.Name} unlocked: {base.IsUnlocked} value: {_value.Value}";
	}

	protected override bool CanUnlock()
	{
		return _value.Value;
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
		if (ToDisqualify != null)
		{
			StatsConfig[] toDisqualify = ToDisqualify;
			foreach (StatsConfig config in toDisqualify)
			{
				if (StatsRuntimeComponent.Entity.StatsRuntimeComponent.IsUnlocked(config))
				{
					return;
				}
			}
		}
		if (eventData is GameEvent<IEntity> gameEvent)
		{
			if (!IsSpecificEntity || gameEvent.Value == StatsRuntimeComponent.Entity)
			{
				_value.Value = true;
				CheckUnlock();
			}
		}
		else
		{
			_value.Value = true;
			CheckUnlock();
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(4)
		{
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnReset, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ToString, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.CanUnlock, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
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
		if (name == PropertyName.ToDisqualify)
		{
			ToDisqualify = VariantUtils.ConvertToSystemArrayOfGodotObject<StatsConfig>(in value);
			return true;
		}
		if (name == PropertyName.IsSpecificEntity)
		{
			IsSpecificEntity = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.EventTag)
		{
			value = VariantUtils.CreateFrom(in EventTag);
			return true;
		}
		if (name == PropertyName.ToDisqualify)
		{
			GodotObject[] toDisqualify = ToDisqualify;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(toDisqualify);
			return true;
		}
		if (name == PropertyName.IsSpecificEntity)
		{
			value = VariantUtils.CreateFrom(in IsSpecificEntity);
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
			new PropertyInfo(Variant.Type.Array, PropertyName.ToDisqualify, PropertyHint.TypeString, "24/17:StatsConfig", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.IsSpecificEntity, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.EventTag, Variant.From(in EventTag));
		StringName toDisqualify = PropertyName.ToDisqualify;
		GodotObject[] toDisqualify2 = ToDisqualify;
		info.AddProperty(toDisqualify, Variant.CreateFrom(toDisqualify2));
		info.AddProperty(PropertyName.IsSpecificEntity, Variant.From(in IsSpecificEntity));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.EventTag, out var value))
		{
			EventTag = value.As<GameplayTag>();
		}
		if (info.TryGetProperty(PropertyName.ToDisqualify, out var value2))
		{
			ToDisqualify = value2.AsGodotObjectArray<StatsConfig>();
		}
		if (info.TryGetProperty(PropertyName.IsSpecificEntity, out var value3))
		{
			IsSpecificEntity = value3.As<bool>();
		}
	}
}
