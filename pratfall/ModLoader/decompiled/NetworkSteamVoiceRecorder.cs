using System;
using System.IO;
using Godot;
using Steamworks;

public class NetworkSteamVoiceRecorder : NetworkVoiceRecorderBase
{
	private const double MinRecordingTime = 0.025;

	private static readonly MemoryStream CompressionStreamIn = new MemoryStream(1024);

	private static readonly MemoryStream CompressionStreamOut = new MemoryStream(1024);

	private static readonly MemoryStream VoiceStream = new MemoryStream(2048);

	private double _lastRecordingTime;

	public static bool UseMinRecordingTime { get; set; } = true;

	public override NetworkVoiceSourceType GetSourceType()
	{
		return NetworkVoiceSourceType.Steam;
	}

	public override void Update(double delta)
	{
		if (!SteamClient.IsValid || !base.IsRecording)
		{
			return;
		}
		if (UseMinRecordingTime)
		{
			ulong ticksMsec = Time.GetTicksMsec();
			if ((double)ticksMsec - _lastRecordingTime < 0.025)
			{
				return;
			}
			_lastRecordingTime = ticksMsec;
		}
		SteamUser.ReadVoiceData(VoiceStream);
	}

	public override void StartRecording()
	{
		if (!base.IsRecording && SteamClient.IsValid)
		{
			base.IsRecording = true;
			SteamUser.VoiceRecord = true;
			SteamUser.SampleRate = SteamUser.OptimalSampleRate;
		}
	}

	public override void StopRecording()
	{
		if (base.IsRecording)
		{
			base.IsRecording = false;
			if (SteamClient.IsValid)
			{
				SteamUser.VoiceRecord = false;
			}
		}
	}

	public override void Mute(bool mute)
	{
	}

	public override ReadOnlyMemory<byte> GetData()
	{
		return new ReadOnlyMemory<byte>(VoiceStream.GetBuffer(), 0, (int)VoiceStream.Length);
	}

	public override void ResetData()
	{
		VoiceStream.SetLength(0L);
	}

	public static ReadOnlySpan<byte> Decompress(ReadOnlyMemory<byte> data)
	{
		if (!SteamClient.IsValid || data.Length <= 0)
		{
			return data.Span;
		}
		CompressionStreamOut.SetLength(0L);
		CompressionStreamIn.SetLength(0L);
		CompressionStreamIn.Write(data.Span);
		CompressionStreamIn.Position = 0L;
		int length = SteamUser.DecompressVoice(CompressionStreamIn, data.Length, CompressionStreamOut);
		return new ReadOnlySpan<byte>(CompressionStreamOut.GetBuffer(), 0, length);
	}
}
