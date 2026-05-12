using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/helper/Preloader.cs")]
public class Preloader : Node
{
	public new class MethodName : Node.MethodName
	{
		public new static readonly StringName _Ready = "_Ready";

		public static readonly StringName QueueFreeNextFrame = "QueueFreeNextFrame";

		public static readonly StringName SkipPreload = "SkipPreload";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName IsPreloadTriggered = "IsPreloadTriggered";

		public static readonly StringName IsPreloadCompleted = "IsPreloadCompleted";

		public static readonly StringName AutoPrespawn = "AutoPrespawn";

		public static readonly StringName AddPrefabsToScene = "AddPrefabsToScene";

		public static readonly StringName QueueFreeAfterPreload = "QueueFreeAfterPreload";

		public static readonly StringName QueueFreeFrameDelay = "QueueFreeFrameDelay";

		public static readonly StringName Prefabs = "Prefabs";

		public static readonly StringName PrefabParent = "PrefabParent";

		public static readonly StringName AudioStreamsConfig = "AudioStreamsConfig";

		public static readonly StringName AudioPlayer = "AudioPlayer";
	}

	public new class SignalName : Node.SignalName
	{
	}

	public static Preloader Instance;

	[Export(PropertyHint.None, "")]
	public bool AutoPrespawn = true;

	[Export(PropertyHint.None, "")]
	public bool AddPrefabsToScene = true;

	[Export(PropertyHint.None, "")]
	public bool QueueFreeAfterPreload = true;

	[Export(PropertyHint.None, "")]
	public ulong QueueFreeFrameDelay = 1uL;

	[ExportGroup("Prefabs", "")]
	[Export(PropertyHint.None, "")]
	public PackedScene[] Prefabs;

	[Export(PropertyHint.None, "")]
	public Node3D PrefabParent;

	[ExportGroup("Audio", "")]
	[Export(PropertyHint.None, "")]
	public AudioStreamsPreloadConfig AudioStreamsConfig;

	[Export(PropertyHint.None, "")]
	public AudioStreamPlayer AudioPlayer;

	public bool IsPreloadTriggered { get; private set; }

	public bool IsPreloadCompleted { get; private set; }

	public override void _Ready()
	{
		base._Ready();
		Instance = this;
		if (SkipPreload())
		{
			Network.PrefabManager.EnsureDataIsLoaded();
			IsPreloadTriggered = true;
			IsPreloadCompleted = true;
		}
		else if (AutoPrespawn)
		{
			Execute();
		}
	}

	public void Execute(Action onComplete = null)
	{
		if (IsPreloadTriggered)
		{
			onComplete?.Invoke();
			return;
		}
		IsPreloadTriggered = true;
		try
		{
			Log.Always($"Start preloading at frame: {Engine.GetFramesDrawn()}", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\scripts\\helper\\Preloader.cs", 63);
			GcManager.RequestCollectBlock(this);
			FrameBudgetTaskRunner.AssetLoader.Add(GameplayTags.PreloadAll);
			Network.PrefabManager.PreloadData(prespawnPrefabs: true, delegate
			{
				PrespawnAllPrefabs(delegate
				{
					PreloadAllAudioClips(delegate
					{
						IsPreloadCompleted = true;
						GcManager.ReleaseCollectBlock(this);
						if (QueueFreeAfterPreload)
						{
							QueueFreeNextFrame();
						}
						Log.Always($"End preloading at frame: {Engine.GetFramesDrawn()}", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\scripts\\helper\\Preloader.cs", 78);
						onComplete?.Invoke();
					});
				});
			});
		}
		catch
		{
			IsPreloadCompleted = true;
			GcManager.ReleaseCollectBlock(this);
			onComplete?.Invoke();
		}
	}

	private void PrespawnAllPrefabs(Action onComplete)
	{
		if (Prefabs == null || Prefabs.Length == 0 || !PrefabParent.IsValid())
		{
			onComplete?.Invoke();
			return;
		}
		PackedScene[] prefabs = Prefabs;
		foreach (PackedScene prefab in prefabs)
		{
			if (!prefab.IsValid())
			{
				continue;
			}
			FrameBudgetTaskRunner.AssetLoader.Add(delegate
			{
				LifecycleHelper.BlockAllNotifications = true;
				try
				{
					Node node = prefab.Instantiate(PackedScene.GenEditState.Disabled);
					if (!node.IsValid())
					{
						return;
					}
					if (AddPrefabsToScene)
					{
						PrefabParent.AddChild(node, forceReadableName: false, InternalMode.Disabled);
						if (!QueueFreeAfterPreload)
						{
							node.QueueFree();
						}
					}
					else
					{
						node.Free();
					}
				}
				catch
				{
				}
				LifecycleHelper.BlockAllNotifications = false;
			});
		}
		FrameBudgetTaskRunner.AssetLoader.Add(delegate
		{
			if (!QueueFreeAfterPreload)
			{
				PrefabParent.QueueFree();
			}
			onComplete?.Invoke();
		});
	}

	private void PreloadAllAudioClips(Action onComplete = null)
	{
		if (AudioStreamsConfig.IsValid() && AudioPlayer.IsValid())
		{
			AudioStreamsConfig.PreloadAllAudioClips(AudioPlayer, onComplete);
			if (!QueueFreeAfterPreload)
			{
				AudioPlayer.QueueFree();
			}
		}
	}

	private void QueueFreeNextFrame()
	{
		WaitFrameJob.Create(delegate
		{
			if (this.IsValid())
			{
				QueueFree();
			}
		}, QueueFreeFrameDelay);
	}

	private static bool SkipPreload()
	{
		RenderingDevice renderingDevice = RenderingServer.GetRenderingDevice();
		if (renderingDevice == null)
		{
			return true;
		}
		string deviceVendorName = renderingDevice.GetDeviceVendorName();
		if (!string.IsNullOrEmpty(deviceVendorName) && deviceVendorName.Contains("Intel", StringComparison.OrdinalIgnoreCase))
		{
			Log.Always("Skipping preload on Intel GPU", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\scripts\\helper\\Preloader.cs", 177);
			return true;
		}
		return SystemArguments.HasFlag("--qh-skip-preload");
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(3)
		{
			new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.QueueFreeNextFrame, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SkipPreload, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, null, null)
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
		if (method == MethodName.QueueFreeNextFrame && args.Count == 0)
		{
			QueueFreeNextFrame();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SkipPreload && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<bool>(SkipPreload());
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool InvokeGodotClassStaticMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.SkipPreload && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<bool>(SkipPreload());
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
		if (method == MethodName.QueueFreeNextFrame)
		{
			return true;
		}
		if (method == MethodName.SkipPreload)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.IsPreloadTriggered)
		{
			IsPreloadTriggered = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.IsPreloadCompleted)
		{
			IsPreloadCompleted = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.AutoPrespawn)
		{
			AutoPrespawn = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.AddPrefabsToScene)
		{
			AddPrefabsToScene = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.QueueFreeAfterPreload)
		{
			QueueFreeAfterPreload = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.QueueFreeFrameDelay)
		{
			QueueFreeFrameDelay = VariantUtils.ConvertTo<ulong>(in value);
			return true;
		}
		if (name == PropertyName.Prefabs)
		{
			Prefabs = VariantUtils.ConvertToSystemArrayOfGodotObject<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.PrefabParent)
		{
			PrefabParent = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.AudioStreamsConfig)
		{
			AudioStreamsConfig = VariantUtils.ConvertTo<AudioStreamsPreloadConfig>(in value);
			return true;
		}
		if (name == PropertyName.AudioPlayer)
		{
			AudioPlayer = VariantUtils.ConvertTo<AudioStreamPlayer>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		bool from;
		if (name == PropertyName.IsPreloadTriggered)
		{
			from = IsPreloadTriggered;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == PropertyName.IsPreloadCompleted)
		{
			from = IsPreloadCompleted;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == PropertyName.AutoPrespawn)
		{
			value = VariantUtils.CreateFrom(in AutoPrespawn);
			return true;
		}
		if (name == PropertyName.AddPrefabsToScene)
		{
			value = VariantUtils.CreateFrom(in AddPrefabsToScene);
			return true;
		}
		if (name == PropertyName.QueueFreeAfterPreload)
		{
			value = VariantUtils.CreateFrom(in QueueFreeAfterPreload);
			return true;
		}
		if (name == PropertyName.QueueFreeFrameDelay)
		{
			value = VariantUtils.CreateFrom(in QueueFreeFrameDelay);
			return true;
		}
		if (name == PropertyName.Prefabs)
		{
			GodotObject[] prefabs = Prefabs;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(prefabs);
			return true;
		}
		if (name == PropertyName.PrefabParent)
		{
			value = VariantUtils.CreateFrom(in PrefabParent);
			return true;
		}
		if (name == PropertyName.AudioStreamsConfig)
		{
			value = VariantUtils.CreateFrom(in AudioStreamsConfig);
			return true;
		}
		if (name == PropertyName.AudioPlayer)
		{
			value = VariantUtils.CreateFrom(in AudioPlayer);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Bool, PropertyName.AutoPrespawn, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.AddPrefabsToScene, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.QueueFreeAfterPreload, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.QueueFreeFrameDelay, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Nil, "Prefabs", PropertyHint.None, "", PropertyUsageFlags.Group, exported: true),
			new PropertyInfo(Variant.Type.Array, PropertyName.Prefabs, PropertyHint.TypeString, "24/17:PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.PrefabParent, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Nil, "Audio", PropertyHint.None, "", PropertyUsageFlags.Group, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.AudioStreamsConfig, PropertyHint.ResourceType, "AudioStreamsPreloadConfig", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.AudioPlayer, PropertyHint.NodeType, "AudioStreamPlayer", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.IsPreloadTriggered, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName.IsPreloadCompleted, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.IsPreloadTriggered, Variant.From<bool>(IsPreloadTriggered));
		info.AddProperty(PropertyName.IsPreloadCompleted, Variant.From<bool>(IsPreloadCompleted));
		info.AddProperty(PropertyName.AutoPrespawn, Variant.From(in AutoPrespawn));
		info.AddProperty(PropertyName.AddPrefabsToScene, Variant.From(in AddPrefabsToScene));
		info.AddProperty(PropertyName.QueueFreeAfterPreload, Variant.From(in QueueFreeAfterPreload));
		info.AddProperty(PropertyName.QueueFreeFrameDelay, Variant.From(in QueueFreeFrameDelay));
		StringName prefabs = PropertyName.Prefabs;
		GodotObject[] prefabs2 = Prefabs;
		info.AddProperty(prefabs, Variant.CreateFrom(prefabs2));
		info.AddProperty(PropertyName.PrefabParent, Variant.From(in PrefabParent));
		info.AddProperty(PropertyName.AudioStreamsConfig, Variant.From(in AudioStreamsConfig));
		info.AddProperty(PropertyName.AudioPlayer, Variant.From(in AudioPlayer));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.IsPreloadTriggered, out var value))
		{
			IsPreloadTriggered = value.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.IsPreloadCompleted, out var value2))
		{
			IsPreloadCompleted = value2.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.AutoPrespawn, out var value3))
		{
			AutoPrespawn = value3.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.AddPrefabsToScene, out var value4))
		{
			AddPrefabsToScene = value4.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.QueueFreeAfterPreload, out var value5))
		{
			QueueFreeAfterPreload = value5.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.QueueFreeFrameDelay, out var value6))
		{
			QueueFreeFrameDelay = value6.As<ulong>();
		}
		if (info.TryGetProperty(PropertyName.Prefabs, out var value7))
		{
			Prefabs = value7.AsGodotObjectArray<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.PrefabParent, out var value8))
		{
			PrefabParent = value8.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.AudioStreamsConfig, out var value9))
		{
			AudioStreamsConfig = value9.As<AudioStreamsPreloadConfig>();
		}
		if (info.TryGetProperty(PropertyName.AudioPlayer, out var value10))
		{
			AudioPlayer = value10.As<AudioStreamPlayer>();
		}
	}
}
