using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/ui/leaderboards/LeaderboardEntryUIController.cs")]
public class LeaderboardEntryUIController : HBoxContainer
{
	public new class MethodName : HBoxContainer.MethodName
	{
		public static readonly StringName SetData = "SetData";
	}

	public new class PropertyName : HBoxContainer.PropertyName
	{
		public static readonly StringName RankLabel = "RankLabel";

		public static readonly StringName NameLabel = "NameLabel";

		public static readonly StringName GroupSizeLabel = "GroupSizeLabel";

		public static readonly StringName TimeLabel = "TimeLabel";

		public static readonly StringName LocalPlayerColor = "LocalPlayerColor";

		public static readonly StringName OtherPlayerColor = "OtherPlayerColor";
	}

	public new class SignalName : HBoxContainer.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public Label RankLabel;

	[Export(PropertyHint.None, "")]
	public Label NameLabel;

	[Export(PropertyHint.None, "")]
	public Label GroupSizeLabel;

	[Export(PropertyHint.None, "")]
	public Label TimeLabel;

	[Export(PropertyHint.None, "")]
	public Color LocalPlayerColor = new Color(0.2f, 0.8f, 0.2f);

	[Export(PropertyHint.None, "")]
	public Color OtherPlayerColor = Colors.White;

	private const string TimeFormatter = "hh\\:mm\\:ss\\.fff";

	private const string DefaultGroupSize = "1";

	public void SetData(bool isLocalPlayer, int rank, string name, int groupSize, int time)
	{
		string text = TimeSpan.FromMilliseconds(time).ToString("hh\\:mm\\:ss\\.fff");
		RankLabel.Text = rank.ToString();
		NameLabel.Text = name;
		GroupSizeLabel.Text = ((groupSize == 1) ? "1" : groupSize.ToString());
		TimeLabel.Text = text;
		if (isLocalPlayer)
		{
			base.Modulate = LocalPlayerColor;
		}
		else
		{
			base.Modulate = OtherPlayerColor;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(1)
		{
			new MethodInfo(MethodName.SetData, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "isLocalPlayer", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "rank", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "name", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "groupSize", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "time", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.SetData && args.Count == 5)
		{
			SetData(VariantUtils.ConvertTo<bool>(in args[0]), VariantUtils.ConvertTo<int>(in args[1]), VariantUtils.ConvertTo<string>(in args[2]), VariantUtils.ConvertTo<int>(in args[3]), VariantUtils.ConvertTo<int>(in args[4]));
			ret = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName.SetData)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.RankLabel)
		{
			RankLabel = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == PropertyName.NameLabel)
		{
			NameLabel = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == PropertyName.GroupSizeLabel)
		{
			GroupSizeLabel = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == PropertyName.TimeLabel)
		{
			TimeLabel = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == PropertyName.LocalPlayerColor)
		{
			LocalPlayerColor = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == PropertyName.OtherPlayerColor)
		{
			OtherPlayerColor = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.RankLabel)
		{
			value = VariantUtils.CreateFrom(in RankLabel);
			return true;
		}
		if (name == PropertyName.NameLabel)
		{
			value = VariantUtils.CreateFrom(in NameLabel);
			return true;
		}
		if (name == PropertyName.GroupSizeLabel)
		{
			value = VariantUtils.CreateFrom(in GroupSizeLabel);
			return true;
		}
		if (name == PropertyName.TimeLabel)
		{
			value = VariantUtils.CreateFrom(in TimeLabel);
			return true;
		}
		if (name == PropertyName.LocalPlayerColor)
		{
			value = VariantUtils.CreateFrom(in LocalPlayerColor);
			return true;
		}
		if (name == PropertyName.OtherPlayerColor)
		{
			value = VariantUtils.CreateFrom(in OtherPlayerColor);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.RankLabel, PropertyHint.NodeType, "Label", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.NameLabel, PropertyHint.NodeType, "Label", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.GroupSizeLabel, PropertyHint.NodeType, "Label", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.TimeLabel, PropertyHint.NodeType, "Label", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Color, PropertyName.LocalPlayerColor, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Color, PropertyName.OtherPlayerColor, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.RankLabel, Variant.From(in RankLabel));
		info.AddProperty(PropertyName.NameLabel, Variant.From(in NameLabel));
		info.AddProperty(PropertyName.GroupSizeLabel, Variant.From(in GroupSizeLabel));
		info.AddProperty(PropertyName.TimeLabel, Variant.From(in TimeLabel));
		info.AddProperty(PropertyName.LocalPlayerColor, Variant.From(in LocalPlayerColor));
		info.AddProperty(PropertyName.OtherPlayerColor, Variant.From(in OtherPlayerColor));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.RankLabel, out var value))
		{
			RankLabel = value.As<Label>();
		}
		if (info.TryGetProperty(PropertyName.NameLabel, out var value2))
		{
			NameLabel = value2.As<Label>();
		}
		if (info.TryGetProperty(PropertyName.GroupSizeLabel, out var value3))
		{
			GroupSizeLabel = value3.As<Label>();
		}
		if (info.TryGetProperty(PropertyName.TimeLabel, out var value4))
		{
			TimeLabel = value4.As<Label>();
		}
		if (info.TryGetProperty(PropertyName.LocalPlayerColor, out var value5))
		{
			LocalPlayerColor = value5.As<Color>();
		}
		if (info.TryGetProperty(PropertyName.OtherPlayerColor, out var value6))
		{
			OtherPlayerColor = value6.As<Color>();
		}
	}
}
