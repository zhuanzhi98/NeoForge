using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/ui/hud/ButtonPromptOptions.cs")]
public class ButtonPromptOptions : Resource
{
	public new class MethodName : Resource.MethodName
	{
		public static readonly StringName GetDescription = "GetDescription";
	}

	public new class PropertyName : Resource.PropertyName
	{
		public static readonly StringName Description = "Description";

		public static readonly StringName LocalizedDescription = "LocalizedDescription";

		public static readonly StringName ActionName = "ActionName";
	}

	public new class SignalName : Resource.SignalName
	{
	}

	public string Description;

	[Export(PropertyHint.None, "")]
	public LocalizedString LocalizedDescription;

	[Export(PropertyHint.None, "")]
	public string ActionName;

	public string GetDescription()
	{
		if (!Description.IsNullOrEmpty())
		{
			return Description;
		}
		if (LocalizedDescription.IsValid())
		{
			return LocalizedDescription.GetLocalizedValue();
		}
		return string.Empty;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(1)
		{
			new MethodInfo(MethodName.GetDescription, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.GetDescription && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<string>(GetDescription());
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName.GetDescription)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.Description)
		{
			Description = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == PropertyName.LocalizedDescription)
		{
			LocalizedDescription = VariantUtils.ConvertTo<LocalizedString>(in value);
			return true;
		}
		if (name == PropertyName.ActionName)
		{
			ActionName = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Description)
		{
			value = VariantUtils.CreateFrom(in Description);
			return true;
		}
		if (name == PropertyName.LocalizedDescription)
		{
			value = VariantUtils.CreateFrom(in LocalizedDescription);
			return true;
		}
		if (name == PropertyName.ActionName)
		{
			value = VariantUtils.CreateFrom(in ActionName);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.String, PropertyName.Description, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName.LocalizedDescription, PropertyHint.ResourceType, "LocalizedString", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.String, PropertyName.ActionName, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Description, Variant.From(in Description));
		info.AddProperty(PropertyName.LocalizedDescription, Variant.From(in LocalizedDescription));
		info.AddProperty(PropertyName.ActionName, Variant.From(in ActionName));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Description, out var value))
		{
			Description = value.As<string>();
		}
		if (info.TryGetProperty(PropertyName.LocalizedDescription, out var value2))
		{
			LocalizedDescription = value2.As<LocalizedString>();
		}
		if (info.TryGetProperty(PropertyName.ActionName, out var value3))
		{
			ActionName = value3.As<string>();
		}
	}
}
