using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/manager/CollisionSoundEntry.cs")]
public class CollisionSoundEntry : Resource
{
	public new class MethodName : Resource.MethodName
	{
	}

	public new class PropertyName : Resource.PropertyName
	{
		public static readonly StringName Tag1 = "Tag1";

		public static readonly StringName Tag2 = "Tag2";

		public static readonly StringName Sound = "Sound";
	}

	public new class SignalName : Resource.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public GameplayTag Tag1;

	[Export(PropertyHint.None, "")]
	public GameplayTag Tag2;

	[Export(PropertyHint.None, "")]
	public AudioStream Sound;

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.Tag1)
		{
			Tag1 = VariantUtils.ConvertTo<GameplayTag>(in value);
			return true;
		}
		if (name == PropertyName.Tag2)
		{
			Tag2 = VariantUtils.ConvertTo<GameplayTag>(in value);
			return true;
		}
		if (name == PropertyName.Sound)
		{
			Sound = VariantUtils.ConvertTo<AudioStream>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Tag1)
		{
			value = VariantUtils.CreateFrom(in Tag1);
			return true;
		}
		if (name == PropertyName.Tag2)
		{
			value = VariantUtils.CreateFrom(in Tag2);
			return true;
		}
		if (name == PropertyName.Sound)
		{
			value = VariantUtils.CreateFrom(in Sound);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.Tag1, PropertyHint.ResourceType, "GameplayTag", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Tag2, PropertyHint.ResourceType, "GameplayTag", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Sound, PropertyHint.ResourceType, "AudioStream", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Tag1, Variant.From(in Tag1));
		info.AddProperty(PropertyName.Tag2, Variant.From(in Tag2));
		info.AddProperty(PropertyName.Sound, Variant.From(in Sound));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Tag1, out var value))
		{
			Tag1 = value.As<GameplayTag>();
		}
		if (info.TryGetProperty(PropertyName.Tag2, out var value2))
		{
			Tag2 = value2.As<GameplayTag>();
		}
		if (info.TryGetProperty(PropertyName.Sound, out var value3))
		{
			Sound = value3.As<AudioStream>();
		}
	}
}
