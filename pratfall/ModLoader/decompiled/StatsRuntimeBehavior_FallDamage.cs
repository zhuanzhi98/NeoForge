using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[Tool]
[GlobalClass]
[ScriptPath("res://scripts/stats/StatsRuntimeBehavior_FallDamage.cs")]
public class StatsRuntimeBehavior_FallDamage : StatsRuntimeBehavior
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
		public static readonly StringName MinDamage = "MinDamage";

		public static readonly StringName FoamMaterialId = "FoamMaterialId";
	}

	public new class SignalName : StatsRuntimeBehavior.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public float MinDamage = 50f;

	[Export(PropertyHint.None, "")]
	public byte FoamMaterialId;

	private NetworkVarFloat _damage = new NetworkVarFloat();

	protected override void OnStart()
	{
		base.OnStart();
		StatsRuntimeComponent.Entity.NetworkComponent.RegisterVar(_damage);
	}

	protected override void OnReset()
	{
		if (StatsRuntimeComponent.Entity.NetworkComponent.HasAuthority())
		{
			_damage.Value = 0f;
		}
	}

	public override string ToString()
	{
		return $"({GetClass()}) {StatsConfig.Name} unlocked: {base.IsUnlocked} value: {_damage.Value}";
	}

	protected override bool CanUnlock()
	{
		return _damage.Value >= MinDamage;
	}

	protected override void OnGameEventReceived(GameplayTag tag, IGameEvent eventData)
	{
		base.OnGameEventReceived(tag, eventData);
		if (CanProgress() && tag.Equals(GameplayTags.Stats_Gameplay_Fall_Damage) && HasAuthority() && eventData is GameEvent<IEntity, float, MaterialConfig> gameEvent && gameEvent.Value1 == StatsRuntimeComponent.Entity && gameEvent.Value3.IsValid() && gameEvent.Value3.MaterialId == FoamMaterialId)
		{
			_damage.Value = Mathf.Max(_damage.Value, gameEvent.Value2);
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
		if (name == PropertyName.MinDamage)
		{
			MinDamage = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.FoamMaterialId)
		{
			FoamMaterialId = VariantUtils.ConvertTo<byte>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.MinDamage)
		{
			value = VariantUtils.CreateFrom(in MinDamage);
			return true;
		}
		if (name == PropertyName.FoamMaterialId)
		{
			value = VariantUtils.CreateFrom(in FoamMaterialId);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, PropertyName.MinDamage, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.FoamMaterialId, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.MinDamage, Variant.From(in MinDamage));
		info.AddProperty(PropertyName.FoamMaterialId, Variant.From(in FoamMaterialId));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.MinDamage, out var value))
		{
			MinDamage = value.As<float>();
		}
		if (info.TryGetProperty(PropertyName.FoamMaterialId, out var value2))
		{
			FoamMaterialId = value2.As<byte>();
		}
	}
}
