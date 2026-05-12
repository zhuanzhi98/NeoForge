using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[Tool]
[GlobalClass]
[ScriptPath("res://addons/tdd_networking/prefabs/NetworkPrefabsConfigItem.cs")]
public class NetworkPrefabsConfigItem : Resource
{
	public new class MethodName : Resource.MethodName
	{
	}

	public new class PropertyName : Resource.PropertyName
	{
		public static readonly StringName Prefab = "Prefab";

		public static readonly StringName NetworkComponentChildIndex = "NetworkComponentChildIndex";

		public static readonly StringName Name = "Name";

		public static readonly StringName ShouldPreload = "ShouldPreload";
	}

	public new class SignalName : Resource.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public PackedScene Prefab;

	[Export(PropertyHint.None, "")]
	public int NetworkComponentChildIndex = -1;

	[Export(PropertyHint.None, "")]
	public string Name;

	[Export(PropertyHint.None, "")]
	public bool ShouldPreload = true;

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.Prefab)
		{
			Prefab = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.NetworkComponentChildIndex)
		{
			NetworkComponentChildIndex = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.Name)
		{
			Name = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == PropertyName.ShouldPreload)
		{
			ShouldPreload = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Prefab)
		{
			value = VariantUtils.CreateFrom(in Prefab);
			return true;
		}
		if (name == PropertyName.NetworkComponentChildIndex)
		{
			value = VariantUtils.CreateFrom(in NetworkComponentChildIndex);
			return true;
		}
		if (name == PropertyName.Name)
		{
			value = VariantUtils.CreateFrom(in Name);
			return true;
		}
		if (name == PropertyName.ShouldPreload)
		{
			value = VariantUtils.CreateFrom(in ShouldPreload);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.Prefab, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.NetworkComponentChildIndex, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.String, PropertyName.Name, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.ShouldPreload, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Prefab, Variant.From(in Prefab));
		info.AddProperty(PropertyName.NetworkComponentChildIndex, Variant.From(in NetworkComponentChildIndex));
		info.AddProperty(PropertyName.Name, Variant.From(in Name));
		info.AddProperty(PropertyName.ShouldPreload, Variant.From(in ShouldPreload));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Prefab, out var value))
		{
			Prefab = value.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.NetworkComponentChildIndex, out var value2))
		{
			NetworkComponentChildIndex = value2.As<int>();
		}
		if (info.TryGetProperty(PropertyName.Name, out var value3))
		{
			Name = value3.As<string>();
		}
		if (info.TryGetProperty(PropertyName.ShouldPreload, out var value4))
		{
			ShouldPreload = value4.As<bool>();
		}
	}
}
