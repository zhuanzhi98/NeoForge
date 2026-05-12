using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[ScriptPath("res://scripts/ui/base/UIViewControllerManager.cs")]
public class UIViewControllerManager : Node
{
	public new class MethodName : Node.MethodName
	{
		public new static readonly StringName _EnterTree = "_EnterTree";

		public new static readonly StringName _ExitTree = "_ExitTree";

		public static readonly StringName OnNodeAdded = "OnNodeAdded";

		public static readonly StringName OnGuiFocusChanged = "OnGuiFocusChanged";

		public new static readonly StringName _Process = "_Process";

		public static readonly StringName ShowViewController = "ShowViewController";

		public static readonly StringName HideViewController = "HideViewController";

		public static readonly StringName ClearStack = "ClearStack";

		public static readonly StringName GetTopViewController = "GetTopViewController";

		public static readonly StringName SetViewControllerVisible = "SetViewControllerVisible";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName FadeDuration = "FadeDuration";
	}

	public new class SignalName : Node.SignalName
	{
	}

	public static UIViewControllerManager Instance;

	[ExportGroup("Settings", "")]
	[Export(PropertyHint.None, "")]
	public double FadeDuration = 0.2;

	private readonly TaskQueue _tasks = new TaskQueue(TaskQueueUpdateMode.Call);

	private readonly Stack<UIViewControllerBase> _viewControllerStack = new Stack<UIViewControllerBase>(8);

	public override void _EnterTree()
	{
		base._EnterTree();
		Instance = this;
		base.ProcessMode = ProcessModeEnum.Always;
		GetTree().NodeAdded += OnNodeAdded;
		GetViewport().GuiFocusChanged += OnGuiFocusChanged;
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		GetTree().NodeAdded -= OnNodeAdded;
		GetViewport().GuiFocusChanged -= OnGuiFocusChanged;
	}

	private void OnNodeAdded(Node node)
	{
		if (node.GetType() != typeof(Button))
		{
			return;
		}
		Button button = node as Button;
		if (button == null)
		{
			return;
		}
		if (button.FocusMode == Control.FocusModeEnum.All)
		{
			Action onMouseEntered = delegate
			{
				button.GrabFocus();
			};
			button.MouseEntered += onMouseEntered;
			button.TreeExiting += delegate
			{
				button.MouseEntered -= onMouseEntered;
			};
		}
	}

	private void OnGuiFocusChanged(Control node)
	{
		UIViewControllerBase topViewController = GetTopViewController();
		if (topViewController.IsValid() && topViewController.IsVisible())
		{
			if (InputManager.IsInputSourceGamepad(InputManager.LastInputSource))
			{
				UISoundManager.Instance.Play(UISoundType.Hover);
			}
			topViewController.LastFocusedControl = node;
			topViewController.OnGuiFocusChanged(node);
		}
	}

	public override void _Process(double delta)
	{
		base._Process(delta);
		UIViewControllerBase topViewController = GetTopViewController();
		if (topViewController.IsValid() && topViewController.IsVisible())
		{
			topViewController.OnUIUpdate(delta);
		}
		if (_tasks.Count > 0)
		{
			_tasks.UpdateQueue(delta);
		}
	}

	public void ShowViewController(UIViewControllerBase viewController, UIViewControllerAnimationType animationType)
	{
		UIViewControllerBase topViewController = GetTopViewController();
		if (!viewController.ShowAsOverlay() && topViewController.IsValid())
		{
			SetViewControllerVisible(topViewController, visible: false, animationType);
		}
		viewController.ParentViewController = topViewController;
		SetViewControllerVisible(viewController, visible: true, animationType);
		_viewControllerStack.Push(viewController);
	}

	public void HideViewController(UIViewControllerBase viewController, UIViewControllerAnimationType animationType)
	{
		viewController.ParentViewController = null;
		SetViewControllerVisible(viewController, visible: false, animationType);
		if (_viewControllerStack.Count > 0)
		{
			_viewControllerStack.Pop();
		}
		UIViewControllerBase topViewController = GetTopViewController();
		if (topViewController.IsValid())
		{
			if (!viewController.ShowAsOverlay())
			{
				SetViewControllerVisible(topViewController, visible: true, animationType);
			}
			else
			{
				topViewController.ResetFocus();
			}
		}
	}

	public void ClearStack()
	{
		_viewControllerStack.Clear();
	}

	public UIViewControllerBase GetTopViewController()
	{
		if (_viewControllerStack.Count == 0)
		{
			return null;
		}
		return _viewControllerStack.Peek();
	}

	private void SetViewControllerVisible(UIViewControllerBase viewController, bool visible, UIViewControllerAnimationType animationType)
	{
		if (viewController.RootControl.IsValid() && animationType == UIViewControllerAnimationType.Fade)
		{
			if (visible)
			{
				viewController.RootLayer.Visible = true;
				viewController.RootControl.Modulate = Colors.Transparent;
				viewController.SetProcess(enable: true);
				viewController.ViewDidAppear();
				_tasks.Add(CommonTasks.FadeIn(viewController.RootControl, FadeDuration));
			}
			else
			{
				viewController.RootLayer.Visible = false;
				viewController.RootControl.Modulate = Colors.White;
				viewController.SetProcess(enable: false);
				viewController.ViewDidDisappear();
				_tasks.Add(CommonTasks.FadeOut(viewController.RootControl, FadeDuration));
			}
		}
		else
		{
			viewController.RootLayer.Visible = visible;
			viewController.SetProcess(visible);
			if (visible)
			{
				viewController.ViewDidAppear();
			}
			else
			{
				viewController.ViewDidDisappear();
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(10)
		{
			new MethodInfo(MethodName._EnterTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._ExitTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnNodeAdded, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "node", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node"), exported: false)
			}, null),
			new MethodInfo(MethodName.OnGuiFocusChanged, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "node", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false)
			}, null),
			new MethodInfo(MethodName._Process, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.ShowViewController, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "viewController", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node"), exported: false),
				new PropertyInfo(Variant.Type.Int, "animationType", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.HideViewController, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "viewController", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node"), exported: false),
				new PropertyInfo(Variant.Type.Int, "animationType", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.ClearStack, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetTopViewController, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node"), exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SetViewControllerVisible, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "viewController", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node"), exported: false),
				new PropertyInfo(Variant.Type.Bool, "visible", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "animationType", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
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
		if (method == MethodName._ExitTree && args.Count == 0)
		{
			_ExitTree();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnNodeAdded && args.Count == 1)
		{
			OnNodeAdded(VariantUtils.ConvertTo<Node>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnGuiFocusChanged && args.Count == 1)
		{
			OnGuiFocusChanged(VariantUtils.ConvertTo<Control>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._Process && args.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ShowViewController && args.Count == 2)
		{
			ShowViewController(VariantUtils.ConvertTo<UIViewControllerBase>(in args[0]), VariantUtils.ConvertTo<UIViewControllerAnimationType>(in args[1]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.HideViewController && args.Count == 2)
		{
			HideViewController(VariantUtils.ConvertTo<UIViewControllerBase>(in args[0]), VariantUtils.ConvertTo<UIViewControllerAnimationType>(in args[1]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ClearStack && args.Count == 0)
		{
			ClearStack();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GetTopViewController && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<UIViewControllerBase>(GetTopViewController());
			return true;
		}
		if (method == MethodName.SetViewControllerVisible && args.Count == 3)
		{
			SetViewControllerVisible(VariantUtils.ConvertTo<UIViewControllerBase>(in args[0]), VariantUtils.ConvertTo<bool>(in args[1]), VariantUtils.ConvertTo<UIViewControllerAnimationType>(in args[2]));
			ret = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName._EnterTree)
		{
			return true;
		}
		if (method == MethodName._ExitTree)
		{
			return true;
		}
		if (method == MethodName.OnNodeAdded)
		{
			return true;
		}
		if (method == MethodName.OnGuiFocusChanged)
		{
			return true;
		}
		if (method == MethodName._Process)
		{
			return true;
		}
		if (method == MethodName.ShowViewController)
		{
			return true;
		}
		if (method == MethodName.HideViewController)
		{
			return true;
		}
		if (method == MethodName.ClearStack)
		{
			return true;
		}
		if (method == MethodName.GetTopViewController)
		{
			return true;
		}
		if (method == MethodName.SetViewControllerVisible)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.FadeDuration)
		{
			FadeDuration = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.FadeDuration)
		{
			value = VariantUtils.CreateFrom(in FadeDuration);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Nil, "Settings", PropertyHint.None, "", PropertyUsageFlags.Group, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.FadeDuration, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.FadeDuration, Variant.From(in FadeDuration));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.FadeDuration, out var value))
		{
			FadeDuration = value.As<double>();
		}
	}
}
