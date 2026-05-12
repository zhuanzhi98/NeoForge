using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Godot;
using ImGuiNET;

namespace ImGuiGodot.Internal;

internal sealed class Viewports
{
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate void Platform_CreateWindow(ImGuiViewportPtr vp);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate void Platform_DestroyWindow(ImGuiViewportPtr vp);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate void Platform_ShowWindow(ImGuiViewportPtr vp);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate void Platform_SetWindowPos(ImGuiViewportPtr vp, System.Numerics.Vector2 pos);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate void Platform_GetWindowPos(ImGuiViewportPtr vp, out System.Numerics.Vector2 pos);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate void Platform_SetWindowSize(ImGuiViewportPtr vp, System.Numerics.Vector2 pos);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate void Platform_GetWindowSize(ImGuiViewportPtr vp, out System.Numerics.Vector2 size);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate void Platform_SetWindowFocus(ImGuiViewportPtr vp);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate bool Platform_GetWindowFocus(ImGuiViewportPtr vp);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate bool Platform_GetWindowMinimized(ImGuiViewportPtr vp);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate void Platform_SetWindowTitle(ImGuiViewportPtr vp, string title);

	private static readonly Platform_CreateWindow _createWindow = Godot_CreateWindow;

	private static readonly Platform_DestroyWindow _destroyWindow = Godot_DestroyWindow;

	private static readonly Platform_ShowWindow _showWindow = Godot_ShowWindow;

	private static readonly Platform_SetWindowPos _setWindowPos = Godot_SetWindowPos;

	private static readonly Platform_GetWindowPos _getWindowPos = Godot_GetWindowPos;

	private static readonly Platform_SetWindowSize _setWindowSize = Godot_SetWindowSize;

	private static readonly Platform_GetWindowSize _getWindowSize = Godot_GetWindowSize;

	private static readonly Platform_SetWindowFocus _setWindowFocus = Godot_SetWindowFocus;

	private static readonly Platform_GetWindowFocus _getWindowFocus = Godot_GetWindowFocus;

	private static readonly Platform_GetWindowMinimized _getWindowMinimized = Godot_GetWindowMinimized;

	private static readonly Platform_SetWindowTitle _setWindowTitle = Godot_SetWindowTitle;

	private GodotImGuiWindow _mainWindow;

	[DllImport("cimgui", ExactSpelling = true)]
	[LibraryImport("cimgui")]
	[UnmanagedCallConv(CallConvs = new Type[] { typeof(CallConvCdecl) })]
	private unsafe static extern void ImGuiPlatformIO_Set_Platform_GetWindowPos(ImGuiPlatformIO* platform_io, nint funcPtr);

	[DllImport("cimgui", ExactSpelling = true)]
	[LibraryImport("cimgui")]
	[UnmanagedCallConv(CallConvs = new Type[] { typeof(CallConvCdecl) })]
	private unsafe static extern void ImGuiPlatformIO_Set_Platform_GetWindowSize(ImGuiPlatformIO* platform_io, nint funcPtr);

	private unsafe static void UpdateMonitors()
	{
		ImGuiPlatformIOPtr platformIO = ImGui.GetPlatformIO();
		int screenCount = DisplayServer.GetScreenCount();
		int size = screenCount * sizeof(ImGuiPlatformMonitor);
		if (platformIO.NativePtr->Monitors.Data != IntPtr.Zero)
		{
			ImGui.MemFree(platformIO.NativePtr->Monitors.Data);
		}
		platformIO.NativePtr->Monitors.Data = ImGui.MemAlloc((uint)size);
		platformIO.NativePtr->Monitors.Capacity = screenCount;
		platformIO.NativePtr->Monitors.Size = screenCount;
		for (int i = 0; i < screenCount; i++)
		{
			ImGuiPlatformMonitorPtr imGuiPlatformMonitorPtr = platformIO.Monitors[i];
			imGuiPlatformMonitorPtr.MainPos = DisplayServer.ScreenGetPosition(i).ToImVec2();
			imGuiPlatformMonitorPtr.MainSize = DisplayServer.ScreenGetSize(i).ToImVec2();
			imGuiPlatformMonitorPtr.DpiScale = DisplayServer.ScreenGetScale(i);
			Rect2I rect2I = DisplayServer.ScreenGetUsableRect(i);
			imGuiPlatformMonitorPtr.WorkPos = rect2I.Position.ToImVec2();
			imGuiPlatformMonitorPtr.WorkSize = rect2I.Size.ToImVec2();
		}
	}

	private unsafe static void InitPlatformInterface()
	{
		ImGuiPlatformIO* nativePtr = ImGui.GetPlatformIO().NativePtr;
		nativePtr->Platform_CreateWindow = Marshal.GetFunctionPointerForDelegate(_createWindow);
		nativePtr->Platform_DestroyWindow = Marshal.GetFunctionPointerForDelegate(_destroyWindow);
		nativePtr->Platform_ShowWindow = Marshal.GetFunctionPointerForDelegate(_showWindow);
		nativePtr->Platform_SetWindowPos = Marshal.GetFunctionPointerForDelegate(_setWindowPos);
		nativePtr->Platform_SetWindowSize = Marshal.GetFunctionPointerForDelegate(_setWindowSize);
		nativePtr->Platform_SetWindowFocus = Marshal.GetFunctionPointerForDelegate(_setWindowFocus);
		nativePtr->Platform_GetWindowFocus = Marshal.GetFunctionPointerForDelegate(_getWindowFocus);
		nativePtr->Platform_GetWindowMinimized = Marshal.GetFunctionPointerForDelegate(_getWindowMinimized);
		nativePtr->Platform_SetWindowTitle = Marshal.GetFunctionPointerForDelegate(_setWindowTitle);
		ImGuiPlatformIO_Set_Platform_GetWindowPos(nativePtr, Marshal.GetFunctionPointerForDelegate(_getWindowPos));
		ImGuiPlatformIO_Set_Platform_GetWindowSize(nativePtr, Marshal.GetFunctionPointerForDelegate(_getWindowSize));
	}

	public Viewports()
	{
		InitPlatformInterface();
		UpdateMonitors();
	}

	public void SetMainWindow(Window window, Rid mainSubViewport)
	{
		_mainWindow?.Dispose();
		_mainWindow = new GodotImGuiWindow(ImGui.GetMainViewport(), window, mainSubViewport);
	}

	private static void Godot_CreateWindow(ImGuiViewportPtr vp)
	{
		new GodotImGuiWindow(vp);
	}

	private static void Godot_DestroyWindow(ImGuiViewportPtr vp)
	{
		if (vp.PlatformUserData != IntPtr.Zero)
		{
			((GodotImGuiWindow)GCHandle.FromIntPtr(vp.PlatformUserData).Target).Dispose();
			vp.PlatformUserData = IntPtr.Zero;
			vp.RendererUserData = IntPtr.Zero;
		}
	}

	private static void Godot_ShowWindow(ImGuiViewportPtr vp)
	{
		((GodotImGuiWindow)GCHandle.FromIntPtr(vp.PlatformUserData).Target).ShowWindow();
	}

	private static void Godot_SetWindowPos(ImGuiViewportPtr vp, System.Numerics.Vector2 pos)
	{
		((GodotImGuiWindow)GCHandle.FromIntPtr(vp.PlatformUserData).Target).SetWindowPos(pos.ToVector2I());
	}

	private static void Godot_GetWindowPos(ImGuiViewportPtr vp, out System.Numerics.Vector2 pos)
	{
		GodotImGuiWindow godotImGuiWindow = (GodotImGuiWindow)GCHandle.FromIntPtr(vp.PlatformUserData).Target;
		pos = godotImGuiWindow.GetWindowPos().ToImVec2();
	}

	private static void Godot_SetWindowSize(ImGuiViewportPtr vp, System.Numerics.Vector2 size)
	{
		((GodotImGuiWindow)GCHandle.FromIntPtr(vp.PlatformUserData).Target).SetWindowSize(size.ToVector2I());
	}

	private static void Godot_GetWindowSize(ImGuiViewportPtr vp, out System.Numerics.Vector2 size)
	{
		GodotImGuiWindow godotImGuiWindow = (GodotImGuiWindow)GCHandle.FromIntPtr(vp.PlatformUserData).Target;
		size = godotImGuiWindow.GetWindowSize().ToImVec2();
	}

	private static void Godot_SetWindowFocus(ImGuiViewportPtr vp)
	{
		((GodotImGuiWindow)GCHandle.FromIntPtr(vp.PlatformUserData).Target).SetWindowFocus();
	}

	private static bool Godot_GetWindowFocus(ImGuiViewportPtr vp)
	{
		return ((GodotImGuiWindow)GCHandle.FromIntPtr(vp.PlatformUserData).Target).GetWindowFocus();
	}

	private static bool Godot_GetWindowMinimized(ImGuiViewportPtr vp)
	{
		return ((GodotImGuiWindow)GCHandle.FromIntPtr(vp.PlatformUserData).Target).GetWindowMinimized();
	}

	private static void Godot_SetWindowTitle(ImGuiViewportPtr vp, string title)
	{
		((GodotImGuiWindow)GCHandle.FromIntPtr(vp.PlatformUserData).Target).SetWindowTitle(title);
	}
}
