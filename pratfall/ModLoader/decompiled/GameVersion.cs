using System;
using Godot;

public class GameVersion
{
	private string _cachedVersion;

	private string _cachedEngineVersion;

	private uint _cachedVersionNumber;

	public uint Major { get; } = 1u;

	public uint Minor { get; }

	public uint Patch { get; }

	public string BuildNumber { get; } = "R2832";

	public string BuildDate { get; } = "2026-05-04 17:15:40";

	public string BuildCommit { get; } = "244db8ea";

	public string GetVersionNumberWithoutLetters()
	{
		return $"{Major}.{Minor}.{Patch}.{BuildNumber.Substring(1)}";
	}

	public string GetVersion()
	{
		if (string.IsNullOrEmpty(_cachedVersion))
		{
			_cachedVersion = $"{Major}.{Minor}.{Patch}.{BuildNumber} ({BuildCommit})";
		}
		return _cachedVersion;
	}

	public uint GetVersionNumber()
	{
		if (_cachedVersionNumber == 0)
		{
			uint result = 0u;
			if (!string.IsNullOrEmpty(BuildNumber) && BuildNumber.Length > 1)
			{
				uint.TryParse(BuildNumber.AsSpan(1), out result);
			}
			_cachedVersionNumber = Major * 1000 + Minor * 100 + Patch * 10 + result;
		}
		return _cachedVersionNumber;
	}

	public string GetEngineVersion()
	{
		if (_cachedEngineVersion == null)
		{
			_cachedEngineVersion = Engine.GetVersionInfo()["string"].AsString();
		}
		return _cachedEngineVersion;
	}
}
