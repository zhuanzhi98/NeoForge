using System;
using System.Collections.Generic;
using Godot;
using Steamworks;

public class NetworkVoiceManager
{
	private const uint FallbackSampleRate = 44100u;

	public Action<ReadOnlyMemory<byte>> OnVoiceDataRecorded;

	private bool _isEnabled;

	private NetworkVoiceRecorderBase _recorder;

	private readonly List<INetworkVoicePlayer> _voicePlayers = new List<INetworkVoicePlayer>(4);

	public bool HasVoiceData { get; private set; }

	public bool EnableVoiceDataEvent { get; set; }

	public bool EnableLocalVoicePlayerComponentUpdate { get; set; }

	public bool EnableLocalVoicePlayback { get; set; }

	public bool IsMuted { get; private set; }

	public void Prepare()
	{
	}

	public void Cleanup()
	{
		Disable();
		IsMuted = false;
		_recorder?.Mute(mute: false);
		_voicePlayers.Clear();
	}

	public void Mute(bool mute)
	{
		IsMuted = mute;
		_recorder?.Mute(mute);
	}

	public void Enable()
	{
		if (!_isEnabled && Network.Config.EnableVoiceChat)
		{
			_recorder = CreateVoiceRecorder();
			_isEnabled = _recorder != null;
			if (_isEnabled)
			{
				_recorder?.StartRecording();
				SetAllVoicePlayerEnabled(enabled: true);
			}
		}
	}

	public void Disable()
	{
		if (_isEnabled && Network.Config.EnableVoiceChat)
		{
			_isEnabled = false;
			if (_recorder != null)
			{
				_recorder.StopRecording();
				_recorder = null;
			}
			SetAllVoicePlayerEnabled(enabled: false);
		}
	}

	public void RegisterVoicePlayer(INetworkVoicePlayer playerComponent)
	{
		_voicePlayers.Add(playerComponent);
		playerComponent.SetEnabled(_isEnabled);
	}

	public void UnregisterVoicePlayer(INetworkVoicePlayer playerComponent)
	{
		_voicePlayers.Remove(playerComponent);
	}

	public void Update(double delta)
	{
		_recorder?.Update(delta);
	}

	public NetworkVoiceRecorderBase GetRecorder()
	{
		return _recorder;
	}

	public uint GetSampleRate()
	{
		if (GetSourceType() == NetworkVoiceSourceType.Steam)
		{
			if (SteamClient.IsValid)
			{
				return SteamUser.OptimalSampleRate;
			}
			return 44100u;
		}
		return 44100u;
	}

	private NetworkVoiceRecorderBase CreateVoiceRecorder()
	{
		if (GetSourceType() == NetworkVoiceSourceType.Steam)
		{
			return new NetworkSteamVoiceRecorder();
		}
		return null;
	}

	private NetworkVoiceSourceType GetSourceType()
	{
		NetworkVoiceSourceType networkVoiceSourceType = Network.Config.VoiceSourceType;
		if (networkVoiceSourceType == NetworkVoiceSourceType.Auto)
		{
			networkVoiceSourceType = NetworkVoiceSourceType.Steam;
		}
		return networkVoiceSourceType;
	}

	private void SetAllVoicePlayerEnabled(bool enabled)
	{
		foreach (INetworkVoicePlayer voicePlayer in _voicePlayers)
		{
			if (GodotObject.IsInstanceValid((GodotObject)voicePlayer))
			{
				voicePlayer.SetEnabled(enabled);
			}
		}
	}

	public INetworkVoicePlayer GetVoicePlayer(byte playerId)
	{
		foreach (INetworkVoicePlayer voicePlayer in _voicePlayers)
		{
			if (GodotObject.IsInstanceValid((GodotObject)voicePlayer) && voicePlayer.GetOwnerIndex() == playerId)
			{
				return voicePlayer;
			}
		}
		return null;
	}

	public INetworkVoicePlayer GetLocalVoicePlayer()
	{
		return GetVoicePlayer(Network.LobbyManager.LocalLobbyMember.Index);
	}

	private bool ShouldRecordVoiceData()
	{
		if (_isEnabled && !IsMuted && (Network.LobbyManager.IsSupportingMultiplayer() || EnableLocalVoicePlayerComponentUpdate || EnableLocalVoicePlayback))
		{
			return _recorder != null;
		}
		return false;
	}

	public void ReadVoiceData()
	{
		HasVoiceData = false;
		if (_recorder == null)
		{
			return;
		}
		ReadOnlyMemory<byte> data = _recorder.GetData();
		if (data.Length == 0)
		{
			return;
		}
		if (ShouldRecordVoiceData())
		{
			NetworkVoiceSourceType sourceType = _recorder.GetSourceType();
			HasVoiceData = true;
			if (EnableVoiceDataEvent)
			{
				ReadOnlySpan<byte> readOnlySpan = ProcessVoiceData(sourceType, data);
				OnVoiceDataRecorded?.Invoke(readOnlySpan.ToArray());
			}
			if (Network.LobbyManager.IsSupportingMultiplayer() || EnableLocalVoicePlayerComponentUpdate || EnableLocalVoicePlayback)
			{
				INetworkVoicePlayer localVoicePlayer = GetLocalVoicePlayer();
				if (GodotObject.IsInstanceValid((GodotObject)localVoicePlayer))
				{
					localVoicePlayer.ProcessData(ProcessVoiceData(sourceType, data), EnableLocalVoicePlayback);
				}
			}
			if (Network.ConnectionManager.ValidConnectionCount > 0)
			{
				Network.StatsManager.TrackRecordedVoiceData((uint)data.Length);
				VoiceDataNetworkMessage message = new VoiceDataNetworkMessage
				{
					SpeakerIndex = Network.LobbyManager.LocalLobbyMember.Index,
					VoiceSourceType = sourceType,
					Data = data
				};
				foreach (INetworkLobbyMember lobbyMember in Network.LobbyManager.LobbyMembers)
				{
					if (!lobbyMember.IsLocal)
					{
						Network.MessageManager.SendMessageToMember(message, NetworkMessageSendOption.Unreliable, lobbyMember);
					}
				}
			}
		}
		_recorder.ResetData();
	}

	public void ProcessVoiceDataMessage(VoiceDataNetworkMessage message)
	{
		INetworkVoicePlayer voicePlayer = GetVoicePlayer(message.SpeakerIndex);
		if (GodotObject.IsInstanceValid((GodotObject)voicePlayer))
		{
			voicePlayer.ProcessData(ProcessVoiceData(message.VoiceSourceType, message.Data), outputToSpeaker: true);
		}
	}

	private static ReadOnlySpan<byte> ProcessVoiceData(NetworkVoiceSourceType voiceSourceType, ReadOnlyMemory<byte> data)
	{
		if (voiceSourceType == NetworkVoiceSourceType.Steam)
		{
			return NetworkSteamVoiceRecorder.Decompress(data);
		}
		return data.Span;
	}
}
