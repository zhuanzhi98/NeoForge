using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[ScriptPath("res://scripts/scenes/SceneManager.cs")]
public class SceneManager : Node
{
	public new class MethodName : Node.MethodName
	{
		public new static readonly StringName _Ready = "_Ready";

		public new static readonly StringName _Process = "_Process";

		public static readonly StringName CancelSceneLoad = "CancelSceneLoad";

		public static readonly StringName StartSceneLoad = "StartSceneLoad";

		public static readonly StringName ScenePreloadCompleted = "ScenePreloadCompleted";

		public static readonly StringName ActivateLoadedScene = "ActivateLoadedScene";

		public static readonly StringName IsSceneLoaded = "IsSceneLoaded";

		public static readonly StringName UnloadAllScenes = "UnloadAllScenes";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName LoadingScreenManager = "LoadingScreenManager";

		public static readonly StringName World = "World";

		public static readonly StringName _currentLoadingScenePath = "_currentLoadingScenePath";
	}

	public new class SignalName : Node.SignalName
	{
	}

	public static SceneManager Instance;

	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public LoadingScreenManager LoadingScreenManager;

	[Export(PropertyHint.None, "")]
	public Node World;

	private readonly List<LoadedSceneData> _loadedScenes = new List<LoadedSceneData>();

	private string _currentLoadingScenePath;

	private SceneLoadSettings _currentLoadingSceneSettings;

	private Action<Action> _preSceneActivationCallback;

	private Action<bool, LoadedSceneData> _onLoadCompleteCallback;

	public override void _Ready()
	{
		base._Ready();
		Instance = this;
		SetProcess(enable: false);
	}

	public override void _Process(double delta)
	{
		ResourceLoader.ThreadLoadStatus threadLoadStatus = ResourceLoader.LoadThreadedGetStatus(_currentLoadingScenePath);
		if ((ulong)threadLoadStatus <= 3uL)
		{
			switch ((int)threadLoadStatus)
			{
			case 3:
				ScenePreloadCompleted();
				break;
			case 0:
			case 2:
				_currentLoadingScenePath = null;
				_preSceneActivationCallback = null;
				_onLoadCompleteCallback?.Invoke(arg1: false, null);
				_onLoadCompleteCallback = null;
				break;
			case 1:
				break;
			}
		}
	}

	public void CancelSceneLoad()
	{
		if (_currentLoadingScenePath != null)
		{
			_currentLoadingScenePath = null;
			_preSceneActivationCallback = null;
			_onLoadCompleteCallback = null;
			LoadingScreenManager.HideLoadingScreen(animated: true);
			SetProcess(enable: false);
		}
	}

	public void LoadScene(string scenePath, SceneLoadSettings settings, Action<Action> preActivation = null, Action<bool, LoadedSceneData> onComplete = null)
	{
		if (_currentLoadingScenePath == null)
		{
			GcManager.RequestCollectBlock(this);
			_currentLoadingScenePath = scenePath;
			_currentLoadingSceneSettings = settings;
			_preSceneActivationCallback = preActivation;
			_onLoadCompleteCallback = onComplete;
			if (settings.ShowLoadingScreen)
			{
				LoadingScreenManager.SetLoadingScreenTextVisible(!settings.HideLoadingScreenText);
				LoadingScreenManager.ShowLoadingScreen(animated: true, StartSceneLoad);
			}
			else
			{
				StartSceneLoad();
			}
		}
	}

	private void StartSceneLoad()
	{
		if (_currentLoadingSceneSettings.LoadAsync)
		{
			SetProcess(enable: true);
			ResourceLoader.LoadThreadedRequest(_currentLoadingScenePath, "", useSubThreads: false, ResourceLoader.CacheMode.Reuse);
		}
		else
		{
			ScenePreloadCompleted();
		}
	}

	private void ScenePreloadCompleted()
	{
		SetProcess(enable: false);
		if (_preSceneActivationCallback != null)
		{
			_preSceneActivationCallback?.Invoke(ActivateLoadedScene);
			_preSceneActivationCallback = null;
		}
		else
		{
			ActivateLoadedScene();
		}
	}

	public void ActivateLoadedScene()
	{
		if (_currentLoadingScenePath != null)
		{
			if (_currentLoadingSceneSettings.LoadMode == SceneLoadMode.Single)
			{
				UnloadAllScenes();
			}
			Node node = ((!_currentLoadingSceneSettings.LoadAsync) ? ResourceLoader.Load<PackedScene>(_currentLoadingScenePath, null, ResourceLoader.CacheMode.Reuse).Instantiate(PackedScene.GenEditState.Disabled) : ((PackedScene)ResourceLoader.LoadThreadedGet(_currentLoadingScenePath)).Instantiate(PackedScene.GenEditState.Disabled));
			LoadedSceneData loadedSceneData = new LoadedSceneData
			{
				Path = _currentLoadingScenePath,
				RootNode = node
			};
			_loadedScenes.Add(loadedSceneData);
			Action<bool, LoadedSceneData> onLoadCompleteCallback = _onLoadCompleteCallback;
			_currentLoadingScenePath = null;
			_onLoadCompleteCallback = null;
			World.AddChild(node, forceReadableName: false, InternalMode.Disabled);
			if (_currentLoadingSceneSettings.AutoHideLoadingScreen)
			{
				LoadingScreenManager.HideLoadingScreen(animated: true);
			}
			GcManager.ReleaseCollectBlock(this);
			onLoadCompleteCallback?.Invoke(arg1: true, loadedSceneData);
		}
	}

	public bool IsSceneLoaded(string path)
	{
		return GetLoadedScene(path) != null;
	}

	public LoadedSceneData GetLoadedScene(Node node)
	{
		foreach (LoadedSceneData loadedScene in _loadedScenes)
		{
			if (loadedScene.RootNode == node)
			{
				return loadedScene;
			}
		}
		return null;
	}

	public LoadedSceneData GetLoadedScene(string path)
	{
		foreach (LoadedSceneData loadedScene in _loadedScenes)
		{
			if (loadedScene.Path == path)
			{
				return loadedScene;
			}
		}
		return null;
	}

	public List<LoadedSceneData> GetLoadedScenes()
	{
		return _loadedScenes;
	}

	public void UnloadScene(LoadedSceneData sceneData)
	{
		_loadedScenes.Remove(sceneData);
		if (sceneData.RootNode.IsValid())
		{
			sceneData.RootNode.QueueFree();
		}
	}

	public void UnloadAllScenes()
	{
		for (int num = _loadedScenes.Count - 1; num >= 0; num--)
		{
			LoadedSceneData loadedSceneData = _loadedScenes[num];
			if (loadedSceneData.RootNode.IsValid())
			{
				loadedSceneData.RootNode.QueueFree();
			}
		}
		_loadedScenes.Clear();
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(8)
		{
			new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Process, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.CancelSceneLoad, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.StartSceneLoad, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ScenePreloadCompleted, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ActivateLoadedScene, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.IsSceneLoaded, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "path", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.UnloadAllScenes, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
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
		if (method == MethodName.CancelSceneLoad && args.Count == 0)
		{
			CancelSceneLoad();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.StartSceneLoad && args.Count == 0)
		{
			StartSceneLoad();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ScenePreloadCompleted && args.Count == 0)
		{
			ScenePreloadCompleted();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ActivateLoadedScene && args.Count == 0)
		{
			ActivateLoadedScene();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.IsSceneLoaded && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<bool>(IsSceneLoaded(VariantUtils.ConvertTo<string>(in args[0])));
			return true;
		}
		if (method == MethodName.UnloadAllScenes && args.Count == 0)
		{
			UnloadAllScenes();
			ret = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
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
		if (method == MethodName.CancelSceneLoad)
		{
			return true;
		}
		if (method == MethodName.StartSceneLoad)
		{
			return true;
		}
		if (method == MethodName.ScenePreloadCompleted)
		{
			return true;
		}
		if (method == MethodName.ActivateLoadedScene)
		{
			return true;
		}
		if (method == MethodName.IsSceneLoaded)
		{
			return true;
		}
		if (method == MethodName.UnloadAllScenes)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.LoadingScreenManager)
		{
			LoadingScreenManager = VariantUtils.ConvertTo<LoadingScreenManager>(in value);
			return true;
		}
		if (name == PropertyName.World)
		{
			World = VariantUtils.ConvertTo<Node>(in value);
			return true;
		}
		if (name == PropertyName._currentLoadingScenePath)
		{
			_currentLoadingScenePath = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.LoadingScreenManager)
		{
			value = VariantUtils.CreateFrom(in LoadingScreenManager);
			return true;
		}
		if (name == PropertyName.World)
		{
			value = VariantUtils.CreateFrom(in World);
			return true;
		}
		if (name == PropertyName._currentLoadingScenePath)
		{
			value = VariantUtils.CreateFrom(in _currentLoadingScenePath);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Nil, "Mappings", PropertyHint.None, "", PropertyUsageFlags.Group, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.LoadingScreenManager, PropertyHint.NodeType, "LoadingScreenManager", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.World, PropertyHint.NodeType, "Node", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.String, PropertyName._currentLoadingScenePath, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.LoadingScreenManager, Variant.From(in LoadingScreenManager));
		info.AddProperty(PropertyName.World, Variant.From(in World));
		info.AddProperty(PropertyName._currentLoadingScenePath, Variant.From(in _currentLoadingScenePath));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.LoadingScreenManager, out var value))
		{
			LoadingScreenManager = value.As<LoadingScreenManager>();
		}
		if (info.TryGetProperty(PropertyName.World, out var value2))
		{
			World = value2.As<Node>();
		}
		if (info.TryGetProperty(PropertyName._currentLoadingScenePath, out var value3))
		{
			_currentLoadingScenePath = value3.As<string>();
		}
	}
}
