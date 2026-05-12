using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Numerics;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using ImGuiGodot.Internal;
using ImGuiNET;

namespace ImGuiGodot;

[ScriptPath("res://addons/imgui-godot/ImGuiGodot/ImGuiController.cs")]
public class ImGuiController : Node
{
	private sealed class ImGuiControllerHelper : Node
	{
		public new class MethodName : Node.MethodName
		{
			public new static readonly StringName _Ready = "_Ready";

			public new static readonly StringName _Process = "_Process";
		}

		public new class PropertyName : Node.PropertyName
		{
		}

		public new class SignalName : Node.SignalName
		{
		}

		public override void _Ready()
		{
			base._Ready();
			base.Name = "ImGuiControllerHelper";
			base.ProcessPriority = int.MinValue;
			base.ProcessMode = ProcessModeEnum.Always;
		}

		public override void _Process(double delta)
		{
			State.Instance.InProcessFrame = true;
			Vector2I vector2I = State.Instance.Layer.UpdateViewport();
			State.Instance.Update(delta, new System.Numerics.Vector2(vector2I.X, vector2I.Y));
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		internal static List<MethodInfo> GetGodotMethodList()
		{
			return new List<MethodInfo>(2)
			{
				new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
				new MethodInfo(MethodName._Process, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
				{
					new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
				}, null)
			};
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
		{
			if (method == MethodName._Ready && args.Count == 0)
			{
				_Ready();
				ret = default(godot_variant);
				return true;
			}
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
			if (method == MethodName._Ready)
			{
				return true;
			}
			if (method == MethodName._Process)
			{
				return true;
			}
			return base.HasGodotClassMethod(in method);
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		protected override void SaveGodotObjectData(GodotSerializationInfo info)
		{
			base.SaveGodotObjectData(info);
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		protected override void RestoreGodotObjectData(GodotSerializationInfo info)
		{
			base.RestoreGodotObjectData(info);
		}
	}

	public new class MethodName : Node.MethodName
	{
		public new static readonly StringName _EnterTree = "_EnterTree";

		public new static readonly StringName _Ready = "_Ready";

		public new static readonly StringName _ExitTree = "_ExitTree";

		public new static readonly StringName _Process = "_Process";

		public new static readonly StringName _Notification = "_Notification";

		public static readonly StringName OnLayerExiting = "OnLayerExiting";

		public static readonly StringName SetMainViewport = "SetMainViewport";

		public static readonly StringName CheckContentScale = "CheckContentScale";

		public static readonly StringName WindowInputCallback = "WindowInputCallback";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName Signaler = "Signaler";

		public static readonly StringName _window = "_window";

		public static readonly StringName _helper = "_helper";

		public static readonly StringName _signalName = "_signalName";
	}

	public new class SignalName : Node.SignalName
	{
	}

	private Window _window;

	private ImGuiControllerHelper _helper;

	private readonly StringName _signalName = "imgui_layout";

	public static ImGuiController Instance { get; private set; }

	public Node Signaler { get; private set; }

	public override void _EnterTree()
	{
		base._EnterTree();
		Instance = this;
		_window = GetWindow();
		CheckContentScale();
		string text = (string)ProjectSettings.GetSetting("addons/imgui/config", "");
		Resource resource = null;
		if (ResourceLoader.Exists(text))
		{
			resource = ResourceLoader.Load(text, "", ResourceLoader.CacheMode.Reuse);
			if (!((float)resource.Get("Scale") > 0f))
			{
				GD.PushError("imgui-godot: config not a valid ImGuiConfig resource: " + text);
				resource = null;
			}
		}
		else if (text.Length > 0)
		{
			GD.PushError("imgui-godot: config does not exist: " + text);
		}
		State.Init(resource ?? ((Resource)(GodotObject)((GDScript)GD.Load("res://addons/imgui-godot/scripts/ImGuiConfig.gd")).New()));
		_helper = new ImGuiControllerHelper();
		AddChild(_helper, forceReadableName: false, InternalMode.Disabled);
		Signaler = GetParent();
		SetMainViewport(_window);
	}

	public override void _Ready()
	{
		base._Ready();
		base.ProcessPriority = int.MaxValue;
		base.ProcessMode = ProcessModeEnum.Always;
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		State.Instance.Dispose();
	}

	public override void _Process(double delta)
	{
		Signaler.EmitSignal(_signalName);
		State.Instance.Render();
		State.Instance.InProcessFrame = false;
	}

	public override void _Notification(int what)
	{
		ImGuiGodot.Internal.Input.ProcessNotification(what);
	}

	public void OnLayerExiting()
	{
		if (State.Instance.Layer.GetViewport() != _window)
		{
			SetMainViewport(_window);
		}
	}

	public void SetMainViewport(Viewport vp)
	{
		ImGuiLayer layer = State.Instance.Layer;
		if (layer != null)
		{
			layer.TreeExiting -= OnLayerExiting;
			layer.QueueFree();
		}
		ImGuiLayer imGuiLayer = new ImGuiLayer();
		imGuiLayer.TreeExiting += OnLayerExiting;
		ImGuiIOPtr iO;
		if (vp is Window window)
		{
			State.Instance.Input = new ImGuiGodot.Internal.Input();
			if (window == _window)
			{
				AddChild(imGuiLayer, forceReadableName: false, InternalMode.Disabled);
			}
			else
			{
				window.AddChild(imGuiLayer, forceReadableName: false, InternalMode.Disabled);
			}
			iO = ImGui.GetIO();
			iO.BackendFlags |= ImGuiBackendFlags.PlatformHasViewports | ImGuiBackendFlags.HasMouseHoveredViewport;
		}
		else
		{
			if (!(vp is SubViewport subViewport))
			{
				throw new ArgumentException("secret third kind of viewport??", "vp");
			}
			State.Instance.Input = new InputLocal();
			subViewport.AddChild(imGuiLayer, forceReadableName: false, InternalMode.Disabled);
			iO = ImGui.GetIO();
			iO.BackendFlags &= ~ImGuiBackendFlags.PlatformHasViewports;
			iO = ImGui.GetIO();
			iO.BackendFlags &= ~ImGuiBackendFlags.HasMouseHoveredViewport;
		}
		State.Instance.Layer = imGuiLayer;
	}

	private void CheckContentScale()
	{
		_ = _window.ContentScaleMode;
		_ = 2;
	}

	public static void WindowInputCallback(InputEvent evt)
	{
		State.Instance.Input.ProcessInput(evt);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(9)
		{
			new MethodInfo(MethodName._EnterTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._ExitTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Process, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName._Notification, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "what", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.OnLayerExiting, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SetMainViewport, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "vp", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Viewport"), exported: false)
			}, null),
			new MethodInfo(MethodName.CheckContentScale, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.WindowInputCallback, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "evt", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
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
		if (method == MethodName._Process && args.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._Notification && args.Count == 1)
		{
			_Notification(VariantUtils.ConvertTo<int>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnLayerExiting && args.Count == 0)
		{
			OnLayerExiting();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetMainViewport && args.Count == 1)
		{
			SetMainViewport(VariantUtils.ConvertTo<Viewport>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.CheckContentScale && args.Count == 0)
		{
			CheckContentScale();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.WindowInputCallback && args.Count == 1)
		{
			WindowInputCallback(VariantUtils.ConvertTo<InputEvent>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool InvokeGodotClassStaticMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.WindowInputCallback && args.Count == 1)
		{
			WindowInputCallback(VariantUtils.ConvertTo<InputEvent>(in args[0]));
			ret = default(godot_variant);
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
		if (method == MethodName._Process)
		{
			return true;
		}
		if (method == MethodName._Notification)
		{
			return true;
		}
		if (method == MethodName.OnLayerExiting)
		{
			return true;
		}
		if (method == MethodName.SetMainViewport)
		{
			return true;
		}
		if (method == MethodName.CheckContentScale)
		{
			return true;
		}
		if (method == MethodName.WindowInputCallback)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.Signaler)
		{
			Signaler = VariantUtils.ConvertTo<Node>(in value);
			return true;
		}
		if (name == PropertyName._window)
		{
			_window = VariantUtils.ConvertTo<Window>(in value);
			return true;
		}
		if (name == PropertyName._helper)
		{
			_helper = VariantUtils.ConvertTo<ImGuiControllerHelper>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Signaler)
		{
			value = VariantUtils.CreateFrom<Node>(Signaler);
			return true;
		}
		if (name == PropertyName._window)
		{
			value = VariantUtils.CreateFrom(in _window);
			return true;
		}
		if (name == PropertyName._helper)
		{
			value = VariantUtils.CreateFrom(in _helper);
			return true;
		}
		if (name == PropertyName._signalName)
		{
			value = VariantUtils.CreateFrom(in _signalName);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName._window, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._helper, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName.Signaler, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.StringName, PropertyName._signalName, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Signaler, Variant.From<Node>(Signaler));
		info.AddProperty(PropertyName._window, Variant.From(in _window));
		info.AddProperty(PropertyName._helper, Variant.From(in _helper));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Signaler, out var value))
		{
			Signaler = value.As<Node>();
		}
		if (info.TryGetProperty(PropertyName._window, out var value2))
		{
			_window = value2.As<Window>();
		}
		if (info.TryGetProperty(PropertyName._helper, out var value3))
		{
			_helper = value3.As<ImGuiControllerHelper>();
		}
	}
}
