using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[Tool]
[GlobalClass]
[ScriptPath("res://scripts/ui/icons/IconScreenshotManager.cs")]
public class IconScreenshotManager : Node3D
{
	public new class MethodName : Node3D.MethodName
	{
		public static readonly StringName GetChildNameOfScene = "GetChildNameOfScene";

		public static readonly StringName GetChildOfScene = "GetChildOfScene";

		public static readonly StringName UpdateScenes = "UpdateScenes";

		public static readonly StringName TakeAllScreenshots = "TakeAllScreenshots";
	}

	public new class PropertyName : Node3D.PropertyName
	{
		public static readonly StringName DoUpdate = "DoUpdate";

		public static readonly StringName TakeScreenshots = "TakeScreenshots";

		public static readonly StringName TargetPath = "TargetPath";

		public static readonly StringName ScreenshotTaker = "ScreenshotTaker";

		public static readonly StringName Items = "Items";
	}

	public new class SignalName : Node3D.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public string TargetPath = "res://assets/icons/";

	[Export(PropertyHint.None, "")]
	public PackedScene ScreenshotTaker;

	[Export(PropertyHint.None, "")]
	public PackedScene[] Items;

	[ExportToolButton("Update Scenes")]
	public Callable DoUpdate => Callable.From(UpdateScenes);

	[ExportToolButton("Take Screenshots")]
	public Callable TakeScreenshots => Callable.From(TakeAllScreenshots);

	private string GetChildNameOfScene(PackedScene scene)
	{
		return scene.ResourcePath.Split('/').Last().Replace(".", "_")
			.Replace("_tscn", "");
	}

	private Node3D GetChildOfScene(PackedScene scene)
	{
		StringName stringName = new StringName(GetChildNameOfScene(scene));
		foreach (Node child in GetChildren())
		{
			if (child.Name == stringName)
			{
				return (Node3D)child;
			}
		}
		return null;
	}

	private void UpdateScenes()
	{
	}

	private void TakeAllScreenshots()
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(4)
		{
			new MethodInfo(MethodName.GetChildNameOfScene, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "scene", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("PackedScene"), exported: false)
			}, null),
			new MethodInfo(MethodName.GetChildOfScene, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "scene", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("PackedScene"), exported: false)
			}, null),
			new MethodInfo(MethodName.UpdateScenes, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.TakeAllScreenshots, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.GetChildNameOfScene && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<string>(GetChildNameOfScene(VariantUtils.ConvertTo<PackedScene>(in args[0])));
			return true;
		}
		if (method == MethodName.GetChildOfScene && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<Node3D>(GetChildOfScene(VariantUtils.ConvertTo<PackedScene>(in args[0])));
			return true;
		}
		if (method == MethodName.UpdateScenes && args.Count == 0)
		{
			UpdateScenes();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.TakeAllScreenshots && args.Count == 0)
		{
			TakeAllScreenshots();
			ret = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName.GetChildNameOfScene)
		{
			return true;
		}
		if (method == MethodName.GetChildOfScene)
		{
			return true;
		}
		if (method == MethodName.UpdateScenes)
		{
			return true;
		}
		if (method == MethodName.TakeAllScreenshots)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.TargetPath)
		{
			TargetPath = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == PropertyName.ScreenshotTaker)
		{
			ScreenshotTaker = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.Items)
		{
			Items = VariantUtils.ConvertToSystemArrayOfGodotObject<PackedScene>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		Callable from;
		if (name == PropertyName.DoUpdate)
		{
			from = DoUpdate;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == PropertyName.TakeScreenshots)
		{
			from = TakeScreenshots;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == PropertyName.TargetPath)
		{
			value = VariantUtils.CreateFrom(in TargetPath);
			return true;
		}
		if (name == PropertyName.ScreenshotTaker)
		{
			value = VariantUtils.CreateFrom(in ScreenshotTaker);
			return true;
		}
		if (name == PropertyName.Items)
		{
			GodotObject[] items = Items;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(items);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.String, PropertyName.TargetPath, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Callable, PropertyName.DoUpdate, PropertyHint.ToolButton, "Update Scenes", PropertyUsageFlags.Editor, exported: true),
			new PropertyInfo(Variant.Type.Callable, PropertyName.TakeScreenshots, PropertyHint.ToolButton, "Take Screenshots", PropertyUsageFlags.Editor, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ScreenshotTaker, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Array, PropertyName.Items, PropertyHint.TypeString, "24/17:PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.TargetPath, Variant.From(in TargetPath));
		info.AddProperty(PropertyName.ScreenshotTaker, Variant.From(in ScreenshotTaker));
		StringName items = PropertyName.Items;
		GodotObject[] items2 = Items;
		info.AddProperty(items, Variant.CreateFrom(items2));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.TargetPath, out var value))
		{
			TargetPath = value.As<string>();
		}
		if (info.TryGetProperty(PropertyName.ScreenshotTaker, out var value2))
		{
			ScreenshotTaker = value2.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.Items, out var value3))
		{
			Items = value3.AsGodotObjectArray<PackedScene>();
		}
	}
}
