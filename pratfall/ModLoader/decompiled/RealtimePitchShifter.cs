using System;

public class RealtimePitchShifter
{
	private readonly float[] _buffer;

	private int _writePos;

	private float _readPos;

	private readonly int _capacity;

	public float Pitch { get; set; } = 1f;

	public float Gain { get; set; } = 1f;

	public RealtimePitchShifter(int capacity = 48000)
	{
		_capacity = capacity;
		_buffer = new float[_capacity];
		_writePos = 0;
		_readPos = 0f;
	}

	public int Process(ReadOnlySpan<byte> pcm16, int length, float[] output)
	{
		int num = 0;
		for (int i = 0; i < length; i += 2)
		{
			float num2 = (float)(short)(pcm16[i] | (pcm16[i + 1] << 8)) / 32768f;
			_buffer[_writePos] = num2;
			_writePos = (_writePos + 1) % _capacity;
		}
		int num3 = AvailableSamples();
		while (num3 > 2 && num < output.Length)
		{
			int num4 = (int)_readPos;
			int num5 = (num4 + 1) % _capacity;
			float num6 = _readPos - (float)num4;
			float num7 = _buffer[num4];
			float num8 = _buffer[num5];
			float num9 = num7 + (num8 - num7) * num6;
			num9 *= Gain;
			if (float.IsNaN(num9) || float.IsInfinity(num9))
			{
				num9 = 0f;
			}
			num9 = (float)Math.Tanh(num9);
			output[num++] = num9;
			_readPos += Pitch;
			while (_readPos >= (float)_capacity)
			{
				_readPos -= _capacity;
			}
			num3 = AvailableSamples();
		}
		return num;
	}

	private int AvailableSamples()
	{
		int num = (int)_readPos;
		if (_writePos >= num)
		{
			return _writePos - num;
		}
		return _capacity - num + _writePos;
	}
}
