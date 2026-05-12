using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/CrownFloatComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class CrownFloatComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName OnUpdate = "OnUpdate";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName CrownHolder = "CrownHolder";

		public static readonly StringName Crown = "Crown";

		public static readonly StringName FakeCrownHolder = "FakeCrownHolder";

		public static readonly StringName FakeCrown = "FakeCrown";

		public static readonly StringName FloatHeight = "FloatHeight";

		public static readonly StringName FloatSpeed = "FloatSpeed";

		public static readonly StringName SpinSpeed = "SpinSpeed";

		public static readonly StringName LoopSpeed = "LoopSpeed";

		public static readonly StringName _startHeight = "_startHeight";

		public static readonly StringName _fakeStartHeight = "_fakeStartHeight";

		public static readonly StringName _time = "_time";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public Node3D CrownHolder;

	[Export(PropertyHint.None, "")]
	public Node3D Crown;

	[Export(PropertyHint.None, "")]
	public Node3D FakeCrownHolder;

	[Export(PropertyHint.None, "")]
	public Node3D FakeCrown;

	[Export(PropertyHint.None, "")]
	public float FloatHeight = 1f;

	[Export(PropertyHint.None, "")]
	public float FloatSpeed = 1f;

	[Export(PropertyHint.None, "")]
	public float SpinSpeed = -10f;

	[Export(PropertyHint.None, "")]
	public float LoopSpeed = 5f;

	private float _startHeight;

	private float _fakeStartHeight;

	private float _time;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		_startHeight = CrownHolder.Position.Z;
		_fakeStartHeight = FakeCrownHolder.Position.Y;
	}

	public void OnUpdate(double delta)
	{
		CrownHolder.Rotate(CrownHolder.Basis.Y.Normalized(), LoopSpeed * (float)delta);
		FakeCrownHolder.Rotate(FakeCrownHolder.Basis.Y.Normalized(), LoopSpeed * (float)delta);
		Crown.Rotate(Crown.Basis.Y.Normalized(), SpinSpeed * (float)delta);
		_time += (float)delta;
		CrownHolder.SetPosition(new Vector3(CrownHolder.Position.X, CrownHolder.Position.Y, _startHeight + Mathf.Sin(_time * FloatSpeed) * FloatHeight));
		FakeCrownHolder.SetPosition(new Vector3(FakeCrownHolder.Position.X, _fakeStartHeight + Mathf.Sin(_time * FloatSpeed) * FloatHeight, FakeCrownHolder.Position.Z));
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(3)
		{
			new MethodInfo(MethodName.OnReady, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName._Notification, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "what", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.OnReady && args.Count == 0)
		{
			OnReady();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnUpdate && args.Count == 1)
		{
			OnUpdate(VariantUtils.ConvertTo<double>(in args[0]));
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
		if (method == MethodName.OnReady)
		{
			return true;
		}
		if (method == MethodName.OnUpdate)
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
		if (name == PropertyName.CrownHolder)
		{
			CrownHolder = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.Crown)
		{
			Crown = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.FakeCrownHolder)
		{
			FakeCrownHolder = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.FakeCrown)
		{
			FakeCrown = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.FloatHeight)
		{
			FloatHeight = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.FloatSpeed)
		{
			FloatSpeed = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.SpinSpeed)
		{
			SpinSpeed = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.LoopSpeed)
		{
			LoopSpeed = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._startHeight)
		{
			_startHeight = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._fakeStartHeight)
		{
			_fakeStartHeight = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._time)
		{
			_time = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.CrownHolder)
		{
			value = VariantUtils.CreateFrom(in CrownHolder);
			return true;
		}
		if (name == PropertyName.Crown)
		{
			value = VariantUtils.CreateFrom(in Crown);
			return true;
		}
		if (name == PropertyName.FakeCrownHolder)
		{
			value = VariantUtils.CreateFrom(in FakeCrownHolder);
			return true;
		}
		if (name == PropertyName.FakeCrown)
		{
			value = VariantUtils.CreateFrom(in FakeCrown);
			return true;
		}
		if (name == PropertyName.FloatHeight)
		{
			value = VariantUtils.CreateFrom(in FloatHeight);
			return true;
		}
		if (name == PropertyName.FloatSpeed)
		{
			value = VariantUtils.CreateFrom(in FloatSpeed);
			return true;
		}
		if (name == PropertyName.SpinSpeed)
		{
			value = VariantUtils.CreateFrom(in SpinSpeed);
			return true;
		}
		if (name == PropertyName.LoopSpeed)
		{
			value = VariantUtils.CreateFrom(in LoopSpeed);
			return true;
		}
		if (name == PropertyName._startHeight)
		{
			value = VariantUtils.CreateFrom(in _startHeight);
			return true;
		}
		if (name == PropertyName._fakeStartHeight)
		{
			value = VariantUtils.CreateFrom(in _fakeStartHeight);
			return true;
		}
		if (name == PropertyName._time)
		{
			value = VariantUtils.CreateFrom(in _time);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.CrownHolder, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Crown, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.FakeCrownHolder, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.FakeCrown, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.FloatHeight, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.FloatSpeed, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.SpinSpeed, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.LoopSpeed, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName._startHeight, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._fakeStartHeight, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._time, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.CrownHolder, Variant.From(in CrownHolder));
		info.AddProperty(PropertyName.Crown, Variant.From(in Crown));
		info.AddProperty(PropertyName.FakeCrownHolder, Variant.From(in FakeCrownHolder));
		info.AddProperty(PropertyName.FakeCrown, Variant.From(in FakeCrown));
		info.AddProperty(PropertyName.FloatHeight, Variant.From(in FloatHeight));
		info.AddProperty(PropertyName.FloatSpeed, Variant.From(in FloatSpeed));
		info.AddProperty(PropertyName.SpinSpeed, Variant.From(in SpinSpeed));
		info.AddProperty(PropertyName.LoopSpeed, Variant.From(in LoopSpeed));
		info.AddProperty(PropertyName._startHeight, Variant.From(in _startHeight));
		info.AddProperty(PropertyName._fakeStartHeight, Variant.From(in _fakeStartHeight));
		info.AddProperty(PropertyName._time, Variant.From(in _time));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.CrownHolder, out var value))
		{
			CrownHolder = value.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.Crown, out var value2))
		{
			Crown = value2.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.FakeCrownHolder, out var value3))
		{
			FakeCrownHolder = value3.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.FakeCrown, out var value4))
		{
			FakeCrown = value4.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.FloatHeight, out var value5))
		{
			FloatHeight = value5.As<float>();
		}
		if (info.TryGetProperty(PropertyName.FloatSpeed, out var value6))
		{
			FloatSpeed = value6.As<float>();
		}
		if (info.TryGetProperty(PropertyName.SpinSpeed, out var value7))
		{
			SpinSpeed = value7.As<float>();
		}
		if (info.TryGetProperty(PropertyName.LoopSpeed, out var value8))
		{
			LoopSpeed = value8.As<float>();
		}
		if (info.TryGetProperty(PropertyName._startHeight, out var value9))
		{
			_startHeight = value9.As<float>();
		}
		if (info.TryGetProperty(PropertyName._fakeStartHeight, out var value10))
		{
			_fakeStartHeight = value10.As<float>();
		}
		if (info.TryGetProperty(PropertyName._time, out var value11))
		{
			_time = value11.As<float>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.CrownFloatComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public LifecycleUpdateType GetUpdateType()
	{
		return LifecycleUpdateType.Update;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ProcessNotification(int what)
	{
		LifecycleHelper.ProcessNotification(this, this, what);
	}
}
