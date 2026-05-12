using System;
using System.Runtime.InteropServices;
using Godot;
using ImGuiNET;

namespace ImGuiGodot.Internal;

internal sealed class GodotImGuiWindow : IDisposable
{
	private readonly GCHandle _gcHandle;

	private readonly ImGuiViewportPtr _vp;

	private readonly Window _window;

	private readonly bool _isOwnedWindow;

	public GodotImGuiWindow(ImGuiViewportPtr vp)
	{
		_gcHandle = GCHandle.Alloc(this);
		_vp = vp;
		_vp.PlatformUserData = (nint)_gcHandle;
		_isOwnedWindow = true;
		Rect2I rect2I = new Rect2I(_vp.Pos.ToVector2I(), _vp.Size.ToVector2I());
		Window window = ImGuiController.Instance.GetWindow();
		if (window.GuiEmbedSubwindows)
		{
			if ((bool)ProjectSettings.GetSetting("display/window/subwindows/embed_subwindows"))
			{
				GD.PushWarning("ImGui Viewports: 'display/window/subwindows/embed_subwindows' needs to be disabled");
			}
			window.GuiEmbedSubwindows = false;
		}
		_window = new Window
		{
			Borderless = true,
			Position = rect2I.Position,
			Size = rect2I.Size,
			Transparent = true,
			TransparentBg = true,
			AlwaysOnTop = vp.Flags.HasFlag(ImGuiViewportFlags.TopMost),
			Unfocusable = vp.Flags.HasFlag(ImGuiViewportFlags.NoFocusOnClick)
		};
		_window.CloseRequested += delegate
		{
			_vp.PlatformRequestClose = true;
		};
		_window.SizeChanged += delegate
		{
			_vp.PlatformRequestResize = true;
		};
		_window.WindowInput += ImGuiController.WindowInputCallback;
		ImGuiController.Instance.AddChild(_window, forceReadableName: false, Node.InternalMode.Disabled);
		_window.Transparent = true;
		Rid viewportRid = _window.GetViewportRid();
		_vp.RendererUserData = (nint)viewportRid.Id;
		_vp.PlatformHandle = _window.GetWindowId();
		State.Instance.Renderer.InitViewport(viewportRid);
		RenderingServer.ViewportSetTransparentBackground(_window.GetViewportRid(), enabled: true);
	}

	public GodotImGuiWindow(ImGuiViewportPtr vp, Window gw, Rid mainSubViewport)
	{
		_gcHandle = GCHandle.Alloc(this);
		_vp = vp;
		_vp.PlatformUserData = (nint)_gcHandle;
		_window = gw;
		_vp.RendererUserData = (nint)mainSubViewport.Id;
	}

	public void Dispose()
	{
		if (_gcHandle.IsAllocated)
		{
			if (_isOwnedWindow)
			{
				State.Instance.Renderer.CloseViewport(Util.ConstructRid((ulong)_vp.RendererUserData));
				_window.GetParent().RemoveChild(_window);
				_window.Free();
			}
			_gcHandle.Free();
		}
	}

	public void ShowWindow()
	{
		_window.Show();
	}

	public void SetWindowPos(Vector2I pos)
	{
		_window.Position = pos;
	}

	public Vector2I GetWindowPos()
	{
		return _window.Position;
	}

	public void SetWindowSize(Vector2I size)
	{
		_window.Size = size;
	}

	public Vector2I GetWindowSize()
	{
		return _window.Size;
	}

	public void SetWindowFocus()
	{
		_window.GrabFocus();
	}

	public bool GetWindowFocus()
	{
		return _window.HasFocus();
	}

	public bool GetWindowMinimized()
	{
		return _window.Mode.HasFlag(Window.ModeEnum.Minimized);
	}

	public void SetWindowTitle(string title)
	{
		_window.Title = title;
	}
}
