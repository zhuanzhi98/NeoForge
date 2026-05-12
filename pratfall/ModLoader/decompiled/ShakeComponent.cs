using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/ShakeComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class ShakeComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnUpdate = "OnUpdate";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName AxisMultiplier = "AxisMultiplier";

		public static readonly StringName ShakeStrength = "ShakeStrength";

		public static readonly StringName Enabled = "Enabled";

		public static readonly StringName NodeToShake = "NodeToShake";

		public static readonly StringName _initialPosition = "_initialPosition";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public Vector3 AxisMultiplier = new Vector3(1f, 1f, 1f);

	[Export(PropertyHint.None, "")]
	public float ShakeStrength = 1f;

	[Export(PropertyHint.None, "")]
	public bool Enabled;

	[Export(PropertyHint.None, "")]
	public Node3D NodeToShake;

	private Vector3 _initialPosition;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		_initialPosition = NodeToShake.Position;
	}

	public void OnUpdate(double delta)
	{
		if (Enabled)
		{
			Vector3 vector = default(Vector3);
			vector.X = (float)GD.RandRange(0f - ShakeStrength, ShakeStrength) * AxisMultiplier.X;
			vector.Y = (float)GD.RandRange(0f - ShakeStrength, ShakeStrength) * AxisMultiplier.Y;
			vector.Z = (float)GD.RandRange(0f - ShakeStrength, ShakeStrength) * AxisMultiplier.Z;
			NodeToShake.Position = _initialPosition + vector;
		}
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
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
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
		if (method == MethodName.OnStart && args.Count == 0)
		{
			OnStart();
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
		if (method == MethodName.OnStart)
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
		if (name == PropertyName.AxisMultiplier)
		{
			AxisMultiplier = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == PropertyName.ShakeStrength)
		{
			ShakeStrength = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.Enabled)
		{
			Enabled = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.NodeToShake)
		{
			NodeToShake = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName._initialPosition)
		{
			_initialPosition = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.AxisMultiplier)
		{
			value = VariantUtils.CreateFrom(in AxisMultiplier);
			return true;
		}
		if (name == PropertyName.ShakeStrength)
		{
			value = VariantUtils.CreateFrom(in ShakeStrength);
			return true;
		}
		if (name == PropertyName.Enabled)
		{
			value = VariantUtils.CreateFrom(in Enabled);
			return true;
		}
		if (name == PropertyName.NodeToShake)
		{
			value = VariantUtils.CreateFrom(in NodeToShake);
			return true;
		}
		if (name == PropertyName._initialPosition)
		{
			value = VariantUtils.CreateFrom(in _initialPosition);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Vector3, PropertyName.AxisMultiplier, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.ShakeStrength, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.Enabled, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.NodeToShake, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector3, PropertyName._initialPosition, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.AxisMultiplier, Variant.From(in AxisMultiplier));
		info.AddProperty(PropertyName.ShakeStrength, Variant.From(in ShakeStrength));
		info.AddProperty(PropertyName.Enabled, Variant.From(in Enabled));
		info.AddProperty(PropertyName.NodeToShake, Variant.From(in NodeToShake));
		info.AddProperty(PropertyName._initialPosition, Variant.From(in _initialPosition));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.AxisMultiplier, out var value))
		{
			AxisMultiplier = value.As<Vector3>();
		}
		if (info.TryGetProperty(PropertyName.ShakeStrength, out var value2))
		{
			ShakeStrength = value2.As<float>();
		}
		if (info.TryGetProperty(PropertyName.Enabled, out var value3))
		{
			Enabled = value3.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.NodeToShake, out var value4))
		{
			NodeToShake = value4.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName._initialPosition, out var value5))
		{
			_initialPosition = value5.As<Vector3>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.ShakeComponent;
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
