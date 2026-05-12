using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/procedural/BiomeGenerationConfig.cs")]
public class BiomeGenerationConfig : Resource
{
	public new class MethodName : Resource.MethodName
	{
	}

	public new class PropertyName : Resource.PropertyName
	{
		public static readonly StringName BiomeConfigDepths = "BiomeConfigDepths";

		public static readonly StringName BottomDepth = "BottomDepth";

		public static readonly StringName DepthOffset = "DepthOffset";
	}

	public new class SignalName : Resource.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public BiomeDepthMapping[] BiomeConfigDepths;

	[Export(PropertyHint.None, "")]
	public float BottomDepth;

	[Export(PropertyHint.None, "")]
	public float DepthOffset;

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.BiomeConfigDepths)
		{
			BiomeConfigDepths = VariantUtils.ConvertToSystemArrayOfGodotObject<BiomeDepthMapping>(in value);
			return true;
		}
		if (name == PropertyName.BottomDepth)
		{
			BottomDepth = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.DepthOffset)
		{
			DepthOffset = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.BiomeConfigDepths)
		{
			GodotObject[] biomeConfigDepths = BiomeConfigDepths;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(biomeConfigDepths);
			return true;
		}
		if (name == PropertyName.BottomDepth)
		{
			value = VariantUtils.CreateFrom(in BottomDepth);
			return true;
		}
		if (name == PropertyName.DepthOffset)
		{
			value = VariantUtils.CreateFrom(in DepthOffset);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Array, PropertyName.BiomeConfigDepths, PropertyHint.TypeString, "24/17:BiomeDepthMapping", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.BottomDepth, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.DepthOffset, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		StringName biomeConfigDepths = PropertyName.BiomeConfigDepths;
		GodotObject[] biomeConfigDepths2 = BiomeConfigDepths;
		info.AddProperty(biomeConfigDepths, Variant.CreateFrom(biomeConfigDepths2));
		info.AddProperty(PropertyName.BottomDepth, Variant.From(in BottomDepth));
		info.AddProperty(PropertyName.DepthOffset, Variant.From(in DepthOffset));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.BiomeConfigDepths, out var value))
		{
			BiomeConfigDepths = value.AsGodotObjectArray<BiomeDepthMapping>();
		}
		if (info.TryGetProperty(PropertyName.BottomDepth, out var value2))
		{
			BottomDepth = value2.As<float>();
		}
		if (info.TryGetProperty(PropertyName.DepthOffset, out var value3))
		{
			DepthOffset = value3.As<float>();
		}
	}
}
