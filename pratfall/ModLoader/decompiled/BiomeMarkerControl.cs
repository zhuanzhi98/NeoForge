using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/ui/controls/BiomeMarkerControl.cs")]
public class BiomeMarkerControl : Control
{
	public new class MethodName : Control.MethodName
	{
	}

	public new class PropertyName : Control.PropertyName
	{
		public static readonly StringName IconGray = "IconGray";

		public static readonly StringName IconColor = "IconColor";

		public static readonly StringName HasBounced = "HasBounced";

		public static readonly StringName IsYarnBall = "IsYarnBall";

		public static readonly StringName WorldPosition = "WorldPosition";
	}

	public new class SignalName : Control.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public TextureRect IconGray;

	[Export(PropertyHint.None, "")]
	public TextureRect IconColor;

	public bool HasBounced;

	public bool IsYarnBall;

	public Vector3 WorldPosition;

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.IconGray)
		{
			IconGray = VariantUtils.ConvertTo<TextureRect>(in value);
			return true;
		}
		if (name == PropertyName.IconColor)
		{
			IconColor = VariantUtils.ConvertTo<TextureRect>(in value);
			return true;
		}
		if (name == PropertyName.HasBounced)
		{
			HasBounced = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.IsYarnBall)
		{
			IsYarnBall = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.WorldPosition)
		{
			WorldPosition = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.IconGray)
		{
			value = VariantUtils.CreateFrom(in IconGray);
			return true;
		}
		if (name == PropertyName.IconColor)
		{
			value = VariantUtils.CreateFrom(in IconColor);
			return true;
		}
		if (name == PropertyName.HasBounced)
		{
			value = VariantUtils.CreateFrom(in HasBounced);
			return true;
		}
		if (name == PropertyName.IsYarnBall)
		{
			value = VariantUtils.CreateFrom(in IsYarnBall);
			return true;
		}
		if (name == PropertyName.WorldPosition)
		{
			value = VariantUtils.CreateFrom(in WorldPosition);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.IconGray, PropertyHint.NodeType, "TextureRect", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.IconColor, PropertyHint.NodeType, "TextureRect", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.HasBounced, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName.IsYarnBall, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, PropertyName.WorldPosition, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.IconGray, Variant.From(in IconGray));
		info.AddProperty(PropertyName.IconColor, Variant.From(in IconColor));
		info.AddProperty(PropertyName.HasBounced, Variant.From(in HasBounced));
		info.AddProperty(PropertyName.IsYarnBall, Variant.From(in IsYarnBall));
		info.AddProperty(PropertyName.WorldPosition, Variant.From(in WorldPosition));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.IconGray, out var value))
		{
			IconGray = value.As<TextureRect>();
		}
		if (info.TryGetProperty(PropertyName.IconColor, out var value2))
		{
			IconColor = value2.As<TextureRect>();
		}
		if (info.TryGetProperty(PropertyName.HasBounced, out var value3))
		{
			HasBounced = value3.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.IsYarnBall, out var value4))
		{
			IsYarnBall = value4.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.WorldPosition, out var value5))
		{
			WorldPosition = value5.As<Vector3>();
		}
	}
}
