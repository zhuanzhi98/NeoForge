using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://addons/tdd_shared_code/events/Event.cs")]
public class Event : Resource
{
	public delegate void EventTriggered(object payload);

	public new class MethodName : Resource.MethodName
	{
	}

	public new class PropertyName : Resource.PropertyName
	{
		public static readonly StringName TriggeredCount = "TriggeredCount";
	}

	public new class SignalName : Resource.SignalName
	{
	}

	public int TriggeredCount { get; private set; }

	private event EventTriggered Triggered;

	public void Trigger(object payload = null)
	{
		if (this.Triggered != null)
		{
			TriggeredCount++;
			this.Triggered(payload);
		}
	}

	public void Register(EventTriggered callback)
	{
		Triggered += callback;
	}

	public void Unregister(EventTriggered callback)
	{
		Triggered -= callback;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.TriggeredCount)
		{
			TriggeredCount = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.TriggeredCount)
		{
			value = VariantUtils.CreateFrom<int>(TriggeredCount);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, PropertyName.TriggeredCount, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.TriggeredCount, Variant.From<int>(TriggeredCount));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.TriggeredCount, out var value))
		{
			TriggeredCount = value.As<int>();
		}
	}
}
