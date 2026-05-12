using System;
using Godot;

public abstract class NetworkVoiceRecorderBase
{
	public bool IsRecording { get; protected set; }

	public abstract NetworkVoiceSourceType GetSourceType();

	public abstract void StartRecording();

	public abstract void StopRecording();

	public abstract void Mute(bool mute);

	public abstract ReadOnlyMemory<byte> GetData();

	public abstract void ResetData();

	public virtual void Update(double delta)
	{
	}

	protected float CalculatePeak(byte[] buffer, int bytesRecorded)
	{
		float num = 0f;
		for (int i = 0; i < bytesRecorded; i += 2)
		{
			float s = (float)BitConverter.ToInt16(buffer, i) / 32768f;
			num = Mathf.Max(num, Mathf.Abs(s));
		}
		return num;
	}
}
