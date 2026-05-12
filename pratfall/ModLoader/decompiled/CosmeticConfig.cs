using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[Tool]
[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/cosmetics/CosmeticConfig.cs")]
public class CosmeticConfig : Resource, IPersistentId
{
	public new class MethodName : Resource.MethodName
	{
		public static readonly StringName GetDisplayName = "GetDisplayName";

		public static readonly StringName IsVisible = "IsVisible";

		public static readonly StringName IsLocallyUnlocked = "IsLocallyUnlocked";
	}

	public new class PropertyName : Resource.PropertyName
	{
		public static readonly StringName PersistentId = "PersistentId";

		public static readonly StringName Disabled = "Disabled";

		public static readonly StringName SlotType = "SlotType";

		public static readonly StringName Requirement = "Requirement";

		public static readonly StringName IsDefault = "IsDefault";

		public static readonly StringName HasMesh = "HasMesh";

		public static readonly StringName MeshScene = "MeshScene";

		public static readonly StringName Texture = "Texture";

		public static readonly StringName Mask = "Mask";

		public static readonly StringName Name = "Name";

		public static readonly StringName LockedInDemo = "LockedInDemo";

		public static readonly StringName HideInNonDemoIfNotUnlocked = "HideInNonDemoIfNotUnlocked";

		public static readonly StringName CreatorCode = "CreatorCode";

		public static readonly StringName IsSupporterPack = "IsSupporterPack";

		public static readonly StringName IsSpecialCosmetic = "IsSpecialCosmetic";
	}

	public new class SignalName : Resource.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public bool Disabled;

	[Export(PropertyHint.None, "")]
	public CosmeticSlotType SlotType;

	[Export(PropertyHint.None, "")]
	public StatsConfig Requirement;

	[Export(PropertyHint.None, "")]
	public bool IsDefault;

	[Export(PropertyHint.None, "")]
	public bool HasMesh = true;

	[Export(PropertyHint.None, "")]
	public PackedScene MeshScene;

	[Export(PropertyHint.None, "")]
	public Texture2D Texture;

	[Export(PropertyHint.None, "")]
	public Texture2D Mask;

	[Export(PropertyHint.None, "")]
	public string Name;

	[Export(PropertyHint.None, "")]
	public bool LockedInDemo = true;

	[Export(PropertyHint.None, "")]
	public bool HideInNonDemoIfNotUnlocked;

	[Export(PropertyHint.None, "")]
	public string CreatorCode = "";

	[Export(PropertyHint.None, "")]
	public bool IsSupporterPack;

	[Export(PropertyHint.None, "")]
	public bool IsSpecialCosmetic;

	[Export(PropertyHint.None, "")]
	public string PersistentId { get; set; }

	public virtual void GetTextures(IEntity entity, Action<Texture2D, Texture2D> callback)
	{
		callback(Texture, Mask);
	}

	public string GetDisplayName()
	{
		if (Name.Contains("{0}"))
		{
			string arg = PersistentId.Right(PersistentId.Length - 2);
			return string.Format(TranslationServer.Translate(new StringName(Name)), arg);
		}
		return Name;
	}

	public bool IsVisible()
	{
		if (Disabled)
		{
			return false;
		}
		if (IsSupporterPack && !DlcHelper.IsSupporterPackInstalled())
		{
			return false;
		}
		if (HideInNonDemoIfNotUnlocked && !IsLocallyUnlocked())
		{
			return false;
		}
		if (!CreatorCode.IsNullOrEmpty())
		{
			if (SavegameManager.CurrentSavegame.UnlockedCreatorCodes.Contains(CreatorCode))
			{
				return true;
			}
			return false;
		}
		return true;
	}

	public bool IsLocallyUnlocked()
	{
		if (Requirement == null)
		{
			return true;
		}
		if (Player.LocalPlayer.IsValid())
		{
			return Player.LocalPlayer.StatsRuntimeComponent.IsUnlocked(Requirement);
		}
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(3)
		{
			new MethodInfo(MethodName.GetDisplayName, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.IsVisible, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.IsLocallyUnlocked, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.GetDisplayName && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<string>(GetDisplayName());
			return true;
		}
		if (method == MethodName.IsVisible && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<bool>(IsVisible());
			return true;
		}
		if (method == MethodName.IsLocallyUnlocked && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<bool>(IsLocallyUnlocked());
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName.GetDisplayName)
		{
			return true;
		}
		if (method == MethodName.IsVisible)
		{
			return true;
		}
		if (method == MethodName.IsLocallyUnlocked)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.PersistentId)
		{
			PersistentId = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == PropertyName.Disabled)
		{
			Disabled = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.SlotType)
		{
			SlotType = VariantUtils.ConvertTo<CosmeticSlotType>(in value);
			return true;
		}
		if (name == PropertyName.Requirement)
		{
			Requirement = VariantUtils.ConvertTo<StatsConfig>(in value);
			return true;
		}
		if (name == PropertyName.IsDefault)
		{
			IsDefault = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.HasMesh)
		{
			HasMesh = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.MeshScene)
		{
			MeshScene = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.Texture)
		{
			Texture = VariantUtils.ConvertTo<Texture2D>(in value);
			return true;
		}
		if (name == PropertyName.Mask)
		{
			Mask = VariantUtils.ConvertTo<Texture2D>(in value);
			return true;
		}
		if (name == PropertyName.Name)
		{
			Name = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == PropertyName.LockedInDemo)
		{
			LockedInDemo = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.HideInNonDemoIfNotUnlocked)
		{
			HideInNonDemoIfNotUnlocked = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.CreatorCode)
		{
			CreatorCode = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == PropertyName.IsSupporterPack)
		{
			IsSupporterPack = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.IsSpecialCosmetic)
		{
			IsSpecialCosmetic = VariantUtils.ConvertTo<bool>(in value);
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
		if (name == PropertyName.Disabled)
		{
			value = VariantUtils.CreateFrom(in Disabled);
			return true;
		}
		if (name == PropertyName.SlotType)
		{
			value = VariantUtils.CreateFrom(in SlotType);
			return true;
		}
		if (name == PropertyName.Requirement)
		{
			value = VariantUtils.CreateFrom(in Requirement);
			return true;
		}
		if (name == PropertyName.IsDefault)
		{
			value = VariantUtils.CreateFrom(in IsDefault);
			return true;
		}
		if (name == PropertyName.HasMesh)
		{
			value = VariantUtils.CreateFrom(in HasMesh);
			return true;
		}
		if (name == PropertyName.MeshScene)
		{
			value = VariantUtils.CreateFrom(in MeshScene);
			return true;
		}
		if (name == PropertyName.Texture)
		{
			value = VariantUtils.CreateFrom(in Texture);
			return true;
		}
		if (name == PropertyName.Mask)
		{
			value = VariantUtils.CreateFrom(in Mask);
			return true;
		}
		if (name == PropertyName.Name)
		{
			value = VariantUtils.CreateFrom(in Name);
			return true;
		}
		if (name == PropertyName.LockedInDemo)
		{
			value = VariantUtils.CreateFrom(in LockedInDemo);
			return true;
		}
		if (name == PropertyName.HideInNonDemoIfNotUnlocked)
		{
			value = VariantUtils.CreateFrom(in HideInNonDemoIfNotUnlocked);
			return true;
		}
		if (name == PropertyName.CreatorCode)
		{
			value = VariantUtils.CreateFrom(in CreatorCode);
			return true;
		}
		if (name == PropertyName.IsSupporterPack)
		{
			value = VariantUtils.CreateFrom(in IsSupporterPack);
			return true;
		}
		if (name == PropertyName.IsSpecialCosmetic)
		{
			value = VariantUtils.CreateFrom(in IsSpecialCosmetic);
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
			new PropertyInfo(Variant.Type.Bool, PropertyName.Disabled, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.SlotType, PropertyHint.Enum, "None,Hat,Nose,Teeth,Ears,Eyebrows,Eyelids,Eyes,Shirt", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Requirement, PropertyHint.ResourceType, "StatsConfig", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.IsDefault, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.HasMesh, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.MeshScene, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Texture, PropertyHint.ResourceType, "Texture2D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Mask, PropertyHint.ResourceType, "Texture2D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.String, PropertyName.Name, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.LockedInDemo, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.HideInNonDemoIfNotUnlocked, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.String, PropertyName.CreatorCode, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.IsSupporterPack, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.IsSpecialCosmetic, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.PersistentId, Variant.From<string>(PersistentId));
		info.AddProperty(PropertyName.Disabled, Variant.From(in Disabled));
		info.AddProperty(PropertyName.SlotType, Variant.From(in SlotType));
		info.AddProperty(PropertyName.Requirement, Variant.From(in Requirement));
		info.AddProperty(PropertyName.IsDefault, Variant.From(in IsDefault));
		info.AddProperty(PropertyName.HasMesh, Variant.From(in HasMesh));
		info.AddProperty(PropertyName.MeshScene, Variant.From(in MeshScene));
		info.AddProperty(PropertyName.Texture, Variant.From(in Texture));
		info.AddProperty(PropertyName.Mask, Variant.From(in Mask));
		info.AddProperty(PropertyName.Name, Variant.From(in Name));
		info.AddProperty(PropertyName.LockedInDemo, Variant.From(in LockedInDemo));
		info.AddProperty(PropertyName.HideInNonDemoIfNotUnlocked, Variant.From(in HideInNonDemoIfNotUnlocked));
		info.AddProperty(PropertyName.CreatorCode, Variant.From(in CreatorCode));
		info.AddProperty(PropertyName.IsSupporterPack, Variant.From(in IsSupporterPack));
		info.AddProperty(PropertyName.IsSpecialCosmetic, Variant.From(in IsSpecialCosmetic));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.PersistentId, out var value))
		{
			PersistentId = value.As<string>();
		}
		if (info.TryGetProperty(PropertyName.Disabled, out var value2))
		{
			Disabled = value2.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.SlotType, out var value3))
		{
			SlotType = value3.As<CosmeticSlotType>();
		}
		if (info.TryGetProperty(PropertyName.Requirement, out var value4))
		{
			Requirement = value4.As<StatsConfig>();
		}
		if (info.TryGetProperty(PropertyName.IsDefault, out var value5))
		{
			IsDefault = value5.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.HasMesh, out var value6))
		{
			HasMesh = value6.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.MeshScene, out var value7))
		{
			MeshScene = value7.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.Texture, out var value8))
		{
			Texture = value8.As<Texture2D>();
		}
		if (info.TryGetProperty(PropertyName.Mask, out var value9))
		{
			Mask = value9.As<Texture2D>();
		}
		if (info.TryGetProperty(PropertyName.Name, out var value10))
		{
			Name = value10.As<string>();
		}
		if (info.TryGetProperty(PropertyName.LockedInDemo, out var value11))
		{
			LockedInDemo = value11.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.HideInNonDemoIfNotUnlocked, out var value12))
		{
			HideInNonDemoIfNotUnlocked = value12.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.CreatorCode, out var value13))
		{
			CreatorCode = value13.As<string>();
		}
		if (info.TryGetProperty(PropertyName.IsSupporterPack, out var value14))
		{
			IsSupporterPack = value14.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.IsSpecialCosmetic, out var value15))
		{
			IsSpecialCosmetic = value15.As<bool>();
		}
	}
}
