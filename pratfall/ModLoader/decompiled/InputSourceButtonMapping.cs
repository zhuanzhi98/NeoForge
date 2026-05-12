using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://addons/tdd_shared_code/input/InputSourceButtonMapping.cs")]
public class InputSourceButtonMapping : Resource
{
	public new class MethodName : Resource.MethodName
	{
		public static readonly StringName GetForInputEvent = "GetForInputEvent";

		public static readonly StringName GetForInputEventAsRichText = "GetForInputEventAsRichText";
	}

	public new class PropertyName : Resource.PropertyName
	{
		public static readonly StringName Entries = "Entries";
	}

	public new class SignalName : Resource.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public InputSourceButtonMappingEntry[] Entries;

	public InputSourceButtonMappingEntry GetForInputEvent(InputEvent inputEvent)
	{
		InputSourceButtonMappingEntry[] entries = Entries;
		foreach (InputSourceButtonMappingEntry inputSourceButtonMappingEntry in entries)
		{
			if (inputSourceButtonMappingEntry.InputEvent.IsEqualsToEvent(inputEvent))
			{
				return inputSourceButtonMappingEntry;
			}
		}
		return null;
	}

	public string GetForInputEventAsRichText(InputEvent inputEvent)
	{
		InputSourceButtonMappingEntry[] entries = Entries;
		foreach (InputSourceButtonMappingEntry inputSourceButtonMappingEntry in entries)
		{
			if (inputSourceButtonMappingEntry.InputEvent.IsEqualsToEvent(inputEvent))
			{
				return "[img]" + inputSourceButtonMappingEntry.Icon.ResourcePath + "[/img]";
			}
		}
		return string.Empty;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(2)
		{
			new MethodInfo(MethodName.GetForInputEvent, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "inputEvent", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(MethodName.GetForInputEventAsRichText, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "inputEvent", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.GetForInputEvent && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<InputSourceButtonMappingEntry>(GetForInputEvent(VariantUtils.ConvertTo<InputEvent>(in args[0])));
			return true;
		}
		if (method == MethodName.GetForInputEventAsRichText && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<string>(GetForInputEventAsRichText(VariantUtils.ConvertTo<InputEvent>(in args[0])));
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName.GetForInputEvent)
		{
			return true;
		}
		if (method == MethodName.GetForInputEventAsRichText)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.Entries)
		{
			Entries = VariantUtils.ConvertToSystemArrayOfGodotObject<InputSourceButtonMappingEntry>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Entries)
		{
			GodotObject[] entries = Entries;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(entries);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Array, PropertyName.Entries, PropertyHint.TypeString, "24/17:InputSourceButtonMappingEntry", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		StringName entries = PropertyName.Entries;
		GodotObject[] entries2 = Entries;
		info.AddProperty(entries, Variant.CreateFrom(entries2));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Entries, out var value))
		{
			Entries = value.AsGodotObjectArray<InputSourceButtonMappingEntry>();
		}
	}
}
