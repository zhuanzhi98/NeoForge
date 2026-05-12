using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/SpawnGrenadesOnExplosionComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class SpawnGrenadesOnExplosionComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnExplosion = "OnExplosion";

		public static readonly StringName SpawnGrenade = "SpawnGrenade";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName GrenadeScene = "GrenadeScene";

		public static readonly StringName Amount = "Amount";

		public static readonly StringName Spread = "Spread";

		public static readonly StringName Power = "Power";

		public static readonly StringName SplitSound = "SplitSound";

		public static readonly StringName _lastNormal = "_lastNormal";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public PackedScene GrenadeScene;

	[Export(PropertyHint.None, "")]
	public int Amount = 3;

	[Export(PropertyHint.None, "")]
	public float Spread = 0.5f;

	[Export(PropertyHint.None, "")]
	public float Power;

	[Export(PropertyHint.None, "")]
	public AudioClip SplitSound;

	private Vector3 _lastNormal;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		ExplosionComponent explosionComponent = Entity.ExplosionComponent;
		explosionComponent.OnExplosion = (Action<ExplosionComponent>)Delegate.Combine(explosionComponent.OnExplosion, new Action<ExplosionComponent>(OnExplosion));
		ContactListenerComponent contactListenerComponent = Entity.ContactListenerComponent;
		contactListenerComponent.OnNewContact = (Action<PhysicsContact>)Delegate.Combine(contactListenerComponent.OnNewContact, (Action<PhysicsContact>)delegate(PhysicsContact contact)
		{
			_lastNormal = contact.Normal;
		});
	}

	private void OnExplosion(ExplosionComponent obj)
	{
		RigidBody3DEntity entity = GetEntity<RigidBody3DEntity>();
		SplitSound.Play(entity.GlobalPosition);
		if (!Entity.NetworkComponent.HasAuthority())
		{
			return;
		}
		for (int i = 0; i < Amount; i++)
		{
			Vector3 zero = Vector3.Zero;
			zero.X = GD.RandRange(-1, 1);
			zero.Y = GD.RandRange(-1, 1);
			zero.Z = GD.RandRange(-1, 1);
			zero = zero.Normalized();
			if (!_lastNormal.IsZeroApprox())
			{
				zero = (_lastNormal + zero * Spread).Normalized();
			}
			SpawnGrenade(zero);
		}
	}

	private void SpawnGrenade(Vector3 direction)
	{
		RigidBody3DEntity entity = GetEntity<RigidBody3DEntity>();
		RigidBody3D obj = Network.ComponentManager.SpawnNetworkPrefab(GrenadeScene).RootNode as RigidBody3D;
		obj.GlobalPosition = entity.GlobalPosition + direction * 0.2f;
		obj.ApplyCentralImpulseSafe(direction * Power);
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
			new MethodInfo(MethodName.OnExplosion, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "obj", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(MethodName.SpawnGrenade, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "direction", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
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
		if (method == MethodName.OnExplosion && args.Count == 1)
		{
			OnExplosion(VariantUtils.ConvertTo<ExplosionComponent>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SpawnGrenade && args.Count == 1)
		{
			SpawnGrenade(VariantUtils.ConvertTo<Vector3>(in args[0]));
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
		if (method == MethodName.OnExplosion)
		{
			return true;
		}
		if (method == MethodName.SpawnGrenade)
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
		if (name == PropertyName.GrenadeScene)
		{
			GrenadeScene = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.Amount)
		{
			Amount = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.Spread)
		{
			Spread = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.Power)
		{
			Power = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.SplitSound)
		{
			SplitSound = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName._lastNormal)
		{
			_lastNormal = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.GrenadeScene)
		{
			value = VariantUtils.CreateFrom(in GrenadeScene);
			return true;
		}
		if (name == PropertyName.Amount)
		{
			value = VariantUtils.CreateFrom(in Amount);
			return true;
		}
		if (name == PropertyName.Spread)
		{
			value = VariantUtils.CreateFrom(in Spread);
			return true;
		}
		if (name == PropertyName.Power)
		{
			value = VariantUtils.CreateFrom(in Power);
			return true;
		}
		if (name == PropertyName.SplitSound)
		{
			value = VariantUtils.CreateFrom(in SplitSound);
			return true;
		}
		if (name == PropertyName._lastNormal)
		{
			value = VariantUtils.CreateFrom(in _lastNormal);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.GrenadeScene, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.Amount, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.Spread, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.Power, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.SplitSound, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector3, PropertyName._lastNormal, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.GrenadeScene, Variant.From(in GrenadeScene));
		info.AddProperty(PropertyName.Amount, Variant.From(in Amount));
		info.AddProperty(PropertyName.Spread, Variant.From(in Spread));
		info.AddProperty(PropertyName.Power, Variant.From(in Power));
		info.AddProperty(PropertyName.SplitSound, Variant.From(in SplitSound));
		info.AddProperty(PropertyName._lastNormal, Variant.From(in _lastNormal));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.GrenadeScene, out var value))
		{
			GrenadeScene = value.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.Amount, out var value2))
		{
			Amount = value2.As<int>();
		}
		if (info.TryGetProperty(PropertyName.Spread, out var value3))
		{
			Spread = value3.As<float>();
		}
		if (info.TryGetProperty(PropertyName.Power, out var value4))
		{
			Power = value4.As<float>();
		}
		if (info.TryGetProperty(PropertyName.SplitSound, out var value5))
		{
			SplitSound = value5.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName._lastNormal, out var value6))
		{
			_lastNormal = value6.As<Vector3>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.SpawnGrenadesOnExplosionComponent;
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
