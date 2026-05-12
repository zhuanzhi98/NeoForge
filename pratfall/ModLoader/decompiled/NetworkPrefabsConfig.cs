using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using Godot;
using Godot.Bridge;
using Godot.Collections;
using Godot.NativeInterop;

[Tool]
[GlobalClass]
[ScriptPath("res://addons/tdd_networking/prefabs/NetworkPrefabsConfig.cs")]
public class NetworkPrefabsConfig : Resource, IPreBuildCallback
{
	public new class MethodName : Resource.MethodName
	{
		public static readonly StringName GetPrefab = "GetPrefab";

		public static readonly StringName EnsureResourceNameIsSet = "EnsureResourceNameIsSet";
	}

	public new class PropertyName : Resource.PropertyName
	{
		public static readonly StringName Prefabs = "Prefabs";

		public static readonly StringName IgnorePreloadList = "IgnorePreloadList";
	}

	public new class SignalName : Resource.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public Array<NetworkPrefabsConfigItem> Prefabs;

	[Export(PropertyHint.None, "")]
	public string[] IgnorePreloadList;

	public NetworkPrefabsConfigItem GetPrefab(PackedScene prefab)
	{
		if (Prefabs == null)
		{
			return null;
		}
		foreach (NetworkPrefabsConfigItem prefab2 in Prefabs)
		{
			if (prefab2.Prefab == prefab)
			{
				return prefab2;
			}
		}
		return null;
	}

	public void EnsureResourceNameIsSet()
	{
		if (Prefabs == null)
		{
			return;
		}
		foreach (NetworkPrefabsConfigItem prefab in Prefabs)
		{
			if (string.IsNullOrEmpty(prefab.ResourceName))
			{
				prefab.ResourceName = Path.GetFileNameWithoutExtension(prefab.ResourcePath);
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(2)
		{
			new MethodInfo(MethodName.GetPrefab, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "prefab", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("PackedScene"), exported: false)
			}, null),
			new MethodInfo(MethodName.EnsureResourceNameIsSet, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.GetPrefab && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<NetworkPrefabsConfigItem>(GetPrefab(VariantUtils.ConvertTo<PackedScene>(in args[0])));
			return true;
		}
		if (method == MethodName.EnsureResourceNameIsSet && args.Count == 0)
		{
			EnsureResourceNameIsSet();
			ret = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName.GetPrefab)
		{
			return true;
		}
		if (method == MethodName.EnsureResourceNameIsSet)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.Prefabs)
		{
			Prefabs = VariantUtils.ConvertToArray<NetworkPrefabsConfigItem>(in value);
			return true;
		}
		if (name == PropertyName.IgnorePreloadList)
		{
			IgnorePreloadList = VariantUtils.ConvertTo<string[]>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Prefabs)
		{
			value = VariantUtils.CreateFromArray(Prefabs);
			return true;
		}
		if (name == PropertyName.IgnorePreloadList)
		{
			value = VariantUtils.CreateFrom(in IgnorePreloadList);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Array, PropertyName.Prefabs, PropertyHint.TypeString, "24/17:NetworkPrefabsConfigItem", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.PackedStringArray, PropertyName.IgnorePreloadList, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Prefabs, Variant.CreateFrom(Prefabs));
		info.AddProperty(PropertyName.IgnorePreloadList, Variant.From(in IgnorePreloadList));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Prefabs, out var value))
		{
			Prefabs = value.AsGodotArray<NetworkPrefabsConfigItem>();
		}
		if (info.TryGetProperty(PropertyName.IgnorePreloadList, out var value2))
		{
			IgnorePreloadList = value2.As<string[]>();
		}
	}
}
