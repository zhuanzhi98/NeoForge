using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using ImGuiGodot.Internal;

namespace ImGuiGodot;

[ScriptPath("res://addons/imgui-godot/ImGuiGodot/ImGuiLayer.cs")]
public class ImGuiLayer : CanvasLayer
{
	public new class MethodName : CanvasLayer.MethodName
	{
		public new static readonly StringName _EnterTree = "_EnterTree";

		public new static readonly StringName _Ready = "_Ready";

		public new static readonly StringName _ExitTree = "_ExitTree";

		public static readonly StringName OnChangeVisibility = "OnChangeVisibility";

		public new static readonly StringName _Input = "_Input";

		public static readonly StringName UpdateViewport = "UpdateViewport";

		public static readonly StringName AddLayerSubViewport = "AddLayerSubViewport";
	}

	public new class PropertyName : CanvasLayer.PropertyName
	{
		public static readonly StringName _subViewportRid = "_subViewportRid";

		public static readonly StringName _subViewportSize = "_subViewportSize";

		public static readonly StringName _canvasItem = "_canvasItem";

		public static readonly StringName _finalTransform = "_finalTransform";

		public static readonly StringName _visible = "_visible";

		public static readonly StringName _parentViewport = "_parentViewport";
	}

	public new class SignalName : CanvasLayer.SignalName
	{
	}

	private Rid _subViewportRid;

	private Vector2I _subViewportSize = Vector2I.Zero;

	private Rid _canvasItem;

	private Transform2D _finalTransform = Transform2D.Identity;

	private bool _visible = true;

	private Viewport _parentViewport;

	public override void _EnterTree()
	{
		base._EnterTree();
		base.Name = "ImGuiLayer";
		base.Layer = State.Instance.LayerNum;
		_parentViewport = GetViewport();
		_subViewportRid = AddLayerSubViewport(this);
		_canvasItem = RenderingServer.CanvasItemCreate();
		RenderingServer.CanvasItemSetParent(_canvasItem, GetCanvas());
		State.Instance.Renderer.InitViewport(_subViewportRid);
		State.Instance.Viewports.SetMainWindow(GetWindow(), _subViewportRid);
	}

	public override void _Ready()
	{
		base._Ready();
		base.VisibilityChanged += OnChangeVisibility;
		OnChangeVisibility();
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		RenderingServer.FreeRid(_canvasItem);
		RenderingServer.FreeRid(_subViewportRid);
	}

	private void OnChangeVisibility()
	{
		_visible = base.Visible;
		if (_visible)
		{
			SetProcessInput(enable: true);
			return;
		}
		SetProcessInput(enable: false);
		State.Instance.Renderer.OnHide();
		_subViewportSize = Vector2I.Zero;
		RenderingServer.CanvasItemClear(_canvasItem);
	}

	public override void _Input(InputEvent @event)
	{
		if (State.Instance.Input.ProcessInput(@event))
		{
			_parentViewport.SetInputAsHandled();
		}
	}

	public Vector2I UpdateViewport()
	{
		Vector2I vector2I = ((_parentViewport is Window window) ? window.Size : ((_parentViewport as SubViewport) ?? throw new InvalidOperationException()).Size);
		if (_visible)
		{
			Transform2D finalTransform = _parentViewport.GetFinalTransform();
			if (_subViewportSize != vector2I || _finalTransform != finalTransform)
			{
				_subViewportSize = vector2I;
				_finalTransform = finalTransform;
				RenderingServer.ViewportSetSize(_subViewportRid, _subViewportSize.X, _subViewportSize.Y);
				Rid texture = RenderingServer.ViewportGetTexture(_subViewportRid);
				RenderingServer.CanvasItemClear(_canvasItem);
				RenderingServer.CanvasItemSetTransform(_canvasItem, finalTransform.AffineInverse());
				RenderingServer.CanvasItemAddTextureRect(_canvasItem, new Rect2(0f, 0f, _subViewportSize.X, _subViewportSize.Y), texture);
			}
		}
		return vector2I;
	}

	private static Rid AddLayerSubViewport(Node parent)
	{
		Rid rid = RenderingServer.ViewportCreate();
		RenderingServer.ViewportSetTransparentBackground(rid, enabled: true);
		RenderingServer.ViewportSetUpdateMode(rid, RenderingServer.ViewportUpdateMode.Always);
		RenderingServer.ViewportSetClearMode(rid, RenderingServer.ViewportClearMode.Always);
		RenderingServer.ViewportSetActive(rid, active: true);
		RenderingServer.ViewportSetParentViewport(rid, parent.GetWindow().GetViewportRid());
		return rid;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(7)
		{
			new MethodInfo(MethodName._EnterTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._ExitTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnChangeVisibility, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Input, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "event", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(MethodName.UpdateViewport, new PropertyInfo(Variant.Type.Vector2I, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.AddLayerSubViewport, new PropertyInfo(Variant.Type.Rid, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "parent", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node"), exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName._EnterTree && args.Count == 0)
		{
			_EnterTree();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._Ready && args.Count == 0)
		{
			_Ready();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._ExitTree && args.Count == 0)
		{
			_ExitTree();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnChangeVisibility && args.Count == 0)
		{
			OnChangeVisibility();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._Input && args.Count == 1)
		{
			_Input(VariantUtils.ConvertTo<InputEvent>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UpdateViewport && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<Vector2I>(UpdateViewport());
			return true;
		}
		if (method == MethodName.AddLayerSubViewport && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<Rid>(AddLayerSubViewport(VariantUtils.ConvertTo<Node>(in args[0])));
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool InvokeGodotClassStaticMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.AddLayerSubViewport && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<Rid>(AddLayerSubViewport(VariantUtils.ConvertTo<Node>(in args[0])));
			return true;
		}
		ret = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName._EnterTree)
		{
			return true;
		}
		if (method == MethodName._Ready)
		{
			return true;
		}
		if (method == MethodName._ExitTree)
		{
			return true;
		}
		if (method == MethodName.OnChangeVisibility)
		{
			return true;
		}
		if (method == MethodName._Input)
		{
			return true;
		}
		if (method == MethodName.UpdateViewport)
		{
			return true;
		}
		if (method == MethodName.AddLayerSubViewport)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName._subViewportRid)
		{
			_subViewportRid = VariantUtils.ConvertTo<Rid>(in value);
			return true;
		}
		if (name == PropertyName._subViewportSize)
		{
			_subViewportSize = VariantUtils.ConvertTo<Vector2I>(in value);
			return true;
		}
		if (name == PropertyName._canvasItem)
		{
			_canvasItem = VariantUtils.ConvertTo<Rid>(in value);
			return true;
		}
		if (name == PropertyName._finalTransform)
		{
			_finalTransform = VariantUtils.ConvertTo<Transform2D>(in value);
			return true;
		}
		if (name == PropertyName._visible)
		{
			_visible = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._parentViewport)
		{
			_parentViewport = VariantUtils.ConvertTo<Viewport>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName._subViewportRid)
		{
			value = VariantUtils.CreateFrom(in _subViewportRid);
			return true;
		}
		if (name == PropertyName._subViewportSize)
		{
			value = VariantUtils.CreateFrom(in _subViewportSize);
			return true;
		}
		if (name == PropertyName._canvasItem)
		{
			value = VariantUtils.CreateFrom(in _canvasItem);
			return true;
		}
		if (name == PropertyName._finalTransform)
		{
			value = VariantUtils.CreateFrom(in _finalTransform);
			return true;
		}
		if (name == PropertyName._visible)
		{
			value = VariantUtils.CreateFrom(in _visible);
			return true;
		}
		if (name == PropertyName._parentViewport)
		{
			value = VariantUtils.CreateFrom(in _parentViewport);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Rid, PropertyName._subViewportRid, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2I, PropertyName._subViewportSize, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Rid, PropertyName._canvasItem, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Transform2D, PropertyName._finalTransform, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName._visible, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._parentViewport, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName._subViewportRid, Variant.From(in _subViewportRid));
		info.AddProperty(PropertyName._subViewportSize, Variant.From(in _subViewportSize));
		info.AddProperty(PropertyName._canvasItem, Variant.From(in _canvasItem));
		info.AddProperty(PropertyName._finalTransform, Variant.From(in _finalTransform));
		info.AddProperty(PropertyName._visible, Variant.From(in _visible));
		info.AddProperty(PropertyName._parentViewport, Variant.From(in _parentViewport));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName._subViewportRid, out var value))
		{
			_subViewportRid = value.As<Rid>();
		}
		if (info.TryGetProperty(PropertyName._subViewportSize, out var value2))
		{
			_subViewportSize = value2.As<Vector2I>();
		}
		if (info.TryGetProperty(PropertyName._canvasItem, out var value3))
		{
			_canvasItem = value3.As<Rid>();
		}
		if (info.TryGetProperty(PropertyName._finalTransform, out var value4))
		{
			_finalTransform = value4.As<Transform2D>();
		}
		if (info.TryGetProperty(PropertyName._visible, out var value5))
		{
			_visible = value5.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._parentViewport, out var value6))
		{
			_parentViewport = value6.As<Viewport>();
		}
	}
}
