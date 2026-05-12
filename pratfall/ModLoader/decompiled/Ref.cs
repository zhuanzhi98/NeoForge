using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class Ref<T> : IPooledObject
{
	private T _value;

	public Action<Ref<T>> OnChange;

	public T Value
	{
		get
		{
			return _value;
		}
		set
		{
			if (!EqualityComparer<T>.Default.Equals(_value, value))
			{
				_value = value;
				OnChange?.Invoke(this);
			}
		}
	}

	public T RawValue
	{
		get
		{
			return _value;
		}
		set
		{
			_value = value;
		}
	}

	public bool IsInPool { get; set; }

	public Ref(T value = default(T))
	{
		Value = value;
	}

	public void OnReturn()
	{
		Value = default(T);
		OnChange = null;
	}

	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (this == obj)
		{
			return true;
		}
		if (obj is Ref<T> obj2)
		{
			return EqualityComparer<T>.Default.Equals(_value, obj2._value);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return RuntimeHelpers.GetHashCode(this);
	}

	public override string ToString()
	{
		T value = Value;
		return ((value != null) ? value.ToString() : null) ?? "null";
	}

	public static implicit operator Ref<T>(T value)
	{
		return new Ref<T>(value);
	}

	public static implicit operator T(Ref<T> reference)
	{
		return reference.Value;
	}
}
