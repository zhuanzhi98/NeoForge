using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.Collections;
using Godot.NativeInterop;

[Tool]
[GlobalClass]
[ScriptPath("res://scripts/helper/SteamVoiceSettingsHelper.cs")]
public class SteamVoiceSettingsHelper : Node
{
	public new class MethodName : Node.MethodName
	{
		public new static readonly StringName _Ready = "_Ready";

		public static readonly StringName OpenSteamVoiceSettings = "OpenSteamVoiceSettings";

		public static readonly StringName OpenSteamVoiceGuide = "OpenSteamVoiceGuide";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName SettingsTexturesPaths = "SettingsTexturesPaths";
	}

	public new class SignalName : Node.SignalName
	{
	}

	public static SteamVoiceSettingsHelper Instance;

	[Export(PropertyHint.None, "")]
	public Godot.Collections.Dictionary<string, string> SettingsTexturesPaths;

	public override void _Ready()
	{
		base._Ready();
		Instance = this;
	}

	[DebugAction("Steam")]
	public void OpenSteamVoiceSettings()
	{
		string path = SettingsTexturesPaths["en"];
		if (SettingsTexturesPaths.TryGetValue(SettingsManager.Current.General.Locale, out var value))
		{
			path = value;
		}
		Texture2D texture = ResourceLoader.Load<Texture2D>(path, null, ResourceLoader.CacheMode.Reuse);
		DialogUIShowOptions options = new DialogUIShowOptions
		{
			Title = Localization.ShowAudioSettingsPopupTitleText,
			Message = Localization.ShowAudioSettingsPopupText,
			OkButtonText = Localization.DialogOkText,
			HideCancelButton = true,
			ShowTexture = true,
			Texture = texture
		};
		DialogUIViewController.Instance.Show(options, delegate
		{
			Steam.OpenSteamSettingsOverlay();
		});
	}

	[DebugAction("Steam")]
	public void OpenSteamVoiceGuide()
	{
		Steam.OpenSteamWebOverlay("https://steamcommunity.com/sharedfiles/filedetails/?id=3704517669");
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(3)
		{
			new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OpenSteamVoiceSettings, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OpenSteamVoiceGuide, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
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
		if (method == MethodName.OpenSteamVoiceSettings && args.Count == 0)
		{
			OpenSteamVoiceSettings();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OpenSteamVoiceGuide && args.Count == 0)
		{
			OpenSteamVoiceGuide();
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
		if (method == MethodName.OpenSteamVoiceSettings)
		{
			return true;
		}
		if (method == MethodName.OpenSteamVoiceGuide)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.SettingsTexturesPaths)
		{
			SettingsTexturesPaths = VariantUtils.ConvertToDictionary<string, string>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.SettingsTexturesPaths)
		{
			value = VariantUtils.CreateFromDictionary(SettingsTexturesPaths);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Dictionary, PropertyName.SettingsTexturesPaths, PropertyHint.TypeString, "4/0:;4/0:", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.SettingsTexturesPaths, Variant.CreateFrom(SettingsTexturesPaths));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.SettingsTexturesPaths, out var value))
		{
			SettingsTexturesPaths = value.AsGodotDictionary<string, string>();
		}
	}
}
