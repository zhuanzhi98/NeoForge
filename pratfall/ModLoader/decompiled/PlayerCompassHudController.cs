using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[ScriptPath("res://scripts/ui/hud/PlayerCompassHudController.cs")]
public class PlayerCompassHudController : Node
{
	public new class MethodName : Node.MethodName
	{
		public new static readonly StringName _EnterTree = "_EnterTree";

		public new static readonly StringName _Process = "_Process";

		public static readonly StringName UpdateCompassLabel = "UpdateCompassLabel";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName LabelN = "LabelN";

		public static readonly StringName LabelE = "LabelE";

		public static readonly StringName LabelS = "LabelS";

		public static readonly StringName LabelW = "LabelW";
	}

	public new class SignalName : Node.SignalName
	{
	}

	public static PlayerCompassHudController Instance;

	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public Label LabelN;

	[Export(PropertyHint.None, "")]
	public Label LabelE;

	[Export(PropertyHint.None, "")]
	public Label LabelS;

	[Export(PropertyHint.None, "")]
	public Label LabelW;

	public override void _EnterTree()
	{
		base._EnterTree();
		Instance = this;
	}

	public override void _Process(double delta)
	{
		if (Player.LocalPlayer.IsValid())
		{
			Vector3 globalPosition = Player.LocalPlayer.GlobalPosition;
			float num = 100f;
			Vector3 worldTarget = globalPosition + Vector3.Back * num;
			Vector3 worldTarget2 = globalPosition + Vector3.Forward * num;
			Vector3 worldTarget3 = globalPosition + Vector3.Left * num;
			Vector3 worldTarget4 = globalPosition + Vector3.Right * num;
			UpdateCompassLabel(LabelN, worldTarget);
			UpdateCompassLabel(LabelE, worldTarget3);
			UpdateCompassLabel(LabelS, worldTarget2);
			UpdateCompassLabel(LabelW, worldTarget4);
		}
	}

	private void UpdateCompassLabel(Label label, Vector3 worldTarget)
	{
		Camera3D camera = Player.LocalPlayer.Camera;
		Vector2 size = GetViewport().GetVisibleRect().Size;
		Vector2 vector = camera.UnprojectPosition(worldTarget);
		Vector3 with = camera.GlobalTransform.Basis.Z * -1f;
		bool flag = (worldTarget - camera.GlobalPosition).Normalized().Dot(with) < 0f;
		float num = 30f;
		label.Visible = !flag;
		vector.X = Mathf.Clamp(vector.X, num, size.X - num);
		vector.Y = 0f;
		label.Position = vector - label.Size / 2f;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(3)
		{
			new MethodInfo(MethodName._EnterTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Process, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.UpdateCompassLabel, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "label", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Label"), exported: false),
				new PropertyInfo(Variant.Type.Vector3, "worldTarget", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName._EnterTree && args.Count == 0)
		{
			_EnterTree();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._Process && args.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UpdateCompassLabel && args.Count == 2)
		{
			UpdateCompassLabel(VariantUtils.ConvertTo<Label>(in args[0]), VariantUtils.ConvertTo<Vector3>(in args[1]));
			ret = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName._EnterTree)
		{
			return true;
		}
		if (method == MethodName._Process)
		{
			return true;
		}
		if (method == MethodName.UpdateCompassLabel)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.LabelN)
		{
			LabelN = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == PropertyName.LabelE)
		{
			LabelE = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == PropertyName.LabelS)
		{
			LabelS = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == PropertyName.LabelW)
		{
			LabelW = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.LabelN)
		{
			value = VariantUtils.CreateFrom(in LabelN);
			return true;
		}
		if (name == PropertyName.LabelE)
		{
			value = VariantUtils.CreateFrom(in LabelE);
			return true;
		}
		if (name == PropertyName.LabelS)
		{
			value = VariantUtils.CreateFrom(in LabelS);
			return true;
		}
		if (name == PropertyName.LabelW)
		{
			value = VariantUtils.CreateFrom(in LabelW);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Nil, "Mappings", PropertyHint.None, "", PropertyUsageFlags.Group, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.LabelN, PropertyHint.NodeType, "Label", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.LabelE, PropertyHint.NodeType, "Label", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.LabelS, PropertyHint.NodeType, "Label", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.LabelW, PropertyHint.NodeType, "Label", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.LabelN, Variant.From(in LabelN));
		info.AddProperty(PropertyName.LabelE, Variant.From(in LabelE));
		info.AddProperty(PropertyName.LabelS, Variant.From(in LabelS));
		info.AddProperty(PropertyName.LabelW, Variant.From(in LabelW));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.LabelN, out var value))
		{
			LabelN = value.As<Label>();
		}
		if (info.TryGetProperty(PropertyName.LabelE, out var value2))
		{
			LabelE = value2.As<Label>();
		}
		if (info.TryGetProperty(PropertyName.LabelS, out var value3))
		{
			LabelS = value3.As<Label>();
		}
		if (info.TryGetProperty(PropertyName.LabelW, out var value4))
		{
			LabelW = value4.As<Label>();
		}
	}
}
