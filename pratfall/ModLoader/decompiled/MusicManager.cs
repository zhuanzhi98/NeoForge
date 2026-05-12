using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.Collections;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/manager/MusicManager.cs")]
public class MusicManager : Node
{
	public new class MethodName : Node.MethodName
	{
		public new static readonly StringName _EnterTree = "_EnterTree";

		public static readonly StringName FadeToMusic = "FadeToMusic";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName FadeDuration = "FadeDuration";

		public static readonly StringName MusicPlayerArray = "MusicPlayerArray";

		public static readonly StringName _musicPlayer = "_musicPlayer";

		public static readonly StringName _targetVolumes = "_targetVolumes";

		public static readonly StringName _lastMusicType = "_lastMusicType";
	}

	public new class SignalName : Node.SignalName
	{
	}

	public static MusicManager Instance;

	[Export(PropertyHint.None, "")]
	public float FadeDuration = 2f;

	[Export(PropertyHint.None, "")]
	public AudioStreamPlayer[] MusicPlayerArray;

	private Godot.Collections.Dictionary<MusicType, AudioStreamPlayer> _musicPlayer = new Godot.Collections.Dictionary<MusicType, AudioStreamPlayer>();

	private JobHandle _fadeJob;

	private Godot.Collections.Dictionary<MusicType, float> _targetVolumes = new Godot.Collections.Dictionary<MusicType, float>();

	private MusicType _lastMusicType;

	public override void _EnterTree()
	{
		base._EnterTree();
		Instance = this;
		for (int i = 0; i < MusicPlayerArray.Length; i++)
		{
			if (MusicPlayerArray[i].IsValid())
			{
				_musicPlayer.Add((MusicType)i, MusicPlayerArray[i]);
				_targetVolumes.Add((MusicType)i, MusicPlayerArray[i].GetVolumeDb());
			}
		}
	}

	public void FadeToMusic(MusicType type)
	{
		if (type == _lastMusicType)
		{
			return;
		}
		_lastMusicType = type;
		Job.Cancel(ref _fadeJob);
		Godot.Collections.Dictionary<MusicType, float> volumes = new Godot.Collections.Dictionary<MusicType, float>();
		foreach (KeyValuePair<MusicType, AudioStreamPlayer> item in _musicPlayer)
		{
			volumes.Add(item.Key, item.Value.GetVolumeDb());
		}
		if (!_musicPlayer[type].IsPlaying())
		{
			_musicPlayer[type].VolumeDb = -80f;
			_musicPlayer[type].Play();
		}
		_fadeJob = LerpJob.Create(delegate(LerpJob j, float p)
		{
			foreach (KeyValuePair<MusicType, AudioStreamPlayer> item2 in _musicPlayer)
			{
				if (item2.Key == type)
				{
					item2.Value.VolumeDb = Mathf.Lerp(volumes[type], _targetVolumes[type], p);
				}
				else
				{
					item2.Value.VolumeDb = Mathf.Lerp(volumes[item2.Key], -80f, p);
				}
			}
		}, delegate
		{
			foreach (KeyValuePair<MusicType, AudioStreamPlayer> item3 in _musicPlayer)
			{
				if (item3.Key != type)
				{
					item3.Value.Stop();
				}
			}
		}, FadeDuration);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(2)
		{
			new MethodInfo(MethodName._EnterTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.FadeToMusic, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "type", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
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
		if (method == MethodName.FadeToMusic && args.Count == 1)
		{
			FadeToMusic(VariantUtils.ConvertTo<MusicType>(in args[0]));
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
		if (method == MethodName.FadeToMusic)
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
			FadeDuration = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.MusicPlayerArray)
		{
			MusicPlayerArray = VariantUtils.ConvertToSystemArrayOfGodotObject<AudioStreamPlayer>(in value);
			return true;
		}
		if (name == PropertyName._musicPlayer)
		{
			_musicPlayer = VariantUtils.ConvertToDictionary<MusicType, AudioStreamPlayer>(in value);
			return true;
		}
		if (name == PropertyName._targetVolumes)
		{
			_targetVolumes = VariantUtils.ConvertToDictionary<MusicType, float>(in value);
			return true;
		}
		if (name == PropertyName._lastMusicType)
		{
			_lastMusicType = VariantUtils.ConvertTo<MusicType>(in value);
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
		if (name == PropertyName.MusicPlayerArray)
		{
			GodotObject[] musicPlayerArray = MusicPlayerArray;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(musicPlayerArray);
			return true;
		}
		if (name == PropertyName._musicPlayer)
		{
			value = VariantUtils.CreateFromDictionary(_musicPlayer);
			return true;
		}
		if (name == PropertyName._targetVolumes)
		{
			value = VariantUtils.CreateFromDictionary(_targetVolumes);
			return true;
		}
		if (name == PropertyName._lastMusicType)
		{
			value = VariantUtils.CreateFrom(in _lastMusicType);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, PropertyName.FadeDuration, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Array, PropertyName.MusicPlayerArray, PropertyHint.TypeString, "24/34:AudioStreamPlayer", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Dictionary, PropertyName._musicPlayer, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Dictionary, PropertyName._targetVolumes, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName._lastMusicType, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.FadeDuration, Variant.From(in FadeDuration));
		StringName musicPlayerArray = PropertyName.MusicPlayerArray;
		GodotObject[] musicPlayerArray2 = MusicPlayerArray;
		info.AddProperty(musicPlayerArray, Variant.CreateFrom(musicPlayerArray2));
		info.AddProperty(PropertyName._musicPlayer, Variant.CreateFrom(_musicPlayer));
		info.AddProperty(PropertyName._targetVolumes, Variant.CreateFrom(_targetVolumes));
		info.AddProperty(PropertyName._lastMusicType, Variant.From(in _lastMusicType));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.FadeDuration, out var value))
		{
			FadeDuration = value.As<float>();
		}
		if (info.TryGetProperty(PropertyName.MusicPlayerArray, out var value2))
		{
			MusicPlayerArray = value2.AsGodotObjectArray<AudioStreamPlayer>();
		}
		if (info.TryGetProperty(PropertyName._musicPlayer, out var value3))
		{
			_musicPlayer = value3.AsGodotDictionary<MusicType, AudioStreamPlayer>();
		}
		if (info.TryGetProperty(PropertyName._targetVolumes, out var value4))
		{
			_targetVolumes = value4.AsGodotDictionary<MusicType, float>();
		}
		if (info.TryGetProperty(PropertyName._lastMusicType, out var value5))
		{
			_lastMusicType = value5.As<MusicType>();
		}
	}
}
