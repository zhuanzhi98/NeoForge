using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://addons/crowdcontrol/CCEffect.cs")]
public class CCEffect : Resource
{
	public new class MethodName : Resource.MethodName
	{
		public static readonly StringName Trigger = "Trigger";

		public static readonly StringName CanRun = "CanRun";
	}

	public new class PropertyName : Resource.PropertyName
	{
		public static readonly StringName Id = "Id";

		public static readonly StringName TricksId = "TricksId";

		public static readonly StringName Visible = "Visible";

		public static readonly StringName Sellable = "Sellable";

		public static readonly StringName PoolingDisabled = "PoolingDisabled";

		public static readonly StringName Morality = "Morality";

		public static readonly StringName DisplayName = "DisplayName";

		public static readonly StringName Description = "Description";

		public static readonly StringName Price = "Price";

		public static readonly StringName RetryCount = "RetryCount";

		public static readonly StringName RetryDelay = "RetryDelay";

		public static readonly StringName Categories = "Categories";
	}

	public new class SignalName : Resource.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public string Id;

	[Export(PropertyHint.None, "")]
	public string TricksId;

	[Export(PropertyHint.None, "")]
	public bool Visible = true;

	[Export(PropertyHint.None, "")]
	public bool Sellable = true;

	[Export(PropertyHint.None, "")]
	public bool PoolingDisabled;

	[Export(PropertyHint.None, "")]
	public CCEffectMorality Morality;

	[Export(PropertyHint.None, "")]
	public string DisplayName;

	[Export(PropertyHint.None, "")]
	public string Description;

	[Export(PropertyHint.None, "")]
	public int Price = 10;

	[Export(PropertyHint.None, "")]
	public int RetryCount = 5;

	[Export(PropertyHint.None, "")]
	public float RetryDelay = 3f;

	[Export(PropertyHint.None, "")]
	public string[] Categories;

	public virtual CCEffectResult Trigger(string username)
	{
		return CCEffectResult.FAILURE;
	}

	public virtual bool CanRun()
	{
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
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
		if (name == PropertyName.Id)
		{
			Id = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == PropertyName.TricksId)
		{
			TricksId = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == PropertyName.Visible)
		{
			Visible = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.Sellable)
		{
			Sellable = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.PoolingDisabled)
		{
			PoolingDisabled = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.Morality)
		{
			Morality = VariantUtils.ConvertTo<CCEffectMorality>(in value);
			return true;
		}
		if (name == PropertyName.DisplayName)
		{
			DisplayName = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == PropertyName.Description)
		{
			Description = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == PropertyName.Price)
		{
			Price = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.RetryCount)
		{
			RetryCount = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.RetryDelay)
		{
			RetryDelay = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.Categories)
		{
			Categories = VariantUtils.ConvertTo<string[]>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Id)
		{
			value = VariantUtils.CreateFrom(in Id);
			return true;
		}
		if (name == PropertyName.TricksId)
		{
			value = VariantUtils.CreateFrom(in TricksId);
			return true;
		}
		if (name == PropertyName.Visible)
		{
			value = VariantUtils.CreateFrom(in Visible);
			return true;
		}
		if (name == PropertyName.Sellable)
		{
			value = VariantUtils.CreateFrom(in Sellable);
			return true;
		}
		if (name == PropertyName.PoolingDisabled)
		{
			value = VariantUtils.CreateFrom(in PoolingDisabled);
			return true;
		}
		if (name == PropertyName.Morality)
		{
			value = VariantUtils.CreateFrom(in Morality);
			return true;
		}
		if (name == PropertyName.DisplayName)
		{
			value = VariantUtils.CreateFrom(in DisplayName);
			return true;
		}
		if (name == PropertyName.Description)
		{
			value = VariantUtils.CreateFrom(in Description);
			return true;
		}
		if (name == PropertyName.Price)
		{
			value = VariantUtils.CreateFrom(in Price);
			return true;
		}
		if (name == PropertyName.RetryCount)
		{
			value = VariantUtils.CreateFrom(in RetryCount);
			return true;
		}
		if (name == PropertyName.RetryDelay)
		{
			value = VariantUtils.CreateFrom(in RetryDelay);
			return true;
		}
		if (name == PropertyName.Categories)
		{
			value = VariantUtils.CreateFrom(in Categories);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.String, PropertyName.Id, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.String, PropertyName.TricksId, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.Visible, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.Sellable, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.PoolingDisabled, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.Morality, PropertyHint.Enum, "Neutral,Good,Evil", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.String, PropertyName.DisplayName, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.String, PropertyName.Description, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.Price, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.RetryCount, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.RetryDelay, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.PackedStringArray, PropertyName.Categories, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Id, Variant.From(in Id));
		info.AddProperty(PropertyName.TricksId, Variant.From(in TricksId));
		info.AddProperty(PropertyName.Visible, Variant.From(in Visible));
		info.AddProperty(PropertyName.Sellable, Variant.From(in Sellable));
		info.AddProperty(PropertyName.PoolingDisabled, Variant.From(in PoolingDisabled));
		info.AddProperty(PropertyName.Morality, Variant.From(in Morality));
		info.AddProperty(PropertyName.DisplayName, Variant.From(in DisplayName));
		info.AddProperty(PropertyName.Description, Variant.From(in Description));
		info.AddProperty(PropertyName.Price, Variant.From(in Price));
		info.AddProperty(PropertyName.RetryCount, Variant.From(in RetryCount));
		info.AddProperty(PropertyName.RetryDelay, Variant.From(in RetryDelay));
		info.AddProperty(PropertyName.Categories, Variant.From(in Categories));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Id, out var value))
		{
			Id = value.As<string>();
		}
		if (info.TryGetProperty(PropertyName.TricksId, out var value2))
		{
			TricksId = value2.As<string>();
		}
		if (info.TryGetProperty(PropertyName.Visible, out var value3))
		{
			Visible = value3.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.Sellable, out var value4))
		{
			Sellable = value4.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.PoolingDisabled, out var value5))
		{
			PoolingDisabled = value5.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.Morality, out var value6))
		{
			Morality = value6.As<CCEffectMorality>();
		}
		if (info.TryGetProperty(PropertyName.DisplayName, out var value7))
		{
			DisplayName = value7.As<string>();
		}
		if (info.TryGetProperty(PropertyName.Description, out var value8))
		{
			Description = value8.As<string>();
		}
		if (info.TryGetProperty(PropertyName.Price, out var value9))
		{
			Price = value9.As<int>();
		}
		if (info.TryGetProperty(PropertyName.RetryCount, out var value10))
		{
			RetryCount = value10.As<int>();
		}
		if (info.TryGetProperty(PropertyName.RetryDelay, out var value11))
		{
			RetryDelay = value11.As<float>();
		}
		if (info.TryGetProperty(PropertyName.Categories, out var value12))
		{
			Categories = value12.As<string[]>();
		}
	}
}
