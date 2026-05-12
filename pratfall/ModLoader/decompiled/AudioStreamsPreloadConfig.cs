using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[Tool]
[GlobalClass]
[ScriptPath("res://addons/tdd_shared_code/resources/AudioStreamsPreloadConfig.cs")]
public class AudioStreamsPreloadConfig : Resource, IPreBuildCallback
{
	public new class MethodName : Resource.MethodName
	{
	}

	public new class PropertyName : Resource.PropertyName
	{
		public static readonly StringName AudioStreams = "AudioStreams";
	}

	public new class SignalName : Resource.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public AudioStream[] AudioStreams;

	public void PreloadAllAudioClips(AudioStreamPlayer audioPlayer, Action onComplete = null)
	{
		if (AudioStreams == null || AudioStreams.Length == 0 || !audioPlayer.IsValid())
		{
			onComplete?.Invoke();
			return;
		}
		AudioStream[] audioStreams = AudioStreams;
		foreach (AudioStream audioStream in audioStreams)
		{
			if (audioStream.IsValid())
			{
				FrameBudgetTaskRunner.AssetLoader.Add(delegate
				{
					audioPlayer.Stream = audioStream;
					audioPlayer.Play();
					audioPlayer.Stop();
					audioPlayer.Stream = null;
				});
			}
		}
		FrameBudgetTaskRunner.AssetLoader.Add(delegate
		{
			onComplete?.Invoke();
		});
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.AudioStreams)
		{
			AudioStreams = VariantUtils.ConvertToSystemArrayOfGodotObject<AudioStream>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.AudioStreams)
		{
			GodotObject[] audioStreams = AudioStreams;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(audioStreams);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Array, PropertyName.AudioStreams, PropertyHint.TypeString, "24/17:AudioStream", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		StringName audioStreams = PropertyName.AudioStreams;
		GodotObject[] audioStreams2 = AudioStreams;
		info.AddProperty(audioStreams, Variant.CreateFrom(audioStreams2));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.AudioStreams, out var value))
		{
			AudioStreams = value.AsGodotObjectArray<AudioStream>();
		}
	}
}
