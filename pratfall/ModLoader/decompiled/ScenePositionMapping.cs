using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/procedural/Generators/ScenePositionMapping.cs")]
public class ScenePositionMapping : Resource
{
	public new class MethodName : Resource.MethodName
	{
	}

	public new class PropertyName : Resource.PropertyName
	{
		public static readonly StringName Scene = "Scene";

		public static readonly StringName SceneOffset = "SceneOffset";

		public static readonly StringName Networked = "Networked";
	}

	public new class SignalName : Resource.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public PackedScene Scene;

	[Export(PropertyHint.None, "")]
	public Vector3 SceneOffset = Vector3.Zero;

	[Export(PropertyHint.None, "")]
	public bool Networked = true;

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.Scene)
		{
			Scene = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.SceneOffset)
		{
			SceneOffset = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == PropertyName.Networked)
		{
			Networked = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Scene)
		{
			value = VariantUtils.CreateFrom(in Scene);
			return true;
		}
		if (name == PropertyName.SceneOffset)
		{
			value = VariantUtils.CreateFrom(in SceneOffset);
			return true;
		}
		if (name == PropertyName.Networked)
		{
			value = VariantUtils.CreateFrom(in Networked);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.Scene, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector3, PropertyName.SceneOffset, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.Networked, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Scene, Variant.From(in Scene));
		info.AddProperty(PropertyName.SceneOffset, Variant.From(in SceneOffset));
		info.AddProperty(PropertyName.Networked, Variant.From(in Networked));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Scene, out var value))
		{
			Scene = value.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.SceneOffset, out var value2))
		{
			SceneOffset = value2.As<Vector3>();
		}
		if (info.TryGetProperty(PropertyName.Networked, out var value3))
		{
			Networked = value3.As<bool>();
		}
	}
}
