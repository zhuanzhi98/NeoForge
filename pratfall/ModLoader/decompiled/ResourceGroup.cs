using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[Tool]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/resource_group.svg")]
[ScriptPath("res://addons/tdd_shared_code/resources/ResourceGroup.cs")]
public class ResourceGroup : Resource
{
	public new class MethodName : Resource.MethodName
	{
	}

	public new class PropertyName : Resource.PropertyName
	{
		public static readonly StringName OverrideBaseFolder = "OverrideBaseFolder";

		public static readonly StringName Includes = "Includes";

		public static readonly StringName Excludes = "Excludes";

		public static readonly StringName Paths = "Paths";
	}

	public new class SignalName : Resource.SignalName
	{
	}

	[Export(PropertyHint.Dir, "")]
	public string OverrideBaseFolder;

	[Export(PropertyHint.None, "")]
	public string[] Includes = new string[1] { "*" };

	[Export(PropertyHint.None, "")]
	public string[] Excludes;

	[ExportGroup("Generated", "")]
	[Export(PropertyHint.None, "")]
	public string[] Paths;

	public T Load<T>(int index) where T : Resource
	{
		if (Paths == null || index < 0 || index >= Paths.Length)
		{
			return null;
		}
		return ResourceLoader.Load<T>(Paths[index], null, ResourceLoader.CacheMode.Reuse);
	}

	public T[] LoadAll<T>() where T : Resource
	{
		if (Paths == null)
		{
			return null;
		}
		int num = Paths.Length;
		T[] array = new T[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = ResourceLoader.Load<T>(Paths[i], null, ResourceLoader.CacheMode.Reuse);
		}
		return array;
	}

	public int LoadAllNonAlloc<T>(List<T> assets) where T : Resource
	{
		if (Paths == null)
		{
			return 0;
		}
		int num = Paths.Length;
		for (int i = 0; i < num; i++)
		{
			assets.Add(ResourceLoader.Load<T>(Paths[i], null, ResourceLoader.CacheMode.Reuse));
		}
		return num;
	}

	public void LoadAll<T>(Action<int, T> onLoad) where T : Resource
	{
		if (Paths != null)
		{
			for (int i = 0; i < Paths.Length; i++)
			{
				onLoad(i, ResourceLoader.Load<T>(Paths[i], null, ResourceLoader.CacheMode.Reuse));
			}
		}
	}

	public void LoadAllInBackground<T>(Action<T[]> onComplete, bool useSubthreads = false, ResourceLoader.CacheMode cacheMode = ResourceLoader.CacheMode.Reuse) where T : Resource
	{
		if (Paths == null)
		{
			onComplete(null);
			return;
		}
		int count = 0;
		int num = Paths.Length;
		T[] assets = new T[num];
		for (int i = 0; i < num; i++)
		{
			int index = i;
			Loader.Instance.Load(Paths[i], delegate(T resource)
			{
				int num2 = count;
				count = num2 + 1;
				assets[index] = resource;
				if (count == assets.Length)
				{
					onComplete(assets);
				}
			}, null, useSubthreads, cacheMode);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.OverrideBaseFolder)
		{
			OverrideBaseFolder = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == PropertyName.Includes)
		{
			Includes = VariantUtils.ConvertTo<string[]>(in value);
			return true;
		}
		if (name == PropertyName.Excludes)
		{
			Excludes = VariantUtils.ConvertTo<string[]>(in value);
			return true;
		}
		if (name == PropertyName.Paths)
		{
			Paths = VariantUtils.ConvertTo<string[]>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.OverrideBaseFolder)
		{
			value = VariantUtils.CreateFrom(in OverrideBaseFolder);
			return true;
		}
		if (name == PropertyName.Includes)
		{
			value = VariantUtils.CreateFrom(in Includes);
			return true;
		}
		if (name == PropertyName.Excludes)
		{
			value = VariantUtils.CreateFrom(in Excludes);
			return true;
		}
		if (name == PropertyName.Paths)
		{
			value = VariantUtils.CreateFrom(in Paths);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.String, PropertyName.OverrideBaseFolder, PropertyHint.Dir, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.PackedStringArray, PropertyName.Includes, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.PackedStringArray, PropertyName.Excludes, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Nil, "Generated", PropertyHint.None, "", PropertyUsageFlags.Group, exported: true),
			new PropertyInfo(Variant.Type.PackedStringArray, PropertyName.Paths, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.OverrideBaseFolder, Variant.From(in OverrideBaseFolder));
		info.AddProperty(PropertyName.Includes, Variant.From(in Includes));
		info.AddProperty(PropertyName.Excludes, Variant.From(in Excludes));
		info.AddProperty(PropertyName.Paths, Variant.From(in Paths));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.OverrideBaseFolder, out var value))
		{
			OverrideBaseFolder = value.As<string>();
		}
		if (info.TryGetProperty(PropertyName.Includes, out var value2))
		{
			Includes = value2.As<string[]>();
		}
		if (info.TryGetProperty(PropertyName.Excludes, out var value3))
		{
			Excludes = value3.As<string[]>();
		}
		if (info.TryGetProperty(PropertyName.Paths, out var value4))
		{
			Paths = value4.As<string[]>();
		}
	}
}
