using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/StickyComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class StickyComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName OnUpdate = "OnUpdate";

		public static readonly StringName OnDropped = "OnDropped";

		public static readonly StringName OnPickedUp = "OnPickedUp";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName InteractableComponent = "InteractableComponent";

		public static readonly StringName AlignOnStick = "AlignOnStick";

		public static readonly StringName OnlyStickyAfterThrow = "OnlyStickyAfterThrow";

		public static readonly StringName FakeReparentToStuckObject = "FakeReparentToStuckObject";

		public static readonly StringName KillOnStick = "KillOnStick";

		public static readonly StringName DisableColliderOnStick = "DisableColliderOnStick";

		public static readonly StringName StickSound = "StickSound";

		public static readonly StringName GameEventTagOnStick = "GameEventTagOnStick";

		public static readonly StringName _thrown = "_thrown";

		public static readonly StringName _localStuckTransform = "_localStuckTransform";

		public static readonly StringName _stuckToObject = "_stuckToObject";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public InteractableComponent InteractableComponent;

	[Export(PropertyHint.None, "")]
	public bool AlignOnStick;

	[Export(PropertyHint.None, "")]
	public bool OnlyStickyAfterThrow = true;

	[Export(PropertyHint.None, "")]
	public bool FakeReparentToStuckObject = true;

	[Export(PropertyHint.None, "")]
	public bool KillOnStick;

	[Export(PropertyHint.None, "")]
	public bool DisableColliderOnStick = true;

	[Export(PropertyHint.None, "")]
	public AudioClip StickSound;

	[Export(PropertyHint.None, "")]
	public GameplayTag GameEventTagOnStick;

	public Action<Node3D> OnStuckToObject;

	public Action<StickyComponent> OnStuck;

	private bool _thrown;

	private Transform3D _localStuckTransform;

	private Node3D _stuckToObject;

	private NetworkVarBool _isStuck = new NetworkVarBool();

	private List<CollisionShape3D> _disabledCollisionShapes = new List<CollisionShape3D>();

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_isStuck);
		_isStuck.OnValueChanged += delegate(bool b)
		{
			if (b && DisableColliderOnStick)
			{
				Helper.IterateChildrenRecursively(GetEntity<Node3D>(), (Node n) => false, delegate(CollisionShape3D collider)
				{
					if (!collider.Disabled)
					{
						collider.Disabled = true;
						_disabledCollisionShapes.Add(collider);
					}
				});
			}
			else if (!b && DisableColliderOnStick)
			{
				foreach (CollisionShape3D disabledCollisionShape in _disabledCollisionShapes)
				{
					disabledCollisionShape.Disabled = false;
				}
				_disabledCollisionShapes.Clear();
			}
		};
	}

	public void OnStart()
	{
		ContactListenerComponent contactListenerComponent = Entity.ContactListenerComponent;
		contactListenerComponent.OnNewContact = (Action<PhysicsContact>)Delegate.Combine(contactListenerComponent.OnNewContact, new Action<PhysicsContact>(OnNewContact));
		if (InteractableComponent.IsValid())
		{
			InteractableComponent interactableComponent = InteractableComponent;
			interactableComponent.OnDropped = (Action<InteractableComponent, InteractableHolderComponent, bool>)Delegate.Combine(interactableComponent.OnDropped, new Action<InteractableComponent, InteractableHolderComponent, bool>(OnDropped));
			InteractableComponent interactableComponent2 = InteractableComponent;
			interactableComponent2.OnPickedUp = (Action<InteractableComponent, InteractableHolderComponent>)Delegate.Combine(interactableComponent2.OnPickedUp, new Action<InteractableComponent, InteractableHolderComponent>(OnPickedUp));
		}
	}

	public void OnDestroy()
	{
		ContactListenerComponent contactListenerComponent = Entity.ContactListenerComponent;
		contactListenerComponent.OnNewContact = (Action<PhysicsContact>)Delegate.Remove(contactListenerComponent.OnNewContact, new Action<PhysicsContact>(OnNewContact));
		if (InteractableComponent.IsValid())
		{
			InteractableComponent interactableComponent = InteractableComponent;
			interactableComponent.OnDropped = (Action<InteractableComponent, InteractableHolderComponent, bool>)Delegate.Remove(interactableComponent.OnDropped, new Action<InteractableComponent, InteractableHolderComponent, bool>(OnDropped));
			InteractableComponent interactableComponent2 = InteractableComponent;
			interactableComponent2.OnPickedUp = (Action<InteractableComponent, InteractableHolderComponent>)Delegate.Remove(interactableComponent2.OnPickedUp, new Action<InteractableComponent, InteractableHolderComponent>(OnPickedUp));
		}
	}

	public void OnUpdate(double delta)
	{
		if (_stuckToObject.IsValid() && _stuckToObject.IsInsideTree())
		{
			Node3D entity = GetEntity<Node3D>();
			Transform3D globalTransform = _stuckToObject.GlobalTransform * _localStuckTransform;
			if (globalTransform.IsFinite())
			{
				entity.GlobalTransform = globalTransform;
			}
		}
	}

	private void OnDropped(InteractableComponent interactable, InteractableHolderComponent holder, bool wasThrown)
	{
		if (wasThrown)
		{
			_thrown = true;
		}
		else
		{
			_thrown = false;
		}
	}

	private void OnPickedUp(InteractableComponent arg1, InteractableHolderComponent arg2)
	{
		_stuckToObject = null;
		if (Entity.NetworkComponent.HasAuthority())
		{
			_isStuck.Value = false;
		}
	}

	private void OnNewContact(PhysicsContact obj)
	{
		RigidBody3DEntity entity = GetEntity<RigidBody3DEntity>();
		if ((OnlyStickyAfterThrow && !_thrown) || (obj.Body.IsValid() && obj.Body.CollisionLayer == 16))
		{
			return;
		}
		_isStuck.Value = true;
		StickSound.Play(obj.Position);
		if (AlignOnStick && _thrown)
		{
			if (entity.LinearVelocity.Length() >= 2f)
			{
				entity.GlobalPosition = obj.Position;
				entity.LookAtSafe(obj.Position + obj.Normal, Vector3.Up);
				entity.Freeze = true;
			}
		}
		else
		{
			entity.Freeze = true;
		}
		OnStuck?.Invoke(this);
		if (entity.Freeze && FakeReparentToStuckObject && !_stuckToObject.IsValid())
		{
			_stuckToObject = obj.Body;
			if (_stuckToObject.IsValid())
			{
				_localStuckTransform = _stuckToObject.GlobalTransform.AffineInverse() * entity.GlobalTransform;
				OnStuckToObject?.Invoke(_stuckToObject);
				if (GameEventTagOnStick.IsValid())
				{
					GameEventBus.Instance.SendEvent(GameEventTagOnStick, new GameEvent<IEntity, Node3D>(Entity, _stuckToObject));
				}
			}
		}
		if (KillOnStick)
		{
			Entity.DeathComponent.Kill();
		}
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(7)
		{
			new MethodInfo(MethodName.OnReady, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.OnDropped, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "interactable", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false),
				new PropertyInfo(Variant.Type.Object, "holder", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false),
				new PropertyInfo(Variant.Type.Bool, "wasThrown", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.OnPickedUp, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "arg1", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false),
				new PropertyInfo(Variant.Type.Object, "arg2", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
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
		if (method == MethodName.OnStart && args.Count == 0)
		{
			OnStart();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnDestroy && args.Count == 0)
		{
			OnDestroy();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnUpdate && args.Count == 1)
		{
			OnUpdate(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnDropped && args.Count == 3)
		{
			OnDropped(VariantUtils.ConvertTo<InteractableComponent>(in args[0]), VariantUtils.ConvertTo<InteractableHolderComponent>(in args[1]), VariantUtils.ConvertTo<bool>(in args[2]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnPickedUp && args.Count == 2)
		{
			OnPickedUp(VariantUtils.ConvertTo<InteractableComponent>(in args[0]), VariantUtils.ConvertTo<InteractableHolderComponent>(in args[1]));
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
		if (method == MethodName.OnStart)
		{
			return true;
		}
		if (method == MethodName.OnDestroy)
		{
			return true;
		}
		if (method == MethodName.OnUpdate)
		{
			return true;
		}
		if (method == MethodName.OnDropped)
		{
			return true;
		}
		if (method == MethodName.OnPickedUp)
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
		if (name == PropertyName.InteractableComponent)
		{
			InteractableComponent = VariantUtils.ConvertTo<InteractableComponent>(in value);
			return true;
		}
		if (name == PropertyName.AlignOnStick)
		{
			AlignOnStick = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.OnlyStickyAfterThrow)
		{
			OnlyStickyAfterThrow = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.FakeReparentToStuckObject)
		{
			FakeReparentToStuckObject = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.KillOnStick)
		{
			KillOnStick = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.DisableColliderOnStick)
		{
			DisableColliderOnStick = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.StickSound)
		{
			StickSound = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.GameEventTagOnStick)
		{
			GameEventTagOnStick = VariantUtils.ConvertTo<GameplayTag>(in value);
			return true;
		}
		if (name == PropertyName._thrown)
		{
			_thrown = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._localStuckTransform)
		{
			_localStuckTransform = VariantUtils.ConvertTo<Transform3D>(in value);
			return true;
		}
		if (name == PropertyName._stuckToObject)
		{
			_stuckToObject = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.InteractableComponent)
		{
			value = VariantUtils.CreateFrom(in InteractableComponent);
			return true;
		}
		if (name == PropertyName.AlignOnStick)
		{
			value = VariantUtils.CreateFrom(in AlignOnStick);
			return true;
		}
		if (name == PropertyName.OnlyStickyAfterThrow)
		{
			value = VariantUtils.CreateFrom(in OnlyStickyAfterThrow);
			return true;
		}
		if (name == PropertyName.FakeReparentToStuckObject)
		{
			value = VariantUtils.CreateFrom(in FakeReparentToStuckObject);
			return true;
		}
		if (name == PropertyName.KillOnStick)
		{
			value = VariantUtils.CreateFrom(in KillOnStick);
			return true;
		}
		if (name == PropertyName.DisableColliderOnStick)
		{
			value = VariantUtils.CreateFrom(in DisableColliderOnStick);
			return true;
		}
		if (name == PropertyName.StickSound)
		{
			value = VariantUtils.CreateFrom(in StickSound);
			return true;
		}
		if (name == PropertyName.GameEventTagOnStick)
		{
			value = VariantUtils.CreateFrom(in GameEventTagOnStick);
			return true;
		}
		if (name == PropertyName._thrown)
		{
			value = VariantUtils.CreateFrom(in _thrown);
			return true;
		}
		if (name == PropertyName._localStuckTransform)
		{
			value = VariantUtils.CreateFrom(in _localStuckTransform);
			return true;
		}
		if (name == PropertyName._stuckToObject)
		{
			value = VariantUtils.CreateFrom(in _stuckToObject);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.InteractableComponent, PropertyHint.NodeType, "InteractableComponent", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.AlignOnStick, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.OnlyStickyAfterThrow, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.FakeReparentToStuckObject, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.KillOnStick, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.DisableColliderOnStick, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.StickSound, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.GameEventTagOnStick, PropertyHint.ResourceType, "GameplayTag", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName._thrown, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Transform3D, PropertyName._localStuckTransform, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._stuckToObject, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.InteractableComponent, Variant.From(in InteractableComponent));
		info.AddProperty(PropertyName.AlignOnStick, Variant.From(in AlignOnStick));
		info.AddProperty(PropertyName.OnlyStickyAfterThrow, Variant.From(in OnlyStickyAfterThrow));
		info.AddProperty(PropertyName.FakeReparentToStuckObject, Variant.From(in FakeReparentToStuckObject));
		info.AddProperty(PropertyName.KillOnStick, Variant.From(in KillOnStick));
		info.AddProperty(PropertyName.DisableColliderOnStick, Variant.From(in DisableColliderOnStick));
		info.AddProperty(PropertyName.StickSound, Variant.From(in StickSound));
		info.AddProperty(PropertyName.GameEventTagOnStick, Variant.From(in GameEventTagOnStick));
		info.AddProperty(PropertyName._thrown, Variant.From(in _thrown));
		info.AddProperty(PropertyName._localStuckTransform, Variant.From(in _localStuckTransform));
		info.AddProperty(PropertyName._stuckToObject, Variant.From(in _stuckToObject));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.InteractableComponent, out var value))
		{
			InteractableComponent = value.As<InteractableComponent>();
		}
		if (info.TryGetProperty(PropertyName.AlignOnStick, out var value2))
		{
			AlignOnStick = value2.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.OnlyStickyAfterThrow, out var value3))
		{
			OnlyStickyAfterThrow = value3.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.FakeReparentToStuckObject, out var value4))
		{
			FakeReparentToStuckObject = value4.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.KillOnStick, out var value5))
		{
			KillOnStick = value5.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.DisableColliderOnStick, out var value6))
		{
			DisableColliderOnStick = value6.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.StickSound, out var value7))
		{
			StickSound = value7.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.GameEventTagOnStick, out var value8))
		{
			GameEventTagOnStick = value8.As<GameplayTag>();
		}
		if (info.TryGetProperty(PropertyName._thrown, out var value9))
		{
			_thrown = value9.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._localStuckTransform, out var value10))
		{
			_localStuckTransform = value10.As<Transform3D>();
		}
		if (info.TryGetProperty(PropertyName._stuckToObject, out var value11))
		{
			_stuckToObject = value11.As<Node3D>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.StickyComponent;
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
