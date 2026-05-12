using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/mode/GameModeSpeedrunConfig.cs")]
public class GameModeSpeedrunConfig : GameModeBaseConfig
{
	public new class MethodName : GameModeBaseConfig.MethodName
	{
		public new static readonly StringName OnRunStart = "OnRunStart";

		public new static readonly StringName OnRunEnd = "OnRunEnd";

		public new static readonly StringName GetWorldSeed = "GetWorldSeed";

		public new static readonly StringName GetBiomeGenerationConfig = "GetBiomeGenerationConfig";

		public new static readonly StringName GetAllowCrowdControl = "GetAllowCrowdControl";

		public new static readonly StringName GetIsSingleBiomeRun = "GetIsSingleBiomeRun";

		public new static readonly StringName ToString = "ToString";
	}

	public new class PropertyName : GameModeBaseConfig.PropertyName
	{
		public static readonly StringName BiomeGenerationConfigs = "BiomeGenerationConfigs";
	}

	public new class SignalName : GameModeBaseConfig.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public BiomeGenerationConfig[] BiomeGenerationConfigs;

	public override void OnRunStart()
	{
		SpeedrunManager.Instance.StartRun();
	}

	public override void OnRunEnd(bool success)
	{
		if (success)
		{
			GameEventBus.Instance.SendEvent(GameplayTags.Challenge_Win, new GameEvent());
		}
		SpeedrunManager.Instance.EndRun(success);
	}

	public override int GetWorldSeed()
	{
		int calendarWeekAndYear = Helper.GetCalendarWeekAndYear();
		return 666 + calendarWeekAndYear;
	}

	public override BiomeGenerationConfig GetBiomeGenerationConfig()
	{
		int num = Helper.GetCalendarWeekAndYear() - 2;
		return BiomeGenerationConfigs[num % BiomeGenerationConfigs.Length];
	}

	public override bool GetAllowCrowdControl()
	{
		return false;
	}

	public override bool GetIsSingleBiomeRun()
	{
		return true;
	}

	public override string ToString()
	{
		return "Speedrun";
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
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
			new MethodInfo(MethodName.ToString, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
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
		if (method == MethodName.ToString)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.BiomeGenerationConfigs)
		{
			BiomeGenerationConfigs = VariantUtils.ConvertToSystemArrayOfGodotObject<BiomeGenerationConfig>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.BiomeGenerationConfigs)
		{
			GodotObject[] biomeGenerationConfigs = BiomeGenerationConfigs;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(biomeGenerationConfigs);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Array, PropertyName.BiomeGenerationConfigs, PropertyHint.TypeString, "24/17:BiomeGenerationConfig", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		StringName biomeGenerationConfigs = PropertyName.BiomeGenerationConfigs;
		GodotObject[] biomeGenerationConfigs2 = BiomeGenerationConfigs;
		info.AddProperty(biomeGenerationConfigs, Variant.CreateFrom(biomeGenerationConfigs2));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.BiomeGenerationConfigs, out var value))
		{
			BiomeGenerationConfigs = value.AsGodotObjectArray<BiomeGenerationConfig>();
		}
	}
}
