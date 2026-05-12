using Godot;

public static class AudioClipExtension
{
	public static int Play(this AudioClip clip, int overrideClipIndex = -1)
	{
		return clip.Play(Vector3.Zero, overrideClipIndex);
	}

	public static int Play(this AudioClip clip, Vector3 pos, int overrideClipIndex = -1)
	{
		if (!clip.IsValid())
		{
			return -1;
		}
		if (clip.AudioStreams == null)
		{
			return -1;
		}
		if (clip.AudioStreams.Length == 0)
		{
			return -1;
		}
		int num = -1;
		if (overrideClipIndex != -1)
		{
			num = overrideClipIndex % clip.AudioStreams.Length;
		}
		else if (clip.AudioStreams.Length > 1)
		{
			for (num = clip.lastIndex; num == clip.lastIndex; num = GD.RandRange(0, clip.AudioStreams.Length - 1))
			{
			}
			clip.lastIndex = num;
		}
		else
		{
			num = 0;
		}
		AudioStream sound = clip.AudioStreams[num];
		float pitch = (float)GD.RandRange(clip.PitchRange.X, clip.PitchRange.Y);
		if (clip.Is1D)
		{
			AudioManager.Instance.PlaySound1D(sound, new AudioManagerPlayOptions
			{
				UnitSize = clip.UnitSize,
				Volume = clip.Volume,
				BusName = clip.BusName,
				MaxDB = clip.MaxDB,
				Pitch = pitch,
				PanningStrength = clip.PanningStrength,
				Is1D = clip.Is1D
			});
		}
		else
		{
			AudioManager.Instance.PlaySound(sound, pos, new AudioManagerPlayOptions
			{
				UnitSize = clip.UnitSize,
				Volume = clip.Volume,
				BusName = clip.BusName,
				MaxDB = clip.MaxDB,
				Pitch = pitch,
				PanningStrength = clip.PanningStrength,
				Is1D = clip.Is1D
			});
		}
		return num;
	}
}
