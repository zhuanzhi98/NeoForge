using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/mode/GameModeStoryConfig.cs")]
public class GameModeStoryConfig : GameModeBaseConfig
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
		public static readonly StringName BiomeGenerationConfig = "BiomeGenerationConfig";

		public static readonly StringName BiomeDemoGenerationConfig = "BiomeDemoGenerationConfig";
	}

	public new class SignalName : GameModeBaseConfig.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public BiomeGenerationConfig BiomeGenerationConfig;

	[Export(PropertyHint.None, "")]
	public BiomeGenerationConfig BiomeDemoGenerationConfig;

	public override void OnRunStart()
	{
	}

	public override void OnRunEnd(bool success)
	{
	}

	public override int GetWorldSeed()
	{
		return GD.RandRange(-10000, 10000);
	}

	public override BiomeGenerationConfig GetBiomeGenerationConfig()
	{
		return BiomeGenerationConfig;
	}

	public override bool GetAllowCrowdControl()
	{
		return true;
	}

	public override bool GetIsSingleBiomeRun()
	{
		return false;
	}

	public override string ToString()
	{
		return "Story";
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
		if (name == PropertyName.BiomeGenerationConfig)
		{
			BiomeGenerationConfig = VariantUtils.ConvertTo<BiomeGenerationConfig>(in value);
			return true;
		}
		if (name == PropertyName.BiomeDemoGenerationConfig)
		{
			BiomeDemoGenerationConfig = VariantUtils.ConvertTo<BiomeGenerationConfig>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.BiomeGenerationConfig)
		{
			value = VariantUtils.CreateFrom(in BiomeGenerationConfig);
			return true;
		}
		if (name == PropertyName.BiomeDemoGenerationConfig)
		{
			value = VariantUtils.CreateFrom(in BiomeDemoGenerationConfig);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.BiomeGenerationConfig, PropertyHint.ResourceType, "BiomeGenerationConfig", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.BiomeDemoGenerationConfig, PropertyHint.ResourceType, "BiomeGenerationConfig", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.BiomeGenerationConfig, Variant.From(in BiomeGenerationConfig));
		info.AddProperty(PropertyName.BiomeDemoGenerationConfig, Variant.From(in BiomeDemoGenerationConfig));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.BiomeGenerationConfig, out var value))
		{
			BiomeGenerationConfig = value.As<BiomeGenerationConfig>();
		}
		if (info.TryGetProperty(PropertyName.BiomeDemoGenerationConfig, out var value2))
		{
			BiomeDemoGenerationConfig = value2.As<BiomeGenerationConfig>();
		}
	}
}
