using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using Godot;
using ImGuiNET;

namespace ImGuiGodot.Internal;

internal sealed class Fonts
{
	private sealed class FontParams
	{
		public FontFile? Font { get; init; }

		public int FontSize { get; init; }

		public bool Merge { get; init; }

		public ushort[]? Ranges { get; init; }
	}

	private Texture2D? _fontTexture;

	private readonly List<FontParams> _fontConfiguration = new List<FontParams>();

	public Fonts()
	{
		_fontConfiguration.Clear();
	}

	public unsafe void ResetFonts()
	{
		ImGuiIOPtr iO = ImGui.GetIO();
		iO.Fonts.Clear();
		iO.NativePtr->FontDefault = null;
		_fontConfiguration.Clear();
	}

	public void AddFont(FontFile? fontData, int fontSize, bool merge, ushort[]? ranges)
	{
		_fontConfiguration.Add(new FontParams
		{
			Font = fontData,
			FontSize = fontSize,
			Merge = merge,
			Ranges = ranges
		});
	}

	private unsafe static void AddFontToAtlas(FontParams fp, float scale)
	{
		ImGuiIOPtr iO = ImGui.GetIO();
		int num = (int)((float)fp.FontSize * scale);
		ImFontConfig* ptr = ImGuiNative.ImFontConfig_ImFontConfig();
		if (fp.Merge)
		{
			ptr->MergeMode = 1;
		}
		if (fp.Font == null)
		{
			ImFontConfigPtr imFontConfigPtr = new ImFontConfigPtr(ptr);
			imFontConfigPtr.SizePixels = num;
			imFontConfigPtr.OversampleH = 1;
			imFontConfigPtr.OversampleV = 1;
			imFontConfigPtr.PixelSnapH = true;
			iO.Fonts.AddFontDefault(ptr);
		}
		else
		{
			string text = $"{Path.GetFileName(fp.Font.ResourcePath)}, {num}px";
			for (int i = 0; i < text.Length && i < 40; i++)
			{
				ptr->Name[i] = Convert.ToByte(text[i]);
			}
			int num2 = fp.Font.Data.Length;
			nint num3 = ImGui.MemAlloc((uint)num2);
			Marshal.Copy(fp.Font.Data, 0, num3, num2);
			if (fp.Ranges == null)
			{
				ImVector ranges = GetRanges(fp.Font);
				iO.Fonts.AddFontFromMemoryTTF(num3, num2, num, ptr, ranges.Data);
			}
			else
			{
				fixed (ushort* ranges2 = fp.Ranges)
				{
					iO.Fonts.AddFontFromMemoryTTF(num3, num2, num, ptr, (nint)ranges2);
				}
			}
		}
		if (fp.Merge)
		{
			iO.Fonts.Build();
		}
		ImGuiNative.ImFontConfig_destroy(ptr);
	}

	private unsafe static ImVector GetRanges(Font font)
	{
		ImFontGlyphRangesBuilderPtr imFontGlyphRangesBuilderPtr = new ImFontGlyphRangesBuilderPtr(ImGuiNative.ImFontGlyphRangesBuilder_ImFontGlyphRangesBuilder());
		imFontGlyphRangesBuilderPtr.AddText(font.GetSupportedChars());
		imFontGlyphRangesBuilderPtr.BuildRanges(out var out_ranges);
		imFontGlyphRangesBuilderPtr.Destroy();
		return out_ranges;
	}

	private unsafe static void ResetStyle()
	{
		ImGuiStylePtr imGuiStylePtr = new ImGuiStylePtr(ImGuiNative.ImGuiStyle_ImGuiStyle());
		ImGuiStylePtr style = ImGui.GetStyle();
		style.WindowPadding = imGuiStylePtr.WindowPadding;
		style.WindowRounding = imGuiStylePtr.WindowRounding;
		style.WindowMinSize = imGuiStylePtr.WindowMinSize;
		style.ChildRounding = imGuiStylePtr.ChildRounding;
		style.PopupRounding = imGuiStylePtr.PopupRounding;
		style.FramePadding = imGuiStylePtr.FramePadding;
		style.FrameRounding = imGuiStylePtr.FrameRounding;
		style.ItemSpacing = imGuiStylePtr.ItemSpacing;
		style.ItemInnerSpacing = imGuiStylePtr.ItemInnerSpacing;
		style.CellPadding = imGuiStylePtr.CellPadding;
		style.TouchExtraPadding = imGuiStylePtr.TouchExtraPadding;
		style.IndentSpacing = imGuiStylePtr.IndentSpacing;
		style.ColumnsMinSpacing = imGuiStylePtr.ColumnsMinSpacing;
		style.ScrollbarSize = imGuiStylePtr.ScrollbarSize;
		style.ScrollbarRounding = imGuiStylePtr.ScrollbarRounding;
		style.GrabMinSize = imGuiStylePtr.GrabMinSize;
		style.GrabRounding = imGuiStylePtr.GrabRounding;
		style.LogSliderDeadzone = imGuiStylePtr.LogSliderDeadzone;
		style.TabRounding = imGuiStylePtr.TabRounding;
		style.TabMinWidthForCloseButton = imGuiStylePtr.TabMinWidthForCloseButton;
		style.SeparatorTextPadding = imGuiStylePtr.SeparatorTextPadding;
		style.DockingSeparatorSize = imGuiStylePtr.DockingSeparatorSize;
		style.DisplayWindowPadding = imGuiStylePtr.DisplayWindowPadding;
		style.DisplaySafeAreaPadding = imGuiStylePtr.DisplaySafeAreaPadding;
		style.MouseCursorScale = imGuiStylePtr.MouseCursorScale;
		imGuiStylePtr.Destroy();
	}

	public unsafe void RebuildFontAtlas(float scale)
	{
		ImGuiIOPtr iO = ImGui.GetIO();
		int num = -1;
		if (iO.NativePtr->FontDefault != null)
		{
			for (int i = 0; i < iO.Fonts.Fonts.Size; i++)
			{
				if (iO.Fonts.Fonts[i].NativePtr == iO.FontDefault.NativePtr)
				{
					num = i;
					break;
				}
			}
			iO.NativePtr->FontDefault = null;
		}
		iO.Fonts.Clear();
		foreach (FontParams item in _fontConfiguration)
		{
			AddFontToAtlas(item, scale);
		}
		iO.Fonts.GetTexDataAsRGBA32(out byte* out_pixels, out int out_width, out int out_height, out int out_bytes_per_pixel);
		byte[] array = new byte[out_width * out_height * out_bytes_per_pixel];
		Marshal.Copy((nint)out_pixels, array, 0, array.Length);
		Image image = Image.CreateFromData(out_width, out_height, useMipmaps: false, Image.Format.Rgba8, array);
		_fontTexture = ImageTexture.CreateFromImage(image);
		iO.Fonts.SetTexID((nint)_fontTexture.GetRid().Id);
		iO.Fonts.ClearTexData();
		if (num != -1 && num < iO.Fonts.Fonts.Size)
		{
			iO.NativePtr->FontDefault = iO.Fonts.Fonts[num].NativePtr;
		}
		ResetStyle();
		ImGui.GetStyle().ScaleAllSizes(scale);
	}
}
