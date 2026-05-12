using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Godot;
using Godot.Bridge;
using Godot.Collections;
using Godot.NativeInterop;

[Tool]
[ScriptPath("res://addons/tdd_noise_graph/NoiseGraphEditor.cs")]
public class NoiseGraphEditor : Control
{
	public new class MethodName : Control.MethodName
	{
		public new static readonly StringName _Ready = "_Ready";

		public static readonly StringName OnGraphEditGuiInput = "OnGraphEditGuiInput";

		public static readonly StringName AddNodeAtPosition = "AddNodeAtPosition";

		public static readonly StringName EditResource = "EditResource";

		public static readonly StringName RebuildGraphFromResource = "RebuildGraphFromResource";

		public new static readonly StringName _Process = "_Process";

		public static readonly StringName GnodeOnNodeSelected = "GnodeOnNodeSelected";

		public static readonly StringName GnodeOnPositionOffsetChanged = "GnodeOnPositionOffsetChanged";

		public static readonly StringName OnAddNodePressed = "OnAddNodePressed";

		public static readonly StringName OnSavePressed = "OnSavePressed";

		public static readonly StringName OnConnectionRequest = "OnConnectionRequest";

		public static readonly StringName OnDisconnectionRequest = "OnDisconnectionRequest";

		public static readonly StringName DeleteNode = "DeleteNode";
	}

	public new class PropertyName : Control.PropertyName
	{
		public static readonly StringName graphEdit = "graphEdit";

		public static readonly StringName currentResource = "currentResource";

		public static readonly StringName toolbar = "toolbar";

		public static readonly StringName _typeSelect = "_typeSelect";

		public static readonly StringName _currentSeed = "_currentSeed";
	}

	public new class SignalName : Control.SignalName
	{
	}

	private GraphEdit graphEdit;

	private NoiseGraphResource currentResource;

	private VBoxContainer toolbar;

	private OptionButton _typeSelect;

	private Type[] _nodeTypes = new Type[17]
	{
		typeof(NoiseNodeResource_Master),
		typeof(NoiseNodeResource_MasterSelect),
		typeof(NoiseNodeResource_Noise),
		typeof(NoiseNodeResource_Combine),
		typeof(NoiseNodeResource_Multiply),
		typeof(NoiseNodeResource_Const),
		typeof(NoiseNodeResource_Abs),
		typeof(NoiseNodeResource_Remap),
		typeof(NoiseNodeResource_Mask),
		typeof(NoiseNodeResource_Clamp),
		typeof(NoiseNodeResource_Select),
		typeof(NoiseNodeResource_Coordinate),
		typeof(NoiseNodeResource_SetMaterial),
		typeof(NoiseNodeResource_Lerp),
		typeof(NoiseNodeResource_Cache),
		typeof(NoiseNodeResource_Blend),
		typeof(NoiseNodeResource_Floor)
	};

	private System.Collections.Generic.Dictionary<NoiseNodeResource, GraphNode> _nodes = new System.Collections.Generic.Dictionary<NoiseNodeResource, GraphNode>();

	private int _currentSeed;

	public override void _Ready()
	{
		base.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		base.SizeFlagsVertical = SizeFlags.ExpandFill;
		HBoxContainer hBoxContainer = new HBoxContainer();
		hBoxContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		hBoxContainer.SizeFlagsVertical = SizeFlags.ExpandFill;
		AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		toolbar = new VBoxContainer();
		toolbar.CustomMinimumSize = new Vector2(200f, 0f);
		toolbar.SizeFlagsVertical = SizeFlags.ExpandFill;
		hBoxContainer.AddChild(toolbar, forceReadableName: false, InternalMode.Disabled);
		Button button = new Button
		{
			Text = "Reload"
		};
		button.Pressed += RebuildGraphFromResource;
		toolbar.AddChild(button, forceReadableName: false, InternalMode.Disabled);
		Label node = new Label
		{
			Text = "Add node:"
		};
		toolbar.AddChild(node, forceReadableName: false, InternalMode.Disabled);
		_typeSelect = new OptionButton();
		Type[] nodeTypes = _nodeTypes;
		foreach (Type type in nodeTypes)
		{
			_typeSelect.AddItem(type.Name);
		}
		toolbar.AddChild(_typeSelect, forceReadableName: false, InternalMode.Disabled);
		Button button2 = new Button
		{
			Text = "Add"
		};
		button2.Pressed += OnAddNodePressed;
		toolbar.AddChild(button2, forceReadableName: false, InternalMode.Disabled);
		Button button3 = new Button
		{
			Text = "Save Resource"
		};
		button3.Pressed += OnSavePressed;
		toolbar.AddChild(button3, forceReadableName: false, InternalMode.Disabled);
		Control control = new Control();
		control.SetVSizeFlags(SizeFlags.ExpandFill);
		toolbar.AddChild(control, forceReadableName: false, InternalMode.Disabled);
		graphEdit = new GraphEdit();
		graphEdit.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		graphEdit.SizeFlagsVertical = SizeFlags.ExpandFill;
		graphEdit.Visible = true;
		graphEdit.Connect("connection_request", new Callable(this, "OnConnectionRequest"));
		graphEdit.Connect("disconnection_request", new Callable(this, "OnDisconnectionRequest"));
		graphEdit.RightDisconnects = true;
		hBoxContainer.AddChild(graphEdit, forceReadableName: false, InternalMode.Disabled);
		graphEdit.Owner = null;
		ColorRect colorRect = new ColorRect();
		colorRect.Color = new Color(0f, 0f, 0f, 0.03f);
		colorRect.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		colorRect.SizeFlagsVertical = SizeFlags.ExpandFill;
		graphEdit.AddChild(colorRect, forceReadableName: false, InternalMode.Disabled);
		graphEdit.GuiInput += OnGraphEditGuiInput;
	}

	private void OnGraphEditGuiInput(InputEvent ev)
	{
		if (ev is InputEventKey { Pressed: not false } inputEventKey && inputEventKey.Keycode == Key.Delete && _nodes.Count > 0)
		{
			KeyValuePair<NoiseNodeResource, GraphNode> keyValuePair = _nodes.First((KeyValuePair<NoiseNodeResource, GraphNode> n) => n.Value.Selected);
			if (keyValuePair.Value != null)
			{
				DeleteNode(keyValuePair.Key);
			}
		}
	}

	private void AddNodeAtPosition(string typeName, Vector2 position)
	{
		if (currentResource == null)
		{
			return;
		}
		Type type = _nodeTypes.FirstOrDefault((Type t) => t.Name == typeName);
		if (!(type == null))
		{
			try
			{
				NoiseNodeResource noiseNodeResource = (NoiseNodeResource)Activator.CreateInstance(type);
				noiseNodeResource.Position = position;
				currentResource.AddNode(noiseNodeResource);
			}
			catch
			{
				GD.PrintErr("Failed to create node of type: " + typeName);
			}
			RebuildGraphFromResource();
		}
	}

	public void EditResource(NoiseGraphResource resource)
	{
		graphEdit.CustomMinimumSize = new Vector2(GetRect().Size.X - toolbar.Size.X, GetRect().Size.Y);
		currentResource = resource;
		RebuildGraphFromResource();
	}

	private void RebuildGraphFromResource()
	{
		if (graphEdit == null)
		{
			return;
		}
		_currentSeed = (int)GD.Randi();
		graphEdit.ClearConnections();
		_nodes.Clear();
		for (int num = graphEdit.GetChildCount() - 1; num >= 0; num--)
		{
			Node child = graphEdit.GetChild(num);
			if (child is GraphNode)
			{
				child.QueueFree();
				graphEdit.RemoveChild(child);
			}
		}
		if (currentResource == null)
		{
			return;
		}
		int num2 = 0;
		foreach (NoiseNodeResource node in currentResource.Nodes)
		{
			GraphNode graphNode = new GraphNode();
			graphNode.Name = node.Id;
			graphNode.Title = node.TypeName;
			Vector2 vector = node.Position;
			if (vector == Vector2.Zero)
			{
				vector = new Vector2(150 * num2, 100 * num2);
			}
			graphNode.SetPositionOffset(vector);
			graphNode.UpdateMinimumSize();
			node.SetupGraphNode(graphNode, graphEdit, currentResource, _currentSeed);
			graphEdit.AddChild(graphNode, forceReadableName: false, InternalMode.Disabled);
			_nodes.Add(node, graphNode);
			graphNode.PositionOffsetChanged += GnodeOnPositionOffsetChanged;
			graphNode.NodeSelected += GnodeOnNodeSelected;
			num2++;
		}
		foreach (Variant connection in currentResource.Connections)
		{
			Dictionary dictionary = (Dictionary)connection;
			string text = (string)dictionary["from"];
			string text2 = (string)dictionary["to"];
			bool flag = false;
			bool flag2 = false;
			foreach (Node child2 in graphEdit.GetChildren())
			{
				if (child2 is GraphNode graphNode2)
				{
					if (graphNode2.Name == (StringName)text)
					{
						flag = true;
					}
					if (graphNode2.Name == (StringName)text2)
					{
						flag2 = true;
					}
				}
			}
			if (flag && flag2)
			{
				graphEdit.ConnectNode(text, (int)dictionary["from_slot"], text2, (int)dictionary["to_slot"]);
			}
		}
	}

	public override void _Process(double delta)
	{
		base._Process(delta);
		foreach (KeyValuePair<NoiseNodeResource, GraphNode> node in _nodes)
		{
			node.Key.Update(delta);
		}
	}

	private void GnodeOnNodeSelected()
	{
		if (_nodes.Count != 0)
		{
			_nodes.First((KeyValuePair<NoiseNodeResource, GraphNode> n) => n.Value.Selected);
		}
	}

	private void GnodeOnPositionOffsetChanged()
	{
		foreach (KeyValuePair<NoiseNodeResource, GraphNode> node in _nodes)
		{
			node.Key.Position = node.Value.PositionOffset;
		}
	}

	private void OnAddNodePressed()
	{
		string itemText = _typeSelect.GetItemText(_typeSelect.Selected);
		if (currentResource == null)
		{
			return;
		}
		Type type = typeof(NoiseNodeResource);
		Type[] nodeTypes = _nodeTypes;
		foreach (Type type2 in nodeTypes)
		{
			if (type2.Name == itemText)
			{
				type = type2;
				break;
			}
		}
		try
		{
			NoiseNodeResource noiseNodeResource = (NoiseNodeResource)Activator.CreateInstance(type);
			noiseNodeResource.Position = graphEdit.ScrollOffset + graphEdit.Size * 0.5f;
			currentResource.AddNode(noiseNodeResource);
		}
		catch
		{
			GD.PrintErr("Failed to create node of type: " + itemText);
		}
		RebuildGraphFromResource();
	}

	private void OnSavePressed()
	{
		if (currentResource != null)
		{
			ResourceSaver.Save(currentResource, currentResource.ResourcePath, ResourceSaver.SaverFlags.None);
			GD.Print("Saved resource: " + currentResource.ResourcePath);
		}
	}

	private void OnConnectionRequest(string fromNode, int fromSlot, string toNode, int toSlot)
	{
		if (currentResource != null)
		{
			currentResource.AddConnection(fromNode, fromSlot.ToString(), toNode, toSlot.ToString());
			graphEdit.ConnectNode(fromNode, fromSlot, toNode, toSlot);
		}
	}

	private void OnDisconnectionRequest(string fromNode, int fromSlot, string toNode, int toSlot)
	{
		if (currentResource == null)
		{
			return;
		}
		Dictionary dictionary = null;
		foreach (Variant connection in currentResource.Connections)
		{
			Dictionary dictionary2 = (Dictionary)connection;
			if ((string)dictionary2["from"] == fromNode && (string)dictionary2["to"] == toNode)
			{
				dictionary = dictionary2;
				break;
			}
		}
		if (dictionary != null)
		{
			currentResource.RemoveConnection(dictionary);
		}
		graphEdit.DisconnectNode(fromNode, fromSlot, toNode, toSlot);
	}

	private void DeleteNode(NoiseNodeResource nodeResource)
	{
		if (nodeResource != null && _nodes.ContainsKey(nodeResource))
		{
			_nodes[nodeResource].QueueFree();
			_nodes.Remove(nodeResource);
			currentResource.RemoveNode(nodeResource.Id);
			GD.Print("Deleted node: " + nodeResource.Id);
			RebuildGraphFromResource();
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(13)
		{
			new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnGraphEditGuiInput, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "ev", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(MethodName.AddNodeAtPosition, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "typeName", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector2, "position", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.EditResource, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "resource", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false)
			}, null),
			new MethodInfo(MethodName.RebuildGraphFromResource, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Process, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.GnodeOnNodeSelected, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GnodeOnPositionOffsetChanged, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnAddNodePressed, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnSavePressed, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnConnectionRequest, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "fromNode", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "fromSlot", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "toNode", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "toSlot", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.OnDisconnectionRequest, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "fromNode", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "fromSlot", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "toNode", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "toSlot", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.DeleteNode, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "nodeResource", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false)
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
		if (method == MethodName.OnGraphEditGuiInput && args.Count == 1)
		{
			OnGraphEditGuiInput(VariantUtils.ConvertTo<InputEvent>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.AddNodeAtPosition && args.Count == 2)
		{
			AddNodeAtPosition(VariantUtils.ConvertTo<string>(in args[0]), VariantUtils.ConvertTo<Vector2>(in args[1]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.EditResource && args.Count == 1)
		{
			EditResource(VariantUtils.ConvertTo<NoiseGraphResource>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.RebuildGraphFromResource && args.Count == 0)
		{
			RebuildGraphFromResource();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._Process && args.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GnodeOnNodeSelected && args.Count == 0)
		{
			GnodeOnNodeSelected();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GnodeOnPositionOffsetChanged && args.Count == 0)
		{
			GnodeOnPositionOffsetChanged();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnAddNodePressed && args.Count == 0)
		{
			OnAddNodePressed();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnSavePressed && args.Count == 0)
		{
			OnSavePressed();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnConnectionRequest && args.Count == 4)
		{
			OnConnectionRequest(VariantUtils.ConvertTo<string>(in args[0]), VariantUtils.ConvertTo<int>(in args[1]), VariantUtils.ConvertTo<string>(in args[2]), VariantUtils.ConvertTo<int>(in args[3]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnDisconnectionRequest && args.Count == 4)
		{
			OnDisconnectionRequest(VariantUtils.ConvertTo<string>(in args[0]), VariantUtils.ConvertTo<int>(in args[1]), VariantUtils.ConvertTo<string>(in args[2]), VariantUtils.ConvertTo<int>(in args[3]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.DeleteNode && args.Count == 1)
		{
			DeleteNode(VariantUtils.ConvertTo<NoiseNodeResource>(in args[0]));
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
		if (method == MethodName.OnGraphEditGuiInput)
		{
			return true;
		}
		if (method == MethodName.AddNodeAtPosition)
		{
			return true;
		}
		if (method == MethodName.EditResource)
		{
			return true;
		}
		if (method == MethodName.RebuildGraphFromResource)
		{
			return true;
		}
		if (method == MethodName._Process)
		{
			return true;
		}
		if (method == MethodName.GnodeOnNodeSelected)
		{
			return true;
		}
		if (method == MethodName.GnodeOnPositionOffsetChanged)
		{
			return true;
		}
		if (method == MethodName.OnAddNodePressed)
		{
			return true;
		}
		if (method == MethodName.OnSavePressed)
		{
			return true;
		}
		if (method == MethodName.OnConnectionRequest)
		{
			return true;
		}
		if (method == MethodName.OnDisconnectionRequest)
		{
			return true;
		}
		if (method == MethodName.DeleteNode)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.graphEdit)
		{
			graphEdit = VariantUtils.ConvertTo<GraphEdit>(in value);
			return true;
		}
		if (name == PropertyName.currentResource)
		{
			currentResource = VariantUtils.ConvertTo<NoiseGraphResource>(in value);
			return true;
		}
		if (name == PropertyName.toolbar)
		{
			toolbar = VariantUtils.ConvertTo<VBoxContainer>(in value);
			return true;
		}
		if (name == PropertyName._typeSelect)
		{
			_typeSelect = VariantUtils.ConvertTo<OptionButton>(in value);
			return true;
		}
		if (name == PropertyName._currentSeed)
		{
			_currentSeed = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.graphEdit)
		{
			value = VariantUtils.CreateFrom(in graphEdit);
			return true;
		}
		if (name == PropertyName.currentResource)
		{
			value = VariantUtils.CreateFrom(in currentResource);
			return true;
		}
		if (name == PropertyName.toolbar)
		{
			value = VariantUtils.CreateFrom(in toolbar);
			return true;
		}
		if (name == PropertyName._typeSelect)
		{
			value = VariantUtils.CreateFrom(in _typeSelect);
			return true;
		}
		if (name == PropertyName._currentSeed)
		{
			value = VariantUtils.CreateFrom(in _currentSeed);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.graphEdit, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName.currentResource, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName.toolbar, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._typeSelect, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName._currentSeed, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.graphEdit, Variant.From(in graphEdit));
		info.AddProperty(PropertyName.currentResource, Variant.From(in currentResource));
		info.AddProperty(PropertyName.toolbar, Variant.From(in toolbar));
		info.AddProperty(PropertyName._typeSelect, Variant.From(in _typeSelect));
		info.AddProperty(PropertyName._currentSeed, Variant.From(in _currentSeed));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.graphEdit, out var value))
		{
			graphEdit = value.As<GraphEdit>();
		}
		if (info.TryGetProperty(PropertyName.currentResource, out var value2))
		{
			currentResource = value2.As<NoiseGraphResource>();
		}
		if (info.TryGetProperty(PropertyName.toolbar, out var value3))
		{
			toolbar = value3.As<VBoxContainer>();
		}
		if (info.TryGetProperty(PropertyName._typeSelect, out var value4))
		{
			_typeSelect = value4.As<OptionButton>();
		}
		if (info.TryGetProperty(PropertyName._currentSeed, out var value5))
		{
			_currentSeed = value5.As<int>();
		}
	}
}
