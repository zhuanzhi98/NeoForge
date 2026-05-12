using System;
using System.Collections.Generic;

public class NetworkSignalBus
{
	private static readonly Stack<List<Delegate>> BufferPool = new Stack<List<Delegate>>();

	private readonly Dictionary<Type, List<Delegate>> _subscribers = new Dictionary<Type, List<Delegate>>();

	public void Publish<T>(T signal) where T : struct
	{
		if (!_subscribers.TryGetValue(typeof(T), out var value))
		{
			return;
		}
		if (!BufferPool.TryPop(out var result))
		{
			result = new List<Delegate>(16);
		}
		try
		{
			result.AddRange(value);
			foreach (Action<T> item in result)
			{
				item(signal);
			}
		}
		finally
		{
			result.Clear();
			BufferPool.Push(result);
		}
	}

	public void Subscribe<T>(Action<T> callback) where T : struct
	{
		if (!_subscribers.TryGetValue(typeof(T), out var value))
		{
			value = (_subscribers[typeof(T)] = new List<Delegate>());
		}
		value.Add(callback);
	}

	public void Unsubscribe<T>(Action<T> callback) where T : struct
	{
		if (_subscribers.TryGetValue(typeof(T), out var value))
		{
			value.Remove(callback);
		}
	}

	public void Clear()
	{
		_subscribers.Clear();
	}
}
