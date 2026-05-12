using System;
using Godot;
using ImGuiNET;

namespace ImGuiGodot.Internal;

internal sealed class RdRendererThreadSafe : RdRenderer, IRenderer, IDisposable
{
	public new string Name => "godot4_net_rd_mt";

	public new void Render()
	{
		ImGuiPlatformIOPtr platformIO = ImGui.GetPlatformIO();
		DisposableList<Rid, ClonedDrawData> newData = new DisposableList<Rid, ClonedDrawData>(platformIO.Viewports.Size);
		for (int i = 0; i < platformIO.Viewports.Size; i++)
		{
			ImGuiViewportPtr imGuiViewportPtr = platformIO.Viewports[i];
			if (!imGuiViewportPtr.Flags.HasFlag(ImGuiViewportFlags.IsMinimized))
			{
				Rid item = Util.ConstructRid((ulong)imGuiViewportPtr.RendererUserData);
				newData.Add(new Tuple<Rid, ClonedDrawData>(item, new ClonedDrawData(imGuiViewportPtr.DrawData)));
			}
		}
		RenderingServer.CallOnRenderThread(Callable.From(delegate
		{
			DrawOnRenderThread(newData);
		}));
	}

	private void DrawOnRenderThread(DisposableList<Rid, ClonedDrawData> dataArray)
	{
		foreach (Tuple<Rid, ClonedDrawData> item3 in dataArray)
		{
			item3.Deconstruct(out var item, out var item2);
			Rid vprid = item;
			ClonedDrawData clonedDrawData = item2;
			Rid framebuffer = GetFramebuffer(vprid);
			if (RD.FramebufferIsValid(framebuffer))
			{
				RdRenderer.ReplaceTextureRids(clonedDrawData.Data);
				RenderOne(framebuffer, clonedDrawData.Data);
			}
		}
		FreeUnusedTextures();
		dataArray.Dispose();
	}
}
