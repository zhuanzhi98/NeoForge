using System.Text.Json.Serialization;
using Godot;

public class AudioSettings
{
	private static readonly AudioSettings _defaults = new AudioSettings();

	private int _masterAudioIndex = -1;

	private int _musicAudioIndex = -1;

	private int _environmentAudioIndex = -1;

	private int _voiceAudioIndex = -1;

	private int _effectsAudioIndex = -1;

	private int _uiAudioIndex = -1;

	[JsonIgnore]
	public AudioSettings Defaults => _defaults;

	public float MasterVolumeLinear { get; set; } = 100f;

	public float MusicVolumeLinear { get; set; } = 80f;

	public float EnvironmentVolumeLinear { get; set; } = 80f;

	public float VoiceVolumeLinear { get; set; } = 100f;

	public float EffectsVolumeLinear { get; set; } = 80f;

	public float UiVolumeLinear { get; set; } = 100f;

	public bool EnableVoiceModifier { get; set; } = true;

	public void Apply(bool isInitialApply = false)
	{
		ApplyAudioVolume();
		ApplyVoiceModifier();
	}

	public void ApplyAudioVolume()
	{
		if (_masterAudioIndex == -1)
		{
			_masterAudioIndex = AudioServer.GetBusIndex(Constants.MasterAudioChannelName);
		}
		if (_musicAudioIndex == -1)
		{
			_musicAudioIndex = AudioServer.GetBusIndex(Constants.MusicAudioChannelName);
		}
		if (_environmentAudioIndex == -1)
		{
			_environmentAudioIndex = AudioServer.GetBusIndex(Constants.EnvironmentAudioChannelName);
		}
		if (_voiceAudioIndex == -1)
		{
			_voiceAudioIndex = AudioServer.GetBusIndex(Constants.VoiceAudioChannelName);
		}
		if (_effectsAudioIndex == -1)
		{
			_effectsAudioIndex = AudioServer.GetBusIndex(Constants.EffectsAudioChannelName);
		}
		if (_uiAudioIndex == -1)
		{
			_uiAudioIndex = AudioServer.GetBusIndex(Constants.UiAudioChannelName);
		}
		SetVolume(_masterAudioIndex, MasterVolumeLinear);
		SetVolume(_musicAudioIndex, MusicVolumeLinear);
		SetVolume(_environmentAudioIndex, EnvironmentVolumeLinear);
		SetVolume(_voiceAudioIndex, VoiceVolumeLinear);
		SetVolume(_effectsAudioIndex, EffectsVolumeLinear);
		SetVolume(_uiAudioIndex, UiVolumeLinear);
	}

	public void ApplyVoiceModifier()
	{
		if (EnableVoiceModifier || !PlayerManager.Instance.IsValid())
		{
			return;
		}
		foreach (Player item in PlayerManager.Instance.GetAllPlayer())
		{
			if (item.IsValid() && item.NetworkVoicePlayerComponent.IsValid() && item.NetworkVoicePlayerComponent.AudioPlayer.IsValid())
			{
				StringName defaultAudioBusName = item.NetworkVoicePlayerComponent.DefaultAudioBusName;
				item.NetworkVoicePlayerComponent.AudioPlayer.SetBus(defaultAudioBusName);
			}
		}
	}

	private void SetVolume(int index, float volume)
	{
		if (volume > 0f)
		{
			AudioServer.SetBusMute(index, enable: false);
			AudioServer.SetBusVolumeLinear(index, Mathf.Clamp(volume * 0.01f, 0f, 1f));
		}
		else
		{
			AudioServer.SetBusMute(index, enable: true);
		}
	}

	public void UpdateVolumeLevels()
	{
		if (AudioServer.IsBusMute(_masterAudioIndex))
		{
			MasterVolumeLinear = 0f;
		}
		if (AudioServer.IsBusMute(_musicAudioIndex))
		{
			MusicVolumeLinear = 0f;
		}
		if (AudioServer.IsBusMute(_environmentAudioIndex))
		{
			EnvironmentVolumeLinear = 0f;
		}
		if (AudioServer.IsBusMute(_voiceAudioIndex))
		{
			VoiceVolumeLinear = 0f;
		}
		if (AudioServer.IsBusMute(_effectsAudioIndex))
		{
			EffectsVolumeLinear = 0f;
		}
		if (AudioServer.IsBusMute(_uiAudioIndex))
		{
			UiVolumeLinear = 0f;
		}
	}
}
