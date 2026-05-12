using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/mode/GameModeBaseConfig.cs")]
public abstract class GameModeBaseConfig : Resource
{
	public new class MethodName : Resource.MethodName
	{
		public static readonly StringName OnRunStart = "OnRunStart";

		public static readonly StringName OnRunEnd = "OnRunEnd";

		public static readonly StringName GetWorldSeed = "GetWorldSeed";

		public static readonly StringName GetBiomeGenerationConfig = "GetBiomeGenerationConfig";

		public static readonly StringName GetAllowCrowdControl = "GetAllowCrowdControl";

		public static readonly StringName GetIsSingleBiomeRun = "GetIsSingleBiomeRun";

		public static readonly StringName GetLocalizedName = "GetLocalizedName";
	}

	public new class PropertyName : Resource.PropertyName
	{
		public static readonly StringName Name = "Name";

		public static readonly StringName ModeType = "ModeType";
	}

	public new class SignalName : Resource.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public LocalizedString Name;

	[Export(PropertyHint.None, "")]
	public GameModeType ModeType;

	public abstract void OnRunStart();

	public abstract void OnRunEnd(bool success);

	public abstract int GetWorldSeed();

	public abstract BiomeGenerationConfig GetBiomeGenerationConfig();

	public abstract bool GetAllowCrowdControl();

	public abstract bool GetIsSingleBiomeRun();

	public string GetLocalizedName()
	{
		if (Name.IsValid())
		{
			return Name.GetLocalizedValue();
		}
		return ToString();
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(7)
		{
			new MethodInfo(MethodName.OnRunStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnRunEnd, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "success", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.GetWorldSeed, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetBiomeGenerationConfig, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetAllowCrowdControl, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetIsSingleBiomeRun, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetLocalizedName, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.OnRunStart && args.Count == 0)
		{
			OnRunStart();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnRunEnd && args.Count == 1)
		{
			OnRunEnd(VariantUtils.ConvertTo<bool>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GetWorldSeed && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<int>(GetWorldSeed());
			return true;
		}
		if (method == MethodName.GetBiomeGenerationConfig && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<BiomeGenerationConfig>(GetBiomeGenerationConfig());
			return true;
		}
		if (method == MethodName.GetAllowCrowdControl && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<bool>(GetAllowCrowdControl());
			return true;
		}
		if (method == MethodName.GetIsSingleBiomeRun && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<bool>(GetIsSingleBiomeRun());
			return true;
		}
		if (method == MethodName.GetLocalizedName && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<string>(GetLocalizedName());
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName.OnRunStart)
		{
			return true;
		}
		if (method == MethodName.OnRunEnd)
		{
			return true;
		}
		if (method == MethodName.GetWorldSeed)
		{
			return true;
		}
		if (method == MethodName.GetBiomeGenerationConfig)
		{
			return true;
		}
		if (method == MethodName.GetAllowCrowdControl)
		{
			return true;
		}
		if (method == MethodName.GetIsSingleBiomeRun)
		{
			return true;
		}
		if (method == MethodName.GetLocalizedName)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.Name)
		{
			Name = VariantUtils.ConvertTo<LocalizedString>(in value);
			return true;
		}
		if (name == PropertyName.ModeType)
		{
			ModeType = VariantUtils.ConvertTo<GameModeType>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Name)
		{
			value = VariantUtils.CreateFrom(in Name);
			return true;
		}
		if (name == PropertyName.ModeType)
		{
			value = VariantUtils.CreateFrom(in ModeType);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.Name, PropertyHint.ResourceType, "LocalizedString", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.ModeType, PropertyHint.Enum, "Default:0,Speedrun:1,Custom:2,Invalid:99", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Name, Variant.From(in Name));
		info.AddProperty(PropertyName.ModeType, Variant.From(in ModeType));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Name, out var value))
		{
			Name = value.As<LocalizedString>();
		}
		if (info.TryGetProperty(PropertyName.ModeType, out var value2))
		{
			ModeType = value2.As<GameModeType>();
		}
	}
}
