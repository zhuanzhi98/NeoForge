using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.Collections;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://addons/tdd_shared_code/gameplay_tags/GameplayTagFilter.cs")]
public class GameplayTagFilter : Resource
{
	public new class MethodName : Resource.MethodName
	{
	}

	public new class PropertyName : Resource.PropertyName
	{
		public static readonly StringName HasAllTags = "HasAllTags";

		public static readonly StringName HasNotTags = "HasNotTags";

		public static readonly StringName HasAnyTags = "HasAnyTags";
	}

	public new class SignalName : Resource.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public Array<GameplayTag> HasAllTags = new Array<GameplayTag>();

	[Export(PropertyHint.None, "")]
	public Array<GameplayTag> HasNotTags = new Array<GameplayTag>();

	[Export(PropertyHint.None, "")]
	public Array<GameplayTag> HasAnyTags = new Array<GameplayTag>();

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.HasAllTags)
		{
			HasAllTags = VariantUtils.ConvertToArray<GameplayTag>(in value);
			return true;
		}
		if (name == PropertyName.HasNotTags)
		{
			HasNotTags = VariantUtils.ConvertToArray<GameplayTag>(in value);
			return true;
		}
		if (name == PropertyName.HasAnyTags)
		{
			HasAnyTags = VariantUtils.ConvertToArray<GameplayTag>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.HasAllTags)
		{
			value = VariantUtils.CreateFromArray(HasAllTags);
			return true;
		}
		if (name == PropertyName.HasNotTags)
		{
			value = VariantUtils.CreateFromArray(HasNotTags);
			return true;
		}
		if (name == PropertyName.HasAnyTags)
		{
			value = VariantUtils.CreateFromArray(HasAnyTags);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Array, PropertyName.HasAllTags, PropertyHint.TypeString, "24/17:GameplayTag", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Array, PropertyName.HasNotTags, PropertyHint.TypeString, "24/17:GameplayTag", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Array, PropertyName.HasAnyTags, PropertyHint.TypeString, "24/17:GameplayTag", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.HasAllTags, Variant.CreateFrom(HasAllTags));
		info.AddProperty(PropertyName.HasNotTags, Variant.CreateFrom(HasNotTags));
		info.AddProperty(PropertyName.HasAnyTags, Variant.CreateFrom(HasAnyTags));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.HasAllTags, out var value))
		{
			HasAllTags = value.AsGodotArray<GameplayTag>();
		}
		if (info.TryGetProperty(PropertyName.HasNotTags, out var value2))
		{
			HasNotTags = value2.AsGodotArray<GameplayTag>();
		}
		if (info.TryGetProperty(PropertyName.HasAnyTags, out var value3))
		{
			HasAnyTags = value3.AsGodotArray<GameplayTag>();
		}
	}
}
