using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/ui/sounds/UISoundManager.cs")]
public class UISoundManager : Node
{
	public new class MethodName : Node.MethodName
	{
		public new static readonly StringName _EnterTree = "_EnterTree";

		public new static readonly StringName _Ready = "_Ready";

		public new static readonly StringName _ExitTree = "_ExitTree";

		public static readonly StringName OnNodeAdded = "OnNodeAdded";

		public static readonly StringName Play = "Play";

		public static readonly StringName CancelAllHoverSounds = "CancelAllHoverSounds";

		public static readonly StringName GetSound = "GetSound";

		public static readonly StringName GetAvailableAudioPlayer = "GetAvailableAudioPlayer";

		public static readonly StringName CreateAudioPlayer = "CreateAudioPlayer";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName IsEnabled = "IsEnabled";

		public static readonly StringName AudioPlayer = "AudioPlayer";

		public static readonly StringName SoundMappings = "SoundMappings";

		public static readonly StringName AudioPlayerCount = "AudioPlayerCount";

		public static readonly StringName PitchVariance = "PitchVariance";

		public static readonly StringName VolumeVariance = "VolumeVariance";

		public static readonly StringName _random = "_random";

		public static readonly StringName _lastPlayFrame = "_lastPlayFrame";
	}

	public new class SignalName : Node.SignalName
	{
	}

	public static UISoundManager Instance;

	[Export(PropertyHint.None, "")]
	public PackedScene AudioPlayer;

	[Export(PropertyHint.None, "")]
	public UISoundTypeMapping[] SoundMappings;

	[Export(PropertyHint.None, "")]
	public int AudioPlayerCount = 8;

	[Export(PropertyHint.None, "")]
	public float PitchVariance = 0.05f;

	[Export(PropertyHint.None, "")]
	public float VolumeVariance = 0.05f;

	private readonly RandomNumberGenerator _random = new RandomNumberGenerator();

	private readonly List<AudioStreamPlayer> _audioPlayers = new List<AudioStreamPlayer>(16);

	private int _lastPlayFrame;

	private Action _onPressed;

	private Action _onMouseEntered;

	public bool IsEnabled { get; set; }

	public override void _EnterTree()
	{
		base._EnterTree();
		_onPressed = delegate
		{
			Play(UISoundType.Click);
		};
		_onMouseEntered = delegate
		{
		};
		GetTree().NodeAdded += OnNodeAdded;
	}

	public override void _Ready()
	{
		base._Ready();
		Instance = this;
		base.ProcessMode = ProcessModeEnum.Always;
		for (int i = 0; i < AudioPlayerCount; i++)
		{
			CreateAudioPlayer();
		}
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		GetTree().NodeAdded -= OnNodeAdded;
	}

	private void OnNodeAdded(Node node)
	{
		Type type = node.GetType();
		if (type != typeof(Button) && !type.IsSubclassOf(typeof(Button)))
		{
			return;
		}
		Button button = node as Button;
		if (button != null)
		{
			button.Pressed += _onPressed;
			button.MouseEntered += _onMouseEntered;
			button.TreeExiting += delegate
			{
				button.Pressed -= _onPressed;
				button.MouseEntered -= _onMouseEntered;
			};
		}
	}

	public void Play(UISoundType soundType)
	{
		if (!IsEnabled)
		{
			return;
		}
		int framesDrawn = Engine.GetFramesDrawn();
		if (framesDrawn != _lastPlayFrame)
		{
			_lastPlayFrame = framesDrawn;
			CancelAllHoverSounds();
			UISoundTypeMapping sound = GetSound(soundType);
			AudioStreamPlayer availableAudioPlayer = GetAvailableAudioPlayer();
			if (availableAudioPlayer.IsValid() && sound.IsValid())
			{
				availableAudioPlayer.Stream = sound.AudioStream;
				availableAudioPlayer.PitchScale = 1f + _random.RandfRange(0f - PitchVariance, PitchVariance);
				availableAudioPlayer.VolumeLinear = _random.RandfRange(sound.Volume - VolumeVariance, sound.Volume + VolumeVariance);
				availableAudioPlayer.Play();
			}
		}
	}

	private void CancelAllHoverSounds()
	{
		AudioStream audioStream = GetSound(UISoundType.Hover).AudioStream;
		foreach (AudioStreamPlayer audioPlayer in _audioPlayers)
		{
			if (audioPlayer.IsPlaying() && audioPlayer.Stream == audioStream)
			{
				audioPlayer.Stop();
			}
		}
	}

	private UISoundTypeMapping GetSound(UISoundType soundType)
	{
		UISoundTypeMapping[] soundMappings = SoundMappings;
		foreach (UISoundTypeMapping uISoundTypeMapping in soundMappings)
		{
			if (uISoundTypeMapping.SoundType == soundType)
			{
				return uISoundTypeMapping;
			}
		}
		return null;
	}

	private AudioStreamPlayer GetAvailableAudioPlayer(bool createIfRequired = true)
	{
		foreach (AudioStreamPlayer audioPlayer in _audioPlayers)
		{
			if (!audioPlayer.IsPlaying())
			{
				return audioPlayer;
			}
		}
		if (createIfRequired)
		{
			return CreateAudioPlayer();
		}
		return null;
	}

	private AudioStreamPlayer CreateAudioPlayer()
	{
		AudioStreamPlayer audioStreamPlayer = AudioPlayer.Instantiate<AudioStreamPlayer>(PackedScene.GenEditState.Disabled);
		audioStreamPlayer.Bus = Constants.BusNameUI;
		AddChild(audioStreamPlayer, forceReadableName: false, InternalMode.Disabled);
		_audioPlayers.Add(audioStreamPlayer);
		return audioStreamPlayer;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(9)
		{
			new MethodInfo(MethodName._EnterTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._ExitTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnNodeAdded, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "node", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node"), exported: false)
			}, null),
			new MethodInfo(MethodName.Play, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "soundType", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.CancelAllHoverSounds, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetSound, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "soundType", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.GetAvailableAudioPlayer, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("AudioStreamPlayer"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "createIfRequired", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.CreateAudioPlayer, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("AudioStreamPlayer"), exported: false), MethodFlags.Normal, null, null)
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
		if (method == MethodName.OnNodeAdded && args.Count == 1)
		{
			OnNodeAdded(VariantUtils.ConvertTo<Node>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.Play && args.Count == 1)
		{
			Play(VariantUtils.ConvertTo<UISoundType>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.CancelAllHoverSounds && args.Count == 0)
		{
			CancelAllHoverSounds();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GetSound && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<UISoundTypeMapping>(GetSound(VariantUtils.ConvertTo<UISoundType>(in args[0])));
			return true;
		}
		if (method == MethodName.GetAvailableAudioPlayer && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<AudioStreamPlayer>(GetAvailableAudioPlayer(VariantUtils.ConvertTo<bool>(in args[0])));
			return true;
		}
		if (method == MethodName.CreateAudioPlayer && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<AudioStreamPlayer>(CreateAudioPlayer());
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
		if (method == MethodName._Ready)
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
		if (method == MethodName.Play)
		{
			return true;
		}
		if (method == MethodName.CancelAllHoverSounds)
		{
			return true;
		}
		if (method == MethodName.GetSound)
		{
			return true;
		}
		if (method == MethodName.GetAvailableAudioPlayer)
		{
			return true;
		}
		if (method == MethodName.CreateAudioPlayer)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.IsEnabled)
		{
			IsEnabled = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.AudioPlayer)
		{
			AudioPlayer = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.SoundMappings)
		{
			SoundMappings = VariantUtils.ConvertToSystemArrayOfGodotObject<UISoundTypeMapping>(in value);
			return true;
		}
		if (name == PropertyName.AudioPlayerCount)
		{
			AudioPlayerCount = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.PitchVariance)
		{
			PitchVariance = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.VolumeVariance)
		{
			VolumeVariance = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._lastPlayFrame)
		{
			_lastPlayFrame = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.IsEnabled)
		{
			value = VariantUtils.CreateFrom<bool>(IsEnabled);
			return true;
		}
		if (name == PropertyName.AudioPlayer)
		{
			value = VariantUtils.CreateFrom(in AudioPlayer);
			return true;
		}
		if (name == PropertyName.SoundMappings)
		{
			GodotObject[] soundMappings = SoundMappings;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(soundMappings);
			return true;
		}
		if (name == PropertyName.AudioPlayerCount)
		{
			value = VariantUtils.CreateFrom(in AudioPlayerCount);
			return true;
		}
		if (name == PropertyName.PitchVariance)
		{
			value = VariantUtils.CreateFrom(in PitchVariance);
			return true;
		}
		if (name == PropertyName.VolumeVariance)
		{
			value = VariantUtils.CreateFrom(in VolumeVariance);
			return true;
		}
		if (name == PropertyName._random)
		{
			value = VariantUtils.CreateFrom(in _random);
			return true;
		}
		if (name == PropertyName._lastPlayFrame)
		{
			value = VariantUtils.CreateFrom(in _lastPlayFrame);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.AudioPlayer, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Array, PropertyName.SoundMappings, PropertyHint.TypeString, "24/17:UISoundTypeMapping", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.AudioPlayerCount, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.PitchVariance, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.VolumeVariance, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.IsEnabled, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._random, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName._lastPlayFrame, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.IsEnabled, Variant.From<bool>(IsEnabled));
		info.AddProperty(PropertyName.AudioPlayer, Variant.From(in AudioPlayer));
		StringName soundMappings = PropertyName.SoundMappings;
		GodotObject[] soundMappings2 = SoundMappings;
		info.AddProperty(soundMappings, Variant.CreateFrom(soundMappings2));
		info.AddProperty(PropertyName.AudioPlayerCount, Variant.From(in AudioPlayerCount));
		info.AddProperty(PropertyName.PitchVariance, Variant.From(in PitchVariance));
		info.AddProperty(PropertyName.VolumeVariance, Variant.From(in VolumeVariance));
		info.AddProperty(PropertyName._lastPlayFrame, Variant.From(in _lastPlayFrame));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.IsEnabled, out var value))
		{
			IsEnabled = value.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.AudioPlayer, out var value2))
		{
			AudioPlayer = value2.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.SoundMappings, out var value3))
		{
			SoundMappings = value3.AsGodotObjectArray<UISoundTypeMapping>();
		}
		if (info.TryGetProperty(PropertyName.AudioPlayerCount, out var value4))
		{
			AudioPlayerCount = value4.As<int>();
		}
		if (info.TryGetProperty(PropertyName.PitchVariance, out var value5))
		{
			PitchVariance = value5.As<float>();
		}
		if (info.TryGetProperty(PropertyName.VolumeVariance, out var value6))
		{
			VolumeVariance = value6.As<float>();
		}
		if (info.TryGetProperty(PropertyName._lastPlayFrame, out var value7))
		{
			_lastPlayFrame = value7.As<int>();
		}
	}
}
