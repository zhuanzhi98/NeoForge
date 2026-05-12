using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/manager/CustomGameManager.cs")]
public class CustomGameManager : Node, ILifecycleHandler
{
	public struct CustomGameSettingsNetworkEvent : INetworkEvent, ISerializationCallbackReceiver
	{
		public Dictionary<CustomGameSettings, int> Settings;

		public string FixedSeedString;

		public override string ToString()
		{
			return $"CustomGameSettingsNetworkEvent, Count: {Settings?.Count}";
		}

		public void Serialize(ByteBufferWriter writer)
		{
			if (Settings == null)
			{
				writer.Write(0u);
			}
			writer.WritePackedUInt32((uint)Settings.Count);
			foreach (KeyValuePair<CustomGameSettings, int> setting in Settings)
			{
				writer.WritePackedUInt32((uint)setting.Key);
				writer.WritePackedUInt32((uint)setting.Value);
			}
			writer.Write(FixedSeedString);
		}

		public void Deserialize(ByteBufferReader reader)
		{
			uint num = reader.ReadPackedUInt32();
			if (Settings == null)
			{
				Settings = new Dictionary<CustomGameSettings, int>();
			}
			for (int i = 0; i < num; i++)
			{
				uint key = reader.ReadPackedUInt32();
				uint value = reader.ReadPackedUInt32();
				Settings[(CustomGameSettings)key] = (int)value;
			}
			FixedSeedString = reader.ReadString();
		}
	}

	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnEnterTree = "OnEnterTree";

		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName OnPlayerJoined = "OnPlayerJoined";

		public static readonly StringName OnPostLevelLoad = "OnPostLevelLoad";

		public static readonly StringName IsActive = "IsActive";

		public static readonly StringName SetSetting = "SetSetting";

		public static readonly StringName ClearSetting = "ClearSetting";

		public static readonly StringName ClearSettings = "ClearSettings";

		public static readonly StringName ApplyPreset = "ApplyPreset";

		public static readonly StringName GetGameSettingsIntRaw = "GetGameSettingsIntRaw";

		public static readonly StringName GetGameSettingsForMaterial = "GetGameSettingsForMaterial";

		public static readonly StringName ConvertMaterial = "ConvertMaterial";

		public static readonly StringName OnUpdate = "OnUpdate";

		public static readonly StringName SendNetworkUpdate = "SendNetworkUpdate";

		public new static readonly StringName _Notification = "_Notification";

		public static readonly StringName WriteToFile = "WriteToFile";

		public static readonly StringName CreateUserDataDirectory = "CreateUserDataDirectory";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName Presets = "Presets";

		public static readonly StringName FixedSeedString = "FixedSeedString";

		public static readonly StringName _networkDirty = "_networkDirty";
	}

	public new class SignalName : Node.SignalName
	{
	}

	public static CustomGameManager Instance;

	[Export(PropertyHint.None, "")]
	public CustomGamePreset[] Presets;

	public static float LowGravity = 4.9f;

	public static float HighFrequencyMultiplier = 3f;

	public static float LowFrequencyMultiplier = 0.25f;

	public static float HighSpeedPickaxeCooldownMultiplier = 0.5f;

	public static float HighSpeedPickaxeAnimationSpeedScale = 2f;

	public static float WormFrequencySpawnIntervalLowMultiplier = 3f;

	public static float WormFrequencySpawnIntervalHighMultiplier = 0.5f;

	public static float WormFrequencyChanceLowMultiplier = 0.5f;

	public static float WormFrequencyChanceHighMultiplier = 2f;

	public static float BiomeLengthMultiplierVeryShort = 0.3f;

	public static float BiomeLengthMultiplierShort = 0.5f;

	public static float BiomeLengthMultiplierLong = 2f;

	public static float BiomeLengthMultiplierVeryLong = 3f;

	public static float FallDamageLowMultiplier = 0.5f;

	public static float FallDamageHighMultiplier = 2f;

	private static string _cachedUserDataPath;

	public Dictionary<CustomGameSettings, int> Settings = new Dictionary<CustomGameSettings, int>();

	public string FixedSeedString = "";

	public Action OnSettingsChanged;

	public Action OnSingleSettingChanged;

	private bool _networkDirty;

	private static readonly JsonSerializerOptions JsonSerializerOptions = new JsonSerializerOptions
	{
		WriteIndented = true
	};

	public void OnEnterTree()
	{
		Instance = this;
		CustomGameManagerJsonFormat customGameManagerJsonFormat = ReadFromFile();
		if (customGameManagerJsonFormat != null && customGameManagerJsonFormat.Settings != null)
		{
			Settings = customGameManagerJsonFormat.Settings;
			FixedSeedString = customGameManagerJsonFormat.FixedSeedString;
		}
		else
		{
			Settings = new Dictionary<CustomGameSettings, int>();
			FixedSeedString = "";
		}
	}

	public void OnStart()
	{
		LevelManager instance = LevelManager.Instance;
		instance.OnPostLevelLoad = (Action)Delegate.Combine(instance.OnPostLevelLoad, new Action(OnPostLevelLoad));
		PlayerManager.OnPlayerJoined = (Action<Player>)Delegate.Combine(PlayerManager.OnPlayerJoined, new Action<Player>(OnPlayerJoined));
		Network.EventManager.OnNetworkEventReceived += EventManagerOnOnNetworkEventReceived;
		OnPostLevelLoad();
	}

	public void OnDestroy()
	{
		LevelManager instance = LevelManager.Instance;
		instance.OnPostLevelLoad = (Action)Delegate.Remove(instance.OnPostLevelLoad, new Action(OnPostLevelLoad));
		PlayerManager.OnPlayerJoined = (Action<Player>)Delegate.Remove(PlayerManager.OnPlayerJoined, new Action<Player>(OnPlayerJoined));
		Network.EventManager.OnNetworkEventReceived -= EventManagerOnOnNetworkEventReceived;
	}

	private void EventManagerOnOnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 151)
		{
			CustomGameSettingsNetworkEvent customGameSettingsNetworkEvent = eventData.GetEvent<CustomGameSettingsNetworkEvent>();
			if (customGameSettingsNetworkEvent.Settings != null)
			{
				Settings = customGameSettingsNetworkEvent.Settings;
				FixedSeedString = customGameSettingsNetworkEvent.FixedSeedString;
				OnSettingsChanged?.Invoke();
			}
		}
	}

	private void OnPlayerJoined(Player obj)
	{
		if (obj != Player.LocalPlayer && LevelManager.Instance.IsValid() && LevelManager.Instance.NetworkComponent.HasAuthority())
		{
			SendNetworkUpdate();
		}
	}

	private void OnPostLevelLoad()
	{
		if (this.IsValid() && WorldEntity.Instance.IsValid())
		{
			float num = (GetGameSettings(CustomGameSettings.LowGravity, defaultValue: false) ? LowGravity : 9.8f);
			PhysicsServer3D.AreaSetParam(WorldEntity.Instance.GetWorld3D().Space, PhysicsServer3D.AreaParameter.Gravity, num);
		}
	}

	public static bool IsActive()
	{
		if (WorldEntity.Instance.IsValid() && !WorldEntity.Instance.IsHub && GameModeManager.Instance.IsValid())
		{
			GameModeBaseConfig currentMode = GameModeManager.Instance.GetCurrentMode();
			if (currentMode.IsValid() && currentMode.ModeType == GameModeType.Custom)
			{
				return true;
			}
		}
		return false;
	}

	public void SetSetting(CustomGameSettings setting, int value, bool notify = true)
	{
		Settings[setting] = value;
		if (notify)
		{
			OnSingleSettingChanged?.Invoke();
		}
		_networkDirty = true;
	}

	public void ClearSetting(CustomGameSettings setting)
	{
		Settings.Remove(setting);
		OnSingleSettingChanged?.Invoke();
		_networkDirty = true;
	}

	public void ClearSettings(bool notify = true)
	{
		Settings.Clear();
		if (notify)
		{
			OnSettingsChanged?.Invoke();
		}
		_networkDirty = true;
	}

	public void ApplyPreset(CustomGamePreset preset)
	{
		ClearSettings(notify: false);
		if (!preset.Settings.IsNullOrEmpty())
		{
			CustomGamePresetEntry[] settings = preset.Settings;
			foreach (CustomGamePresetEntry customGamePresetEntry in settings)
			{
				Settings[customGamePresetEntry.Setting] = customGamePresetEntry.Value;
			}
		}
		FixedSeedString = "";
		OnSettingsChanged?.Invoke();
		_networkDirty = true;
	}

	public static T GetGameSettings<T>(CustomGameSettings settings, T defaultValue)
	{
		if (!Instance.IsValid())
		{
			return defaultValue;
		}
		if (!IsActive())
		{
			return defaultValue;
		}
		if (Instance.Settings.TryGetValue(settings, out var value))
		{
			Type typeFromHandle = typeof(T);
			if (typeFromHandle.IsEnum)
			{
				return (T)Enum.ToObject(typeFromHandle, value);
			}
			if (typeFromHandle == typeof(float))
			{
				return (T)(object)((float)value / 100f);
			}
			if (typeFromHandle == typeof(double))
			{
				return (T)(object)value;
			}
			if (typeFromHandle == typeof(bool))
			{
				return (T)(object)(value == 1);
			}
			if (typeFromHandle == typeof(int))
			{
				return (T)(object)value;
			}
		}
		return defaultValue;
	}

	public static int GetGameSettingsIntRaw(CustomGameSettings settings, int defaultValue)
	{
		if (!Instance.IsValid())
		{
			return defaultValue;
		}
		if (Instance.Settings.TryGetValue(settings, out var value))
		{
			return value;
		}
		return defaultValue;
	}

	public static CustomGameSettings GetGameSettingsForMaterial(byte materialId)
	{
		return (CustomGameSettings)(400 + materialId);
	}

	public static byte ConvertMaterial(byte materialId)
	{
		if (!Instance.IsValid())
		{
			return materialId;
		}
		if (!IsActive())
		{
			return materialId;
		}
		if (Instance.Settings.TryGetValue(GetGameSettingsForMaterial(materialId), out var value))
		{
			return (byte)value;
		}
		return materialId;
	}

	public void OnUpdate(double delta)
	{
		if (LevelManager.Instance.IsValid() && LevelManager.Instance.NetworkComponent.HasAuthority() && _networkDirty)
		{
			SendNetworkUpdate();
			_networkDirty = false;
		}
	}

	private void SendNetworkUpdate()
	{
		if (LevelManager.Instance.IsValid() && LevelManager.Instance.NetworkComponent.HasAuthority())
		{
			CustomGameSettingsNetworkEvent networkEvent = new CustomGameSettingsNetworkEvent
			{
				Settings = Settings,
				FixedSeedString = FixedSeedString
			};
			Network.EventManager.SendEvent(151, networkEvent, NetworkMessageSendOption.Reliable, "Constants.EventIdUpdateCustomGameSettings");
		}
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	public bool WriteToFile(string fileName = "custom_game_mode")
	{
		CreateUserDataDirectory();
		try
		{
			using FileAccess fileAccess = FileAccess.Open(_cachedUserDataPath + "/" + fileName + ".json", FileAccess.ModeFlags.Write);
			if (fileAccess == null)
			{
				return false;
			}
			string text = JsonSerializer.Serialize(new CustomGameManagerJsonFormat
			{
				Settings = Settings,
				FixedSeedString = FixedSeedString
			}, JsonSerializerOptions);
			if (string.IsNullOrEmpty(text))
			{
				return false;
			}
			fileAccess.StoreString(text);
			fileAccess.Flush();
			return true;
		}
		catch
		{
			return false;
		}
	}

	public CustomGameManagerJsonFormat ReadFromFile(string fileName = "custom_game_mode")
	{
		CreateUserDataDirectory();
		try
		{
			using FileAccess fileAccess = FileAccess.Open(_cachedUserDataPath + "/" + fileName + ".json", FileAccess.ModeFlags.Read);
			if (fileAccess == null)
			{
				return null;
			}
			string asText = fileAccess.GetAsText();
			if (string.IsNullOrEmpty(asText))
			{
				return null;
			}
			CustomGameManagerJsonFormat customGameManagerJsonFormat = JsonSerializer.Deserialize<CustomGameManagerJsonFormat>(asText);
			if (customGameManagerJsonFormat == null)
			{
				return null;
			}
			return customGameManagerJsonFormat;
		}
		catch
		{
			return null;
		}
	}

	private void CreateUserDataDirectory()
	{
		try
		{
			if (string.IsNullOrEmpty(_cachedUserDataPath))
			{
				_cachedUserDataPath = Game.Platform.GetUserDataPath() + "/custom_games";
				if (!DirAccess.DirExistsAbsolute(_cachedUserDataPath))
				{
					DirAccess.MakeDirAbsolute(_cachedUserDataPath);
				}
			}
		}
		catch
		{
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(18)
		{
			new MethodInfo(MethodName.OnEnterTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnPlayerJoined, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "obj", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("RigidBody3D"), exported: false)
			}, null),
			new MethodInfo(MethodName.OnPostLevelLoad, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.IsActive, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, null, null),
			new MethodInfo(MethodName.SetSetting, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "setting", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "value", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "notify", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.ClearSetting, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "setting", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.ClearSettings, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "notify", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.ApplyPreset, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "preset", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false)
			}, null),
			new MethodInfo(MethodName.GetGameSettingsIntRaw, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "settings", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "defaultValue", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.GetGameSettingsForMaterial, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "materialId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.ConvertMaterial, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "materialId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.OnUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SendNetworkUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Notification, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "what", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.WriteToFile, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "fileName", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.CreateUserDataDirectory, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.OnEnterTree && args.Count == 0)
		{
			OnEnterTree();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnStart && args.Count == 0)
		{
			OnStart();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnDestroy && args.Count == 0)
		{
			OnDestroy();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnPlayerJoined && args.Count == 1)
		{
			OnPlayerJoined(VariantUtils.ConvertTo<Player>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnPostLevelLoad && args.Count == 0)
		{
			OnPostLevelLoad();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.IsActive && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<bool>(IsActive());
			return true;
		}
		if (method == MethodName.SetSetting && args.Count == 3)
		{
			SetSetting(VariantUtils.ConvertTo<CustomGameSettings>(in args[0]), VariantUtils.ConvertTo<int>(in args[1]), VariantUtils.ConvertTo<bool>(in args[2]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ClearSetting && args.Count == 1)
		{
			ClearSetting(VariantUtils.ConvertTo<CustomGameSettings>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ClearSettings && args.Count == 1)
		{
			ClearSettings(VariantUtils.ConvertTo<bool>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ApplyPreset && args.Count == 1)
		{
			ApplyPreset(VariantUtils.ConvertTo<CustomGamePreset>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GetGameSettingsIntRaw && args.Count == 2)
		{
			ret = VariantUtils.CreateFrom<int>(GetGameSettingsIntRaw(VariantUtils.ConvertTo<CustomGameSettings>(in args[0]), VariantUtils.ConvertTo<int>(in args[1])));
			return true;
		}
		if (method == MethodName.GetGameSettingsForMaterial && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<CustomGameSettings>(GetGameSettingsForMaterial(VariantUtils.ConvertTo<byte>(in args[0])));
			return true;
		}
		if (method == MethodName.ConvertMaterial && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<byte>(ConvertMaterial(VariantUtils.ConvertTo<byte>(in args[0])));
			return true;
		}
		if (method == MethodName.OnUpdate && args.Count == 1)
		{
			OnUpdate(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SendNetworkUpdate && args.Count == 0)
		{
			SendNetworkUpdate();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._Notification && args.Count == 1)
		{
			_Notification(VariantUtils.ConvertTo<int>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.WriteToFile && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<bool>(WriteToFile(VariantUtils.ConvertTo<string>(in args[0])));
			return true;
		}
		if (method == MethodName.CreateUserDataDirectory && args.Count == 0)
		{
			CreateUserDataDirectory();
			ret = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool InvokeGodotClassStaticMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.IsActive && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<bool>(IsActive());
			return true;
		}
		if (method == MethodName.GetGameSettingsIntRaw && args.Count == 2)
		{
			ret = VariantUtils.CreateFrom<int>(GetGameSettingsIntRaw(VariantUtils.ConvertTo<CustomGameSettings>(in args[0]), VariantUtils.ConvertTo<int>(in args[1])));
			return true;
		}
		if (method == MethodName.GetGameSettingsForMaterial && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<CustomGameSettings>(GetGameSettingsForMaterial(VariantUtils.ConvertTo<byte>(in args[0])));
			return true;
		}
		if (method == MethodName.ConvertMaterial && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<byte>(ConvertMaterial(VariantUtils.ConvertTo<byte>(in args[0])));
			return true;
		}
		ret = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName.OnEnterTree)
		{
			return true;
		}
		if (method == MethodName.OnStart)
		{
			return true;
		}
		if (method == MethodName.OnDestroy)
		{
			return true;
		}
		if (method == MethodName.OnPlayerJoined)
		{
			return true;
		}
		if (method == MethodName.OnPostLevelLoad)
		{
			return true;
		}
		if (method == MethodName.IsActive)
		{
			return true;
		}
		if (method == MethodName.SetSetting)
		{
			return true;
		}
		if (method == MethodName.ClearSetting)
		{
			return true;
		}
		if (method == MethodName.ClearSettings)
		{
			return true;
		}
		if (method == MethodName.ApplyPreset)
		{
			return true;
		}
		if (method == MethodName.GetGameSettingsIntRaw)
		{
			return true;
		}
		if (method == MethodName.GetGameSettingsForMaterial)
		{
			return true;
		}
		if (method == MethodName.ConvertMaterial)
		{
			return true;
		}
		if (method == MethodName.OnUpdate)
		{
			return true;
		}
		if (method == MethodName.SendNetworkUpdate)
		{
			return true;
		}
		if (method == MethodName._Notification)
		{
			return true;
		}
		if (method == MethodName.WriteToFile)
		{
			return true;
		}
		if (method == MethodName.CreateUserDataDirectory)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.Presets)
		{
			Presets = VariantUtils.ConvertToSystemArrayOfGodotObject<CustomGamePreset>(in value);
			return true;
		}
		if (name == PropertyName.FixedSeedString)
		{
			FixedSeedString = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == PropertyName._networkDirty)
		{
			_networkDirty = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Presets)
		{
			GodotObject[] presets = Presets;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(presets);
			return true;
		}
		if (name == PropertyName.FixedSeedString)
		{
			value = VariantUtils.CreateFrom(in FixedSeedString);
			return true;
		}
		if (name == PropertyName._networkDirty)
		{
			value = VariantUtils.CreateFrom(in _networkDirty);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Array, PropertyName.Presets, PropertyHint.TypeString, "24/17:CustomGamePreset", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.String, PropertyName.FixedSeedString, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName._networkDirty, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		StringName presets = PropertyName.Presets;
		GodotObject[] presets2 = Presets;
		info.AddProperty(presets, Variant.CreateFrom(presets2));
		info.AddProperty(PropertyName.FixedSeedString, Variant.From(in FixedSeedString));
		info.AddProperty(PropertyName._networkDirty, Variant.From(in _networkDirty));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Presets, out var value))
		{
			Presets = value.AsGodotObjectArray<CustomGamePreset>();
		}
		if (info.TryGetProperty(PropertyName.FixedSeedString, out var value2))
		{
			FixedSeedString = value2.As<string>();
		}
		if (info.TryGetProperty(PropertyName._networkDirty, out var value3))
		{
			_networkDirty = value3.As<bool>();
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public LifecycleUpdateType GetUpdateType()
	{
		return LifecycleUpdateType.Update;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ProcessNotification(int what)
	{
		LifecycleHelper.ProcessNotification(this, this, what);
	}
}
