using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.Collections;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/scenes/intro/IntroSceneManager.cs")]
public class IntroSceneManager : Node
{
	public new class MethodName : Node.MethodName
	{
		public new static readonly StringName _Ready = "_Ready";

		public new static readonly StringName _Input = "_Input";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName Panels = "Panels";

		public static readonly StringName InitialWaitTime = "InitialWaitTime";

		public static readonly StringName ShowTime = "ShowTime";

		public static readonly StringName TimeBetween = "TimeBetween";

		public static readonly StringName FadeTime = "FadeTime";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public Array<Control> Panels;

	[ExportGroup("Settings", "")]
	[Export(PropertyHint.None, "")]
	public double InitialWaitTime = 1.0;

	[Export(PropertyHint.None, "")]
	public double ShowTime = 3.5;

	[Export(PropertyHint.None, "")]
	public double TimeBetween = 0.5;

	[Export(PropertyHint.None, "")]
	public double FadeTime = 0.5;

	private Action _sceneActivationCallback;

	private readonly TaskQueue _tasks = new TaskQueue();

	public override void _Ready()
	{
		base._Ready();
		SceneLoadSettings settings = new SceneLoadSettings
		{
			ShowLoadingScreen = false,
			LoadAsync = true
		};
		SceneManager.Instance.LoadScene("res://scenes/main_menu.tscn", settings, PreActivationCallback);
		foreach (Control panel in Panels)
		{
			panel.Visible = true;
			panel.Modulate = Colors.Transparent;
		}
		_tasks.Add(CommonTasks.Wait(InitialWaitTime));
		for (int i = 0; i < Panels.Count; i++)
		{
			Control control = Panels[i];
			if (control.IsValid())
			{
				_tasks.Add(CommonTasks.FadeIn(control, FadeTime));
				_tasks.Add(CommonTasks.Wait(ShowTime));
				_tasks.Add(CommonTasks.FadeOut(control, FadeTime));
				_tasks.Add(CommonTasks.Wait(TimeBetween));
			}
		}
		_tasks.Add(LoadNextScene());
	}

	private void PreActivationCallback(Action callback)
	{
		_sceneActivationCallback = callback;
	}

	public override void _Input(InputEvent inputEvent)
	{
		base._Input(inputEvent);
		if (!GameEntry.IsFirstLaunch && (!Preloader.Instance.IsValid() || Preloader.Instance.IsPreloadCompleted) && _tasks.Count > 1 && inputEvent.IsPressed())
		{
			_tasks.Clear();
			_tasks.Add(LoadNextScene());
		}
	}

	private Func<double, bool> LoadNextScene()
	{
		return delegate
		{
			GameController.Instance.CanAcceptNetworkInvites = true;
			if (Network.LobbyManager.Invites.Count == 0)
			{
				LoadingScreenManager.Instance.SetLoadingScreenTextVisible(visible: false);
				LoadingScreenManager.Instance.ShowLoadingScreen(animated: false);
				if (_sceneActivationCallback != null)
				{
					_sceneActivationCallback();
					_sceneActivationCallback = null;
					LoadingScreenManager.Instance.HideLoadingScreen(animated: true);
					return true;
				}
				return false;
			}
			SceneManager.Instance.CancelSceneLoad();
			_sceneActivationCallback = null;
			GameController.Instance.CheckInvites();
			return true;
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(2)
		{
			new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Input, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "inputEvent", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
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
		if (method == MethodName._Input && args.Count == 1)
		{
			_Input(VariantUtils.ConvertTo<InputEvent>(in args[0]));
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
		if (method == MethodName._Input)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.Panels)
		{
			Panels = VariantUtils.ConvertToArray<Control>(in value);
			return true;
		}
		if (name == PropertyName.InitialWaitTime)
		{
			InitialWaitTime = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == PropertyName.ShowTime)
		{
			ShowTime = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == PropertyName.TimeBetween)
		{
			TimeBetween = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == PropertyName.FadeTime)
		{
			FadeTime = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Panels)
		{
			value = VariantUtils.CreateFromArray(Panels);
			return true;
		}
		if (name == PropertyName.InitialWaitTime)
		{
			value = VariantUtils.CreateFrom(in InitialWaitTime);
			return true;
		}
		if (name == PropertyName.ShowTime)
		{
			value = VariantUtils.CreateFrom(in ShowTime);
			return true;
		}
		if (name == PropertyName.TimeBetween)
		{
			value = VariantUtils.CreateFrom(in TimeBetween);
			return true;
		}
		if (name == PropertyName.FadeTime)
		{
			value = VariantUtils.CreateFrom(in FadeTime);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Nil, "Mappings", PropertyHint.None, "", PropertyUsageFlags.Group, exported: true),
			new PropertyInfo(Variant.Type.Array, PropertyName.Panels, PropertyHint.TypeString, "24/34:Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Nil, "Settings", PropertyHint.None, "", PropertyUsageFlags.Group, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.InitialWaitTime, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.ShowTime, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.TimeBetween, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.FadeTime, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Panels, Variant.CreateFrom(Panels));
		info.AddProperty(PropertyName.InitialWaitTime, Variant.From(in InitialWaitTime));
		info.AddProperty(PropertyName.ShowTime, Variant.From(in ShowTime));
		info.AddProperty(PropertyName.TimeBetween, Variant.From(in TimeBetween));
		info.AddProperty(PropertyName.FadeTime, Variant.From(in FadeTime));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Panels, out var value))
		{
			Panels = value.AsGodotArray<Control>();
		}
		if (info.TryGetProperty(PropertyName.InitialWaitTime, out var value2))
		{
			InitialWaitTime = value2.As<double>();
		}
		if (info.TryGetProperty(PropertyName.ShowTime, out var value3))
		{
			ShowTime = value3.As<double>();
		}
		if (info.TryGetProperty(PropertyName.TimeBetween, out var value4))
		{
			TimeBetween = value4.As<double>();
		}
		if (info.TryGetProperty(PropertyName.FadeTime, out var value5))
		{
			FadeTime = value5.As<double>();
		}
	}
}
