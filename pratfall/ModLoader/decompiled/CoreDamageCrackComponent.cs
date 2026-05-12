using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/CoreDamageCrackComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class CoreDamageCrackComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName OnDeath = "OnDeath";

		public static readonly StringName SpawnCrack = "SpawnCrack";

		public static readonly StringName CreateHoleAt = "CreateHoleAt";

		public static readonly StringName SpawnParticles = "SpawnParticles";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName CracksPerHit = "CracksPerHit";

		public static readonly StringName CrackLength = "CrackLength";

		public static readonly StringName CrackRadius = "CrackRadius";

		public static readonly StringName AnglePerCrack = "AnglePerCrack";

		public static readonly StringName CrackDelay = "CrackDelay";

		public static readonly StringName CrackRandomDirectionPercent = "CrackRandomDirectionPercent";

		public static readonly StringName ParticleSystem = "ParticleSystem";

		public static readonly StringName ParticleMaterial = "ParticleMaterial";

		public static readonly StringName DeathAudioClip = "DeathAudioClip";

		public static readonly StringName DeathCraterRadius = "DeathCraterRadius";

		public static readonly StringName NodeToDisable = "NodeToDisable";

		public static readonly StringName ShapeToDisable = "ShapeToDisable";

		public static readonly StringName Particles = "Particles";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public int CracksPerHit = 1;

	[Export(PropertyHint.None, "")]
	public int CrackLength = 10;

	[Export(PropertyHint.None, "")]
	public float CrackRadius = 1f;

	[Export(PropertyHint.None, "")]
	public float AnglePerCrack = 10f;

	[Export(PropertyHint.None, "")]
	public float CrackDelay = 0.1f;

	[Export(PropertyHint.None, "")]
	public float CrackRandomDirectionPercent = 0.3f;

	[Export(PropertyHint.None, "")]
	public DynamicParticleSystem ParticleSystem;

	[Export(PropertyHint.None, "")]
	public MaterialConfig ParticleMaterial;

	[Export(PropertyHint.None, "")]
	public AudioClip DeathAudioClip;

	[Export(PropertyHint.None, "")]
	public int DeathCraterRadius = 25;

	[Export(PropertyHint.None, "")]
	public Node3D NodeToDisable;

	[Export(PropertyHint.None, "")]
	public CollisionShape3D ShapeToDisable;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D Particles;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		PickaxeHittableComponent pickaxeHittableComponent = Entity.PickaxeHittableComponent;
		pickaxeHittableComponent.OnHit = (Action<Vector3, IEntity>)Delegate.Combine(pickaxeHittableComponent.OnHit, new Action<Vector3, IEntity>(OnPickaxeHit));
		DeathComponent deathComponent = Entity.DeathComponent;
		deathComponent.OnDeath = (Action)Delegate.Combine(deathComponent.OnDeath, new Action(OnDeath));
	}

	private void OnDeath()
	{
		StaticBody3DEntity entity = GetEntity<StaticBody3DEntity>();
		DeathAudioClip.Play(entity.GlobalPosition);
		ProceduralCaveComponent.Instance.VoxelField.AddSphere(entity.GlobalPosition, DeathCraterRadius, null, cut: true);
		Particles.Emitting = true;
		NodeToDisable.Visible = false;
		ShapeToDisable.Disabled = true;
	}

	private void OnPickaxeHit(Vector3 worldPos, IEntity entity)
	{
		for (int i = 0; i < CracksPerHit; i++)
		{
			SpawnCrack(worldPos);
		}
	}

	private void SpawnCrack(Vector3 worldPos)
	{
		StaticBody3DEntity entity = GetEntity<StaticBody3DEntity>();
		CreateHoleAt(worldPos);
		Vector3 vector = default(Vector3);
		vector.X = GD.RandRange(-1, 1);
		vector.Y = GD.RandRange(-1, 1);
		vector.Z = GD.RandRange(-1, 1);
		Vector3 vector3 = default(Vector3);
		for (int i = 0; i < CrackLength; i++)
		{
			Vector3 vector2 = entity.GlobalTransform.Inverse() * worldPos;
			vector3.X = GD.RandRange(-1, 1);
			vector3.Y = GD.RandRange(-1, 1);
			vector3.Z = GD.RandRange(-1, 1);
			vector3 = (vector + vector3 * CrackRandomDirectionPercent).Normalized();
			vector2 = new Basis(vector3, float.DegreesToRadians(AnglePerCrack)) * vector2;
			worldPos = entity.GlobalTransform * vector2;
			Vector3 pos = worldPos;
			WaitJob.Create(delegate
			{
				if (this.IsValid())
				{
					CreateHoleAt(pos);
				}
			}, (float)(i + 1) * CrackDelay);
		}
	}

	private void CreateHoleAt(Vector3 worldPos)
	{
		ProceduralCaveComponent.Instance.VoxelField.AddSphere(worldPos, CrackRadius, null, cut: true);
		StaticBody3DEntity entity = GetEntity<StaticBody3DEntity>();
		for (int i = 0; i < 2; i++)
		{
			worldPos += (worldPos - entity.GlobalPosition).Normalized();
			ProceduralCaveComponent.Instance.VoxelField.AddSphere(worldPos, CrackRadius, null, cut: true);
		}
		ParticleMaterial.HitClip.Play(worldPos);
		SpawnParticles(worldPos);
	}

	private void SpawnParticles(Vector3 pos)
	{
		((StandardMaterial3D)ParticleSystem.Material).AlbedoColor = ParticleMaterial.ParticleColor;
		DynamicParticleManager.Instance.SpawnParticleSystem(ParticleSystem, pos);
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
			new MethodInfo(MethodName.OnReady, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDeath, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SpawnCrack, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "worldPos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.CreateHoleAt, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "worldPos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SpawnParticles, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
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
		if (method == MethodName.OnDeath && args.Count == 0)
		{
			OnDeath();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SpawnCrack && args.Count == 1)
		{
			SpawnCrack(VariantUtils.ConvertTo<Vector3>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.CreateHoleAt && args.Count == 1)
		{
			CreateHoleAt(VariantUtils.ConvertTo<Vector3>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SpawnParticles && args.Count == 1)
		{
			SpawnParticles(VariantUtils.ConvertTo<Vector3>(in args[0]));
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
		if (method == MethodName.OnDeath)
		{
			return true;
		}
		if (method == MethodName.SpawnCrack)
		{
			return true;
		}
		if (method == MethodName.CreateHoleAt)
		{
			return true;
		}
		if (method == MethodName.SpawnParticles)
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
		if (name == PropertyName.CracksPerHit)
		{
			CracksPerHit = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.CrackLength)
		{
			CrackLength = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.CrackRadius)
		{
			CrackRadius = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.AnglePerCrack)
		{
			AnglePerCrack = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.CrackDelay)
		{
			CrackDelay = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.CrackRandomDirectionPercent)
		{
			CrackRandomDirectionPercent = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.ParticleSystem)
		{
			ParticleSystem = VariantUtils.ConvertTo<DynamicParticleSystem>(in value);
			return true;
		}
		if (name == PropertyName.ParticleMaterial)
		{
			ParticleMaterial = VariantUtils.ConvertTo<MaterialConfig>(in value);
			return true;
		}
		if (name == PropertyName.DeathAudioClip)
		{
			DeathAudioClip = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.DeathCraterRadius)
		{
			DeathCraterRadius = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.NodeToDisable)
		{
			NodeToDisable = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.ShapeToDisable)
		{
			ShapeToDisable = VariantUtils.ConvertTo<CollisionShape3D>(in value);
			return true;
		}
		if (name == PropertyName.Particles)
		{
			Particles = VariantUtils.ConvertTo<GpuParticles3D>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.CracksPerHit)
		{
			value = VariantUtils.CreateFrom(in CracksPerHit);
			return true;
		}
		if (name == PropertyName.CrackLength)
		{
			value = VariantUtils.CreateFrom(in CrackLength);
			return true;
		}
		if (name == PropertyName.CrackRadius)
		{
			value = VariantUtils.CreateFrom(in CrackRadius);
			return true;
		}
		if (name == PropertyName.AnglePerCrack)
		{
			value = VariantUtils.CreateFrom(in AnglePerCrack);
			return true;
		}
		if (name == PropertyName.CrackDelay)
		{
			value = VariantUtils.CreateFrom(in CrackDelay);
			return true;
		}
		if (name == PropertyName.CrackRandomDirectionPercent)
		{
			value = VariantUtils.CreateFrom(in CrackRandomDirectionPercent);
			return true;
		}
		if (name == PropertyName.ParticleSystem)
		{
			value = VariantUtils.CreateFrom(in ParticleSystem);
			return true;
		}
		if (name == PropertyName.ParticleMaterial)
		{
			value = VariantUtils.CreateFrom(in ParticleMaterial);
			return true;
		}
		if (name == PropertyName.DeathAudioClip)
		{
			value = VariantUtils.CreateFrom(in DeathAudioClip);
			return true;
		}
		if (name == PropertyName.DeathCraterRadius)
		{
			value = VariantUtils.CreateFrom(in DeathCraterRadius);
			return true;
		}
		if (name == PropertyName.NodeToDisable)
		{
			value = VariantUtils.CreateFrom(in NodeToDisable);
			return true;
		}
		if (name == PropertyName.ShapeToDisable)
		{
			value = VariantUtils.CreateFrom(in ShapeToDisable);
			return true;
		}
		if (name == PropertyName.Particles)
		{
			value = VariantUtils.CreateFrom(in Particles);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, PropertyName.CracksPerHit, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.CrackLength, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.CrackRadius, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.AnglePerCrack, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.CrackDelay, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.CrackRandomDirectionPercent, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ParticleSystem, PropertyHint.ResourceType, "DynamicParticleSystem", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ParticleMaterial, PropertyHint.ResourceType, "MaterialConfig", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.DeathAudioClip, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.DeathCraterRadius, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.NodeToDisable, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ShapeToDisable, PropertyHint.NodeType, "CollisionShape3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Particles, PropertyHint.NodeType, "GPUParticles3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.CracksPerHit, Variant.From(in CracksPerHit));
		info.AddProperty(PropertyName.CrackLength, Variant.From(in CrackLength));
		info.AddProperty(PropertyName.CrackRadius, Variant.From(in CrackRadius));
		info.AddProperty(PropertyName.AnglePerCrack, Variant.From(in AnglePerCrack));
		info.AddProperty(PropertyName.CrackDelay, Variant.From(in CrackDelay));
		info.AddProperty(PropertyName.CrackRandomDirectionPercent, Variant.From(in CrackRandomDirectionPercent));
		info.AddProperty(PropertyName.ParticleSystem, Variant.From(in ParticleSystem));
		info.AddProperty(PropertyName.ParticleMaterial, Variant.From(in ParticleMaterial));
		info.AddProperty(PropertyName.DeathAudioClip, Variant.From(in DeathAudioClip));
		info.AddProperty(PropertyName.DeathCraterRadius, Variant.From(in DeathCraterRadius));
		info.AddProperty(PropertyName.NodeToDisable, Variant.From(in NodeToDisable));
		info.AddProperty(PropertyName.ShapeToDisable, Variant.From(in ShapeToDisable));
		info.AddProperty(PropertyName.Particles, Variant.From(in Particles));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.CracksPerHit, out var value))
		{
			CracksPerHit = value.As<int>();
		}
		if (info.TryGetProperty(PropertyName.CrackLength, out var value2))
		{
			CrackLength = value2.As<int>();
		}
		if (info.TryGetProperty(PropertyName.CrackRadius, out var value3))
		{
			CrackRadius = value3.As<float>();
		}
		if (info.TryGetProperty(PropertyName.AnglePerCrack, out var value4))
		{
			AnglePerCrack = value4.As<float>();
		}
		if (info.TryGetProperty(PropertyName.CrackDelay, out var value5))
		{
			CrackDelay = value5.As<float>();
		}
		if (info.TryGetProperty(PropertyName.CrackRandomDirectionPercent, out var value6))
		{
			CrackRandomDirectionPercent = value6.As<float>();
		}
		if (info.TryGetProperty(PropertyName.ParticleSystem, out var value7))
		{
			ParticleSystem = value7.As<DynamicParticleSystem>();
		}
		if (info.TryGetProperty(PropertyName.ParticleMaterial, out var value8))
		{
			ParticleMaterial = value8.As<MaterialConfig>();
		}
		if (info.TryGetProperty(PropertyName.DeathAudioClip, out var value9))
		{
			DeathAudioClip = value9.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.DeathCraterRadius, out var value10))
		{
			DeathCraterRadius = value10.As<int>();
		}
		if (info.TryGetProperty(PropertyName.NodeToDisable, out var value11))
		{
			NodeToDisable = value11.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.ShapeToDisable, out var value12))
		{
			ShapeToDisable = value12.As<CollisionShape3D>();
		}
		if (info.TryGetProperty(PropertyName.Particles, out var value13))
		{
			Particles = value13.As<GpuParticles3D>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.CoreDamageCrackComponent;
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
