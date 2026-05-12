using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/ExplosionInstanceComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class ExplosionInstanceComponent : Node3D, IComponent, ILifecycleHandler
{
	public new class MethodName : Node3D.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName Explode = "Explode";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node3D.PropertyName
	{
		public static readonly StringName ExplosionVisuals = "ExplosionVisuals";

		public static readonly StringName ExplosionLight = "ExplosionLight";

		public static readonly StringName ExplosionSound = "ExplosionSound";

		public static readonly StringName Particles = "Particles";

		public static readonly StringName LightCurve = "LightCurve";
	}

	public new class SignalName : Node3D.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public Node3D ExplosionVisuals;

	[Export(PropertyHint.None, "")]
	public OmniLight3D ExplosionLight;

	[Export(PropertyHint.None, "")]
	public AudioClip ExplosionSound;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D Particles;

	[Export(PropertyHint.None, "")]
	public Curve LightCurve;

	public NetworkVarFloat ExplosionRadius = new NetworkVarFloat();

	public NetworkVarFloat ExplosionDamage = new NetworkVarFloat();

	public NetworkVarFloat ExplosionKnockback = new NetworkVarFloat(1f);

	public NetworkVarInt MaterialId = new NetworkVarInt(-1);

	public NetworkVarBool IsRandomExplosion = new NetworkVarBool();

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(ExplosionRadius);
		Entity.NetworkComponent.RegisterVar(ExplosionDamage);
		Entity.NetworkComponent.RegisterVar(ExplosionKnockback);
		Entity.NetworkComponent.RegisterVar(MaterialId);
		Entity.NetworkComponent.RegisterVar(IsRandomExplosion);
	}

	public void OnStart()
	{
		ExplosionVisuals.Scale = Vector3.One * ExplosionRadius.Value;
		ParticleProcessMaterial particleProcessMaterial = (ParticleProcessMaterial)Particles.ProcessMaterial.Duplicate();
		particleProcessMaterial.EmissionSphereRadius = ExplosionRadius.Value;
		Particles.ProcessMaterial = particleProcessMaterial;
		Explode();
	}

	protected virtual void Explode()
	{
		Node3D root = GetEntity<Node3D>();
		Particles.Emitting = true;
		if (ExplosionVisuals.IsValid())
		{
			ExplosionVisuals.Visible = true;
			WaitJob.Create(delegate
			{
				if (this.IsValid())
				{
					ExplosionVisuals.Visible = false;
				}
			}, 0.20000000298023224);
		}
		ExplosionLight.Visible = true;
		float initialEnergy = ExplosionLight.LightEnergy;
		LerpJob.Create(delegate(LerpJob j, float p)
		{
			if (this.IsValid())
			{
				ExplosionLight.LightEnergy = LightCurve.Sample(p) * initialEnergy;
			}
		}, null, 5.0);
		ExplosionSound.Play(root.GlobalPosition);
		if ((float)ExplosionRadius > 0f && ProceduralCaveComponent.Instance.IsValid() && ExplosionManager.Instance.IsValid())
		{
			MaterialConfig materialForId = ProceduralCaveComponent.Instance.GetMaterialForId(MaterialId.Value);
			ExplosionManager.Instance.DoExplosionDamage(root.GlobalPosition, ExplosionRadius, ExplosionDamage, ExplosionKnockback, materialForId, IsRandomExplosion.Value);
		}
		if (!Entity.NetworkComponent.HasAuthority())
		{
			return;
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
		return new List<MethodInfo>(4)
		{
			new MethodInfo(MethodName.OnReady, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.Explode, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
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
		if (method == MethodName.Explode && args.Count == 0)
		{
			Explode();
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
		if (method == MethodName.Explode)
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
		if (name == PropertyName.ExplosionVisuals)
		{
			ExplosionVisuals = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.ExplosionLight)
		{
			ExplosionLight = VariantUtils.ConvertTo<OmniLight3D>(in value);
			return true;
		}
		if (name == PropertyName.ExplosionSound)
		{
			ExplosionSound = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.Particles)
		{
			Particles = VariantUtils.ConvertTo<GpuParticles3D>(in value);
			return true;
		}
		if (name == PropertyName.LightCurve)
		{
			LightCurve = VariantUtils.ConvertTo<Curve>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.ExplosionVisuals)
		{
			value = VariantUtils.CreateFrom(in ExplosionVisuals);
			return true;
		}
		if (name == PropertyName.ExplosionLight)
		{
			value = VariantUtils.CreateFrom(in ExplosionLight);
			return true;
		}
		if (name == PropertyName.ExplosionSound)
		{
			value = VariantUtils.CreateFrom(in ExplosionSound);
			return true;
		}
		if (name == PropertyName.Particles)
		{
			value = VariantUtils.CreateFrom(in Particles);
			return true;
		}
		if (name == PropertyName.LightCurve)
		{
			value = VariantUtils.CreateFrom(in LightCurve);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.ExplosionVisuals, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ExplosionLight, PropertyHint.NodeType, "OmniLight3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ExplosionSound, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Particles, PropertyHint.NodeType, "GPUParticles3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.LightCurve, PropertyHint.ResourceType, "Curve", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.ExplosionVisuals, Variant.From(in ExplosionVisuals));
		info.AddProperty(PropertyName.ExplosionLight, Variant.From(in ExplosionLight));
		info.AddProperty(PropertyName.ExplosionSound, Variant.From(in ExplosionSound));
		info.AddProperty(PropertyName.Particles, Variant.From(in Particles));
		info.AddProperty(PropertyName.LightCurve, Variant.From(in LightCurve));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.ExplosionVisuals, out var value))
		{
			ExplosionVisuals = value.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.ExplosionLight, out var value2))
		{
			ExplosionLight = value2.As<OmniLight3D>();
		}
		if (info.TryGetProperty(PropertyName.ExplosionSound, out var value3))
		{
			ExplosionSound = value3.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.Particles, out var value4))
		{
			Particles = value4.As<GpuParticles3D>();
		}
		if (info.TryGetProperty(PropertyName.LightCurve, out var value5))
		{
			LightCurve = value5.As<Curve>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.ExplosionInstanceComponent;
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
