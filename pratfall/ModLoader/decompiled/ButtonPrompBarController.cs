using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/ui/hud/ButtonPrompBarController.cs")]
public class ButtonPrompBarController : Node
{
	public new class MethodName : Node.MethodName
	{
		public new static readonly StringName _EnterTree = "_EnterTree";

		public static readonly StringName ClearButtonPrompts = "ClearButtonPrompts";

		public static readonly StringName AddButtonPrompt = "AddButtonPrompt";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName BoxContainer = "BoxContainer";

		public static readonly StringName ButtonPromptScene = "ButtonPromptScene";
	}

	public new class SignalName : Node.SignalName
	{
	}

	public static ButtonPrompBarController Instance;

	[Export(PropertyHint.None, "")]
	public BoxContainer BoxContainer;

	[Export(PropertyHint.None, "")]
	public PackedScene ButtonPromptScene;

	private readonly Dictionary<string, List<Control>> _buttonPrompts = new Dictionary<string, List<Control>>();

	public override void _EnterTree()
	{
		base._EnterTree();
		Instance = this;
	}

	public void ClearButtonPrompts(string context)
	{
		if (!_buttonPrompts.TryGetValue(context, out var value) || value == null || value.Count == 0)
		{
			return;
		}
		foreach (Control item in value)
		{
			if (item.IsValid())
			{
				item.QueueFree();
			}
		}
		value.Clear();
	}

	public void AddButtonPrompt(ButtonPromptOptions options, string context)
	{
		HBoxContainer hBoxContainer = new HBoxContainer();
		Control control = new Control();
		control.SizeFlagsHorizontal |= Control.SizeFlags.Expand;
		hBoxContainer.AddChild(control, forceReadableName: false, InternalMode.Disabled);
		ButtonPromptControl buttonPromptControl = (ButtonPromptControl)ButtonPromptScene.Instantiate(PackedScene.GenEditState.Disabled);
		hBoxContainer.AddChild(buttonPromptControl, forceReadableName: false, InternalMode.Disabled);
		buttonPromptControl.GrowHorizontal = Control.GrowDirection.End;
		buttonPromptControl.UpdateWithActionName(options.ActionName, options.GetDescription());
		if (_buttonPrompts.TryGetValue(context, out var value))
		{
			value.Add(hBoxContainer);
		}
		else
		{
			_buttonPrompts.Add(context, new List<Control> { hBoxContainer });
		}
		BoxContainer.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(3)
		{
			new MethodInfo(MethodName._EnterTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ClearButtonPrompts, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "context", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.AddButtonPrompt, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "options", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false),
				new PropertyInfo(Variant.Type.String, "context", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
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
		if (method == MethodName.ClearButtonPrompts && args.Count == 1)
		{
			ClearButtonPrompts(VariantUtils.ConvertTo<string>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.AddButtonPrompt && args.Count == 2)
		{
			AddButtonPrompt(VariantUtils.ConvertTo<ButtonPromptOptions>(in args[0]), VariantUtils.ConvertTo<string>(in args[1]));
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
		if (method == MethodName.ClearButtonPrompts)
		{
			return true;
		}
		if (method == MethodName.AddButtonPrompt)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.BoxContainer)
		{
			BoxContainer = VariantUtils.ConvertTo<BoxContainer>(in value);
			return true;
		}
		if (name == PropertyName.ButtonPromptScene)
		{
			ButtonPromptScene = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.BoxContainer)
		{
			value = VariantUtils.CreateFrom(in BoxContainer);
			return true;
		}
		if (name == PropertyName.ButtonPromptScene)
		{
			value = VariantUtils.CreateFrom(in ButtonPromptScene);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.BoxContainer, PropertyHint.NodeType, "BoxContainer", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ButtonPromptScene, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.BoxContainer, Variant.From(in BoxContainer));
		info.AddProperty(PropertyName.ButtonPromptScene, Variant.From(in ButtonPromptScene));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.BoxContainer, out var value))
		{
			BoxContainer = value.As<BoxContainer>();
		}
		if (info.TryGetProperty(PropertyName.ButtonPromptScene, out var value2))
		{
			ButtonPromptScene = value2.As<PackedScene>();
		}
	}
}
