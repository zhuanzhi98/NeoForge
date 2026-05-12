using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Text.Json;
using Godot;
using Godot.Bridge;
using Godot.Collections;
using Godot.NativeInterop;

[ScriptPath("res://addons/tdd_shared_code/localization/LocalizationManager.cs")]
public class LocalizationManager : Node
{
	public delegate void LocaleChanged(string locale);

	public new class MethodName : Node.MethodName
	{
		public new static readonly StringName _Ready = "_Ready";

		public new static readonly StringName _Notification = "_Notification";

		public static readonly StringName LoadUserLocalizations = "LoadUserLocalizations";

		public static readonly StringName IsLocaleAvailable = "IsLocaleAvailable";

		public static readonly StringName GetIndexOfLocale = "GetIndexOfLocale";

		public static readonly StringName GetLocaleForIndex = "GetLocaleForIndex";

		public static readonly StringName GetComputerLanguage = "GetComputerLanguage";

		public static readonly StringName CreateUserDataDirectory = "CreateUserDataDirectory";

		public static readonly StringName LoadJsonFiles = "LoadJsonFiles";

		public static readonly StringName UpdateAvailableLocales = "UpdateAvailableLocales";

		public static readonly StringName CreateTemplateJsonFile = "CreateTemplateJsonFile";

		public static readonly StringName GetUserLanguageName = "GetUserLanguageName";

		public static readonly StringName GetFirstValidString = "GetFirstValidString";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName _cachedUserDataPath = "_cachedUserDataPath";
	}

	public new class SignalName : Node.SignalName
	{
	}

	public const string DEBUG_LOCALE = "debug";

	public const string VALIDATE_LOCALE = "validate";

	public const string USER_LOCALE_PREFIX = "zuser";

	public static LocalizationManager Instance;

	public static string OverrideOsLocale;

	private string _cachedUserDataPath;

	private readonly System.Collections.Generic.Dictionary<string, string> _userLanguageNames = new System.Collections.Generic.Dictionary<string, string>();

	public List<string> AvailableLocales { get; } = new List<string>();

	public static event LocaleChanged OnLocalChanged;

	public override void _Ready()
	{
		base._Ready();
		Instance = this;
	}

	public override void _Notification(int what)
	{
		base._Notification(what);
		if ((long)what == 2010)
		{
			LocalizationManager.OnLocalChanged?.Invoke(TranslationServer.GetLocale());
		}
	}

	public void LoadUserLocalizations()
	{
		if (Game.Config.AllowUserLocalization && Game.Platform.IsSupportingDirectFileAccess())
		{
			CreateUserDataDirectory();
			CreateTemplateJsonFile();
			LoadJsonFiles();
		}
		UpdateAvailableLocales();
	}

	public bool IsLocaleAvailable(string locale)
	{
		return AvailableLocales.Contains(locale);
	}

	public int GetIndexOfLocale(string locale)
	{
		for (int i = 0; i < AvailableLocales.Count; i++)
		{
			if (AvailableLocales[i].Equals(locale))
			{
				return i;
			}
		}
		return 0;
	}

	public string GetLocaleForIndex(int index)
	{
		if (index < 0 || index >= AvailableLocales.Count)
		{
			return "en";
		}
		return AvailableLocales[index];
	}

	public static string GetComputerLanguage()
	{
		if (string.IsNullOrEmpty(OverrideOsLocale))
		{
			return OS.GetLocaleLanguage();
		}
		return OverrideOsLocale;
	}

	private void CreateUserDataDirectory()
	{
		try
		{
			if (string.IsNullOrEmpty(_cachedUserDataPath))
			{
				string userDataPath = Game.Platform.GetUserDataPath();
				_cachedUserDataPath = userDataPath + "/localization";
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

	private void LoadJsonFiles()
	{
		try
		{
			using DirAccess dirAccess = DirAccess.Open(_cachedUserDataPath);
			dirAccess.ListDirBegin();
			string next = dirAccess.GetNext();
			while (!string.IsNullOrEmpty(next))
			{
				try
				{
					if (dirAccess.CurrentIsDir() || !next.EndsWith(".json"))
					{
						next = dirAccess.GetNext();
						continue;
					}
					string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(next);
					if (fileNameWithoutExtension.StartsWith("_"))
					{
						next = dirAccess.GetNext();
						continue;
					}
					using Godot.FileAccess fileAccess = Godot.FileAccess.Open(_cachedUserDataPath + "/" + next, Godot.FileAccess.ModeFlags.Read);
					if (fileAccess == null)
					{
						next = dirAccess.GetNext();
						continue;
					}
					string text = "zuser" + fileNameWithoutExtension;
					System.Collections.Generic.Dictionary<string, string>? dictionary = JsonSerializer.Deserialize(fileAccess.GetAsText(), LocalizationSourceGenerationContext.Default.DictionaryStringString);
					Translation translation = new Translation
					{
						Locale = text
					};
					foreach (KeyValuePair<string, string> item in dictionary)
					{
						translation.AddMessage(new StringName(item.Key), new StringName(item.Value));
					}
					TranslationServer.AddTranslation(translation);
					_userLanguageNames[text] = fileNameWithoutExtension;
					next = dirAccess.GetNext();
				}
				catch (Exception)
				{
				}
			}
			dirAccess.ListDirEnd();
		}
		catch (Exception)
		{
		}
	}

	private void UpdateAvailableLocales()
	{
		AvailableLocales.Clear();
		AvailableLocales.Add("en");
		string[] loadedLocales = TranslationServer.GetLoadedLocales();
		foreach (string item in loadedLocales)
		{
			AvailableLocales.Add(item);
		}
	}

	private void CreateTemplateJsonFile()
	{
		try
		{
			string[] loadedLocales = TranslationServer.GetLoadedLocales();
			if (loadedLocales.Length == 0)
			{
				return;
			}
			Translation translation = null;
			string[] array = loadedLocales;
			for (int i = 0; i < array.Length; i++)
			{
				Array<Translation> array2 = TranslationServer.FindTranslations(array[i], exact: false);
				if (array2 != null && array2.Count > 0)
				{
					translation = array2[0];
					break;
				}
			}
			if (!translation.IsValid())
			{
				return;
			}
			System.Collections.Generic.Dictionary<string, string> dictionary = new System.Collections.Generic.Dictionary<string, string>(256);
			foreach (Variant key in translation.Messages.Keys)
			{
				try
				{
					string firstValidString = GetFirstValidString(key.AsStringArray());
					dictionary[firstValidString] = firstValidString;
				}
				catch
				{
				}
			}
			string text = JsonSerializer.Serialize(dictionary, LocalizationSourceGenerationContext.Default.DictionaryStringString);
			using Godot.FileAccess fileAccess = Godot.FileAccess.Open(_cachedUserDataPath + "/_template.json", Godot.FileAccess.ModeFlags.Write);
			fileAccess?.StoreString(text);
		}
		catch (Exception)
		{
		}
	}

	public string GetUserLanguageName(string locale)
	{
		return _userLanguageNames.GetValueOrDefault(locale, locale);
	}

	private static string GetFirstValidString(string[] values, string defaultValue = null)
	{
		if (values == null || values.Length == 0)
		{
			return defaultValue;
		}
		foreach (string text in values)
		{
			if (text != null && text.Length > 0)
			{
				return text;
			}
		}
		return defaultValue;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(13)
		{
			new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Notification, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "what", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.LoadUserLocalizations, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.IsLocaleAvailable, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "locale", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.GetIndexOfLocale, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "locale", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.GetLocaleForIndex, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "index", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.GetComputerLanguage, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, null, null),
			new MethodInfo(MethodName.CreateUserDataDirectory, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.LoadJsonFiles, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.UpdateAvailableLocales, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.CreateTemplateJsonFile, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetUserLanguageName, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "locale", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.GetFirstValidString, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.PackedStringArray, "values", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "defaultValue", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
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
		if (method == MethodName._Notification && args.Count == 1)
		{
			_Notification(VariantUtils.ConvertTo<int>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.LoadUserLocalizations && args.Count == 0)
		{
			LoadUserLocalizations();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.IsLocaleAvailable && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<bool>(IsLocaleAvailable(VariantUtils.ConvertTo<string>(in args[0])));
			return true;
		}
		if (method == MethodName.GetIndexOfLocale && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<int>(GetIndexOfLocale(VariantUtils.ConvertTo<string>(in args[0])));
			return true;
		}
		if (method == MethodName.GetLocaleForIndex && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<string>(GetLocaleForIndex(VariantUtils.ConvertTo<int>(in args[0])));
			return true;
		}
		if (method == MethodName.GetComputerLanguage && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<string>(GetComputerLanguage());
			return true;
		}
		if (method == MethodName.CreateUserDataDirectory && args.Count == 0)
		{
			CreateUserDataDirectory();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.LoadJsonFiles && args.Count == 0)
		{
			LoadJsonFiles();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UpdateAvailableLocales && args.Count == 0)
		{
			UpdateAvailableLocales();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.CreateTemplateJsonFile && args.Count == 0)
		{
			CreateTemplateJsonFile();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GetUserLanguageName && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<string>(GetUserLanguageName(VariantUtils.ConvertTo<string>(in args[0])));
			return true;
		}
		if (method == MethodName.GetFirstValidString && args.Count == 2)
		{
			ret = VariantUtils.CreateFrom<string>(GetFirstValidString(VariantUtils.ConvertTo<string[]>(in args[0]), VariantUtils.ConvertTo<string>(in args[1])));
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool InvokeGodotClassStaticMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.GetComputerLanguage && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<string>(GetComputerLanguage());
			return true;
		}
		if (method == MethodName.GetFirstValidString && args.Count == 2)
		{
			ret = VariantUtils.CreateFrom<string>(GetFirstValidString(VariantUtils.ConvertTo<string[]>(in args[0]), VariantUtils.ConvertTo<string>(in args[1])));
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
		if (method == MethodName._Notification)
		{
			return true;
		}
		if (method == MethodName.LoadUserLocalizations)
		{
			return true;
		}
		if (method == MethodName.IsLocaleAvailable)
		{
			return true;
		}
		if (method == MethodName.GetIndexOfLocale)
		{
			return true;
		}
		if (method == MethodName.GetLocaleForIndex)
		{
			return true;
		}
		if (method == MethodName.GetComputerLanguage)
		{
			return true;
		}
		if (method == MethodName.CreateUserDataDirectory)
		{
			return true;
		}
		if (method == MethodName.LoadJsonFiles)
		{
			return true;
		}
		if (method == MethodName.UpdateAvailableLocales)
		{
			return true;
		}
		if (method == MethodName.CreateTemplateJsonFile)
		{
			return true;
		}
		if (method == MethodName.GetUserLanguageName)
		{
			return true;
		}
		if (method == MethodName.GetFirstValidString)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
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
			new PropertyInfo(Variant.Type.String, PropertyName._cachedUserDataPath, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName._cachedUserDataPath, Variant.From(in _cachedUserDataPath));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName._cachedUserDataPath, out var value))
		{
			_cachedUserDataPath = value.As<string>();
		}
	}
}
