using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.Collections;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://addons/crowdcontrol/CrowdControlEffectMapping.cs")]
public class CrowdControlEffectMapping : Resource
{
	public new class MethodName : Resource.MethodName
	{
		public static readonly StringName LogJson = "LogJson";
	}

	public new class PropertyName : Resource.PropertyName
	{
		public static readonly StringName LogJsonOnStart = "LogJsonOnStart";

		public static readonly StringName Effects = "Effects";
	}

	public new class SignalName : Resource.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public bool LogJsonOnStart;

	[Export(PropertyHint.None, "")]
	public CCGenericEffect[] Effects;

	public void LogJson()
	{
		if (!LogJsonOnStart)
		{
			return;
		}
		Dictionary dictionary = new Dictionary();
		dictionary["meta"] = new Dictionary
		{
			{
				"connector",
				new Array<string>()
			},
			{ "emulator", "" },
			{ "guide", "" },
			{ "name", "Pratfall" },
			{ "notes", "" },
			{ "patch", false },
			{ "platform", "PC" },
			{ "safename", "" }
		};
		Dictionary dictionary2 = new Dictionary();
		CCGenericEffect[] effects = Effects;
		foreach (CCGenericEffect cCGenericEffect in effects)
		{
			dictionary2[cCGenericEffect.Id] = new Dictionary
			{
				{ "category", cCGenericEffect.Categories },
				{ "description", cCGenericEffect.Description },
				{
					"disabled",
					!cCGenericEffect.Visible
				},
				{
					"inactive",
					!cCGenericEffect.Sellable
				},
				{
					"moral",
					(cCGenericEffect.Morality == CCEffectMorality.Evil) ? (-1) : ((cCGenericEffect.Morality == CCEffectMorality.Good) ? 1 : 0)
				},
				{ "name", cCGenericEffect.DisplayName },
				{ "note", "" },
				{ "price", cCGenericEffect.Price },
				{ "sortName", "" },
				{ "unpoolable", cCGenericEffect.PoolingDisabled }
			};
		}
		dictionary["effects"] = new Dictionary { { "game", dictionary2 } };
		Json.Stringify(dictionary);
		string text = "EventID;Name;Description;Category;Cost\n";
		effects = Effects;
		foreach (CCGenericEffect cCGenericEffect2 in effects)
		{
			string value = "";
			if (cCGenericEffect2.Categories != null)
			{
				value = string.Join(",", cCGenericEffect2.Categories);
			}
			text += $"{cCGenericEffect2.TricksId};{cCGenericEffect2.DisplayName};{cCGenericEffect2.Description};{value};{cCGenericEffect2.Price * 5}\n";
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(1)
		{
			new MethodInfo(MethodName.LogJson, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.LogJson && args.Count == 0)
		{
			LogJson();
			ret = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName.LogJson)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.LogJsonOnStart)
		{
			LogJsonOnStart = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.Effects)
		{
			Effects = VariantUtils.ConvertToSystemArrayOfGodotObject<CCGenericEffect>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.LogJsonOnStart)
		{
			value = VariantUtils.CreateFrom(in LogJsonOnStart);
			return true;
		}
		if (name == PropertyName.Effects)
		{
			GodotObject[] effects = Effects;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(effects);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Bool, PropertyName.LogJsonOnStart, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Array, PropertyName.Effects, PropertyHint.TypeString, "24/17:CCGenericEffect", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.LogJsonOnStart, Variant.From(in LogJsonOnStart));
		StringName effects = PropertyName.Effects;
		GodotObject[] effects2 = Effects;
		info.AddProperty(effects, Variant.CreateFrom(effects2));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.LogJsonOnStart, out var value))
		{
			LogJsonOnStart = value.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.Effects, out var value2))
		{
			Effects = value2.AsGodotObjectArray<CCGenericEffect>();
		}
	}
}
