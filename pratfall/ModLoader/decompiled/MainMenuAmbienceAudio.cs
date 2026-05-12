using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/scenes/main_menu/MainMenuAmbienceAudio.cs")]
public class MainMenuAmbienceAudio : Node
{
	public new class MethodName : Node.MethodName
	{
		public new static readonly StringName _Ready = "_Ready";

		public static readonly StringName SetPlaying = "SetPlaying";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName MainMenuAudioPrefab = "MainMenuAudioPrefab";

		public static readonly StringName _ambiencePlayer = "_ambiencePlayer";
	}

	public new class SignalName : Node.SignalName
	{
	}

	public static MainMenuAmbienceAudio Instance;

	[Export(PropertyHint.None, "")]
	public PackedScene MainMenuAudioPrefab;

	private AudioStreamPlayer _ambiencePlayer;

	public override void _Ready()
	{
		base._Ready();
		Instance = this;
		if (MainMenuAudioPrefab.IsValid())
		{
			_ambiencePlayer = MainMenuAudioPrefab.Instantiate<AudioStreamPlayer>(PackedScene.GenEditState.Disabled);
			AddChild(_ambiencePlayer, forceReadableName: false, InternalMode.Disabled);
		}
	}

	public void SetPlaying(bool isPlaying)
	{
		if (_ambiencePlayer.IsValid() && _ambiencePlayer.IsPlaying() != isPlaying)
		{
			if (isPlaying)
			{
				_ambiencePlayer.Play();
			}
			else
			{
				_ambiencePlayer.Stop();
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(2)
		{
			new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SetPlaying, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "isPlaying", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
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
		if (method == MethodName.SetPlaying && args.Count == 1)
		{
			SetPlaying(VariantUtils.ConvertTo<bool>(in args[0]));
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
		if (method == MethodName.SetPlaying)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.MainMenuAudioPrefab)
		{
			MainMenuAudioPrefab = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName._ambiencePlayer)
		{
			_ambiencePlayer = VariantUtils.ConvertTo<AudioStreamPlayer>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.MainMenuAudioPrefab)
		{
			value = VariantUtils.CreateFrom(in MainMenuAudioPrefab);
			return true;
		}
		if (name == PropertyName._ambiencePlayer)
		{
			value = VariantUtils.CreateFrom(in _ambiencePlayer);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.MainMenuAudioPrefab, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName._ambiencePlayer, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.MainMenuAudioPrefab, Variant.From(in MainMenuAudioPrefab));
		info.AddProperty(PropertyName._ambiencePlayer, Variant.From(in _ambiencePlayer));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.MainMenuAudioPrefab, out var value))
		{
			MainMenuAudioPrefab = value.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName._ambiencePlayer, out var value2))
		{
			_ambiencePlayer = value2.As<AudioStreamPlayer>();
		}
	}
}
