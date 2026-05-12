using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/PlayerAmbientParticleComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class PlayerAmbientParticleComponent : Node3D, IComponent, ILifecycleHandler
{
	public new class MethodName : Node3D.MethodName
	{
		public static readonly StringName OnUpdate = "OnUpdate";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node3D.PropertyName
	{
		public static readonly StringName ParticleFadeoutDuration = "ParticleFadeoutDuration";

		public static readonly StringName _lastBiome = "_lastBiome";

		public static readonly StringName _particleSystem = "_particleSystem";
	}

	public new class SignalName : Node3D.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public float ParticleFadeoutDuration = 8f;

	private BiomeConfig _lastBiome;

	private GpuParticles3D _particleSystem;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnUpdate(double delta)
	{
		if (!Entity.NetworkComponent.HasAuthority())
		{
			return;
		}
		if (WorldEntity.Instance.IsValid() && WorldEntity.Instance.IsHub)
		{
			if (_particleSystem.IsValid())
			{
				_particleSystem.QueueFree();
				_lastBiome = null;
			}
			return;
		}
		Node3D entity = GetEntity<Node3D>();
		int indexForDepthPosition = ProceduralCaveComponent.Instance.GetIndexForDepthPosition(entity.GlobalPosition.RoundToVector3I());
		BiomeDepthMapping biomeMappingForDepthIndex = ProceduralCaveComponent.Instance.GetBiomeMappingForDepthIndex(indexForDepthPosition);
		if (biomeMappingForDepthIndex == null || _lastBiome == biomeMappingForDepthIndex.Biome || biomeMappingForDepthIndex.Biome.AmbientParticlesScene == null)
		{
			return;
		}
		_lastBiome = biomeMappingForDepthIndex.Biome;
		if (_particleSystem.IsValid())
		{
			GpuParticles3D oldSystem = _particleSystem;
			oldSystem.Emitting = false;
			WaitJob.Create(delegate
			{
				if (oldSystem.IsValid())
				{
					oldSystem.QueueFree();
				}
			}, ParticleFadeoutDuration);
		}
		_particleSystem = (GpuParticles3D)_lastBiome.AmbientParticlesScene.Instantiate(PackedScene.GenEditState.Disabled);
		AddChild(_particleSystem, forceReadableName: false, InternalMode.Disabled);
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(2)
		{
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
		if (name == PropertyName.ParticleFadeoutDuration)
		{
			ParticleFadeoutDuration = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._lastBiome)
		{
			_lastBiome = VariantUtils.ConvertTo<BiomeConfig>(in value);
			return true;
		}
		if (name == PropertyName._particleSystem)
		{
			_particleSystem = VariantUtils.ConvertTo<GpuParticles3D>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.ParticleFadeoutDuration)
		{
			value = VariantUtils.CreateFrom(in ParticleFadeoutDuration);
			return true;
		}
		if (name == PropertyName._lastBiome)
		{
			value = VariantUtils.CreateFrom(in _lastBiome);
			return true;
		}
		if (name == PropertyName._particleSystem)
		{
			value = VariantUtils.CreateFrom(in _particleSystem);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, PropertyName.ParticleFadeoutDuration, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName._lastBiome, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._particleSystem, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.ParticleFadeoutDuration, Variant.From(in ParticleFadeoutDuration));
		info.AddProperty(PropertyName._lastBiome, Variant.From(in _lastBiome));
		info.AddProperty(PropertyName._particleSystem, Variant.From(in _particleSystem));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.ParticleFadeoutDuration, out var value))
		{
			ParticleFadeoutDuration = value.As<float>();
		}
		if (info.TryGetProperty(PropertyName._lastBiome, out var value2))
		{
			_lastBiome = value2.As<BiomeConfig>();
		}
		if (info.TryGetProperty(PropertyName._particleSystem, out var value3))
		{
			_particleSystem = value3.As<GpuParticles3D>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.PlayerAmbientParticleComponent;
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
