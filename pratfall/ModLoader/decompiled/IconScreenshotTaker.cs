using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[Tool]
[GlobalClass]
[ScriptPath("res://scripts/ui/icons/IconScreenshotTaker.cs")]
public class IconScreenshotTaker : Node3D
{
	public new class MethodName : Node3D.MethodName
	{
		public new static readonly StringName _Process = "_Process";

		public static readonly StringName GetTargetViewport = "GetTargetViewport";

		public static readonly StringName UpdateMaterials = "UpdateMaterials";
	}

	public new class PropertyName : Node3D.PropertyName
	{
		public static readonly StringName DoUpdate = "DoUpdate";

		public static readonly StringName Icon = "Icon";

		public static readonly StringName SubViewport = "SubViewport";

		public static readonly StringName SubViewportOutline = "SubViewportOutline";

		public static readonly StringName OutlineIcon = "OutlineIcon";

		public static readonly StringName Camera = "Camera";

		public static readonly StringName ApplyOutline = "ApplyOutline";
	}

	public new class SignalName : Node3D.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public bool DoUpdate;

	[Export(PropertyHint.None, "")]
	public MeshInstance3D Icon;

	[Export(PropertyHint.None, "")]
	public SubViewport SubViewport;

	[Export(PropertyHint.None, "")]
	public SubViewport SubViewportOutline;

	[Export(PropertyHint.None, "")]
	public TextureRect OutlineIcon;

	[Export(PropertyHint.None, "")]
	public Camera3D Camera;

	[Export(PropertyHint.None, "")]
	public bool ApplyOutline = true;

	public override void _Process(double delta)
	{
		base._Process(delta);
		if (DoUpdate)
		{
			DoUpdate = false;
			UpdateMaterials();
		}
	}

	public Viewport GetTargetViewport()
	{
		if (!ApplyOutline)
		{
			return SubViewport;
		}
		return SubViewportOutline;
	}

	private void UpdateMaterials()
	{
		StandardMaterial3D standardMaterial3D = (StandardMaterial3D)Icon.GetActiveMaterial(0).Duplicate();
		ViewportTexture viewportTexture = new ViewportTexture();
		viewportTexture.ViewportPath = string.Concat(base.Name, "/SubViewport");
		standardMaterial3D.AlbedoTexture = viewportTexture;
		Icon.SetSurfaceOverrideMaterial(0, standardMaterial3D);
		OutlineIcon.Texture = viewportTexture;
		Camera.GlobalPosition = new Vector3(Camera.GlobalPosition.X, Camera.GlobalPosition.Y, base.GlobalPosition.Z);
		for (int i = 2; i < GetChildCount(); i++)
		{
			Helper.IterateChildrenRecursively(GetChild(i), (Node n) => true, delegate(MeshInstance3D n)
			{
				for (int j = 0; j < n.GetSurfaceOverrideMaterialCount(); j++)
				{
					if (n.GetActiveMaterial(j).IsValid())
					{
						StandardMaterial3D standardMaterial3D2 = (StandardMaterial3D)n.GetActiveMaterial(j).Duplicate();
						standardMaterial3D2.ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded;
						n.SetSurfaceOverrideMaterial(j, standardMaterial3D2);
					}
				}
			});
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(3)
		{
			new MethodInfo(MethodName._Process, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.GetTargetViewport, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Viewport"), exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.UpdateMaterials, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName._Process && args.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GetTargetViewport && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<Viewport>(GetTargetViewport());
			return true;
		}
		if (method == MethodName.UpdateMaterials && args.Count == 0)
		{
			UpdateMaterials();
			ret = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName._Process)
		{
			return true;
		}
		if (method == MethodName.GetTargetViewport)
		{
			return true;
		}
		if (method == MethodName.UpdateMaterials)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.DoUpdate)
		{
			DoUpdate = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.Icon)
		{
			Icon = VariantUtils.ConvertTo<MeshInstance3D>(in value);
			return true;
		}
		if (name == PropertyName.SubViewport)
		{
			SubViewport = VariantUtils.ConvertTo<SubViewport>(in value);
			return true;
		}
		if (name == PropertyName.SubViewportOutline)
		{
			SubViewportOutline = VariantUtils.ConvertTo<SubViewport>(in value);
			return true;
		}
		if (name == PropertyName.OutlineIcon)
		{
			OutlineIcon = VariantUtils.ConvertTo<TextureRect>(in value);
			return true;
		}
		if (name == PropertyName.Camera)
		{
			Camera = VariantUtils.ConvertTo<Camera3D>(in value);
			return true;
		}
		if (name == PropertyName.ApplyOutline)
		{
			ApplyOutline = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.DoUpdate)
		{
			value = VariantUtils.CreateFrom(in DoUpdate);
			return true;
		}
		if (name == PropertyName.Icon)
		{
			value = VariantUtils.CreateFrom(in Icon);
			return true;
		}
		if (name == PropertyName.SubViewport)
		{
			value = VariantUtils.CreateFrom(in SubViewport);
			return true;
		}
		if (name == PropertyName.SubViewportOutline)
		{
			value = VariantUtils.CreateFrom(in SubViewportOutline);
			return true;
		}
		if (name == PropertyName.OutlineIcon)
		{
			value = VariantUtils.CreateFrom(in OutlineIcon);
			return true;
		}
		if (name == PropertyName.Camera)
		{
			value = VariantUtils.CreateFrom(in Camera);
			return true;
		}
		if (name == PropertyName.ApplyOutline)
		{
			value = VariantUtils.CreateFrom(in ApplyOutline);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Bool, PropertyName.DoUpdate, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Icon, PropertyHint.NodeType, "MeshInstance3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.SubViewport, PropertyHint.NodeType, "SubViewport", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.SubViewportOutline, PropertyHint.NodeType, "SubViewport", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.OutlineIcon, PropertyHint.NodeType, "TextureRect", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Camera, PropertyHint.NodeType, "Camera3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.ApplyOutline, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.DoUpdate, Variant.From(in DoUpdate));
		info.AddProperty(PropertyName.Icon, Variant.From(in Icon));
		info.AddProperty(PropertyName.SubViewport, Variant.From(in SubViewport));
		info.AddProperty(PropertyName.SubViewportOutline, Variant.From(in SubViewportOutline));
		info.AddProperty(PropertyName.OutlineIcon, Variant.From(in OutlineIcon));
		info.AddProperty(PropertyName.Camera, Variant.From(in Camera));
		info.AddProperty(PropertyName.ApplyOutline, Variant.From(in ApplyOutline));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.DoUpdate, out var value))
		{
			DoUpdate = value.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.Icon, out var value2))
		{
			Icon = value2.As<MeshInstance3D>();
		}
		if (info.TryGetProperty(PropertyName.SubViewport, out var value3))
		{
			SubViewport = value3.As<SubViewport>();
		}
		if (info.TryGetProperty(PropertyName.SubViewportOutline, out var value4))
		{
			SubViewportOutline = value4.As<SubViewport>();
		}
		if (info.TryGetProperty(PropertyName.OutlineIcon, out var value5))
		{
			OutlineIcon = value5.As<TextureRect>();
		}
		if (info.TryGetProperty(PropertyName.Camera, out var value6))
		{
			Camera = value6.As<Camera3D>();
		}
		if (info.TryGetProperty(PropertyName.ApplyOutline, out var value7))
		{
			ApplyOutline = value7.As<bool>();
		}
	}
}
