using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[Tool]
[GlobalClass]
[ScriptPath("res://addons/tdd_shared_code/achievements/Achievement.cs")]
public class Achievement : Resource
{
	public new class MethodName : Resource.MethodName
	{
		public static readonly StringName GetId = "GetId";

		public new static readonly StringName ToString = "ToString";
	}

	public new class PropertyName : Resource.PropertyName
	{
		public static readonly StringName SteamAchievementId = "SteamAchievementId";

		public static readonly StringName Ps5TrophyId = "Ps5TrophyId";

		public static readonly StringName GdkAchievementId = "GdkAchievementId";
	}

	public new class SignalName : Resource.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public string SteamAchievementId;

	[Export(PropertyHint.None, "")]
	public int Ps5TrophyId;

	[Export(PropertyHint.None, "")]
	public string GdkAchievementId;

	public string GetId()
	{
		return SteamAchievementId;
	}

	public override string ToString()
	{
		return "Achievement: " + GetId();
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(2)
		{
			new MethodInfo(MethodName.GetId, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ToString, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.GetId && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<string>(GetId());
			return true;
		}
		if (method == MethodName.ToString && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<string>(ToString());
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName.GetId)
		{
			return true;
		}
		if (method == MethodName.ToString)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.SteamAchievementId)
		{
			SteamAchievementId = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == PropertyName.Ps5TrophyId)
		{
			Ps5TrophyId = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.GdkAchievementId)
		{
			GdkAchievementId = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.SteamAchievementId)
		{
			value = VariantUtils.CreateFrom(in SteamAchievementId);
			return true;
		}
		if (name == PropertyName.Ps5TrophyId)
		{
			value = VariantUtils.CreateFrom(in Ps5TrophyId);
			return true;
		}
		if (name == PropertyName.GdkAchievementId)
		{
			value = VariantUtils.CreateFrom(in GdkAchievementId);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.String, PropertyName.SteamAchievementId, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.Ps5TrophyId, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.String, PropertyName.GdkAchievementId, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.SteamAchievementId, Variant.From(in SteamAchievementId));
		info.AddProperty(PropertyName.Ps5TrophyId, Variant.From(in Ps5TrophyId));
		info.AddProperty(PropertyName.GdkAchievementId, Variant.From(in GdkAchievementId));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.SteamAchievementId, out var value))
		{
			SteamAchievementId = value.As<string>();
		}
		if (info.TryGetProperty(PropertyName.Ps5TrophyId, out var value2))
		{
			Ps5TrophyId = value2.As<int>();
		}
		if (info.TryGetProperty(PropertyName.GdkAchievementId, out var value3))
		{
			GdkAchievementId = value3.As<string>();
		}
	}
}
