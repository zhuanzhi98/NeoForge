#define DEBUG
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Threading.Tasks;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Gif;
using SixLabors.ImageSharp.PixelFormats;

[GlobalClass]
[ScriptPath("res://scripts/recorder/GifRecorder.cs")]
public class GifRecorder : Node
{
	private struct FrameData
	{
		public Godot.Image Image;

		public int Width;

		public int Height;
	}

	public new class MethodName : Node.MethodName
	{
		public new static readonly StringName _Ready = "_Ready";

		public new static readonly StringName _Process = "_Process";

		public static readonly StringName CreateGif = "CreateGif";

		public static readonly StringName StartRecording = "StartRecording";

		public static readonly StringName CreateUserDataDirectory = "CreateUserDataDirectory";

		public static readonly StringName GetFileName = "GetFileName";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName IsRecording = "IsRecording";

		public static readonly StringName TargetViewport = "TargetViewport";

		public static readonly StringName CaptureFps = "CaptureFps";

		public static readonly StringName FrameDelay = "FrameDelay";

		public static readonly StringName _isRecording = "_isRecording";

		public static readonly StringName _currentViewport = "_currentViewport";

		public static readonly StringName _frameTimer = "_frameTimer";

		public static readonly StringName _frameInterval = "_frameInterval";

		public static readonly StringName _cachedUserDataPath = "_cachedUserDataPath";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public SubViewport TargetViewport;

	[Export(PropertyHint.None, "")]
	public int CaptureFps = 12;

	[Export(PropertyHint.None, "")]
	public int FrameDelay;

	private bool _isRecording;

	private Viewport _currentViewport;

	private double _frameTimer;

	private double _frameInterval;

	private readonly List<FrameData> _frames = new List<FrameData>(256);

	private string _cachedUserDataPath;

	public bool IsRecording => _isRecording;

	public override void _Ready()
	{
		base._Ready();
		if (CaptureFps > 0)
		{
			_frameInterval = 1.0 / (double)CaptureFps;
		}
		SetProcess(enable: false);
	}

	public override void _Process(double delta)
	{
		base._Process(delta);
		if (_isRecording)
		{
			_frameTimer += delta;
			if (CaptureFps == 0 || _frameTimer >= _frameInterval)
			{
				_frameTimer -= _frameInterval;
				CaptureFrame();
			}
		}
	}

	private async Task CaptureFrame()
	{
		await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
		try
		{
			Godot.Image image = _currentViewport.GetTexture().GetImage();
			image.Convert(Godot.Image.Format.Rgba8);
			_frames.Add(new FrameData
			{
				Image = image,
				Width = image.GetWidth(),
				Height = image.GetHeight()
			});
		}
		catch
		{
		}
	}

	private string CreateGif()
	{
		if (_frames.Count == 0)
		{
			return null;
		}
		try
		{
			FrameData frameData = _frames[0];
			int width = frameData.Width;
			int height = frameData.Height;
			using Image<Rgba32> image = SixLabors.ImageSharp.Image.LoadPixelData<Rgba32>(frameData.Image.GetData(), width, height);
			image.Metadata.GetGifMetadata().RepeatCount = 0;
			image.Frames.RootFrame.Metadata.GetGifMetadata().FrameDelay = FrameDelay;
			for (int i = 1; i < _frames.Count; i++)
			{
				using Image<Rgba32> image2 = SixLabors.ImageSharp.Image.LoadPixelData<Rgba32>(_frames[i].Image.GetData(), width, height);
				image.Frames.AddFrame(image2.Frames.RootFrame);
				image2.Frames.RootFrame.Metadata.GetGifMetadata().FrameDelay = FrameDelay;
			}
			GifEncoder encoder = new GifEncoder
			{
				ColorTableMode = GifColorTableMode.Local
			};
			using MemoryStream memoryStream = new MemoryStream();
			image.SaveAsGif(memoryStream, encoder);
			memoryStream.Position = 0L;
			CreateUserDataDirectory();
			string text = _cachedUserDataPath + "/" + GetFileName();
			using Godot.FileAccess fileAccess = Godot.FileAccess.Open(text, Godot.FileAccess.ModeFlags.Write);
			if (fileAccess == null)
			{
				Log.Error("Failed to open gif file for writing:\n" + text, null, "C:\\Dev\\pratfall\\Project\\scripts\\recorder\\GifRecorder.cs", 138);
				return null;
			}
			fileAccess.StoreBuffer(memoryStream.ToArray());
			fileAccess.Flush();
			_frames.Clear();
			return text;
		}
		catch
		{
		}
		_frames.Clear();
		return null;
	}

	public void StartRecording()
	{
		if (!_isRecording)
		{
			_isRecording = true;
			_frameTimer = 0.0;
			if (TargetViewport.IsValid())
			{
				TargetViewport.RenderTargetUpdateMode = SubViewport.UpdateMode.Always;
				_currentViewport = TargetViewport;
			}
			else
			{
				_currentViewport = GetViewport();
			}
			_frames.Clear();
			SetProcess(enable: true);
		}
	}

	public void StopRecording(Action<string> onComplete = null)
	{
		if (!_isRecording)
		{
			onComplete?.Invoke(null);
			return;
		}
		_isRecording = false;
		string obj = CreateGif();
		if (TargetViewport.IsValid())
		{
			TargetViewport.RenderTargetUpdateMode = SubViewport.UpdateMode.WhenVisible;
		}
		SetProcess(enable: false);
		onComplete?.Invoke(obj);
	}

	private void CreateUserDataDirectory()
	{
		try
		{
			if (string.IsNullOrEmpty(_cachedUserDataPath))
			{
				string userDataPath = Game.Platform.GetUserDataPath();
				_cachedUserDataPath = userDataPath + "/gifs";
				if (!DirAccess.DirExistsAbsolute(_cachedUserDataPath))
				{
					DirAccess.MakeDirAbsolute(_cachedUserDataPath);
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private static string GetFileName()
	{
		DateTime now = DateTime.Now;
		return $"{now.Year}-{now.Month}-{now.Day} {now.Hour}-{now.Minute}-{now.Second}.gif";
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(6)
		{
			new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Process, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.CreateGif, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.StartRecording, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.CreateUserDataDirectory, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetFileName, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName._Ready && args.Count == 0)
		{
			_Ready();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._Process && args.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.CreateGif && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<string>(CreateGif());
			return true;
		}
		if (method == MethodName.StartRecording && args.Count == 0)
		{
			StartRecording();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.CreateUserDataDirectory && args.Count == 0)
		{
			CreateUserDataDirectory();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GetFileName && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<string>(GetFileName());
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool InvokeGodotClassStaticMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.GetFileName && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<string>(GetFileName());
			return true;
		}
		ret = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName._Ready)
		{
			return true;
		}
		if (method == MethodName._Process)
		{
			return true;
		}
		if (method == MethodName.CreateGif)
		{
			return true;
		}
		if (method == MethodName.StartRecording)
		{
			return true;
		}
		if (method == MethodName.CreateUserDataDirectory)
		{
			return true;
		}
		if (method == MethodName.GetFileName)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.TargetViewport)
		{
			TargetViewport = VariantUtils.ConvertTo<SubViewport>(in value);
			return true;
		}
		if (name == PropertyName.CaptureFps)
		{
			CaptureFps = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.FrameDelay)
		{
			FrameDelay = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName._isRecording)
		{
			_isRecording = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._currentViewport)
		{
			_currentViewport = VariantUtils.ConvertTo<Viewport>(in value);
			return true;
		}
		if (name == PropertyName._frameTimer)
		{
			_frameTimer = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == PropertyName._frameInterval)
		{
			_frameInterval = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == PropertyName._cachedUserDataPath)
		{
			_cachedUserDataPath = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.IsRecording)
		{
			value = VariantUtils.CreateFrom<bool>(IsRecording);
			return true;
		}
		if (name == PropertyName.TargetViewport)
		{
			value = VariantUtils.CreateFrom(in TargetViewport);
			return true;
		}
		if (name == PropertyName.CaptureFps)
		{
			value = VariantUtils.CreateFrom(in CaptureFps);
			return true;
		}
		if (name == PropertyName.FrameDelay)
		{
			value = VariantUtils.CreateFrom(in FrameDelay);
			return true;
		}
		if (name == PropertyName._isRecording)
		{
			value = VariantUtils.CreateFrom(in _isRecording);
			return true;
		}
		if (name == PropertyName._currentViewport)
		{
			value = VariantUtils.CreateFrom(in _currentViewport);
			return true;
		}
		if (name == PropertyName._frameTimer)
		{
			value = VariantUtils.CreateFrom(in _frameTimer);
			return true;
		}
		if (name == PropertyName._frameInterval)
		{
			value = VariantUtils.CreateFrom(in _frameInterval);
			return true;
		}
		if (name == PropertyName._cachedUserDataPath)
		{
			value = VariantUtils.CreateFrom(in _cachedUserDataPath);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.TargetViewport, PropertyHint.NodeType, "SubViewport", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.CaptureFps, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.FrameDelay, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName._isRecording, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._currentViewport, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._frameTimer, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._frameInterval, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, PropertyName._cachedUserDataPath, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName.IsRecording, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.TargetViewport, Variant.From(in TargetViewport));
		info.AddProperty(PropertyName.CaptureFps, Variant.From(in CaptureFps));
		info.AddProperty(PropertyName.FrameDelay, Variant.From(in FrameDelay));
		info.AddProperty(PropertyName._isRecording, Variant.From(in _isRecording));
		info.AddProperty(PropertyName._currentViewport, Variant.From(in _currentViewport));
		info.AddProperty(PropertyName._frameTimer, Variant.From(in _frameTimer));
		info.AddProperty(PropertyName._frameInterval, Variant.From(in _frameInterval));
		info.AddProperty(PropertyName._cachedUserDataPath, Variant.From(in _cachedUserDataPath));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.TargetViewport, out var value))
		{
			TargetViewport = value.As<SubViewport>();
		}
		if (info.TryGetProperty(PropertyName.CaptureFps, out var value2))
		{
			CaptureFps = value2.As<int>();
		}
		if (info.TryGetProperty(PropertyName.FrameDelay, out var value3))
		{
			FrameDelay = value3.As<int>();
		}
		if (info.TryGetProperty(PropertyName._isRecording, out var value4))
		{
			_isRecording = value4.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._currentViewport, out var value5))
		{
			_currentViewport = value5.As<Viewport>();
		}
		if (info.TryGetProperty(PropertyName._frameTimer, out var value6))
		{
			_frameTimer = value6.As<double>();
		}
		if (info.TryGetProperty(PropertyName._frameInterval, out var value7))
		{
			_frameInterval = value7.As<double>();
		}
		if (info.TryGetProperty(PropertyName._cachedUserDataPath, out var value8))
		{
			_cachedUserDataPath = value8.As<string>();
		}
	}
}
