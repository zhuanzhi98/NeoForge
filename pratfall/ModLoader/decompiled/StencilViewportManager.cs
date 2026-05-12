using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[ScriptPath("res://scripts/ui/outline/StencilViewportManager.cs")]
public class StencilViewportManager : SubViewport
{
	public new class MethodName : SubViewport.MethodName
	{
		public new static readonly StringName _Process = "_Process";
	}

	public new class PropertyName : SubViewport.PropertyName
	{
		public static readonly StringName StencilViewport = "StencilViewport";

		public static readonly StringName StencilCamera = "StencilCamera";
	}

	public new class SignalName : SubViewport.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	private SubViewport StencilViewport;

	[Export(PropertyHint.None, "")]
	private Camera3D StencilCamera;

	public override void _Process(double delta)
	{
		Viewport viewport = GetParent().GetViewport();
		Camera3D camera3D = viewport.GetCamera3D();
		if (StencilViewport.Size != viewport.GetVisibleRect().Size)
		{
			StencilViewport.SetSize((Vector2I)viewport.GetVisibleRect().Size);
			GD.Print("Update Stencil Viewport Size");
		}
		if (StencilViewport.GetScaling3DScale() != viewport.GetScaling3DScale())
		{
			StencilViewport.SetScaling3DScale(viewport.GetScaling3DScale());
			GD.Print("Update Stencil Viewport 3D Scaling");
		}
		if (camera3D != null)
		{
			StencilCamera.Fov = camera3D.Fov;
			StencilCamera.GlobalTransform = camera3D.GlobalTransform;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(1)
		{
			new MethodInfo(MethodName._Process, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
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
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName._Process)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.StencilViewport)
		{
			StencilViewport = VariantUtils.ConvertTo<SubViewport>(in value);
			return true;
		}
		if (name == PropertyName.StencilCamera)
		{
			StencilCamera = VariantUtils.ConvertTo<Camera3D>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.StencilViewport)
		{
			value = VariantUtils.CreateFrom(in StencilViewport);
			return true;
		}
		if (name == PropertyName.StencilCamera)
		{
			value = VariantUtils.CreateFrom(in StencilCamera);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.StencilViewport, PropertyHint.NodeType, "SubViewport", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.StencilCamera, PropertyHint.NodeType, "Camera3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.StencilViewport, Variant.From(in StencilViewport));
		info.AddProperty(PropertyName.StencilCamera, Variant.From(in StencilCamera));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.StencilViewport, out var value))
		{
			StencilViewport = value.As<SubViewport>();
		}
		if (info.TryGetProperty(PropertyName.StencilCamera, out var value2))
		{
			StencilCamera = value2.As<Camera3D>();
		}
	}
}
