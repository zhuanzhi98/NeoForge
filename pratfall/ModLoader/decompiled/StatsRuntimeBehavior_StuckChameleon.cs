using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[Tool]
[GlobalClass]
[ScriptPath("res://scripts/stats/StatsRuntimeBehavior_StuckChameleon.cs")]
public class StatsRuntimeBehavior_StuckChameleon : StatsRuntimeBehavior_Bool
{
	public new class MethodName : StatsRuntimeBehavior_Bool.MethodName
	{
	}

	public new class PropertyName : StatsRuntimeBehavior_Bool.PropertyName
	{
		public static readonly StringName ChameleonMaterialId = "ChameleonMaterialId";
	}

	public new class SignalName : StatsRuntimeBehavior_Bool.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public byte ChameleonMaterialId;

	protected override bool IsValidEvent(IGameEvent eventData)
	{
		if (eventData is GameEvent<MaterialConfig> gameEvent && gameEvent.Value.IsValid() && gameEvent.Value.MaterialId == ChameleonMaterialId)
		{
			return true;
		}
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.ChameleonMaterialId)
		{
			ChameleonMaterialId = VariantUtils.ConvertTo<byte>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.ChameleonMaterialId)
		{
			value = VariantUtils.CreateFrom(in ChameleonMaterialId);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, PropertyName.ChameleonMaterialId, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.ChameleonMaterialId, Variant.From(in ChameleonMaterialId));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.ChameleonMaterialId, out var value))
		{
			ChameleonMaterialId = value.As<byte>();
		}
	}
}
