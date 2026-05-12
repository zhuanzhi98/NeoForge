using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Diagnostics.Tracing;

public class GcTimingListener : EventListener
{
	public readonly record struct GcTiming(long Index, int Generation, double DurationSeconds);

	private readonly ConcurrentDictionary<long, long> _gcStartTicks = new ConcurrentDictionary<long, long>();

	public bool IncludeGen0 { get; set; } = true;

	public bool IncludeGen1 { get; set; } = true;

	public bool IncludeGen2 { get; set; } = true;

	public event Action<GcTiming> OnGcTiming;

	protected override void OnEventSourceCreated(EventSource eventSource)
	{
		if (eventSource.Name == "Microsoft-Windows-DotNETRuntime" || eventSource.Name == "System.Runtime")
		{
			EnableEvents(eventSource, EventLevel.Informational, (EventKeywords)1L);
		}
	}

	protected override void OnEventWritten(EventWrittenEventArgs e)
	{
		string text = e.EventName ?? string.Empty;
		if (text.Contains("GCStart", StringComparison.Ordinal))
		{
			long num = GetPayloadInt64(e, "Count") ?? GetPayloadInt64(e, "GCIndex") ?? (-1);
			int gen = (int)(GetPayloadInt64(e, "Depth") ?? (-1));
			if (IsGenIncluded(gen))
			{
				long timestamp = Stopwatch.GetTimestamp();
				if (num >= 0)
				{
					_gcStartTicks[num] = timestamp;
				}
				else
				{
					_gcStartTicks[-1L] = timestamp;
				}
			}
		}
		else
		{
			if (!text.Contains("GCEnd", StringComparison.Ordinal))
			{
				return;
			}
			long num2 = GetPayloadInt64(e, "Count") ?? GetPayloadInt64(e, "GCIndex") ?? (-1);
			int gen2 = (int)(GetPayloadInt64(e, "Depth") ?? (-1));
			if (IsGenIncluded(gen2))
			{
				long timestamp2 = Stopwatch.GetTimestamp();
				if (num2 >= 0 && _gcStartTicks.TryRemove(num2, out var value))
				{
					Emit(num2, gen2, value, timestamp2);
				}
				else if (_gcStartTicks.TryRemove(-1L, out value))
				{
					Emit(-1L, gen2, value, timestamp2);
				}
			}
		}
	}

	private void Emit(long gcIndex, int gen, long t0, long t1)
	{
		double durationSeconds = (double)(t1 - t0) / (double)Stopwatch.Frequency;
		this.OnGcTiming?.Invoke(new GcTiming(gcIndex, gen, durationSeconds));
	}

	private bool IsGenIncluded(int gen)
	{
		return gen switch
		{
			0 => IncludeGen0, 
			1 => IncludeGen1, 
			2 => IncludeGen2, 
			_ => true, 
		};
	}

	private static long? GetPayloadInt64(EventWrittenEventArgs e, string key)
	{
		if (e.PayloadNames == null || e.Payload == null)
		{
			return null;
		}
		for (int i = 0; i < e.PayloadNames.Count; i++)
		{
			if (string.Equals(e.PayloadNames[i], key, StringComparison.Ordinal))
			{
				object obj = e.Payload[i];
				if (obj == null)
				{
					return null;
				}
				try
				{
					return Convert.ToInt64(obj);
				}
				catch
				{
					return null;
				}
			}
		}
		return null;
	}
}
