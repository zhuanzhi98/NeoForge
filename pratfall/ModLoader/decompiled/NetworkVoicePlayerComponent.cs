#define DEBUG
using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/NetworkVoicePlayerComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class NetworkVoicePlayerComponent : Node3D, IComponent, INetworkVoicePlayer
{
	public new class MethodName : Node3D.MethodName
	{
		public new static readonly StringName _Ready = "_Ready";

		public static readonly StringName SetupNetwork = "SetupNetwork";

		public new static readonly StringName _Notification = "_Notification";

		public new static readonly StringName _Process = "_Process";

		public new static readonly StringName _PhysicsProcess = "_PhysicsProcess";

		public static readonly StringName ProcessAudioQueue = "ProcessAudioQueue";

		public static readonly StringName GetOwnerIndex = "GetOwnerIndex";

		public static readonly StringName SetEnabled = "SetEnabled";

		public static readonly StringName IsEnabled = "IsEnabled";

		public static readonly StringName SetNormalizedVoiceGain = "SetNormalizedVoiceGain";

		public static readonly StringName SetMegaphoneActive = "SetMegaphoneActive";

		public static readonly StringName GetVoiceGain = "GetVoiceGain";

		public static readonly StringName SetAudioPosition = "SetAudioPosition";

		public static readonly StringName SetVoiceEffect = "SetVoiceEffect";

		public static readonly StringName ResetVoiceEffect = "ResetVoiceEffect";

		public static readonly StringName GetVoiceEffectPitchValue = "GetVoiceEffectPitchValue";

		public static readonly StringName SetAudioBus = "SetAudioBus";

		public static readonly StringName ResetAudioBus = "ResetAudioBus";

		public static readonly StringName GetCurrentAudioBus = "GetCurrentAudioBus";

		public static readonly StringName CanApplyVoiceEffect = "CanApplyVoiceEffect";
	}

	public new class PropertyName : Node3D.PropertyName
	{
		public static readonly StringName HasVoiceData = "HasVoiceData";

		public static readonly StringName NormalizedVoiceLevel = "NormalizedVoiceLevel";

		public static readonly StringName NetworkComponent = "NetworkComponent";

		public static readonly StringName AudioPlayer = "AudioPlayer";

		public static readonly StringName AudioListener = "AudioListener";

		public static readonly StringName AudioPlayerParent = "AudioPlayerParent";

		public static readonly StringName InitialVoiceGain = "InitialVoiceGain";

		public static readonly StringName DefaultAudioBusName = "DefaultAudioBusName";

		public static readonly StringName AttackTimeMs = "AttackTimeMs";

		public static readonly StringName ReleaseTimeMs = "ReleaseTimeMs";

		public static readonly StringName NoiseFloorDb = "NoiseFloorDb";

		public static readonly StringName ExtraGainDb = "ExtraGainDb";

		public static readonly StringName MegaphoneMaxDistance = "MegaphoneMaxDistance";

		public static readonly StringName MegaphoneUnitSize = "MegaphoneUnitSize";

		public static readonly StringName MegaphoneVolumeDb = "MegaphoneVolumeDb";

		public static readonly StringName MegaphoneMaxDb = "MegaphoneMaxDb";

		public static readonly StringName AudioBusMegaphone = "AudioBusMegaphone";

		public static readonly StringName VoiceLevelReductionPerSecond = "VoiceLevelReductionPerSecond";

		public static readonly StringName Spatial3DEnabled = "Spatial3DEnabled";

		public static readonly StringName _isEnabled = "_isEnabled";

		public static readonly StringName _passedTime = "_passedTime";

		public static readonly StringName _playback = "_playback";

		public static readonly StringName _voiceGain = "_voiceGain";

		public static readonly StringName _envelope = "_envelope";

		public static readonly StringName _attackLerp = "_attackLerp";

		public static readonly StringName _releaseLerp = "_releaseLerp";

		public static readonly StringName _initialAudioMaxDistance = "_initialAudioMaxDistance";

		public static readonly StringName _initialAudioUnitSize = "_initialAudioUnitSize";

		public static readonly StringName _initialAudioVolumeDb = "_initialAudioVolumeDb";

		public static readonly StringName _initialAudioMaxDb = "_initialAudioMaxDb";

		public static readonly StringName _lastOutputSample = "_lastOutputSample";
	}

	public new class SignalName : Node3D.SignalName
	{
	}

	private const float VoiceGainMax = 8f;

	private const int TargetSamples = 2048;

	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public NetworkComponent NetworkComponent;

	[Export(PropertyHint.None, "")]
	public AudioStreamPlayer3D AudioPlayer;

	[Export(PropertyHint.None, "")]
	public AudioListener3D AudioListener;

	[Export(PropertyHint.None, "")]
	public Node3D AudioPlayerParent;

	[ExportGroup("Voice Settings", "")]
	public float InitialVoiceGain = 1.5f;

	[Export(PropertyHint.None, "")]
	public StringName DefaultAudioBusName = new StringName("Voice");

	[ExportGroup("Voice Level", "")]
	[Export(PropertyHint.None, "")]
	public float AttackTimeMs = 10f;

	[Export(PropertyHint.None, "")]
	public float ReleaseTimeMs = 120f;

	[Export(PropertyHint.Range, "-80,0,0.1")]
	public float NoiseFloorDb = -45f;

	[Export(PropertyHint.Range, "0,24,0.1")]
	public float ExtraGainDb = 6f;

	[Export(PropertyHint.None, "")]
	public float MegaphoneMaxDistance = 100f;

	[Export(PropertyHint.None, "")]
	public float MegaphoneUnitSize = 20f;

	[Export(PropertyHint.None, "")]
	public float MegaphoneVolumeDb = 3f;

	[Export(PropertyHint.None, "")]
	public float MegaphoneMaxDb = 3f;

	[Export(PropertyHint.None, "")]
	public StringName AudioBusMegaphone = new StringName("VoiceMegaphone");

	[Export(PropertyHint.None, "")]
	public float VoiceLevelReductionPerSecond = 2f;

	public bool Spatial3DEnabled = true;

	private NetworkVarByte _busIndex;

	private readonly NetworkVarByte _effectType = new NetworkVarByte(0);

	private readonly NetworkVarBool _megaphoneActive = new NetworkVarBool();

	private bool _isEnabled = true;

	private double _passedTime;

	private AudioStreamGeneratorPlayback _playback;

	private readonly Queue<Vector2> _audioQueue = new Queue<Vector2>(512);

	private static Vector2[] _audioBuffer = new Vector2[4096];

	private float _voiceGain;

	private float _envelope;

	private float _attackLerp;

	private float _releaseLerp;

	private JobHandle _voicePitchJob;

	private JobHandle _voiceModifierJob;

	private float _initialAudioMaxDistance;

	private float _initialAudioUnitSize;

	private float _initialAudioVolumeDb;

	private float _initialAudioMaxDb;

	private readonly RealtimePitchShifter _pitchShifter = new RealtimePitchShifter(96000);

	private Vector2 _lastOutputSample = Vector2.Zero;

	private static readonly float[] TempBuffer = new float[8192];

	private IEntity __internalEntity;

	public bool HasVoiceData => NormalizedVoiceLevel > 1E-06f;

	public float NormalizedVoiceLevel { get; private set; }

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public override void _Ready()
	{
		base._Ready();
		_pitchShifter.Pitch = 1f;
		_voiceGain = InitialVoiceGain;
		_initialAudioMaxDistance = AudioPlayer.MaxDistance;
		_initialAudioUnitSize = AudioPlayer.UnitSize;
		_initialAudioVolumeDb = AudioPlayer.VolumeDb;
		_initialAudioMaxDb = AudioPlayer.MaxDb;
		SetupNetwork();
		uint sampleRate = Network.VoiceManager.GetSampleRate();
		AudioStreamGenerator stream = new AudioStreamGenerator
		{
			MixRate = sampleRate,
			BufferLength = 0.5f
		};
		AudioPlayer.Stream = stream;
		AudioPlayer.Play();
		_playback = (AudioStreamGeneratorPlayback)AudioPlayer.GetStreamPlayback();
		float num = Mathf.Max(AttackTimeMs, 0.1f) / 1000f;
		float num2 = Mathf.Max(ReleaseTimeMs, 0.1f) / 1000f;
		_attackLerp = 1f - Mathf.Exp(-1f / (num * (float)sampleRate));
		_releaseLerp = 1f - Mathf.Exp(-1f / (num2 * (float)sampleRate));
		if (!Entity.NetworkComponent.HasAuthority() && AudioListener.IsValid())
		{
			AudioListener.QueueFree();
		}
	}

	private void SetupNetwork()
	{
		Network.VoiceManager.RegisterVoicePlayer(this);
		StringName bus = AudioPlayer.Bus;
		_busIndex = new NetworkVarByte((byte)AudioServer.GetBusIndex(bus));
		NetworkComponent.RegisterVar(_busIndex);
		_busIndex.OnRemoteValueChanged += delegate
		{
			SetAudioBus(_busIndex.Value, force: true);
		};
		NetworkComponent.RegisterVar(_effectType);
		_effectType.OnRemoteValueChanged += delegate
		{
			SetVoiceEffect((VoiceEffectType)_effectType.Value, force: true);
		};
		NetworkComponent.RegisterVar(_megaphoneActive);
		_megaphoneActive.OnValueChanged += delegate(bool b)
		{
			AudioPlayer.MaxDistance = (b ? MegaphoneMaxDistance : _initialAudioMaxDistance);
			AudioPlayer.UnitSize = (b ? MegaphoneUnitSize : _initialAudioUnitSize);
			AudioPlayer.VolumeDb = (b ? MegaphoneVolumeDb : _initialAudioVolumeDb);
			AudioPlayer.MaxDb = (b ? MegaphoneMaxDb : _initialAudioMaxDb);
			Network.VoiceManager.EnableLocalVoicePlayerComponentUpdate = b;
			if (b)
			{
				SetAudioBus(AudioBusMegaphone);
			}
			else
			{
				ResetAudioBus();
			}
		};
	}

	public override void _Notification(int what)
	{
		if ((long)what == 1)
		{
			Network.VoiceManager.UnregisterVoicePlayer(this);
			Job.Cancel(ref _voiceModifierJob);
			Job.Cancel(ref _voicePitchJob);
		}
	}

	public override void _Process(double delta)
	{
		if (!Spatial3DEnabled && AudioPlayerParent.IsValid())
		{
			AudioPlayerParent.GlobalPosition = Vector3.Zero;
		}
		if (Entity.NetworkComponent.HasAuthority() && AudioListener.IsValid())
		{
			if (Spatial3DEnabled && AudioListener.IsCurrent())
			{
				AudioListener.ClearCurrent();
			}
			if (!Spatial3DEnabled && !AudioListener.IsCurrent())
			{
				AudioListener.MakeCurrent();
			}
		}
		NormalizedVoiceLevel -= VoiceLevelReductionPerSecond * (float)delta;
		if (NormalizedVoiceLevel < 0f)
		{
			NormalizedVoiceLevel = 0f;
		}
	}

	public override void _PhysicsProcess(double delta)
	{
		ProcessAudioQueue();
	}

	private void ProcessAudioQueue()
	{
		if (!_isEnabled)
		{
			_audioQueue.Clear();
			return;
		}
		int framesAvailable = _playback.GetFramesAvailable();
		if (framesAvailable <= 0)
		{
			return;
		}
		if (framesAvailable > _audioBuffer.Length)
		{
			_audioBuffer = new Vector2[framesAvailable];
		}
		int num = 0;
		for (int i = 0; i < framesAvailable; i++)
		{
			if (_audioQueue.Count <= 0)
			{
				break;
			}
			Vector2 vector = _audioQueue.Dequeue();
			num++;
			_audioBuffer[i] = vector;
			_lastOutputSample = vector;
		}
		if (num > 0)
		{
			_playback.PushBuffer(new ReadOnlySpan<Vector2>(_audioBuffer, 0, num));
		}
	}

	public byte GetOwnerIndex()
	{
		return NetworkComponent.OwnerIndex;
	}

	public void SetEnabled(bool enabled)
	{
		_isEnabled = enabled;
	}

	public bool IsEnabled()
	{
		return _isEnabled;
	}

	public void SetNormalizedVoiceGain(float voiceGain)
	{
		_voiceGain = Mathf.Pow(voiceGain, 2.5f) * InitialVoiceGain;
		_voiceGain = Mathf.Min(_voiceGain, 8f);
	}

	public void SetMegaphoneActive(bool active)
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			_megaphoneActive.Value = active;
		}
	}

	public float GetVoiceGain()
	{
		return _voiceGain;
	}

	public void SetAudioPosition(Vector3 pos, bool local, Basis basis)
	{
		if (!pos.IsFinite() || !basis.IsFinite())
		{
			Log.Error($"Invalid audio position for player\n {pos} {local} {basis}", null, "C:\\Dev\\pratfall\\Project\\scripts\\gameplay\\components\\NetworkVoicePlayerComponent.cs", 288);
		}
		else if (Spatial3DEnabled && AudioPlayerParent.IsValid())
		{
			if (local)
			{
				AudioPlayerParent.Position = pos;
				AudioPlayerParent.Basis = basis;
			}
			else
			{
				AudioPlayerParent.GlobalPosition = pos;
				AudioPlayerParent.GlobalBasis = basis;
			}
		}
	}

	public void SetVoiceEffect(VoiceEffectType effectType, bool force = false, float duration = -1f)
	{
		if (!(NetworkComponent.HasAuthority() || force) || !AudioPlayer.IsValid())
		{
			return;
		}
		if (duration > 0f)
		{
			Job.Cancel(ref _voicePitchJob);
			_voicePitchJob = WaitJob.Create(delegate
			{
				if (this.IsValid())
				{
					ResetVoiceEffect();
				}
			}, duration);
		}
		if (CanApplyVoiceEffect())
		{
			_pitchShifter.Pitch = GetVoiceEffectPitchValue(effectType);
		}
		_effectType.Value = (byte)effectType;
	}

	public void ResetVoiceEffect()
	{
		Job.Cancel(ref _voicePitchJob);
		SetVoiceEffect(VoiceEffectType.Normal);
	}

	private static float GetVoiceEffectPitchValue(VoiceEffectType effectType)
	{
		return effectType switch
		{
			VoiceEffectType.High => 1.2f, 
			VoiceEffectType.Low => 0.8f, 
			_ => 1f, 
		};
	}

	public void SetAudioBus(StringName busName, bool force = false, float duration = -1f)
	{
		if (!(NetworkComponent.HasAuthority() || force) || !AudioPlayer.IsValid())
		{
			return;
		}
		if (duration > 0f)
		{
			Job.Cancel(ref _voiceModifierJob);
			_voiceModifierJob = WaitJob.Create(delegate
			{
				if (this.IsValid())
				{
					ResetAudioBus();
				}
			}, duration);
		}
		if (CanApplyVoiceEffect())
		{
			AudioPlayer.SetBus(busName);
		}
		int busIndex = AudioServer.GetBusIndex(busName);
		_busIndex.Value = (byte)busIndex;
	}

	public void SetAudioBus(int busIndex, bool force = false)
	{
		if ((NetworkComponent.HasAuthority() || force) && AudioPlayer.IsValid())
		{
			string busName = AudioServer.GetBusName(busIndex);
			if (CanApplyVoiceEffect())
			{
				AudioPlayer.SetBus(new StringName(busName));
			}
			_busIndex.Value = (byte)busIndex;
		}
	}

	public void ResetAudioBus()
	{
		Job.Cancel(ref _voiceModifierJob);
		SetAudioBus(DefaultAudioBusName);
	}

	public string GetCurrentAudioBus()
	{
		return AudioPlayer.GetBus();
	}

	private bool CanApplyVoiceEffect()
	{
		if (!SettingsManager.Current.Audio.EnableVoiceModifier)
		{
			return !Network.LobbyManager.IsSupportingMultiplayer();
		}
		return true;
	}

	public void ProcessData(ReadOnlySpan<byte> data, bool outputToSpeaker)
	{
		try
		{
			NormalizedVoiceLevel = 0f;
			if (!_isEnabled || data.Length <= 0)
			{
				return;
			}
			_pitchShifter.Gain = _voiceGain;
			int num = _pitchShifter.Process(data, data.Length, TempBuffer);
			for (int i = 0; i < num; i++)
			{
				try
				{
					float num2 = TempBuffer[i];
					if (outputToSpeaker)
					{
						_audioQueue.Enqueue(new Vector2
						{
							X = num2,
							Y = num2
						});
					}
					float num3 = Mathf.Abs(num2);
					if (num3 > _envelope)
					{
						_envelope = Mathf.Lerp(_envelope, num3, _attackLerp);
					}
					else
					{
						_envelope = Mathf.Lerp(_envelope, num3, _releaseLerp);
					}
				}
				catch
				{
				}
			}
			float value = (Mathf.LinearToDb(Mathf.Max(_envelope * Mathf.DbToLinear(ExtraGainDb), 1E-06f)) - NoiseFloorDb) / (0f - NoiseFloorDb);
			NormalizedVoiceLevel = Mathf.Clamp(value, 0f, 1f);
		}
		catch
		{
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(21)
		{
			new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SetupNetwork, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Notification, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "what", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName._Process, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName._PhysicsProcess, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.ProcessAudioQueue, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetOwnerIndex, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SetEnabled, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "enabled", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.IsEnabled, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SetNormalizedVoiceGain, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "voiceGain", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SetMegaphoneActive, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "active", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.GetVoiceGain, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SetAudioPosition, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "local", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Basis, "basis", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SetVoiceEffect, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "effectType", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "force", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "duration", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.ResetVoiceEffect, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetVoiceEffectPitchValue, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "effectType", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SetAudioBus, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.StringName, "busName", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "force", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "duration", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SetAudioBus, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "busIndex", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "force", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.ResetAudioBus, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetCurrentAudioBus, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.CanApplyVoiceEffect, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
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
		if (method == MethodName.SetupNetwork && args.Count == 0)
		{
			SetupNetwork();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._Notification && args.Count == 1)
		{
			_Notification(VariantUtils.ConvertTo<int>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._Process && args.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._PhysicsProcess && args.Count == 1)
		{
			_PhysicsProcess(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ProcessAudioQueue && args.Count == 0)
		{
			ProcessAudioQueue();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GetOwnerIndex && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<byte>(GetOwnerIndex());
			return true;
		}
		if (method == MethodName.SetEnabled && args.Count == 1)
		{
			SetEnabled(VariantUtils.ConvertTo<bool>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.IsEnabled && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<bool>(IsEnabled());
			return true;
		}
		if (method == MethodName.SetNormalizedVoiceGain && args.Count == 1)
		{
			SetNormalizedVoiceGain(VariantUtils.ConvertTo<float>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetMegaphoneActive && args.Count == 1)
		{
			SetMegaphoneActive(VariantUtils.ConvertTo<bool>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GetVoiceGain && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<float>(GetVoiceGain());
			return true;
		}
		if (method == MethodName.SetAudioPosition && args.Count == 3)
		{
			SetAudioPosition(VariantUtils.ConvertTo<Vector3>(in args[0]), VariantUtils.ConvertTo<bool>(in args[1]), VariantUtils.ConvertTo<Basis>(in args[2]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetVoiceEffect && args.Count == 3)
		{
			SetVoiceEffect(VariantUtils.ConvertTo<VoiceEffectType>(in args[0]), VariantUtils.ConvertTo<bool>(in args[1]), VariantUtils.ConvertTo<float>(in args[2]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ResetVoiceEffect && args.Count == 0)
		{
			ResetVoiceEffect();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GetVoiceEffectPitchValue && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<float>(GetVoiceEffectPitchValue(VariantUtils.ConvertTo<VoiceEffectType>(in args[0])));
			return true;
		}
		if (method == MethodName.SetAudioBus && args.Count == 3)
		{
			SetAudioBus(VariantUtils.ConvertTo<StringName>(in args[0]), VariantUtils.ConvertTo<bool>(in args[1]), VariantUtils.ConvertTo<float>(in args[2]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetAudioBus && args.Count == 2)
		{
			SetAudioBus(VariantUtils.ConvertTo<int>(in args[0]), VariantUtils.ConvertTo<bool>(in args[1]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ResetAudioBus && args.Count == 0)
		{
			ResetAudioBus();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GetCurrentAudioBus && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<string>(GetCurrentAudioBus());
			return true;
		}
		if (method == MethodName.CanApplyVoiceEffect && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<bool>(CanApplyVoiceEffect());
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool InvokeGodotClassStaticMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.GetVoiceEffectPitchValue && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<float>(GetVoiceEffectPitchValue(VariantUtils.ConvertTo<VoiceEffectType>(in args[0])));
			return true;
		}
		ret = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName._Ready)
		{
			return true;
		}
		if (method == MethodName.SetupNetwork)
		{
			return true;
		}
		if (method == MethodName._Notification)
		{
			return true;
		}
		if (method == MethodName._Process)
		{
			return true;
		}
		if (method == MethodName._PhysicsProcess)
		{
			return true;
		}
		if (method == MethodName.ProcessAudioQueue)
		{
			return true;
		}
		if (method == MethodName.GetOwnerIndex)
		{
			return true;
		}
		if (method == MethodName.SetEnabled)
		{
			return true;
		}
		if (method == MethodName.IsEnabled)
		{
			return true;
		}
		if (method == MethodName.SetNormalizedVoiceGain)
		{
			return true;
		}
		if (method == MethodName.SetMegaphoneActive)
		{
			return true;
		}
		if (method == MethodName.GetVoiceGain)
		{
			return true;
		}
		if (method == MethodName.SetAudioPosition)
		{
			return true;
		}
		if (method == MethodName.SetVoiceEffect)
		{
			return true;
		}
		if (method == MethodName.ResetVoiceEffect)
		{
			return true;
		}
		if (method == MethodName.GetVoiceEffectPitchValue)
		{
			return true;
		}
		if (method == MethodName.SetAudioBus)
		{
			return true;
		}
		if (method == MethodName.ResetAudioBus)
		{
			return true;
		}
		if (method == MethodName.GetCurrentAudioBus)
		{
			return true;
		}
		if (method == MethodName.CanApplyVoiceEffect)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.NormalizedVoiceLevel)
		{
			NormalizedVoiceLevel = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.NetworkComponent)
		{
			NetworkComponent = VariantUtils.ConvertTo<NetworkComponent>(in value);
			return true;
		}
		if (name == PropertyName.AudioPlayer)
		{
			AudioPlayer = VariantUtils.ConvertTo<AudioStreamPlayer3D>(in value);
			return true;
		}
		if (name == PropertyName.AudioListener)
		{
			AudioListener = VariantUtils.ConvertTo<AudioListener3D>(in value);
			return true;
		}
		if (name == PropertyName.AudioPlayerParent)
		{
			AudioPlayerParent = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.InitialVoiceGain)
		{
			InitialVoiceGain = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.DefaultAudioBusName)
		{
			DefaultAudioBusName = VariantUtils.ConvertTo<StringName>(in value);
			return true;
		}
		if (name == PropertyName.AttackTimeMs)
		{
			AttackTimeMs = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.ReleaseTimeMs)
		{
			ReleaseTimeMs = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.NoiseFloorDb)
		{
			NoiseFloorDb = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.ExtraGainDb)
		{
			ExtraGainDb = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.MegaphoneMaxDistance)
		{
			MegaphoneMaxDistance = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.MegaphoneUnitSize)
		{
			MegaphoneUnitSize = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.MegaphoneVolumeDb)
		{
			MegaphoneVolumeDb = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.MegaphoneMaxDb)
		{
			MegaphoneMaxDb = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.AudioBusMegaphone)
		{
			AudioBusMegaphone = VariantUtils.ConvertTo<StringName>(in value);
			return true;
		}
		if (name == PropertyName.VoiceLevelReductionPerSecond)
		{
			VoiceLevelReductionPerSecond = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.Spatial3DEnabled)
		{
			Spatial3DEnabled = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._isEnabled)
		{
			_isEnabled = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._passedTime)
		{
			_passedTime = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == PropertyName._playback)
		{
			_playback = VariantUtils.ConvertTo<AudioStreamGeneratorPlayback>(in value);
			return true;
		}
		if (name == PropertyName._voiceGain)
		{
			_voiceGain = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._envelope)
		{
			_envelope = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._attackLerp)
		{
			_attackLerp = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._releaseLerp)
		{
			_releaseLerp = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._initialAudioMaxDistance)
		{
			_initialAudioMaxDistance = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._initialAudioUnitSize)
		{
			_initialAudioUnitSize = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._initialAudioVolumeDb)
		{
			_initialAudioVolumeDb = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._initialAudioMaxDb)
		{
			_initialAudioMaxDb = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._lastOutputSample)
		{
			_lastOutputSample = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.HasVoiceData)
		{
			value = VariantUtils.CreateFrom<bool>(HasVoiceData);
			return true;
		}
		if (name == PropertyName.NormalizedVoiceLevel)
		{
			value = VariantUtils.CreateFrom<float>(NormalizedVoiceLevel);
			return true;
		}
		if (name == PropertyName.NetworkComponent)
		{
			value = VariantUtils.CreateFrom(in NetworkComponent);
			return true;
		}
		if (name == PropertyName.AudioPlayer)
		{
			value = VariantUtils.CreateFrom(in AudioPlayer);
			return true;
		}
		if (name == PropertyName.AudioListener)
		{
			value = VariantUtils.CreateFrom(in AudioListener);
			return true;
		}
		if (name == PropertyName.AudioPlayerParent)
		{
			value = VariantUtils.CreateFrom(in AudioPlayerParent);
			return true;
		}
		if (name == PropertyName.InitialVoiceGain)
		{
			value = VariantUtils.CreateFrom(in InitialVoiceGain);
			return true;
		}
		if (name == PropertyName.DefaultAudioBusName)
		{
			value = VariantUtils.CreateFrom(in DefaultAudioBusName);
			return true;
		}
		if (name == PropertyName.AttackTimeMs)
		{
			value = VariantUtils.CreateFrom(in AttackTimeMs);
			return true;
		}
		if (name == PropertyName.ReleaseTimeMs)
		{
			value = VariantUtils.CreateFrom(in ReleaseTimeMs);
			return true;
		}
		if (name == PropertyName.NoiseFloorDb)
		{
			value = VariantUtils.CreateFrom(in NoiseFloorDb);
			return true;
		}
		if (name == PropertyName.ExtraGainDb)
		{
			value = VariantUtils.CreateFrom(in ExtraGainDb);
			return true;
		}
		if (name == PropertyName.MegaphoneMaxDistance)
		{
			value = VariantUtils.CreateFrom(in MegaphoneMaxDistance);
			return true;
		}
		if (name == PropertyName.MegaphoneUnitSize)
		{
			value = VariantUtils.CreateFrom(in MegaphoneUnitSize);
			return true;
		}
		if (name == PropertyName.MegaphoneVolumeDb)
		{
			value = VariantUtils.CreateFrom(in MegaphoneVolumeDb);
			return true;
		}
		if (name == PropertyName.MegaphoneMaxDb)
		{
			value = VariantUtils.CreateFrom(in MegaphoneMaxDb);
			return true;
		}
		if (name == PropertyName.AudioBusMegaphone)
		{
			value = VariantUtils.CreateFrom(in AudioBusMegaphone);
			return true;
		}
		if (name == PropertyName.VoiceLevelReductionPerSecond)
		{
			value = VariantUtils.CreateFrom(in VoiceLevelReductionPerSecond);
			return true;
		}
		if (name == PropertyName.Spatial3DEnabled)
		{
			value = VariantUtils.CreateFrom(in Spatial3DEnabled);
			return true;
		}
		if (name == PropertyName._isEnabled)
		{
			value = VariantUtils.CreateFrom(in _isEnabled);
			return true;
		}
		if (name == PropertyName._passedTime)
		{
			value = VariantUtils.CreateFrom(in _passedTime);
			return true;
		}
		if (name == PropertyName._playback)
		{
			value = VariantUtils.CreateFrom(in _playback);
			return true;
		}
		if (name == PropertyName._voiceGain)
		{
			value = VariantUtils.CreateFrom(in _voiceGain);
			return true;
		}
		if (name == PropertyName._envelope)
		{
			value = VariantUtils.CreateFrom(in _envelope);
			return true;
		}
		if (name == PropertyName._attackLerp)
		{
			value = VariantUtils.CreateFrom(in _attackLerp);
			return true;
		}
		if (name == PropertyName._releaseLerp)
		{
			value = VariantUtils.CreateFrom(in _releaseLerp);
			return true;
		}
		if (name == PropertyName._initialAudioMaxDistance)
		{
			value = VariantUtils.CreateFrom(in _initialAudioMaxDistance);
			return true;
		}
		if (name == PropertyName._initialAudioUnitSize)
		{
			value = VariantUtils.CreateFrom(in _initialAudioUnitSize);
			return true;
		}
		if (name == PropertyName._initialAudioVolumeDb)
		{
			value = VariantUtils.CreateFrom(in _initialAudioVolumeDb);
			return true;
		}
		if (name == PropertyName._initialAudioMaxDb)
		{
			value = VariantUtils.CreateFrom(in _initialAudioMaxDb);
			return true;
		}
		if (name == PropertyName._lastOutputSample)
		{
			value = VariantUtils.CreateFrom(in _lastOutputSample);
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
			new PropertyInfo(Variant.Type.Object, PropertyName.NetworkComponent, PropertyHint.NodeType, "NetworkComponent", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.AudioPlayer, PropertyHint.NodeType, "AudioStreamPlayer3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.AudioListener, PropertyHint.NodeType, "AudioListener3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.AudioPlayerParent, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Nil, "Voice Settings", PropertyHint.None, "", PropertyUsageFlags.Group, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.InitialVoiceGain, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.StringName, PropertyName.DefaultAudioBusName, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Nil, "Voice Level", PropertyHint.None, "", PropertyUsageFlags.Group, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.AttackTimeMs, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.ReleaseTimeMs, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.NoiseFloorDb, PropertyHint.Range, "-80,0,0.1", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.ExtraGainDb, PropertyHint.Range, "0,24,0.1", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.MegaphoneMaxDistance, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.MegaphoneUnitSize, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.MegaphoneVolumeDb, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.MegaphoneMaxDb, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.StringName, PropertyName.AudioBusMegaphone, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.VoiceLevelReductionPerSecond, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.Spatial3DEnabled, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName.HasVoiceData, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName.NormalizedVoiceLevel, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName._isEnabled, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._passedTime, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._playback, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._voiceGain, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._envelope, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._attackLerp, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._releaseLerp, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._initialAudioMaxDistance, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._initialAudioUnitSize, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._initialAudioVolumeDb, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._initialAudioMaxDb, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, PropertyName._lastOutputSample, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.NormalizedVoiceLevel, Variant.From<float>(NormalizedVoiceLevel));
		info.AddProperty(PropertyName.NetworkComponent, Variant.From(in NetworkComponent));
		info.AddProperty(PropertyName.AudioPlayer, Variant.From(in AudioPlayer));
		info.AddProperty(PropertyName.AudioListener, Variant.From(in AudioListener));
		info.AddProperty(PropertyName.AudioPlayerParent, Variant.From(in AudioPlayerParent));
		info.AddProperty(PropertyName.InitialVoiceGain, Variant.From(in InitialVoiceGain));
		info.AddProperty(PropertyName.DefaultAudioBusName, Variant.From(in DefaultAudioBusName));
		info.AddProperty(PropertyName.AttackTimeMs, Variant.From(in AttackTimeMs));
		info.AddProperty(PropertyName.ReleaseTimeMs, Variant.From(in ReleaseTimeMs));
		info.AddProperty(PropertyName.NoiseFloorDb, Variant.From(in NoiseFloorDb));
		info.AddProperty(PropertyName.ExtraGainDb, Variant.From(in ExtraGainDb));
		info.AddProperty(PropertyName.MegaphoneMaxDistance, Variant.From(in MegaphoneMaxDistance));
		info.AddProperty(PropertyName.MegaphoneUnitSize, Variant.From(in MegaphoneUnitSize));
		info.AddProperty(PropertyName.MegaphoneVolumeDb, Variant.From(in MegaphoneVolumeDb));
		info.AddProperty(PropertyName.MegaphoneMaxDb, Variant.From(in MegaphoneMaxDb));
		info.AddProperty(PropertyName.AudioBusMegaphone, Variant.From(in AudioBusMegaphone));
		info.AddProperty(PropertyName.VoiceLevelReductionPerSecond, Variant.From(in VoiceLevelReductionPerSecond));
		info.AddProperty(PropertyName.Spatial3DEnabled, Variant.From(in Spatial3DEnabled));
		info.AddProperty(PropertyName._isEnabled, Variant.From(in _isEnabled));
		info.AddProperty(PropertyName._passedTime, Variant.From(in _passedTime));
		info.AddProperty(PropertyName._playback, Variant.From(in _playback));
		info.AddProperty(PropertyName._voiceGain, Variant.From(in _voiceGain));
		info.AddProperty(PropertyName._envelope, Variant.From(in _envelope));
		info.AddProperty(PropertyName._attackLerp, Variant.From(in _attackLerp));
		info.AddProperty(PropertyName._releaseLerp, Variant.From(in _releaseLerp));
		info.AddProperty(PropertyName._initialAudioMaxDistance, Variant.From(in _initialAudioMaxDistance));
		info.AddProperty(PropertyName._initialAudioUnitSize, Variant.From(in _initialAudioUnitSize));
		info.AddProperty(PropertyName._initialAudioVolumeDb, Variant.From(in _initialAudioVolumeDb));
		info.AddProperty(PropertyName._initialAudioMaxDb, Variant.From(in _initialAudioMaxDb));
		info.AddProperty(PropertyName._lastOutputSample, Variant.From(in _lastOutputSample));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.NormalizedVoiceLevel, out var value))
		{
			NormalizedVoiceLevel = value.As<float>();
		}
		if (info.TryGetProperty(PropertyName.NetworkComponent, out var value2))
		{
			NetworkComponent = value2.As<NetworkComponent>();
		}
		if (info.TryGetProperty(PropertyName.AudioPlayer, out var value3))
		{
			AudioPlayer = value3.As<AudioStreamPlayer3D>();
		}
		if (info.TryGetProperty(PropertyName.AudioListener, out var value4))
		{
			AudioListener = value4.As<AudioListener3D>();
		}
		if (info.TryGetProperty(PropertyName.AudioPlayerParent, out var value5))
		{
			AudioPlayerParent = value5.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.InitialVoiceGain, out var value6))
		{
			InitialVoiceGain = value6.As<float>();
		}
		if (info.TryGetProperty(PropertyName.DefaultAudioBusName, out var value7))
		{
			DefaultAudioBusName = value7.As<StringName>();
		}
		if (info.TryGetProperty(PropertyName.AttackTimeMs, out var value8))
		{
			AttackTimeMs = value8.As<float>();
		}
		if (info.TryGetProperty(PropertyName.ReleaseTimeMs, out var value9))
		{
			ReleaseTimeMs = value9.As<float>();
		}
		if (info.TryGetProperty(PropertyName.NoiseFloorDb, out var value10))
		{
			NoiseFloorDb = value10.As<float>();
		}
		if (info.TryGetProperty(PropertyName.ExtraGainDb, out var value11))
		{
			ExtraGainDb = value11.As<float>();
		}
		if (info.TryGetProperty(PropertyName.MegaphoneMaxDistance, out var value12))
		{
			MegaphoneMaxDistance = value12.As<float>();
		}
		if (info.TryGetProperty(PropertyName.MegaphoneUnitSize, out var value13))
		{
			MegaphoneUnitSize = value13.As<float>();
		}
		if (info.TryGetProperty(PropertyName.MegaphoneVolumeDb, out var value14))
		{
			MegaphoneVolumeDb = value14.As<float>();
		}
		if (info.TryGetProperty(PropertyName.MegaphoneMaxDb, out var value15))
		{
			MegaphoneMaxDb = value15.As<float>();
		}
		if (info.TryGetProperty(PropertyName.AudioBusMegaphone, out var value16))
		{
			AudioBusMegaphone = value16.As<StringName>();
		}
		if (info.TryGetProperty(PropertyName.VoiceLevelReductionPerSecond, out var value17))
		{
			VoiceLevelReductionPerSecond = value17.As<float>();
		}
		if (info.TryGetProperty(PropertyName.Spatial3DEnabled, out var value18))
		{
			Spatial3DEnabled = value18.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._isEnabled, out var value19))
		{
			_isEnabled = value19.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._passedTime, out var value20))
		{
			_passedTime = value20.As<double>();
		}
		if (info.TryGetProperty(PropertyName._playback, out var value21))
		{
			_playback = value21.As<AudioStreamGeneratorPlayback>();
		}
		if (info.TryGetProperty(PropertyName._voiceGain, out var value22))
		{
			_voiceGain = value22.As<float>();
		}
		if (info.TryGetProperty(PropertyName._envelope, out var value23))
		{
			_envelope = value23.As<float>();
		}
		if (info.TryGetProperty(PropertyName._attackLerp, out var value24))
		{
			_attackLerp = value24.As<float>();
		}
		if (info.TryGetProperty(PropertyName._releaseLerp, out var value25))
		{
			_releaseLerp = value25.As<float>();
		}
		if (info.TryGetProperty(PropertyName._initialAudioMaxDistance, out var value26))
		{
			_initialAudioMaxDistance = value26.As<float>();
		}
		if (info.TryGetProperty(PropertyName._initialAudioUnitSize, out var value27))
		{
			_initialAudioUnitSize = value27.As<float>();
		}
		if (info.TryGetProperty(PropertyName._initialAudioVolumeDb, out var value28))
		{
			_initialAudioVolumeDb = value28.As<float>();
		}
		if (info.TryGetProperty(PropertyName._initialAudioMaxDb, out var value29))
		{
			_initialAudioMaxDb = value29.As<float>();
		}
		if (info.TryGetProperty(PropertyName._lastOutputSample, out var value30))
		{
			_lastOutputSample = value30.As<Vector2>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.NetworkVoicePlayerComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}
}
