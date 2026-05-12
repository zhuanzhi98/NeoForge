using System;

public interface INetworkVoicePlayer
{
	byte GetOwnerIndex();

	void SetEnabled(bool enabled);

	void ProcessData(ReadOnlySpan<byte> data, bool outputToSpeaker);
}
