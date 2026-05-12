#define DEBUG
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading.Tasks;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/ScreenshotComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class ScreenshotComponent : Node3D, IComponent
{
	public new class MethodName : Node3D.MethodName
	{
		public static readonly StringName GetTargetViewport = "GetTargetViewport";
	}

	public new class PropertyName : Node3D.PropertyName
	{
		public static readonly StringName Camera = "Camera";

		public static readonly StringName PhotoViewport = "PhotoViewport";

		public static readonly StringName FileName = "FileName";

		public static readonly StringName AddToSteam = "AddToSteam";
	}

	public new class SignalName : Node3D.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public Camera3D Camera;

	[Export(PropertyHint.None, "")]
	public SubViewport PhotoViewport;

	[Export(PropertyHint.None, "")]
	public string FileName = "screenshot.png";

	[Export(PropertyHint.None, "")]
	public bool AddToSteam = true;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public async Task TakePhotoAsync()
	{
		Viewport viewport = GetTargetViewport();
		if (!viewport.IsValid())
		{
			return;
		}
		if (viewport is SubViewport subViewport)
		{
			subViewport.SetUpdateMode(SubViewport.UpdateMode.Once);
		}
		await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
		ViewportTexture texture = viewport.GetTexture();
		if (texture == null)
		{
			Log.Error("Failed to capture screenshot: Viewport texture is null", null, "C:\\Dev\\pratfall\\Project\\scripts\\gameplay\\components\\ScreenshotComponent.cs", 32);
			return;
		}
		Image image = texture.GetImage();
		if (image == null)
		{
			Log.Error("Failed to capture screenshot: Failed to get image from viewport texture", null, "C:\\Dev\\pratfall\\Project\\scripts\\gameplay\\components\\ScreenshotComponent.cs", 40);
			return;
		}
		string text = "user://" + FileName;
		Error error = image.SavePng(text);
		if (error != Error.Ok)
		{
			Log.Error($"Failed to capture screenshot: Failed to save photo: {error} ({text})", null, "C:\\Dev\\pratfall\\Project\\scripts\\gameplay\\components\\ScreenshotComponent.cs", 49);
		}
		else if (AddToSteam)
		{
			Steam.UploadScreenshot(text);
		}
	}

	private Viewport GetTargetViewport()
	{
		if (PhotoViewport.IsValid())
		{
			return PhotoViewport;
		}
		return GetTargetViewport();
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(1)
		{
			new MethodInfo(MethodName.GetTargetViewport, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Viewport"), exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.GetTargetViewport && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<Viewport>(GetTargetViewport());
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName.GetTargetViewport)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.Camera)
		{
			Camera = VariantUtils.ConvertTo<Camera3D>(in value);
			return true;
		}
		if (name == PropertyName.PhotoViewport)
		{
			PhotoViewport = VariantUtils.ConvertTo<SubViewport>(in value);
			return true;
		}
		if (name == PropertyName.FileName)
		{
			FileName = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == PropertyName.AddToSteam)
		{
			AddToSteam = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Camera)
		{
			value = VariantUtils.CreateFrom(in Camera);
			return true;
		}
		if (name == PropertyName.PhotoViewport)
		{
			value = VariantUtils.CreateFrom(in PhotoViewport);
			return true;
		}
		if (name == PropertyName.FileName)
		{
			value = VariantUtils.CreateFrom(in FileName);
			return true;
		}
		if (name == PropertyName.AddToSteam)
		{
			value = VariantUtils.CreateFrom(in AddToSteam);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.Camera, PropertyHint.NodeType, "Camera3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.PhotoViewport, PropertyHint.NodeType, "SubViewport", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.String, PropertyName.FileName, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.AddToSteam, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Camera, Variant.From(in Camera));
		info.AddProperty(PropertyName.PhotoViewport, Variant.From(in PhotoViewport));
		info.AddProperty(PropertyName.FileName, Variant.From(in FileName));
		info.AddProperty(PropertyName.AddToSteam, Variant.From(in AddToSteam));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Camera, out var value))
		{
			Camera = value.As<Camera3D>();
		}
		if (info.TryGetProperty(PropertyName.PhotoViewport, out var value2))
		{
			PhotoViewport = value2.As<SubViewport>();
		}
		if (info.TryGetProperty(PropertyName.FileName, out var value3))
		{
			FileName = value3.As<string>();
		}
		if (info.TryGetProperty(PropertyName.AddToSteam, out var value4))
		{
			AddToSteam = value4.As<bool>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.ScreenshotComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}
}
