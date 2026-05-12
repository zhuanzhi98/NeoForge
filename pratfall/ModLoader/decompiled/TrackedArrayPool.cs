using System.Buffers;

public class TrackedArrayPool<T> : ArrayPool<T>
{
	private readonly ArrayPool<T> _inner;

	private int _rentedCount;

	public int RentedCount => _rentedCount;

	public TrackedArrayPool(ArrayPool<T> inner = null)
	{
		_inner = inner ?? ArrayPool<T>.Shared;
	}

	public override T[] Rent(int minimumLength)
	{
		_rentedCount++;
		return _inner.Rent(minimumLength);
	}

	public override void Return(T[] array, bool clearArray = false)
	{
		_rentedCount--;
		_inner.Return(array, clearArray);
	}

	public override string ToString()
	{
		return $"{"TrackedArrayPool"}({_rentedCount})";
	}
}
