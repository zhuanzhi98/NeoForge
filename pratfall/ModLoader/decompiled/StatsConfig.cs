using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[Tool]
[GlobalClass]
[ScriptPath("res://scripts/stats/StatsConfig.cs")]
public class StatsConfig : Resource, IPersistentId
{
	public new class MethodName : Resource.MethodName
	{
	}

	public new class PropertyName : Resource.PropertyName
	{
		public static readonly StringName PersistentId = "PersistentId";

		public static readonly StringName Name = "Name";

		public static readonly StringName Description = "Description";

		public static readonly StringName Icon = "Icon";

		public static readonly StringName BehaviorType = "BehaviorType";

		public static readonly StringName CanUnlockInHub = "CanUnlockInHub";

		public static readonly StringName CanUnlockInDemo = "CanUnlockInDemo";

		public static readonly StringName CanUnlockInStoryMode = "CanUnlockInStoryMode";

		public static readonly StringName CanUnlockInChallengeMode = "CanUnlockInChallengeMode";

		public static readonly StringName LoadFromSavegame = "LoadFromSavegame";

		public static readonly StringName ShowToastOnUnlock = "ShowToastOnUnlock";

		public static readonly StringName ShowProgressbarIfAvailable = "ShowProgressbarIfAvailable";

		public static readonly StringName AllowProgressInCustomMode = "AllowProgressInCustomMode";

		public static readonly StringName Achievement = "Achievement";
	}

	public new class SignalName : Resource.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public string Name;

	[Export(PropertyHint.None, "")]
	public string Description;

	[Export(PropertyHint.None, "")]
	public Texture2D Icon;

	[Export(PropertyHint.None, "")]
	public StatsRuntimeBehavior BehaviorType;

	[Export(PropertyHint.None, "")]
	public bool CanUnlockInHub;

	[Export(PropertyHint.None, "")]
	public bool CanUnlockInDemo;

	[Export(PropertyHint.None, "")]
	public bool CanUnlockInStoryMode = true;

	[Export(PropertyHint.None, "")]
	public bool CanUnlockInChallengeMode = true;

	[Export(PropertyHint.None, "")]
	public bool LoadFromSavegame = true;

	[Export(PropertyHint.None, "")]
	public bool ShowToastOnUnlock = true;

	[Export(PropertyHint.None, "")]
	public bool ShowProgressbarIfAvailable = true;

	[Export(PropertyHint.None, "")]
	public bool AllowProgressInCustomMode;

	[Export(PropertyHint.None, "")]
	public Achievement Achievement;

	[Export(PropertyHint.None, "")]
	public string PersistentId { get; set; }

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.PersistentId)
		{
			PersistentId = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == PropertyName.Name)
		{
			Name = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == PropertyName.Description)
		{
			Description = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == PropertyName.Icon)
		{
			Icon = VariantUtils.ConvertTo<Texture2D>(in value);
			return true;
		}
		if (name == PropertyName.BehaviorType)
		{
			BehaviorType = VariantUtils.ConvertTo<StatsRuntimeBehavior>(in value);
			return true;
		}
		if (name == PropertyName.CanUnlockInHub)
		{
			CanUnlockInHub = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.CanUnlockInDemo)
		{
			CanUnlockInDemo = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.CanUnlockInStoryMode)
		{
			CanUnlockInStoryMode = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.CanUnlockInChallengeMode)
		{
			CanUnlockInChallengeMode = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.LoadFromSavegame)
		{
			LoadFromSavegame = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.ShowToastOnUnlock)
		{
			ShowToastOnUnlock = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.ShowProgressbarIfAvailable)
		{
			ShowProgressbarIfAvailable = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.AllowProgressInCustomMode)
		{
			AllowProgressInCustomMode = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.Achievement)
		{
			Achievement = VariantUtils.ConvertTo<Achievement>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.PersistentId)
		{
			value = VariantUtils.CreateFrom<string>(PersistentId);
			return true;
		}
		if (name == PropertyName.Name)
		{
			value = VariantUtils.CreateFrom(in Name);
			return true;
		}
		if (name == PropertyName.Description)
		{
			value = VariantUtils.CreateFrom(in Description);
			return true;
		}
		if (name == PropertyName.Icon)
		{
			value = VariantUtils.CreateFrom(in Icon);
			return true;
		}
		if (name == PropertyName.BehaviorType)
		{
			value = VariantUtils.CreateFrom(in BehaviorType);
			return true;
		}
		if (name == PropertyName.CanUnlockInHub)
		{
			value = VariantUtils.CreateFrom(in CanUnlockInHub);
			return true;
		}
		if (name == PropertyName.CanUnlockInDemo)
		{
			value = VariantUtils.CreateFrom(in CanUnlockInDemo);
			return true;
		}
		if (name == PropertyName.CanUnlockInStoryMode)
		{
			value = VariantUtils.CreateFrom(in CanUnlockInStoryMode);
			return true;
		}
		if (name == PropertyName.CanUnlockInChallengeMode)
		{
			value = VariantUtils.CreateFrom(in CanUnlockInChallengeMode);
			return true;
		}
		if (name == PropertyName.LoadFromSavegame)
		{
			value = VariantUtils.CreateFrom(in LoadFromSavegame);
			return true;
		}
		if (name == PropertyName.ShowToastOnUnlock)
		{
			value = VariantUtils.CreateFrom(in ShowToastOnUnlock);
			return true;
		}
		if (name == PropertyName.ShowProgressbarIfAvailable)
		{
			value = VariantUtils.CreateFrom(in ShowProgressbarIfAvailable);
			return true;
		}
		if (name == PropertyName.AllowProgressInCustomMode)
		{
			value = VariantUtils.CreateFrom(in AllowProgressInCustomMode);
			return true;
		}
		if (name == PropertyName.Achievement)
		{
			value = VariantUtils.CreateFrom(in Achievement);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.String, PropertyName.PersistentId, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.String, PropertyName.Name, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.String, PropertyName.Description, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Icon, PropertyHint.ResourceType, "Texture2D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.BehaviorType, PropertyHint.ResourceType, "StatsRuntimeBehavior", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.CanUnlockInHub, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.CanUnlockInDemo, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.CanUnlockInStoryMode, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.CanUnlockInChallengeMode, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.LoadFromSavegame, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.ShowToastOnUnlock, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.ShowProgressbarIfAvailable, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.AllowProgressInCustomMode, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Achievement, PropertyHint.ResourceType, "Achievement", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.PersistentId, Variant.From<string>(PersistentId));
		info.AddProperty(PropertyName.Name, Variant.From(in Name));
		info.AddProperty(PropertyName.Description, Variant.From(in Description));
		info.AddProperty(PropertyName.Icon, Variant.From(in Icon));
		info.AddProperty(PropertyName.BehaviorType, Variant.From(in BehaviorType));
		info.AddProperty(PropertyName.CanUnlockInHub, Variant.From(in CanUnlockInHub));
		info.AddProperty(PropertyName.CanUnlockInDemo, Variant.From(in CanUnlockInDemo));
		info.AddProperty(PropertyName.CanUnlockInStoryMode, Variant.From(in CanUnlockInStoryMode));
		info.AddProperty(PropertyName.CanUnlockInChallengeMode, Variant.From(in CanUnlockInChallengeMode));
		info.AddProperty(PropertyName.LoadFromSavegame, Variant.From(in LoadFromSavegame));
		info.AddProperty(PropertyName.ShowToastOnUnlock, Variant.From(in ShowToastOnUnlock));
		info.AddProperty(PropertyName.ShowProgressbarIfAvailable, Variant.From(in ShowProgressbarIfAvailable));
		info.AddProperty(PropertyName.AllowProgressInCustomMode, Variant.From(in AllowProgressInCustomMode));
		info.AddProperty(PropertyName.Achievement, Variant.From(in Achievement));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.PersistentId, out var value))
		{
			PersistentId = value.As<string>();
		}
		if (info.TryGetProperty(PropertyName.Name, out var value2))
		{
			Name = value2.As<string>();
		}
		if (info.TryGetProperty(PropertyName.Description, out var value3))
		{
			Description = value3.As<string>();
		}
		if (info.TryGetProperty(PropertyName.Icon, out var value4))
		{
			Icon = value4.As<Texture2D>();
		}
		if (info.TryGetProperty(PropertyName.BehaviorType, out var value5))
		{
			BehaviorType = value5.As<StatsRuntimeBehavior>();
		}
		if (info.TryGetProperty(PropertyName.CanUnlockInHub, out var value6))
		{
			CanUnlockInHub = value6.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.CanUnlockInDemo, out var value7))
		{
			CanUnlockInDemo = value7.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.CanUnlockInStoryMode, out var value8))
		{
			CanUnlockInStoryMode = value8.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.CanUnlockInChallengeMode, out var value9))
		{
			CanUnlockInChallengeMode = value9.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.LoadFromSavegame, out var value10))
		{
			LoadFromSavegame = value10.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.ShowToastOnUnlock, out var value11))
		{
			ShowToastOnUnlock = value11.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.ShowProgressbarIfAvailable, out var value12))
		{
			ShowProgressbarIfAvailable = value12.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.AllowProgressInCustomMode, out var value13))
		{
			AllowProgressInCustomMode = value13.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.Achievement, out var value14))
		{
			Achievement = value14.As<Achievement>();
		}
	}
}
