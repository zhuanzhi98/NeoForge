using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/LineComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class LineComponent : Node3D, IComponent, ILifecycleHandler
{
	public new class MethodName : Node3D.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName UpdateVisualProgress = "UpdateVisualProgress";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node3D.PropertyName
	{
		public static readonly StringName Mesh = "Mesh";

		public static readonly StringName CollisionShape = "CollisionShape";

		public static readonly StringName Particles = "Particles";

		public static readonly StringName _visualProgress = "_visualProgress";
	}

	public new class SignalName : Node3D.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public Node3D Mesh;

	[Export(PropertyHint.None, "")]
	public CollisionShape3D CollisionShape;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D Particles;

	public NetworkVarVector3 StartPosition = new NetworkVarVector3();

	public NetworkVarVector3 EndPosition = new NetworkVarVector3();

	private float _visualProgress = 1f;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(StartPosition);
		Entity.NetworkComponent.RegisterVar(EndPosition);
	}

	public void OnStart()
	{
		Node3D entity = GetEntity<Node3D>();
		entity.GlobalPosition = (StartPosition.Value + EndPosition.Value) / 2f;
		entity.LookAtSafe(EndPosition.Value, Vector3.Up);
		UpdateVisualProgress(1f);
		if (!Particles.IsValid())
		{
			return;
		}
		ParticleProcessMaterial particleProcessMaterial = (ParticleProcessMaterial)Particles.ProcessMaterial.Duplicate();
		particleProcessMaterial.EmissionBoxExtents = new Vector3(particleProcessMaterial.EmissionBoxExtents.X, particleProcessMaterial.EmissionBoxExtents.Y, (EndPosition.Value - StartPosition.Value).Length());
		Particles.ProcessMaterial = particleProcessMaterial;
		Particles.Emitting = true;
		Particles.Reparent(entity.GetParentNode3D());
		WaitJob.Create(delegate
		{
			if (Particles.IsValid())
			{
				Particles.QueueFree();
			}
		}, 3.0);
	}

	public void UpdateVisualProgress(float progress)
	{
		_visualProgress = progress;
		Mesh.Scale = new Vector3(1f, 1f, (EndPosition.Value - StartPosition.Value).Length() * _visualProgress);
		Mesh.GlobalPosition = (StartPosition.Value + (StartPosition.Value + (EndPosition.Value - StartPosition.Value) * _visualProgress)) / 2f;
		if (!Mesh.Scale.IsZeroApprox())
		{
			CollisionShape.Scale = Mesh.Scale;
		}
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
			new MethodInfo(MethodName.UpdateVisualProgress, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "progress", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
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
		if (method == MethodName.UpdateVisualProgress && args.Count == 1)
		{
			UpdateVisualProgress(VariantUtils.ConvertTo<float>(in args[0]));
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
		if (method == MethodName.UpdateVisualProgress)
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
		if (name == PropertyName.Mesh)
		{
			Mesh = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.CollisionShape)
		{
			CollisionShape = VariantUtils.ConvertTo<CollisionShape3D>(in value);
			return true;
		}
		if (name == PropertyName.Particles)
		{
			Particles = VariantUtils.ConvertTo<GpuParticles3D>(in value);
			return true;
		}
		if (name == PropertyName._visualProgress)
		{
			_visualProgress = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Mesh)
		{
			value = VariantUtils.CreateFrom(in Mesh);
			return true;
		}
		if (name == PropertyName.CollisionShape)
		{
			value = VariantUtils.CreateFrom(in CollisionShape);
			return true;
		}
		if (name == PropertyName.Particles)
		{
			value = VariantUtils.CreateFrom(in Particles);
			return true;
		}
		if (name == PropertyName._visualProgress)
		{
			value = VariantUtils.CreateFrom(in _visualProgress);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.Mesh, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.CollisionShape, PropertyHint.NodeType, "CollisionShape3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Particles, PropertyHint.NodeType, "GPUParticles3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName._visualProgress, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Mesh, Variant.From(in Mesh));
		info.AddProperty(PropertyName.CollisionShape, Variant.From(in CollisionShape));
		info.AddProperty(PropertyName.Particles, Variant.From(in Particles));
		info.AddProperty(PropertyName._visualProgress, Variant.From(in _visualProgress));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Mesh, out var value))
		{
			Mesh = value.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.CollisionShape, out var value2))
		{
			CollisionShape = value2.As<CollisionShape3D>();
		}
		if (info.TryGetProperty(PropertyName.Particles, out var value3))
		{
			Particles = value3.As<GpuParticles3D>();
		}
		if (info.TryGetProperty(PropertyName._visualProgress, out var value4))
		{
			_visualProgress = value4.As<float>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.LineComponent;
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
