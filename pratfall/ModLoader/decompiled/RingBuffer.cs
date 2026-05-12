using System;
using System.Collections;
using System.Collections.Generic;

public class RingBuffer<T> : IEnumerable<T>, IEnumerable
{
	private T[] _buffer;

	private int _itemStart;

	private int _itemLength;

	public T this[int index] => GetByRef(index);

	public int Count => _itemLength;

	public int MaxCapacity => _buffer.Length;

	public RingBuffer(int maxItemCount)
	{
		_buffer = new T[maxItemCount];
		_itemStart = 0;
		_itemLength = 0;
	}

	public void Add(T newItem)
	{
		if (_itemLength < _buffer.Length)
		{
			_buffer[(_itemStart + _itemLength) % _buffer.Length] = newItem;
			_itemLength++;
			return;
		}
		_itemStart = (_itemStart + 1) % _buffer.Length;
		int num = _itemStart - 1;
		if (num < 0)
		{
			num = _buffer.Length - 1;
		}
		_buffer[num] = newItem;
	}

	public ref T AddByRef()
	{
		if (_itemLength < _buffer.Length)
		{
			_itemLength++;
			return ref _buffer[(_itemStart + (_itemLength - 1)) % _buffer.Length];
		}
		_itemStart = (_itemStart + 1) % _buffer.Length;
		int num = _itemStart - 1;
		if (num < 0)
		{
			num = _buffer.Length - 1;
		}
		return ref _buffer[num];
	}

	public ref T GetByRef(int index)
	{
		if (index < 0)
		{
			throw new IndexOutOfRangeException();
		}
		if (index >= _itemLength)
		{
			throw new IndexOutOfRangeException();
		}
		return ref _buffer[(_itemStart + index) % _buffer.Length];
	}

	public void RemoveFirst()
	{
		if (_itemLength == 0)
		{
			throw new IndexOutOfRangeException();
		}
		_itemStart++;
		_itemLength--;
		if (_itemStart == _buffer.Length)
		{
			_itemStart = 0;
		}
	}

	public void Clear()
	{
		_itemLength = 0;
		_itemStart = 0;
	}

	public IEnumerator<T> GetEnumerator()
	{
		if (_itemLength != 0)
		{
			for (int i = _itemLength - 1; i >= 0; i--)
			{
				int num = (_itemStart + i) % _buffer.Length;
				yield return _buffer[num];
			}
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
