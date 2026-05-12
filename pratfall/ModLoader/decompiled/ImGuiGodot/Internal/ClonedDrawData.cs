using System;
using System.Runtime.InteropServices;
using ImGuiNET;

namespace ImGuiGodot.Internal;

internal sealed class ClonedDrawData : IDisposable
{
	public ImDrawDataPtr Data { get; private set; }

	public unsafe ClonedDrawData(ImDrawDataPtr inp)
	{
		long num = Marshal.SizeOf<ImDrawData>();
		Data = new ImDrawDataPtr(ImGui.MemAlloc((uint)num));
		Buffer.MemoryCopy(inp.NativePtr, Data.NativePtr, num, num);
		int size = inp.CmdLists.Size;
		nint data = ImGui.MemAlloc((uint)(Marshal.SizeOf<nint>() * size));
		Data.NativePtr->CmdLists = new ImVector(size, size, data);
		for (int i = 0; i < inp.CmdLists.Size; i++)
		{
			ImVector<ImDrawListPtr> cmdLists = Data.CmdLists;
			ref ImDrawListPtr reference = ref cmdLists[i];
			cmdLists = inp.CmdLists;
			reference = (nint)cmdLists[i].CloneOutput().NativePtr;
		}
	}

	public unsafe void Dispose()
	{
		if (Data.NativePtr != null)
		{
			for (int i = 0; i < Data.CmdListsCount; i++)
			{
				Data.CmdLists[i].Destroy();
			}
			Data.Destroy();
			Data = new ImDrawDataPtr(null);
		}
	}
}
