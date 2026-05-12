using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/DestroyOnDeathComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class DestroyOnDeathComponent : Node, IComponent
{
	public new class MethodName : Node.MethodName
	{
		public new static readonly StringName _EnterTree = "_EnterTree";

		public static readonly StringName StartParticles = "StartParticles";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName Delay = "Delay";

		public static readonly StringName Particles = "Particles";

		public static readonly StringName DynamicParticles = "DynamicParticles";

		public static readonly StringName DisableNodesOnDeath = "DisableNodesOnDeath";

		public static readonly StringName DynamicParticlesOffset = "DynamicParticlesOffset";

		public static readonly StringName DeathClip = "DeathClip";

		public static readonly StringName AudioClipAfterDelay = "AudioClipAfterDelay";

		public static readonly StringName SetInvisible = "SetInvisible";

		public static readonly StringName EmitParticlesOnDestroy = "EmitParticlesOnDestroy";

		public static readonly StringName ParticleLifetime = "ParticleLifetime";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public float Delay = 1f;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D Particles;

	[Export(PropertyHint.None, "")]
	public DynamicParticleSystem DynamicParticles;

	[Export(PropertyHint.None, "")]
	public Node3D[] DisableNodesOnDeath;

	[Export(PropertyHint.None, "")]
	public Vector3 DynamicParticlesOffset = Vector3.Zero;

	[Export(PropertyHint.None, "")]
	public AudioClip DeathClip;

	[Export(PropertyHint.None, "")]
	public AudioClip AudioClipAfterDelay;

	[Export(PropertyHint.None, "")]
	public bool SetInvisible = true;

	[Export(PropertyHint.None, "")]
	public bool EmitParticlesOnDestroy;

	[Export(PropertyHint.None, "")]
	public float ParticleLifetime = 6f;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public override void _EnterTree()
	{
		base._EnterTree();
		DeathComponent deathComponent = Entity.DeathComponent;
		deathComponent.OnDeath = (Action)Delegate.Combine(deathComponent.OnDeath, (Action)delegate
		{
			if (DisableNodesOnDeath != null)
			{
				Node3D[] disableNodesOnDeath = DisableNodesOnDeath;
				foreach (Node3D node3D in disableNodesOnDeath)
				{
					if (node3D.IsValid())
					{
						node3D.Visible = false;
					}
				}
			}
			PhysicsBody3D physicsBody3D = Entity as PhysicsBody3D;
			if (SetInvisible)
			{
				physicsBody3D?.SetPhysicsProcess(enable: false);
				physicsBody3D.Visible = false;
			}
			if (DynamicParticles.IsValid())
			{
				DynamicParticleManager.Instance.SpawnParticleSystem(DynamicParticles, physicsBody3D.GlobalTransform * DynamicParticlesOffset);
			}
			if (Particles.IsValid() && !EmitParticlesOnDestroy)
			{
				StartParticles();
			}
			DeathClip.Play(physicsBody3D.GlobalPosition);
			WaitJob.Create(delegate
			{
				if (this.IsValid())
				{
					if (Particles.IsValid() && EmitParticlesOnDestroy)
					{
						StartParticles();
					}
					Node3D entity = GetEntity<Node3D>();
					AudioClipAfterDelay.Play(entity.GlobalPosition);
				}
				if (this.IsValid() && (!Entity.NetworkComponent.IsValid() || Entity.NetworkComponent.HasAuthority()))
				{
					GetParent().QueueFree();
				}
			}, Delay);
		});
	}

	private void StartParticles()
	{
		Particles.Emitting = true;
		Particles.Reparent(GetEntity<Node3D>().GetParent());
		WaitJob.Create(delegate
		{
			if (Particles.IsValid())
			{
				Particles.QueueFree();
			}
		}, ParticleLifetime);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(2)
		{
			new MethodInfo(MethodName._EnterTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.StartParticles, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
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
		if (method == MethodName.StartParticles && args.Count == 0)
		{
			StartParticles();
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
		if (method == MethodName.StartParticles)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.Delay)
		{
			Delay = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.Particles)
		{
			Particles = VariantUtils.ConvertTo<GpuParticles3D>(in value);
			return true;
		}
		if (name == PropertyName.DynamicParticles)
		{
			DynamicParticles = VariantUtils.ConvertTo<DynamicParticleSystem>(in value);
			return true;
		}
		if (name == PropertyName.DisableNodesOnDeath)
		{
			DisableNodesOnDeath = VariantUtils.ConvertToSystemArrayOfGodotObject<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.DynamicParticlesOffset)
		{
			DynamicParticlesOffset = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == PropertyName.DeathClip)
		{
			DeathClip = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.AudioClipAfterDelay)
		{
			AudioClipAfterDelay = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.SetInvisible)
		{
			SetInvisible = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.EmitParticlesOnDestroy)
		{
			EmitParticlesOnDestroy = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.ParticleLifetime)
		{
			ParticleLifetime = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Delay)
		{
			value = VariantUtils.CreateFrom(in Delay);
			return true;
		}
		if (name == PropertyName.Particles)
		{
			value = VariantUtils.CreateFrom(in Particles);
			return true;
		}
		if (name == PropertyName.DynamicParticles)
		{
			value = VariantUtils.CreateFrom(in DynamicParticles);
			return true;
		}
		if (name == PropertyName.DisableNodesOnDeath)
		{
			GodotObject[] disableNodesOnDeath = DisableNodesOnDeath;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(disableNodesOnDeath);
			return true;
		}
		if (name == PropertyName.DynamicParticlesOffset)
		{
			value = VariantUtils.CreateFrom(in DynamicParticlesOffset);
			return true;
		}
		if (name == PropertyName.DeathClip)
		{
			value = VariantUtils.CreateFrom(in DeathClip);
			return true;
		}
		if (name == PropertyName.AudioClipAfterDelay)
		{
			value = VariantUtils.CreateFrom(in AudioClipAfterDelay);
			return true;
		}
		if (name == PropertyName.SetInvisible)
		{
			value = VariantUtils.CreateFrom(in SetInvisible);
			return true;
		}
		if (name == PropertyName.EmitParticlesOnDestroy)
		{
			value = VariantUtils.CreateFrom(in EmitParticlesOnDestroy);
			return true;
		}
		if (name == PropertyName.ParticleLifetime)
		{
			value = VariantUtils.CreateFrom(in ParticleLifetime);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, PropertyName.Delay, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Particles, PropertyHint.NodeType, "GPUParticles3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.DynamicParticles, PropertyHint.ResourceType, "DynamicParticleSystem", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Array, PropertyName.DisableNodesOnDeath, PropertyHint.TypeString, "24/34:Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector3, PropertyName.DynamicParticlesOffset, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.DeathClip, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.AudioClipAfterDelay, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.SetInvisible, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.EmitParticlesOnDestroy, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.ParticleLifetime, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Delay, Variant.From(in Delay));
		info.AddProperty(PropertyName.Particles, Variant.From(in Particles));
		info.AddProperty(PropertyName.DynamicParticles, Variant.From(in DynamicParticles));
		StringName disableNodesOnDeath = PropertyName.DisableNodesOnDeath;
		GodotObject[] disableNodesOnDeath2 = DisableNodesOnDeath;
		info.AddProperty(disableNodesOnDeath, Variant.CreateFrom(disableNodesOnDeath2));
		info.AddProperty(PropertyName.DynamicParticlesOffset, Variant.From(in DynamicParticlesOffset));
		info.AddProperty(PropertyName.DeathClip, Variant.From(in DeathClip));
		info.AddProperty(PropertyName.AudioClipAfterDelay, Variant.From(in AudioClipAfterDelay));
		info.AddProperty(PropertyName.SetInvisible, Variant.From(in SetInvisible));
		info.AddProperty(PropertyName.EmitParticlesOnDestroy, Variant.From(in EmitParticlesOnDestroy));
		info.AddProperty(PropertyName.ParticleLifetime, Variant.From(in ParticleLifetime));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Delay, out var value))
		{
			Delay = value.As<float>();
		}
		if (info.TryGetProperty(PropertyName.Particles, out var value2))
		{
			Particles = value2.As<GpuParticles3D>();
		}
		if (info.TryGetProperty(PropertyName.DynamicParticles, out var value3))
		{
			DynamicParticles = value3.As<DynamicParticleSystem>();
		}
		if (info.TryGetProperty(PropertyName.DisableNodesOnDeath, out var value4))
		{
			DisableNodesOnDeath = value4.AsGodotObjectArray<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.DynamicParticlesOffset, out var value5))
		{
			DynamicParticlesOffset = value5.As<Vector3>();
		}
		if (info.TryGetProperty(PropertyName.DeathClip, out var value6))
		{
			DeathClip = value6.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.AudioClipAfterDelay, out var value7))
		{
			AudioClipAfterDelay = value7.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.SetInvisible, out var value8))
		{
			SetInvisible = value8.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.EmitParticlesOnDestroy, out var value9))
		{
			EmitParticlesOnDestroy = value9.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.ParticleLifetime, out var value10))
		{
			ParticleLifetime = value10.As<float>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.DestroyOnDeathComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}
}
