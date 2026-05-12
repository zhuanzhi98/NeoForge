using System;
using System.Collections.Generic;

namespace ImGuiGodot.Internal;

internal sealed class DisposableList<T, U> : List<Tuple<T, U>>, IDisposable where U : IDisposable
{
	public DisposableList()
	{
	}

	public DisposableList(int capacity)
		: base(capacity)
	{
	}

	public void Dispose()
	{
		using (List<Tuple<T, U>>.Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				var (_, val3) = enumerator.Current;
				val3.Dispose();
			}
		}
		Clear();
	}
}
