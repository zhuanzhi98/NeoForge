#define DEBUG
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[ScriptPath("res://scripts/gameplay/interaction/NetworkTransformComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class NetworkTransformComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public new static readonly StringName _Ready = "_Ready";

		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName ApplyTransform = "ApplyTransform";

		public static readonly StringName UpdateNetVariables = "UpdateNetVariables";

		public new static readonly StringName _PhysicsProcess = "_PhysicsProcess";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName Enabled = "Enabled";

		public static readonly StringName EnabledInitially = "EnabledInitially";

		public static readonly StringName LocalTransform = "LocalTransform";

		public static readonly StringName SyncVelocities = "SyncVelocities";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public bool EnabledInitially = true;

	[Export(PropertyHint.None, "")]
	public bool LocalTransform;

	[Export(PropertyHint.None, "")]
	public bool SyncVelocities = true;

	private readonly NetworkVarVector3 _position = new NetworkVarVector3();

	private readonly NetworkVarVector3 _rotation = new NetworkVarVector3();

	private readonly NetworkVarVector3 _linearVelocity = new NetworkVarVector3();

	private readonly NetworkVarVector3 _angularVelocity = new NetworkVarVector3();

	private readonly NetworkVarBool _enabled = new NetworkVarBool(value: true);

	private readonly NetworkVarBool _frozen = new NetworkVarBool(value: true);

	private IEntity __internalEntity;

	public bool Enabled
	{
		get
		{
			return _enabled.Value;
		}
		set
		{
			if (Entity.NetworkComponent.HasAuthority())
			{
				_enabled.Value = value;
			}
		}
	}

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public override void _Ready()
	{
		base._Ready();
		Entity.NetworkComponent.RegisterVar(_enabled);
		Entity.NetworkComponent.RegisterVar(_position);
		Entity.NetworkComponent.RegisterVar(_rotation);
		Entity.NetworkComponent.RegisterVar(_linearVelocity);
		Entity.NetworkComponent.RegisterVar(_angularVelocity);
		Entity.NetworkComponent.RegisterVar(_frozen);
		_position.OnRemoteValueChanged += delegate(Vector3 newValue)
		{
			if (Enabled)
			{
				Node3D entity = GetEntity<Node3D>();
				if (entity.IsValid())
				{
					if (!newValue.IsFinite())
					{
						Log.Error($"Invalid position:\n{newValue} ({GetPath()})", null, "C:\\Dev\\pratfall\\Project\\scripts\\gameplay\\interaction\\NetworkTransformComponent.cs", 51);
					}
					else if (LocalTransform)
					{
						entity.Position = newValue;
					}
					else if (entity.GlobalPosition.DistanceSquaredTo(newValue) > 0.010000001f)
					{
						entity.GlobalPosition = newValue;
					}
				}
			}
		};
		_rotation.OnRemoteValueChanged += delegate(Vector3 newValue)
		{
			if (Enabled)
			{
				Node3D entity = GetEntity<Node3D>();
				if (entity.IsValid())
				{
					if (LocalTransform)
					{
						entity.Rotation = newValue;
					}
					else
					{
						entity.GlobalRotation = newValue;
					}
				}
			}
		};
		_linearVelocity.OnRemoteValueChanged += delegate(Vector3 newValue)
		{
			if (Enabled)
			{
				RigidBody3D entity = GetEntity<RigidBody3D>();
				if (entity.IsValid())
				{
					entity.LinearVelocity = newValue;
				}
			}
		};
		_angularVelocity.OnRemoteValueChanged += delegate(Vector3 newValue)
		{
			if (Enabled)
			{
				RigidBody3D entity = GetEntity<RigidBody3D>();
				if (entity.IsValid())
				{
					entity.AngularVelocity = newValue;
				}
			}
		};
		_frozen.OnRemoteValueChanged += delegate(bool newValue)
		{
			RigidBody3D entity = GetEntity<RigidBody3D>();
			if (entity.IsValid())
			{
				entity.Freeze = newValue;
			}
		};
	}

	public void OnStart()
	{
		UpdateNetVariables();
		if (Entity.NetworkComponent.HasAuthority())
		{
			_enabled.Value = EnabledInitially;
		}
		WaitFrameJob.Create(delegate
		{
			if (this.IsValid())
			{
				ApplyTransform();
			}
		}, 1uL);
	}

	public void ApplyTransform()
	{
		if (!Enabled || Entity.NetworkComponent.HasAuthority())
		{
			return;
		}
		if (!_position.Value.IsFinite())
		{
			Log.Error($"Invalid position:\n{_position.Value} ({GetPath()})", null, "C:\\Dev\\pratfall\\Project\\scripts\\gameplay\\interaction\\NetworkTransformComponent.cs", 136);
			return;
		}
		if (LocalTransform)
		{
			GetEntity<Node3D>().Position = _position.Value;
			GetEntity<Node3D>().Rotation = _rotation.Value;
		}
		else
		{
			GetEntity<Node3D>().GlobalPosition = _position.Value;
			GetEntity<Node3D>().GlobalRotation = _rotation.Value;
		}
		if (Entity is RigidBody3D rigidBody3D)
		{
			rigidBody3D.Freeze = _frozen.Value;
		}
	}

	private void UpdateNetVariables()
	{
		if (!Enabled)
		{
			return;
		}
		NetworkComponent networkComponent = Entity.NetworkComponent;
		if (networkComponent.IsValid() && networkComponent.HasAuthority())
		{
			Node3D entity = GetEntity<Node3D>();
			if (LocalTransform)
			{
				_position.Value = entity.Position;
				_rotation.Value = entity.Rotation;
			}
			else
			{
				_position.Value = entity.GlobalPosition;
				_rotation.Value = entity.GlobalRotation;
			}
			if (SyncVelocities && Entity is RigidBody3D rigidBody3D)
			{
				_linearVelocity.Value = rigidBody3D.LinearVelocity;
				_angularVelocity.Value = rigidBody3D.AngularVelocity;
			}
			if (Entity is RigidBody3D rigidBody3D2)
			{
				_frozen.Value = rigidBody3D2.Freeze;
			}
		}
	}

	public override void _PhysicsProcess(double delta)
	{
		base._PhysicsProcess(delta);
		UpdateNetVariables();
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(6)
		{
			new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ApplyTransform, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.UpdateNetVariables, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._PhysicsProcess, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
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
		if (method == MethodName._Ready && args.Count == 0)
		{
			_Ready();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnStart && args.Count == 0)
		{
			OnStart();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ApplyTransform && args.Count == 0)
		{
			ApplyTransform();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UpdateNetVariables && args.Count == 0)
		{
			UpdateNetVariables();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._PhysicsProcess && args.Count == 1)
		{
			_PhysicsProcess(VariantUtils.ConvertTo<double>(in args[0]));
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
		if (method == MethodName._Ready)
		{
			return true;
		}
		if (method == MethodName.OnStart)
		{
			return true;
		}
		if (method == MethodName.ApplyTransform)
		{
			return true;
		}
		if (method == MethodName.UpdateNetVariables)
		{
			return true;
		}
		if (method == MethodName._PhysicsProcess)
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
		if (name == PropertyName.Enabled)
		{
			Enabled = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.EnabledInitially)
		{
			EnabledInitially = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.LocalTransform)
		{
			LocalTransform = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.SyncVelocities)
		{
			SyncVelocities = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Enabled)
		{
			value = VariantUtils.CreateFrom<bool>(Enabled);
			return true;
		}
		if (name == PropertyName.EnabledInitially)
		{
			value = VariantUtils.CreateFrom(in EnabledInitially);
			return true;
		}
		if (name == PropertyName.LocalTransform)
		{
			value = VariantUtils.CreateFrom(in LocalTransform);
			return true;
		}
		if (name == PropertyName.SyncVelocities)
		{
			value = VariantUtils.CreateFrom(in SyncVelocities);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Bool, PropertyName.EnabledInitially, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.LocalTransform, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.SyncVelocities, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.Enabled, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Enabled, Variant.From<bool>(Enabled));
		info.AddProperty(PropertyName.EnabledInitially, Variant.From(in EnabledInitially));
		info.AddProperty(PropertyName.LocalTransform, Variant.From(in LocalTransform));
		info.AddProperty(PropertyName.SyncVelocities, Variant.From(in SyncVelocities));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Enabled, out var value))
		{
			Enabled = value.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.EnabledInitially, out var value2))
		{
			EnabledInitially = value2.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.LocalTransform, out var value3))
		{
			LocalTransform = value3.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.SyncVelocities, out var value4))
		{
			SyncVelocities = value4.As<bool>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.NetworkTransformComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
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
