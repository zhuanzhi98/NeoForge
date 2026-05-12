using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/ExplosionComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class ExplosionComponent : Node3D, IComponent, ILifecycleHandler
{
	public new class MethodName : Node3D.MethodName
	{
		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName StartDetonation = "StartDetonation";

		public static readonly StringName StopDetonation = "StopDetonation";

		public static readonly StringName Detonate = "Detonate";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node3D.PropertyName
	{
		public static readonly StringName DetonationDelay = "DetonationDelay";

		public static readonly StringName DetonationRadius = "DetonationRadius";

		public static readonly StringName DetonationDamage = "DetonationDamage";

		public static readonly StringName SetInvisibleOnExplosion = "SetInvisibleOnExplosion";

		public static readonly StringName MaterialConfig = "MaterialConfig";

		public static readonly StringName AutoExplode = "AutoExplode";

		public static readonly StringName TriggerAudio = "TriggerAudio";

		public static readonly StringName IsRandomExplosion = "IsRandomExplosion";
	}

	public new class SignalName : Node3D.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public float DetonationDelay = 3f;

	[Export(PropertyHint.None, "")]
	public float DetonationRadius = 5f;

	[Export(PropertyHint.None, "")]
	public float DetonationDamage = 500f;

	[Export(PropertyHint.None, "")]
	public bool SetInvisibleOnExplosion;

	[Export(PropertyHint.None, "")]
	public MaterialConfig MaterialConfig;

	[Export(PropertyHint.None, "")]
	public bool AutoExplode;

	[Export(PropertyHint.None, "")]
	public AudioClip TriggerAudio;

	[Export(PropertyHint.None, "")]
	public bool IsRandomExplosion;

	public Action<ExplosionComponent> OnStartDetonation;

	public Action<ExplosionComponent> OnStopDetonation;

	public Action<ExplosionComponent> OnExplosion;

	private JobHandle _detonateJob;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		if (AutoExplode)
		{
			StartDetonation();
		}
	}

	public void StartDetonation()
	{
		if (!_detonateJob.IsValid())
		{
			Node3D entity = GetEntity<Node3D>();
			TriggerAudio.Play(entity.GlobalPosition);
			OnStartDetonation?.Invoke(this);
			_detonateJob = WaitJob.Create(delegate
			{
				Detonate();
			}, DetonationDelay);
		}
	}

	public void StopDetonation()
	{
		OnStopDetonation?.Invoke(this);
		Job.Cancel(ref _detonateJob);
	}

	protected virtual void Detonate()
	{
		if (!this.IsValid())
		{
			return;
		}
		Node3D root = GetEntity<Node3D>();
		if (root is RigidBody3D rigidBody3D)
		{
			rigidBody3D.Freeze = true;
		}
		if (SetInvisibleOnExplosion)
		{
			root.Visible = false;
		}
		OnExplosion?.Invoke(this);
		root.SetPhysicsProcess(enable: false);
		Helper.IterateChildrenRecursively(root, (Node child) => false, delegate(CollisionShape3D child)
		{
			child.Disabled = true;
		});
		if (!Entity.NetworkComponent.HasAuthority())
		{
			return;
		}
		if (DetonationRadius > 0f)
		{
			ExplosionManager.Instance.SpawnExplosionInNetwork(root.GlobalPosition, DetonationRadius, DetonationDamage, 1f, MaterialConfig, IsRandomExplosion);
		}
		Entity.NetworkComponent.CanChangeOwner = false;
		WaitJob.Create(delegate
		{
			if (this.IsValid())
			{
				root.QueueFree();
			}
		}, 6.0);
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(5)
		{
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.StartDetonation, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.StopDetonation, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.Detonate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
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
		if (method == MethodName.StartDetonation && args.Count == 0)
		{
			StartDetonation();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.StopDetonation && args.Count == 0)
		{
			StopDetonation();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.Detonate && args.Count == 0)
		{
			Detonate();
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
		if (method == MethodName.StartDetonation)
		{
			return true;
		}
		if (method == MethodName.StopDetonation)
		{
			return true;
		}
		if (method == MethodName.Detonate)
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
		if (name == PropertyName.DetonationDelay)
		{
			DetonationDelay = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.DetonationRadius)
		{
			DetonationRadius = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.DetonationDamage)
		{
			DetonationDamage = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.SetInvisibleOnExplosion)
		{
			SetInvisibleOnExplosion = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.MaterialConfig)
		{
			MaterialConfig = VariantUtils.ConvertTo<MaterialConfig>(in value);
			return true;
		}
		if (name == PropertyName.AutoExplode)
		{
			AutoExplode = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.TriggerAudio)
		{
			TriggerAudio = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.IsRandomExplosion)
		{
			IsRandomExplosion = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.DetonationDelay)
		{
			value = VariantUtils.CreateFrom(in DetonationDelay);
			return true;
		}
		if (name == PropertyName.DetonationRadius)
		{
			value = VariantUtils.CreateFrom(in DetonationRadius);
			return true;
		}
		if (name == PropertyName.DetonationDamage)
		{
			value = VariantUtils.CreateFrom(in DetonationDamage);
			return true;
		}
		if (name == PropertyName.SetInvisibleOnExplosion)
		{
			value = VariantUtils.CreateFrom(in SetInvisibleOnExplosion);
			return true;
		}
		if (name == PropertyName.MaterialConfig)
		{
			value = VariantUtils.CreateFrom(in MaterialConfig);
			return true;
		}
		if (name == PropertyName.AutoExplode)
		{
			value = VariantUtils.CreateFrom(in AutoExplode);
			return true;
		}
		if (name == PropertyName.TriggerAudio)
		{
			value = VariantUtils.CreateFrom(in TriggerAudio);
			return true;
		}
		if (name == PropertyName.IsRandomExplosion)
		{
			value = VariantUtils.CreateFrom(in IsRandomExplosion);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, PropertyName.DetonationDelay, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.DetonationRadius, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.DetonationDamage, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.SetInvisibleOnExplosion, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.MaterialConfig, PropertyHint.ResourceType, "MaterialConfig", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.AutoExplode, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.TriggerAudio, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.IsRandomExplosion, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.DetonationDelay, Variant.From(in DetonationDelay));
		info.AddProperty(PropertyName.DetonationRadius, Variant.From(in DetonationRadius));
		info.AddProperty(PropertyName.DetonationDamage, Variant.From(in DetonationDamage));
		info.AddProperty(PropertyName.SetInvisibleOnExplosion, Variant.From(in SetInvisibleOnExplosion));
		info.AddProperty(PropertyName.MaterialConfig, Variant.From(in MaterialConfig));
		info.AddProperty(PropertyName.AutoExplode, Variant.From(in AutoExplode));
		info.AddProperty(PropertyName.TriggerAudio, Variant.From(in TriggerAudio));
		info.AddProperty(PropertyName.IsRandomExplosion, Variant.From(in IsRandomExplosion));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.DetonationDelay, out var value))
		{
			DetonationDelay = value.As<float>();
		}
		if (info.TryGetProperty(PropertyName.DetonationRadius, out var value2))
		{
			DetonationRadius = value2.As<float>();
		}
		if (info.TryGetProperty(PropertyName.DetonationDamage, out var value3))
		{
			DetonationDamage = value3.As<float>();
		}
		if (info.TryGetProperty(PropertyName.SetInvisibleOnExplosion, out var value4))
		{
			SetInvisibleOnExplosion = value4.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.MaterialConfig, out var value5))
		{
			MaterialConfig = value5.As<MaterialConfig>();
		}
		if (info.TryGetProperty(PropertyName.AutoExplode, out var value6))
		{
			AutoExplode = value6.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.TriggerAudio, out var value7))
		{
			TriggerAudio = value7.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.IsRandomExplosion, out var value8))
		{
			IsRandomExplosion = value8.As<bool>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.ExplosionComponent;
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
