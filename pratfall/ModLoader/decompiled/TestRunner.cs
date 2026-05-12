#define DEBUG
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading.Tasks;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[ScriptPath("res://addons/tdd_shared_code/tests/TestRunner.cs")]
public class TestRunner : Node
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName Create = "Create";

		public static readonly StringName CheckCommandLineArgs = "CheckCommandLineArgs";

		public static readonly StringName HasTest = "HasTest";

		public static readonly StringName ForceTest = "ForceTest";

		public static readonly StringName StartTest = "StartTest";

		public static readonly StringName EndTest = "EndTest";

		public static readonly StringName CaptureScreenshot = "CaptureScreenshot";

		public static readonly StringName StartPerformanceCapture = "StartPerformanceCapture";

		public static readonly StringName EndPerformanceCapture = "EndPerformanceCapture";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName _cachedDataPath = "_cachedDataPath";

		public static readonly StringName _currentTest = "_currentTest";

		public static readonly StringName _testSceneRoot = "_testSceneRoot";
	}

	public new class SignalName : Node.SignalName
	{
	}

	public static TestRunner Instance;

	private string _cachedDataPath;

	private string _currentTest;

	private Node _testSceneRoot;

	public static void Create(Node parent = null)
	{
		if (!Instance.IsValid())
		{
			if (!parent.IsValid())
			{
				parent = Game.RootNode;
			}
			Instance = new TestRunner();
			Instance.Name = new StringName("TestRunner");
			parent.AddChild(Instance, forceReadableName: false, InternalMode.Disabled);
			Instance.CheckCommandLineArgs();
		}
	}

	private void CheckCommandLineArgs()
	{
		string[] commandLineArgs = System.Environment.GetCommandLineArgs();
		for (int i = 0; i < commandLineArgs.Length; i++)
		{
			if (commandLineArgs[i] == "--run-test" && i + 1 < commandLineArgs.Length)
			{
				string text = commandLineArgs[i + 1];
				if (!string.IsNullOrEmpty(text))
				{
					_currentTest = text;
					break;
				}
			}
		}
		for (int j = 0; j < commandLineArgs.Length; j++)
		{
			if (commandLineArgs[j] == "--test-data-dir" && j + 1 < commandLineArgs.Length)
			{
				string text2 = commandLineArgs[j + 1];
				if (!string.IsNullOrEmpty(text2))
				{
					_cachedDataPath = text2;
					break;
				}
			}
		}
	}

	public bool HasTest()
	{
		return _currentTest != null;
	}

	public void ForceTest(string testName)
	{
		_currentTest = testName;
	}

	public void StartTest()
	{
		if (!HasTest())
		{
			return;
		}
		string text = "res://tests/" + _currentTest + ".tscn";
		PackedScene packedScene = ResourceLoader.Load<PackedScene>(text, null, ResourceLoader.CacheMode.Reuse);
		if (!packedScene.IsValid())
		{
			Log.Error("Test scene not found:\n" + text, null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_shared_code\\tests\\TestRunner.cs", 88);
			EndTest(TestResult.Failed);
			return;
		}
		Node node = packedScene.Instantiate(PackedScene.GenEditState.Disabled);
		if (!node.IsValid())
		{
			Log.Error("Failed to instantiate test scene:\n" + text, null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_shared_code\\tests\\TestRunner.cs", 97);
			EndTest(TestResult.Failed);
		}
		else
		{
			_testSceneRoot = node;
			AddChild(node, forceReadableName: false, InternalMode.Disabled);
		}
	}

	public void EndTest(TestResult result, bool shouldCloseGame = true)
	{
		if (HasTest())
		{
			if (_testSceneRoot.IsValid())
			{
				_testSceneRoot.QueueFree();
				_testSceneRoot = null;
			}
			_currentTest = null;
			if (shouldCloseGame)
			{
				Game.Quit((int)result);
			}
		}
	}

	public void CaptureScreenshot(string fileName)
	{
		CaptureScreenshotAsync(fileName);
	}

	public async Task CaptureScreenshotAsync(string fileName)
	{
		if (!HasTest() || string.IsNullOrEmpty(_cachedDataPath))
		{
			return;
		}
		await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
		ViewportTexture texture = GetViewport().GetTexture();
		if (texture == null)
		{
			Log.Error("Failed to capture screenshot: Viewport texture is null", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_shared_code\\tests\\TestRunner.cs", 148);
			return;
		}
		Image image = texture.GetImage();
		if (image == null)
		{
			Log.Error("Failed to capture screenshot: Failed to get image from viewport texture", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_shared_code\\tests\\TestRunner.cs", 156);
			return;
		}
		string text = _cachedDataPath + "/" + fileName + ".png";
		Error error = image.SavePng(text);
		if (error != Error.Ok)
		{
			Log.Error($"Failed to capture screenshot: Failed to save photo:\n{error} ({text})", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_shared_code\\tests\\TestRunner.cs", 165);
		}
	}

	public void StartPerformanceCapture()
	{
		PerformanceMonitorUIController.Create();
		PerformanceMonitorUIController.Instance.EnableMonitor(PerformanceMonitorType.TimeFps);
		PerformanceMonitorUIController.Instance.Start();
	}

	public void EndPerformanceCapture()
	{
		PerformanceMonitorUIController.Instance.Stop();
		string filePath = _cachedDataPath + "/Performance.json";
		PerformanceMonitorUIController.Instance.WriteToFile(filePath);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(9)
		{
			new MethodInfo(MethodName.Create, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "parent", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node"), exported: false)
			}, null),
			new MethodInfo(MethodName.CheckCommandLineArgs, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.HasTest, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ForceTest, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "testName", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.StartTest, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.EndTest, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "result", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "shouldCloseGame", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.CaptureScreenshot, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "fileName", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.StartPerformanceCapture, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.EndPerformanceCapture, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.Create && args.Count == 1)
		{
			Create(VariantUtils.ConvertTo<Node>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.CheckCommandLineArgs && args.Count == 0)
		{
			CheckCommandLineArgs();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.HasTest && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<bool>(HasTest());
			return true;
		}
		if (method == MethodName.ForceTest && args.Count == 1)
		{
			ForceTest(VariantUtils.ConvertTo<string>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.StartTest && args.Count == 0)
		{
			StartTest();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.EndTest && args.Count == 2)
		{
			EndTest(VariantUtils.ConvertTo<TestResult>(in args[0]), VariantUtils.ConvertTo<bool>(in args[1]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.CaptureScreenshot && args.Count == 1)
		{
			CaptureScreenshot(VariantUtils.ConvertTo<string>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.StartPerformanceCapture && args.Count == 0)
		{
			StartPerformanceCapture();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.EndPerformanceCapture && args.Count == 0)
		{
			EndPerformanceCapture();
			ret = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool InvokeGodotClassStaticMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.Create && args.Count == 1)
		{
			Create(VariantUtils.ConvertTo<Node>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		ret = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName.Create)
		{
			return true;
		}
		if (method == MethodName.CheckCommandLineArgs)
		{
			return true;
		}
		if (method == MethodName.HasTest)
		{
			return true;
		}
		if (method == MethodName.ForceTest)
		{
			return true;
		}
		if (method == MethodName.StartTest)
		{
			return true;
		}
		if (method == MethodName.EndTest)
		{
			return true;
		}
		if (method == MethodName.CaptureScreenshot)
		{
			return true;
		}
		if (method == MethodName.StartPerformanceCapture)
		{
			return true;
		}
		if (method == MethodName.EndPerformanceCapture)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName._cachedDataPath)
		{
			_cachedDataPath = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == PropertyName._currentTest)
		{
			_currentTest = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == PropertyName._testSceneRoot)
		{
			_testSceneRoot = VariantUtils.ConvertTo<Node>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName._cachedDataPath)
		{
			value = VariantUtils.CreateFrom(in _cachedDataPath);
			return true;
		}
		if (name == PropertyName._currentTest)
		{
			value = VariantUtils.CreateFrom(in _currentTest);
			return true;
		}
		if (name == PropertyName._testSceneRoot)
		{
			value = VariantUtils.CreateFrom(in _testSceneRoot);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.String, PropertyName._cachedDataPath, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, PropertyName._currentTest, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._testSceneRoot, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName._cachedDataPath, Variant.From(in _cachedDataPath));
		info.AddProperty(PropertyName._currentTest, Variant.From(in _currentTest));
		info.AddProperty(PropertyName._testSceneRoot, Variant.From(in _testSceneRoot));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName._cachedDataPath, out var value))
		{
			_cachedDataPath = value.As<string>();
		}
		if (info.TryGetProperty(PropertyName._currentTest, out var value2))
		{
			_currentTest = value2.As<string>();
		}
		if (info.TryGetProperty(PropertyName._testSceneRoot, out var value3))
		{
			_testSceneRoot = value3.As<Node>();
		}
	}
}
