using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/crowdcontrol/CCGenericEffect.cs")]
public class CCGenericEffect : CCEffect
{
	public new class MethodName : CCEffect.MethodName
	{
		public new static readonly StringName Trigger = "Trigger";

		public new static readonly StringName CanRun = "CanRun";
	}

	public new class PropertyName : CCEffect.PropertyName
	{
		public static readonly StringName AllowedInHub = "AllowedInHub";

		public static readonly StringName AllowedWhileUnconscious = "AllowedWhileUnconscious";
	}

	public new class SignalName : CCEffect.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public bool AllowedInHub;

	[Export(PropertyHint.None, "")]
	public bool AllowedWhileUnconscious;

	public override CCEffectResult Trigger(string username)
	{
		return CrowdControlEffects.OnEffectTriggered(Id, username, DisplayName);
	}

	public override bool CanRun()
	{
		return CrowdControlEffects.CanEffectBeRun(Id, AllowedInHub, AllowedWhileUnconscious);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(2)
		{
			new MethodInfo(MethodName.Trigger, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "username", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.CanRun, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.Trigger && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<CCEffectResult>(Trigger(VariantUtils.ConvertTo<string>(in args[0])));
			return true;
		}
		if (method == MethodName.CanRun && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<bool>(CanRun());
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName.Trigger)
		{
			return true;
		}
		if (method == MethodName.CanRun)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.AllowedInHub)
		{
			AllowedInHub = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.AllowedWhileUnconscious)
		{
			AllowedWhileUnconscious = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.AllowedInHub)
		{
			value = VariantUtils.CreateFrom(in AllowedInHub);
			return true;
		}
		if (name == PropertyName.AllowedWhileUnconscious)
		{
			value = VariantUtils.CreateFrom(in AllowedWhileUnconscious);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Bool, PropertyName.AllowedInHub, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.AllowedWhileUnconscious, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.AllowedInHub, Variant.From(in AllowedInHub));
		info.AddProperty(PropertyName.AllowedWhileUnconscious, Variant.From(in AllowedWhileUnconscious));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.AllowedInHub, out var value))
		{
			AllowedInHub = value.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.AllowedWhileUnconscious, out var value2))
		{
			AllowedWhileUnconscious = value2.As<bool>();
		}
	}
}
