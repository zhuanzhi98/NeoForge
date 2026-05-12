using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://addons/tdd_shared_code/lifecycle/LifecycleManager.cs")]
public class LifecycleManager : Node
{
	public new class MethodName : Node.MethodName
	{
		public new static readonly StringName _EnterTree = "_EnterTree";

		public new static readonly StringName _Ready = "_Ready";

		public new static readonly StringName _Process = "_Process";

		public new static readonly StringName _PhysicsProcess = "_PhysicsProcess";

		public static readonly StringName ProcessAddCommands = "ProcessAddCommands";
	}

	public new class PropertyName : Node.PropertyName
	{
	}

	public new class SignalName : Node.SignalName
	{
	}

	public static LifecycleManager Instance;

	private readonly List<ILifecycleHandler> _addedHandler = new List<ILifecycleHandler>(32);

	private readonly Queue<ILifecycleHandler> _addCommands = new Queue<ILifecycleHandler>(32);

	public override void _EnterTree()
	{
		base._EnterTree();
		Instance = this;
	}

	public override void _Ready()
	{
		base._Ready();
		base.ProcessPriority = int.MinValue;
	}

	public void Register(ILifecycleHandler handler)
	{
		_addCommands.Enqueue(handler);
		LifecycleUpdateType updateType = handler.GetUpdateType();
		Node node = (Node)handler;
		if (updateType.HasFlag(LifecycleUpdateType.Update))
		{
			node.SetProcess(enable: true);
		}
		if (updateType.HasFlag(LifecycleUpdateType.PhysicUpdate))
		{
			node.SetPhysicsProcess(enable: true);
		}
	}

	public void Unregister(ILifecycleHandler handler)
	{
		_addedHandler.Remove(handler);
		LifecycleUpdateType updateType = handler.GetUpdateType();
		Node node = (Node)handler;
		if (updateType.HasFlag(LifecycleUpdateType.Update))
		{
			node.SetProcess(enable: false);
		}
		if (updateType.HasFlag(LifecycleUpdateType.PhysicUpdate))
		{
			node.SetPhysicsProcess(enable: false);
		}
	}

	public override void _Process(double delta)
	{
		base._Process(delta);
		ProcessAddCommands();
	}

	public override void _PhysicsProcess(double delta)
	{
		base._PhysicsProcess(delta);
		ProcessAddCommands();
	}

	public ReadOnlyCollection<ILifecycleHandler> GetHandlers()
	{
		return _addedHandler.AsReadOnly();
	}

	private void ProcessAddCommands()
	{
		while (_addCommands.Count > 0)
		{
			ILifecycleHandler lifecycleHandler = _addCommands.Dequeue();
			if (GodotObject.IsInstanceValid((GodotObject)lifecycleHandler))
			{
				_addedHandler.Add(lifecycleHandler);
				lifecycleHandler.OnStart();
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(5)
		{
			new MethodInfo(MethodName._EnterTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Process, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName._PhysicsProcess, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.ProcessAddCommands, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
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
		if (method == MethodName._Ready && args.Count == 0)
		{
			_Ready();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._Process && args.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._PhysicsProcess && args.Count == 1)
		{
			_PhysicsProcess(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ProcessAddCommands && args.Count == 0)
		{
			ProcessAddCommands();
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
		if (method == MethodName._Ready)
		{
			return true;
		}
		if (method == MethodName._Process)
		{
			return true;
		}
		if (method == MethodName._PhysicsProcess)
		{
			return true;
		}
		if (method == MethodName.ProcessAddCommands)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
	}
}
