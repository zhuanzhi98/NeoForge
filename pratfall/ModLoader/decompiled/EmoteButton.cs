using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/ui/controls/EmoteButton.cs")]
public class EmoteButton : Control, ILifecycleHandler
{
	public new class MethodName : Control.MethodName
	{
		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName SetHovered = "SetHovered";

		public static readonly StringName TriggerPressed = "TriggerPressed";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Control.PropertyName
	{
		public static readonly StringName TextureRect = "TextureRect";

		public static readonly StringName NormalColor = "NormalColor";

		public static readonly StringName DisabledColor = "DisabledColor";

		public static readonly StringName HoveredColor = "HoveredColor";

		public static readonly StringName Title = "Title";

		public static readonly StringName IsEnabled = "IsEnabled";

		public static readonly StringName EmoteType = "EmoteType";
	}

	public new class SignalName : Control.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public TextureRect TextureRect;

	[Export(PropertyHint.None, "")]
	public Color NormalColor = Colors.White;

	[Export(PropertyHint.None, "")]
	public Color DisabledColor = Colors.Gray;

	[Export(PropertyHint.None, "")]
	public Color HoveredColor = Colors.DarkGray;

	[Export(PropertyHint.None, "")]
	public Label Title;

	[Export(PropertyHint.None, "")]
	public bool IsEnabled = true;

	[Export(PropertyHint.None, "")]
	public AnimationStateEmoteType EmoteType;

	public void OnStart()
	{
		Title.RotationDegrees = 0f - base.RotationDegrees;
		TextureRect.SelfModulate = (IsEnabled ? NormalColor : DisabledColor);
	}

	public void SetHovered(bool hovered)
	{
		if (IsEnabled)
		{
			TextureRect.SelfModulate = (hovered ? HoveredColor : NormalColor);
		}
	}

	public void TriggerPressed()
	{
		if (Player.LocalPlayer.IsValid() && Player.LocalPlayer.PlayerEmoteComponent.IsValid())
		{
			Player.LocalPlayer.PlayerEmoteComponent.PlayEmote(EmoteType);
		}
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(4)
		{
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SetHovered, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "hovered", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.TriggerPressed, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Notification, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "what", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.OnStart && args.Count == 0)
		{
			OnStart();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetHovered && args.Count == 1)
		{
			SetHovered(VariantUtils.ConvertTo<bool>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.TriggerPressed && args.Count == 0)
		{
			TriggerPressed();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._Notification && args.Count == 1)
		{
			_Notification(VariantUtils.ConvertTo<int>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName.OnStart)
		{
			return true;
		}
		if (method == MethodName.SetHovered)
		{
			return true;
		}
		if (method == MethodName.TriggerPressed)
		{
			return true;
		}
		if (method == MethodName._Notification)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.TextureRect)
		{
			TextureRect = VariantUtils.ConvertTo<TextureRect>(in value);
			return true;
		}
		if (name == PropertyName.NormalColor)
		{
			NormalColor = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == PropertyName.DisabledColor)
		{
			DisabledColor = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == PropertyName.HoveredColor)
		{
			HoveredColor = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == PropertyName.Title)
		{
			Title = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == PropertyName.IsEnabled)
		{
			IsEnabled = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.EmoteType)
		{
			EmoteType = VariantUtils.ConvertTo<AnimationStateEmoteType>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.TextureRect)
		{
			value = VariantUtils.CreateFrom(in TextureRect);
			return true;
		}
		if (name == PropertyName.NormalColor)
		{
			value = VariantUtils.CreateFrom(in NormalColor);
			return true;
		}
		if (name == PropertyName.DisabledColor)
		{
			value = VariantUtils.CreateFrom(in DisabledColor);
			return true;
		}
		if (name == PropertyName.HoveredColor)
		{
			value = VariantUtils.CreateFrom(in HoveredColor);
			return true;
		}
		if (name == PropertyName.Title)
		{
			value = VariantUtils.CreateFrom(in Title);
			return true;
		}
		if (name == PropertyName.IsEnabled)
		{
			value = VariantUtils.CreateFrom(in IsEnabled);
			return true;
		}
		if (name == PropertyName.EmoteType)
		{
			value = VariantUtils.CreateFrom(in EmoteType);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.TextureRect, PropertyHint.NodeType, "TextureRect", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Color, PropertyName.NormalColor, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Color, PropertyName.DisabledColor, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Color, PropertyName.HoveredColor, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Title, PropertyHint.NodeType, "Label", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.IsEnabled, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.EmoteType, PropertyHint.Enum, "None,Point,Think,Yes,No,Cry,Dance,Rude,Sit", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.TextureRect, Variant.From(in TextureRect));
		info.AddProperty(PropertyName.NormalColor, Variant.From(in NormalColor));
		info.AddProperty(PropertyName.DisabledColor, Variant.From(in DisabledColor));
		info.AddProperty(PropertyName.HoveredColor, Variant.From(in HoveredColor));
		info.AddProperty(PropertyName.Title, Variant.From(in Title));
		info.AddProperty(PropertyName.IsEnabled, Variant.From(in IsEnabled));
		info.AddProperty(PropertyName.EmoteType, Variant.From(in EmoteType));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.TextureRect, out var value))
		{
			TextureRect = value.As<TextureRect>();
		}
		if (info.TryGetProperty(PropertyName.NormalColor, out var value2))
		{
			NormalColor = value2.As<Color>();
		}
		if (info.TryGetProperty(PropertyName.DisabledColor, out var value3))
		{
			DisabledColor = value3.As<Color>();
		}
		if (info.TryGetProperty(PropertyName.HoveredColor, out var value4))
		{
			HoveredColor = value4.As<Color>();
		}
		if (info.TryGetProperty(PropertyName.Title, out var value5))
		{
			Title = value5.As<Label>();
		}
		if (info.TryGetProperty(PropertyName.IsEnabled, out var value6))
		{
			IsEnabled = value6.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.EmoteType, out var value7))
		{
			EmoteType = value7.As<AnimationStateEmoteType>();
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public LifecycleUpdateType GetUpdateType()
	{
		return LifecycleUpdateType.None;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ProcessNotification(int what)
	{
		LifecycleHelper.ProcessNotification(this, this, what);
	}
}
