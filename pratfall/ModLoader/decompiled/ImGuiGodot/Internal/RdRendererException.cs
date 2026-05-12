using System;

namespace ImGuiGodot.Internal;

internal sealed class RdRendererException : ApplicationException
{
	public RdRendererException(string message)
		: base(message)
	{
	}
}
