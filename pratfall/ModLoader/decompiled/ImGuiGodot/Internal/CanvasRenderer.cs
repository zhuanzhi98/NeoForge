using System;
using System.Collections.Generic;
using System.Numerics;
using Godot;
using ImGuiNET;

namespace ImGuiGodot.Internal;

internal sealed class CanvasRenderer : IRenderer, IDisposable
{
	private sealed class ViewportData
	{
		public Rid Canvas { get; set; }

		public Rid RootCanvasItem { get; set; }
	}

	private readonly Dictionary<Rid, List<Rid>> _canvasItemPools = new Dictionary<Rid, List<Rid>>();

	private readonly Dictionary<Rid, ViewportData> _vpData = new Dictionary<Rid, ViewportData>();

	public string Name => "godot4_net_canvas";

	public void InitViewport(Rid vprid)
	{
		Rid rid = RenderingServer.CanvasCreate();
		Rid rid2 = RenderingServer.CanvasItemCreate();
		RenderingServer.ViewportAttachCanvas(vprid, rid);
		RenderingServer.CanvasItemSetParent(rid2, rid);
		_vpData[vprid] = new ViewportData
		{
			Canvas = rid,
			RootCanvasItem = rid2
		};
	}

	public void Render()
	{
		ImGuiPlatformIOPtr platformIO = ImGui.GetPlatformIO();
		for (int i = 0; i < platformIO.Viewports.Size; i++)
		{
			ImGuiViewportPtr imGuiViewportPtr = platformIO.Viewports[i];
			Rid vprid = Util.ConstructRid((ulong)imGuiViewportPtr.RendererUserData);
			RenderOne(vprid, imGuiViewportPtr.DrawData);
		}
	}

	private void RenderOne(Rid vprid, ImDrawDataPtr drawData)
	{
		Rid rootCanvasItem = _vpData[vprid].RootCanvasItem;
		if (!_canvasItemPools.ContainsKey(rootCanvasItem))
		{
			_canvasItemPools[rootCanvasItem] = new List<Rid>();
		}
		List<Rid> list = _canvasItemPools[rootCanvasItem];
		int num = 0;
		for (int i = 0; i < drawData.CmdLists.Size; i++)
		{
			ImPtrVector<ImDrawCmdPtr> cmdBuffer = drawData.CmdLists[i].CmdBuffer;
			num += cmdBuffer.Size;
			for (int j = 0; j < cmdBuffer.Size; j++)
			{
				if (cmdBuffer[j].ElemCount == 0)
				{
					num--;
				}
			}
		}
		while (list.Count < num)
		{
			Rid item = RenderingServer.CanvasItemCreate();
			RenderingServer.CanvasItemSetParent(item, rootCanvasItem);
			RenderingServer.CanvasItemSetDrawIndex(item, list.Count);
			list.Add(item);
		}
		while (list.Count > num)
		{
			int index = list.Count - 1;
			RenderingServer.FreeRid(list[index]);
			list.RemoveAt(index);
		}
		drawData.ScaleClipRects(ImGui.GetIO().DisplayFramebufferScale);
		int num2 = 0;
		for (int k = 0; k < drawData.CmdLists.Size; k++)
		{
			ImDrawListPtr imDrawListPtr = drawData.CmdLists[k];
			int size = imDrawListPtr.VtxBuffer.Size;
			Godot.Vector2[] array = new Godot.Vector2[size];
			Color[] array2 = new Color[size];
			Godot.Vector2[] array3 = new Godot.Vector2[size];
			for (int l = 0; l < imDrawListPtr.VtxBuffer.Size; l++)
			{
				ImDrawVertPtr imDrawVertPtr = imDrawListPtr.VtxBuffer[l];
				array[l] = new Godot.Vector2(imDrawVertPtr.pos.X, imDrawVertPtr.pos.Y);
				uint col = imDrawVertPtr.col;
				float r = (float)(col & 0xFF) / 255f;
				uint num3 = col >> 8;
				float g = (float)(num3 & 0xFF) / 255f;
				uint num4 = num3 >> 8;
				float b = (float)(num4 & 0xFF) / 255f;
				float a = (float)((num4 >> 8) & 0xFF) / 255f;
				array2[l] = new Color(r, g, b, a);
				array3[l] = new Godot.Vector2(imDrawVertPtr.uv.X, imDrawVertPtr.uv.Y);
			}
			for (int m = 0; m < imDrawListPtr.CmdBuffer.Size; m++)
			{
				ImDrawCmdPtr imDrawCmdPtr = imDrawListPtr.CmdBuffer[m];
				if (imDrawCmdPtr.ElemCount != 0)
				{
					int[] array4 = new int[imDrawCmdPtr.ElemCount];
					uint idxOffset = imDrawCmdPtr.IdxOffset;
					uint num5 = idxOffset;
					uint num6 = 0u;
					while (num5 < idxOffset + imDrawCmdPtr.ElemCount)
					{
						array4[num6] = imDrawListPtr.IdxBuffer[(int)num5];
						num5++;
						num6++;
					}
					Godot.Vector2[] array5 = array;
					Color[] array6 = array2;
					Godot.Vector2[] array7 = array3;
					if (imDrawCmdPtr.VtxOffset != 0)
					{
						long num7 = imDrawListPtr.VtxBuffer.Size - imDrawCmdPtr.VtxOffset;
						array5 = new Godot.Vector2[num7];
						array6 = new Color[num7];
						array7 = new Godot.Vector2[num7];
						Array.Copy(array, imDrawCmdPtr.VtxOffset, array5, 0L, num7);
						Array.Copy(array2, imDrawCmdPtr.VtxOffset, array6, 0L, num7);
						Array.Copy(array3, imDrawCmdPtr.VtxOffset, array7, 0L, num7);
					}
					Rid item2 = list[num2++];
					Rid texture = Util.ConstructRid((ulong)imDrawCmdPtr.GetTexID());
					RenderingServer.CanvasItemClear(item2);
					Transform2D transform = Transform2D.Identity;
					if (drawData.DisplayPos != System.Numerics.Vector2.Zero)
					{
						transform = transform.Translated(drawData.DisplayPos.ToVector2I()).Inverse();
					}
					RenderingServer.CanvasItemSetTransform(item2, transform);
					RenderingServer.CanvasItemSetClip(item2, clip: true);
					RenderingServer.CanvasItemSetCustomRect(item2, useCustomRect: true, new Rect2(imDrawCmdPtr.ClipRect.X, imDrawCmdPtr.ClipRect.Y, imDrawCmdPtr.ClipRect.Z - imDrawCmdPtr.ClipRect.X, imDrawCmdPtr.ClipRect.W - imDrawCmdPtr.ClipRect.Y));
					RenderingServer.CanvasItemAddTriangleArray(item2, array4, array5, array6, array7, null, null, texture);
				}
			}
		}
	}

	public void CloseViewport(Rid vprid)
	{
		ViewportData viewportData = _vpData[vprid];
		ClearCanvasItems(viewportData.RootCanvasItem);
		RenderingServer.FreeRid(viewportData.RootCanvasItem);
		RenderingServer.FreeRid(viewportData.Canvas);
	}

	public void OnHide()
	{
		ClearCanvasItems();
	}

	public void Dispose()
	{
		ClearCanvasItems();
		foreach (ViewportData value in _vpData.Values)
		{
			RenderingServer.FreeRid(value.RootCanvasItem);
			RenderingServer.FreeRid(value.Canvas);
		}
	}

	private void ClearCanvasItems(Rid rootci)
	{
		foreach (Rid item in _canvasItemPools[rootci])
		{
			RenderingServer.FreeRid(item);
		}
	}

	private void ClearCanvasItems()
	{
		foreach (Rid key in _canvasItemPools.Keys)
		{
			ClearCanvasItems(key);
		}
		_canvasItemPools.Clear();
	}
}
