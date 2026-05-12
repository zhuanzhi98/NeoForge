using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[ScriptPath("res://scripts/ui/toast/ToastUIController.cs")]
public class ToastUIController : Node
{
	public new class MethodName : Node.MethodName
	{
		public new static readonly StringName _Ready = "_Ready";

		public new static readonly StringName _Process = "_Process";

		public static readonly StringName Show = "Show";

		public static readonly StringName ShowNextMessage = "ShowNextMessage";

		public static readonly StringName TriggerTestToast = "TriggerTestToast";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName RootLayer = "RootLayer";

		public static readonly StringName RootNode = "RootNode";

		public static readonly StringName MessageLabel = "MessageLabel";

		public static readonly StringName ToastSoundPlayer = "ToastSoundPlayer";

		public static readonly StringName MessageDuration = "MessageDuration";

		public static readonly StringName AnimationDuration = "AnimationDuration";

		public static readonly StringName AnimationDelay = "AnimationDelay";

		public static readonly StringName _isShowing = "_isShowing";

		public static readonly StringName _currentDuration = "_currentDuration";

		public static readonly StringName _passedTime = "_passedTime";

		public static readonly StringName _slideDistance = "_slideDistance";

		public static readonly StringName _originalPositionY = "_originalPositionY";

		public static readonly StringName _targetPositionY = "_targetPositionY";
	}

	public new class SignalName : Node.SignalName
	{
	}

	public static ToastUIController Instance;

	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public CanvasLayer RootLayer;

	[Export(PropertyHint.None, "")]
	public Control RootNode;

	[Export(PropertyHint.None, "")]
	public RichTextLabel MessageLabel;

	[Export(PropertyHint.None, "")]
	public AudioStreamPlayer ToastSoundPlayer;

	[ExportGroup("Settings", "")]
	[Export(PropertyHint.None, "")]
	public double MessageDuration = 3.0;

	[ExportGroup("Animation", "")]
	[Export(PropertyHint.None, "")]
	public float AnimationDuration = 1f;

	[Export(PropertyHint.None, "")]
	public float AnimationDelay = 0.5f;

	private readonly Queue<(string, double, bool)> _messages = new Queue<(string, double, bool)>();

	private bool _isShowing;

	private double _currentDuration;

	private double _passedTime;

	private float _slideDistance;

	private float _originalPositionY;

	private float _targetPositionY;

	private JobHandle _animationJob;

	public override void _Ready()
	{
		base._Ready();
		Instance = this;
		_slideDistance = RootNode.Size.Y + RootNode.Position.Y;
		_originalPositionY = RootNode.Position.Y;
		RootLayer.Visible = false;
		SetProcess(enable: false);
	}

	public override void _Process(double delta)
	{
		if (_isShowing)
		{
			_passedTime += delta;
			if (_passedTime >= _currentDuration)
			{
				ShowNextMessage();
			}
		}
	}

	public void Show(string message, double duration = -1.0, bool playSound = true)
	{
		_messages.Enqueue((message, duration, playSound));
		if (!_isShowing)
		{
			ShowNextMessage();
		}
	}

	private void ShowNextMessage()
	{
		if (_isShowing)
		{
			TriggerAnimation(_originalPositionY, _originalPositionY - _slideDistance, delegate
			{
				_isShowing = false;
				RootLayer.Visible = false;
				ShowNextMessage();
			});
			SetProcess(enable: false);
		}
		else if (_messages.Count != 0)
		{
			_isShowing = true;
			_passedTime = 0.0;
			(string, double, bool) tuple = _messages.Dequeue();
			MessageLabel.Text = tuple.Item1;
			RootLayer.Visible = true;
			_currentDuration = tuple.Item2;
			if (_currentDuration <= 0.0)
			{
				_currentDuration = MessageDuration;
			}
			if (tuple.Item3)
			{
				ToastSoundPlayer.Play();
			}
			TriggerAnimation(_originalPositionY - _slideDistance, _originalPositionY, delegate
			{
				SetProcess(enable: true);
			});
		}
	}

	private void TriggerAnimation(float startPositionY, float targetPositionY, Action onComplete = null)
	{
		RootNode.Position = new Vector2(RootNode.Position.X, startPositionY);
		_targetPositionY = targetPositionY;
		Job.Cancel(ref _animationJob);
		double passedTime = 0.0;
		_animationJob = Job.Create(delegate(JobHandle job, double delta)
		{
			passedTime += delta;
			double weight = Mathf.Clamp(passedTime / (double)AnimationDuration, 0.0, 1.0);
			float y = (float)Mathf.Lerp(startPositionY, _targetPositionY, weight);
			RootNode.Position = new Vector2(RootNode.Position.X, y);
			if (passedTime >= (double)(AnimationDuration + AnimationDelay))
			{
				Job.Complete(ref job);
				onComplete?.Invoke();
			}
		});
	}

	[DebugAction("Toast")]
	private void TriggerTestToast()
	{
		Show("Test Toast", 5.0);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(5)
		{
			new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Process, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.Show, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "message", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "duration", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "playSound", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.ShowNextMessage, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.TriggerTestToast, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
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
		if (method == MethodName.Show && args.Count == 3)
		{
			Show(VariantUtils.ConvertTo<string>(in args[0]), VariantUtils.ConvertTo<double>(in args[1]), VariantUtils.ConvertTo<bool>(in args[2]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ShowNextMessage && args.Count == 0)
		{
			ShowNextMessage();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.TriggerTestToast && args.Count == 0)
		{
			TriggerTestToast();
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
		if (method == MethodName.Show)
		{
			return true;
		}
		if (method == MethodName.ShowNextMessage)
		{
			return true;
		}
		if (method == MethodName.TriggerTestToast)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.RootLayer)
		{
			RootLayer = VariantUtils.ConvertTo<CanvasLayer>(in value);
			return true;
		}
		if (name == PropertyName.RootNode)
		{
			RootNode = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.MessageLabel)
		{
			MessageLabel = VariantUtils.ConvertTo<RichTextLabel>(in value);
			return true;
		}
		if (name == PropertyName.ToastSoundPlayer)
		{
			ToastSoundPlayer = VariantUtils.ConvertTo<AudioStreamPlayer>(in value);
			return true;
		}
		if (name == PropertyName.MessageDuration)
		{
			MessageDuration = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == PropertyName.AnimationDuration)
		{
			AnimationDuration = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.AnimationDelay)
		{
			AnimationDelay = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._isShowing)
		{
			_isShowing = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._currentDuration)
		{
			_currentDuration = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == PropertyName._passedTime)
		{
			_passedTime = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == PropertyName._slideDistance)
		{
			_slideDistance = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._originalPositionY)
		{
			_originalPositionY = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._targetPositionY)
		{
			_targetPositionY = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.RootLayer)
		{
			value = VariantUtils.CreateFrom(in RootLayer);
			return true;
		}
		if (name == PropertyName.RootNode)
		{
			value = VariantUtils.CreateFrom(in RootNode);
			return true;
		}
		if (name == PropertyName.MessageLabel)
		{
			value = VariantUtils.CreateFrom(in MessageLabel);
			return true;
		}
		if (name == PropertyName.ToastSoundPlayer)
		{
			value = VariantUtils.CreateFrom(in ToastSoundPlayer);
			return true;
		}
		if (name == PropertyName.MessageDuration)
		{
			value = VariantUtils.CreateFrom(in MessageDuration);
			return true;
		}
		if (name == PropertyName.AnimationDuration)
		{
			value = VariantUtils.CreateFrom(in AnimationDuration);
			return true;
		}
		if (name == PropertyName.AnimationDelay)
		{
			value = VariantUtils.CreateFrom(in AnimationDelay);
			return true;
		}
		if (name == PropertyName._isShowing)
		{
			value = VariantUtils.CreateFrom(in _isShowing);
			return true;
		}
		if (name == PropertyName._currentDuration)
		{
			value = VariantUtils.CreateFrom(in _currentDuration);
			return true;
		}
		if (name == PropertyName._passedTime)
		{
			value = VariantUtils.CreateFrom(in _passedTime);
			return true;
		}
		if (name == PropertyName._slideDistance)
		{
			value = VariantUtils.CreateFrom(in _slideDistance);
			return true;
		}
		if (name == PropertyName._originalPositionY)
		{
			value = VariantUtils.CreateFrom(in _originalPositionY);
			return true;
		}
		if (name == PropertyName._targetPositionY)
		{
			value = VariantUtils.CreateFrom(in _targetPositionY);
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
			new PropertyInfo(Variant.Type.Object, PropertyName.RootLayer, PropertyHint.NodeType, "CanvasLayer", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.RootNode, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.MessageLabel, PropertyHint.NodeType, "RichTextLabel", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ToastSoundPlayer, PropertyHint.NodeType, "AudioStreamPlayer", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Nil, "Settings", PropertyHint.None, "", PropertyUsageFlags.Group, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.MessageDuration, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Nil, "Animation", PropertyHint.None, "", PropertyUsageFlags.Group, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.AnimationDuration, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.AnimationDelay, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName._isShowing, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._currentDuration, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._passedTime, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._slideDistance, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._originalPositionY, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._targetPositionY, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.RootLayer, Variant.From(in RootLayer));
		info.AddProperty(PropertyName.RootNode, Variant.From(in RootNode));
		info.AddProperty(PropertyName.MessageLabel, Variant.From(in MessageLabel));
		info.AddProperty(PropertyName.ToastSoundPlayer, Variant.From(in ToastSoundPlayer));
		info.AddProperty(PropertyName.MessageDuration, Variant.From(in MessageDuration));
		info.AddProperty(PropertyName.AnimationDuration, Variant.From(in AnimationDuration));
		info.AddProperty(PropertyName.AnimationDelay, Variant.From(in AnimationDelay));
		info.AddProperty(PropertyName._isShowing, Variant.From(in _isShowing));
		info.AddProperty(PropertyName._currentDuration, Variant.From(in _currentDuration));
		info.AddProperty(PropertyName._passedTime, Variant.From(in _passedTime));
		info.AddProperty(PropertyName._slideDistance, Variant.From(in _slideDistance));
		info.AddProperty(PropertyName._originalPositionY, Variant.From(in _originalPositionY));
		info.AddProperty(PropertyName._targetPositionY, Variant.From(in _targetPositionY));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.RootLayer, out var value))
		{
			RootLayer = value.As<CanvasLayer>();
		}
		if (info.TryGetProperty(PropertyName.RootNode, out var value2))
		{
			RootNode = value2.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.MessageLabel, out var value3))
		{
			MessageLabel = value3.As<RichTextLabel>();
		}
		if (info.TryGetProperty(PropertyName.ToastSoundPlayer, out var value4))
		{
			ToastSoundPlayer = value4.As<AudioStreamPlayer>();
		}
		if (info.TryGetProperty(PropertyName.MessageDuration, out var value5))
		{
			MessageDuration = value5.As<double>();
		}
		if (info.TryGetProperty(PropertyName.AnimationDuration, out var value6))
		{
			AnimationDuration = value6.As<float>();
		}
		if (info.TryGetProperty(PropertyName.AnimationDelay, out var value7))
		{
			AnimationDelay = value7.As<float>();
		}
		if (info.TryGetProperty(PropertyName._isShowing, out var value8))
		{
			_isShowing = value8.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._currentDuration, out var value9))
		{
			_currentDuration = value9.As<double>();
		}
		if (info.TryGetProperty(PropertyName._passedTime, out var value10))
		{
			_passedTime = value10.As<double>();
		}
		if (info.TryGetProperty(PropertyName._slideDistance, out var value11))
		{
			_slideDistance = value11.As<float>();
		}
		if (info.TryGetProperty(PropertyName._originalPositionY, out var value12))
		{
			_originalPositionY = value12.As<float>();
		}
		if (info.TryGetProperty(PropertyName._targetPositionY, out var value13))
		{
			_targetPositionY = value13.As<float>();
		}
	}
}
