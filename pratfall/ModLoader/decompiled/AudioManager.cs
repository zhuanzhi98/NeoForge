#define DEBUG
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[ScriptPath("res://scripts/audio/AudioManager.cs")]
public class AudioManager : Node
{
	public new class MethodName : Node.MethodName
	{
		public new static readonly StringName _Ready = "_Ready";

		public static readonly StringName GenerateAudioPlayers = "GenerateAudioPlayers";

		public static readonly StringName PlaySound = "PlaySound";

		public static readonly StringName GetAvailableAudioPlayer3D = "GetAvailableAudioPlayer3D";

		public static readonly StringName CreateAudioPlayer3D = "CreateAudioPlayer3D";

		public static readonly StringName GetAvailableAudioPlayer = "GetAvailableAudioPlayer";

		public static readonly StringName CreateAudioPlayer = "CreateAudioPlayer";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName AudioPlayer3D = "AudioPlayer3D";

		public static readonly StringName AudioPlayer = "AudioPlayer";

		public static readonly StringName AudioPlayerCount = "AudioPlayerCount";

		public static readonly StringName _showDebug = "_showDebug";

		public static readonly StringName _effectsAudioIndex = "_effectsAudioIndex";
	}

	public new class SignalName : Node.SignalName
	{
	}

	public static AudioManager Instance;

	[Export(PropertyHint.None, "")]
	public PackedScene AudioPlayer3D;

	[Export(PropertyHint.None, "")]
	public PackedScene AudioPlayer;

	[Export(PropertyHint.None, "")]
	public int AudioPlayerCount = 12;

	private readonly AudioManagerPlayOptions _defaultOptions = new AudioManagerPlayOptions();

	private List<AudioStreamPlayer3D> _audioPlayers3D;

	private List<AudioStreamPlayer> _audioPlayers;

	private bool _showDebug;

	private int _effectsAudioIndex = -1;

	public override void _Ready()
	{
		base._Ready();
		Instance = this;
		GenerateAudioPlayers();
	}

	private void GenerateAudioPlayers()
	{
		_audioPlayers3D = new List<AudioStreamPlayer3D>(AudioPlayerCount);
		_audioPlayers = new List<AudioStreamPlayer>(AudioPlayerCount);
		for (int i = 0; i < AudioPlayerCount; i++)
		{
			CreateAudioPlayer3D();
			CreateAudioPlayer();
		}
	}

	public AudioStreamPlayer3D PlaySound(AudioStream sound, Vector3 position)
	{
		return PlaySound(sound, position, _defaultOptions);
	}

	public AudioStreamPlayer3D PlaySound(AudioStream sound, Vector3 position, AudioManagerPlayOptions options)
	{
		AudioStreamPlayer3D availableAudioPlayer3D = GetAvailableAudioPlayer3D();
		if (!position.IsFinite())
		{
			Log.Error($"Invalid position for sound:\n{position}", null, "C:\\Dev\\pratfall\\Project\\scripts\\audio\\AudioManager.cs", 59);
			return null;
		}
		if (availableAudioPlayer3D.IsValid())
		{
			availableAudioPlayer3D.Stream = sound;
			availableAudioPlayer3D.GlobalPosition = position;
			availableAudioPlayer3D.UnitSize = options.UnitSize;
			availableAudioPlayer3D.VolumeDb = options.Volume;
			availableAudioPlayer3D.Bus = options.BusName;
			availableAudioPlayer3D.MaxDb = options.MaxDB;
			availableAudioPlayer3D.PitchScale = options.Pitch;
			availableAudioPlayer3D.PanningStrength = options.PanningStrength;
			availableAudioPlayer3D.Play();
		}
		return availableAudioPlayer3D;
	}

	public AudioStreamPlayer PlaySound1D(AudioStream sound, AudioManagerPlayOptions options)
	{
		AudioStreamPlayer availableAudioPlayer = GetAvailableAudioPlayer();
		if (availableAudioPlayer.IsValid())
		{
			availableAudioPlayer.Stream = sound;
			availableAudioPlayer.VolumeDb = options.Volume;
			availableAudioPlayer.Bus = options.BusName;
			availableAudioPlayer.PitchScale = options.Pitch;
			availableAudioPlayer.Play();
		}
		return availableAudioPlayer;
	}

	private AudioStreamPlayer3D GetAvailableAudioPlayer3D(bool createIfRequired = true)
	{
		foreach (AudioStreamPlayer3D item in _audioPlayers3D)
		{
			if (!item.IsPlaying())
			{
				return item;
			}
		}
		if (createIfRequired)
		{
			return CreateAudioPlayer3D();
		}
		return null;
	}

	private AudioStreamPlayer3D CreateAudioPlayer3D()
	{
		AudioStreamPlayer3D audioStreamPlayer3D = AudioPlayer3D.Instantiate<AudioStreamPlayer3D>(PackedScene.GenEditState.Disabled);
		AddChild(audioStreamPlayer3D, forceReadableName: false, InternalMode.Disabled);
		_audioPlayers3D.Add(audioStreamPlayer3D);
		return audioStreamPlayer3D;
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
		AddChild(audioStreamPlayer, forceReadableName: false, InternalMode.Disabled);
		_audioPlayers.Add(audioStreamPlayer);
		return audioStreamPlayer;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(7)
		{
			new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GenerateAudioPlayers, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.PlaySound, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("AudioStreamPlayer3D"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "sound", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("AudioStream"), exported: false),
				new PropertyInfo(Variant.Type.Vector3, "position", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.GetAvailableAudioPlayer3D, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("AudioStreamPlayer3D"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "createIfRequired", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.CreateAudioPlayer3D, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("AudioStreamPlayer3D"), exported: false), MethodFlags.Normal, null, null),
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
		if (method == MethodName._Ready && args.Count == 0)
		{
			_Ready();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GenerateAudioPlayers && args.Count == 0)
		{
			GenerateAudioPlayers();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.PlaySound && args.Count == 2)
		{
			ret = VariantUtils.CreateFrom<AudioStreamPlayer3D>(PlaySound(VariantUtils.ConvertTo<AudioStream>(in args[0]), VariantUtils.ConvertTo<Vector3>(in args[1])));
			return true;
		}
		if (method == MethodName.GetAvailableAudioPlayer3D && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<AudioStreamPlayer3D>(GetAvailableAudioPlayer3D(VariantUtils.ConvertTo<bool>(in args[0])));
			return true;
		}
		if (method == MethodName.CreateAudioPlayer3D && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<AudioStreamPlayer3D>(CreateAudioPlayer3D());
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
		if (method == MethodName._Ready)
		{
			return true;
		}
		if (method == MethodName.GenerateAudioPlayers)
		{
			return true;
		}
		if (method == MethodName.PlaySound)
		{
			return true;
		}
		if (method == MethodName.GetAvailableAudioPlayer3D)
		{
			return true;
		}
		if (method == MethodName.CreateAudioPlayer3D)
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
		if (name == PropertyName.AudioPlayer3D)
		{
			AudioPlayer3D = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.AudioPlayer)
		{
			AudioPlayer = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.AudioPlayerCount)
		{
			AudioPlayerCount = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName._showDebug)
		{
			_showDebug = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._effectsAudioIndex)
		{
			_effectsAudioIndex = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.AudioPlayer3D)
		{
			value = VariantUtils.CreateFrom(in AudioPlayer3D);
			return true;
		}
		if (name == PropertyName.AudioPlayer)
		{
			value = VariantUtils.CreateFrom(in AudioPlayer);
			return true;
		}
		if (name == PropertyName.AudioPlayerCount)
		{
			value = VariantUtils.CreateFrom(in AudioPlayerCount);
			return true;
		}
		if (name == PropertyName._showDebug)
		{
			value = VariantUtils.CreateFrom(in _showDebug);
			return true;
		}
		if (name == PropertyName._effectsAudioIndex)
		{
			value = VariantUtils.CreateFrom(in _effectsAudioIndex);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.AudioPlayer3D, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.AudioPlayer, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.AudioPlayerCount, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName._showDebug, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName._effectsAudioIndex, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.AudioPlayer3D, Variant.From(in AudioPlayer3D));
		info.AddProperty(PropertyName.AudioPlayer, Variant.From(in AudioPlayer));
		info.AddProperty(PropertyName.AudioPlayerCount, Variant.From(in AudioPlayerCount));
		info.AddProperty(PropertyName._showDebug, Variant.From(in _showDebug));
		info.AddProperty(PropertyName._effectsAudioIndex, Variant.From(in _effectsAudioIndex));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.AudioPlayer3D, out var value))
		{
			AudioPlayer3D = value.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.AudioPlayer, out var value2))
		{
			AudioPlayer = value2.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.AudioPlayerCount, out var value3))
		{
			AudioPlayerCount = value3.As<int>();
		}
		if (info.TryGetProperty(PropertyName._showDebug, out var value4))
		{
			_showDebug = value4.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._effectsAudioIndex, out var value5))
		{
			_effectsAudioIndex = value5.As<int>();
		}
	}
}
