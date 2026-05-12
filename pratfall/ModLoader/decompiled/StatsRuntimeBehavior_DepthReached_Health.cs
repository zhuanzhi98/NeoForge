using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[Tool]
[GlobalClass]
[ScriptPath("res://scripts/stats/StatsRuntimeBehavior_DepthReached_Health.cs")]
public class StatsRuntimeBehavior_DepthReached_Health : StatsRuntimeBehavior_DepthReached
{
	public new class MethodName : StatsRuntimeBehavior_DepthReached.MethodName
	{
	}

	public new class PropertyName : StatsRuntimeBehavior_DepthReached.PropertyName
	{
		public static readonly StringName MaxHealthLeft = "MaxHealthLeft";
	}

	public new class SignalName : StatsRuntimeBehavior_DepthReached.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public float MaxHealthLeft = 0.05f;

	protected override bool IsValidEvent(IGameEvent eventData)
	{
		if (eventData is GameEvent<IEntity, float> gameEvent && gameEvent.Value1.HitPointsComponent.GetHitPoints() > 0 && gameEvent.Value1.HitPointsComponent.GetNormalizedHitPoints() <= MaxHealthLeft)
		{
			return true;
		}
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.MaxHealthLeft)
		{
			MaxHealthLeft = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.MaxHealthLeft)
		{
			value = VariantUtils.CreateFrom(in MaxHealthLeft);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, PropertyName.MaxHealthLeft, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.MaxHealthLeft, Variant.From(in MaxHealthLeft));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.MaxHealthLeft, out var value))
		{
			MaxHealthLeft = value.As<float>();
		}
	}
}
