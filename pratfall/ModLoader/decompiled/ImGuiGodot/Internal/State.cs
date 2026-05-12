using System;
using System.Numerics;
using System.Runtime.InteropServices;
using Godot;
using Godot.Collections;
using ImGuiNET;

namespace ImGuiGodot.Internal;

internal sealed class State : IDisposable
{
	private enum RendererType
	{
		Dummy,
		Canvas,
		RenderingDevice
	}

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate void PlatformSetImeDataFn(nint ctx, ImGuiViewportPtr vp, ImGuiPlatformImeDataPtr data);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate void SetClipboardTextFn(nint ud, nint text);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate nint GetClipboardTextFn(nint ud);

	private static readonly nint _backendName = Marshal.StringToCoTaskMemAnsi("godot4_net");

	private static nint _rendererName = IntPtr.Zero;

	private static nint _clipBuf = 0;

	private nint _iniFilenameBuffer = IntPtr.Zero;

	private static readonly PlatformSetImeDataFn _setImeData = SetImeData;

	private static readonly SetClipboardTextFn _setClipboardText = SetClipboardText;

	private static readonly GetClipboardTextFn _getClipboardText = GetClipboardText;

	internal Viewports Viewports { get; }

	internal Fonts Fonts { get; }

	internal Input Input { get; set; }

	internal IRenderer Renderer { get; }

	internal float Scale { get; set; } = 1f;

	internal float JoyAxisDeadZone { get; set; } = 0.15f;

	internal int LayerNum { get; private set; } = 128;

	internal ImGuiLayer Layer { get; set; }

	internal bool InProcessFrame { get; set; }

	internal static State Instance { get; set; } = null;

	public unsafe State(IRenderer renderer)
	{
		Renderer = renderer;
		Input = new Input();
		Fonts = new Fonts();
		if (ImGui.GetCurrentContext() != IntPtr.Zero)
		{
			ImGui.DestroyContext();
		}
		ImGui.SetCurrentContext(ImGui.CreateContext());
		ImGuiIOPtr iO = ImGui.GetIO();
		iO.BackendFlags = ImGuiBackendFlags.HasGamepad | ImGuiBackendFlags.HasMouseCursors | ImGuiBackendFlags.HasSetMousePos | ImGuiBackendFlags.RendererHasVtxOffset | ImGuiBackendFlags.RendererHasViewports;
		if (_rendererName == IntPtr.Zero)
		{
			_rendererName = Marshal.StringToCoTaskMemAnsi(Renderer.Name);
		}
		iO.NativePtr->BackendPlatformName = (byte*)_backendName;
		iO.NativePtr->BackendRendererName = (byte*)_rendererName;
		ImGuiPlatformIO* nativePtr = ImGui.GetPlatformIO().NativePtr;
		nativePtr->Platform_SetImeDataFn = Marshal.GetFunctionPointerForDelegate(_setImeData);
		nativePtr->Platform_SetClipboardTextFn = Marshal.GetFunctionPointerForDelegate(_setClipboardText);
		nativePtr->Platform_GetClipboardTextFn = Marshal.GetFunctionPointerForDelegate(_getClipboardText);
		Viewports = new Viewports();
	}

	public void Dispose()
	{
		if (ImGui.GetCurrentContext() != IntPtr.Zero)
		{
			ImGui.DestroyContext();
		}
		Renderer.Dispose();
	}

	public static void Init(Resource cfg)
	{
		if (IntPtr.Size != 8)
		{
			throw new PlatformNotSupportedException("imgui-godot requires 64-bit pointers");
		}
		RendererType rendererType = Enum.Parse<RendererType>((string)cfg.Get("Renderer"));
		if (DisplayServer.GetName() == "headless")
		{
			rendererType = RendererType.Dummy;
		}
		if (rendererType == RendererType.RenderingDevice && RenderingServer.GetRenderingDevice() == null)
		{
			rendererType = RendererType.Canvas;
		}
		int num = (int)ProjectSettings.GetSetting("rendering/driver/threads/thread_model");
		IRenderer renderer;
		try
		{
			renderer = rendererType switch
			{
				RendererType.Dummy => new DummyRenderer(), 
				RendererType.Canvas => new CanvasRenderer(), 
				RendererType.RenderingDevice => (num == 2) ? new RdRendererThreadSafe() : new RdRenderer(), 
				_ => throw new ArgumentException("Invalid renderer", "cfg"), 
			};
		}
		catch (Exception ex)
		{
			if (rendererType == RendererType.RenderingDevice)
			{
				GD.PushWarning("imgui-godot: falling back to Canvas renderer (" + ex.Message + ")");
				renderer = new CanvasRenderer();
			}
			else
			{
				GD.PushError("imgui-godot: failed to init renderer");
				renderer = new DummyRenderer();
			}
		}
		Instance = new State(renderer)
		{
			Scale = (float)cfg.Get("Scale"),
			LayerNum = (int)cfg.Get("Layer")
		};
		ImGui.GetIO().SetIniFilename((string)cfg.Get("IniFilename"));
		Godot.Collections.Array array = (Godot.Collections.Array)cfg.Get("Fonts");
		for (int i = 0; i < array.Count; i++)
		{
			Resource obj = (Resource)(GodotObject)array[i];
			FontFile fontData = (FontFile)(GodotObject)obj.Get("FontData");
			int fontSize = (int)obj.Get("FontSize");
			bool merge = (bool)obj.Get("Merge");
			if (i == 0)
			{
				ImGuiGD.AddFont(fontData, fontSize);
			}
			else
			{
				ImGuiGD.AddFont(fontData, fontSize, merge);
			}
		}
		if ((bool)cfg.Get("AddDefaultFont"))
		{
			ImGuiGD.AddFontDefault();
		}
		ImGuiGD.RebuildFontAtlas();
	}

	public unsafe void SetIniFilename(string fileName)
	{
		ImGuiIOPtr iO = ImGui.GetIO();
		iO.NativePtr->IniFilename = null;
		if (_iniFilenameBuffer != IntPtr.Zero)
		{
			Marshal.FreeCoTaskMem(_iniFilenameBuffer);
			_iniFilenameBuffer = IntPtr.Zero;
		}
		if (fileName != null && fileName.Length > 0)
		{
			fileName = ProjectSettings.GlobalizePath(fileName);
			_iniFilenameBuffer = Marshal.StringToCoTaskMemUTF8(fileName);
			iO.NativePtr->IniFilename = (byte*)_iniFilenameBuffer;
		}
	}

	public void Update(double delta, System.Numerics.Vector2 displaySize)
	{
		ImGuiIOPtr iO = ImGui.GetIO();
		iO.DisplaySize = displaySize;
		iO.DeltaTime = (float)delta;
		Input.Update(iO);
		ImGui.NewFrame();
	}

	public void Render()
	{
		ImGui.Render();
		ImGui.UpdatePlatformWindows();
		Renderer.Render();
	}

	private static void SetImeData(nint ctx, ImGuiViewportPtr vp, ImGuiPlatformImeDataPtr data)
	{
		int windowId = (int)vp.PlatformHandle;
		DisplayServer.WindowSetImeActive(data.WantVisible, windowId);
		if (data.WantVisible)
		{
			DisplayServer.WindowSetImePosition(new Vector2I((int)(data.InputPos.X - vp.Pos.X), (int)(data.InputPos.Y - vp.Pos.Y + data.InputLineHeight)), windowId);
		}
	}

	private static void SetClipboardText(nint ud, nint text)
	{
		DisplayServer.ClipboardSet(Marshal.PtrToStringUTF8(text));
	}

	private static nint GetClipboardText(nint ud)
	{
		if (_clipBuf != 0)
		{
			Marshal.FreeCoTaskMem(_clipBuf);
		}
		_clipBuf = Marshal.StringToCoTaskMemUTF8(DisplayServer.ClipboardGet());
		return _clipBuf;
	}
}
