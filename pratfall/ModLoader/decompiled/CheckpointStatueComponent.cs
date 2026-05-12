using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/CheckpointStatueComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class CheckpointStatueComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public new static readonly StringName _EnterTree = "_EnterTree";

		public static readonly StringName Mark = "Mark";

		public static readonly StringName Unmark = "Unmark";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName Interactable = "Interactable";

		public static readonly StringName RespawnPoint = "RespawnPoint";

		public static readonly StringName LightMesh = "LightMesh";

		public static readonly StringName EnabledLightColor = "EnabledLightColor";

		public static readonly StringName DisabledLightColor = "DisabledLightColor";

		public static readonly StringName NewHealth = "NewHealth";

		public static readonly StringName SetCheckpointSound = "SetCheckpointSound";

		public static readonly StringName EnabledParticles = "EnabledParticles";

		public static readonly StringName ParticlesToDisable = "ParticlesToDisable";

		public static readonly StringName DestroyOnRevive = "DestroyOnRevive";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public InteractableComponent Interactable;

	[Export(PropertyHint.None, "")]
	public Node3D RespawnPoint;

	[Export(PropertyHint.None, "")]
	public MeshInstance3D LightMesh;

	[Export(PropertyHint.None, "")]
	public Color EnabledLightColor = Colors.Gray;

	[Export(PropertyHint.None, "")]
	public Color DisabledLightColor = Colors.Gray;

	[Export(PropertyHint.None, "")]
	public int NewHealth = 50;

	[Export(PropertyHint.None, "")]
	public AudioClip SetCheckpointSound;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D EnabledParticles;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D ParticlesToDisable;

	[Export(PropertyHint.None, "")]
	public bool DestroyOnRevive = true;

	private NetworkVarBool _isMarked = new NetworkVarBool();

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		if (LightMesh.IsValid())
		{
			LightMesh.SetSurfaceOverrideMaterial(0, (StandardMaterial3D)LightMesh.GetActiveMaterial(0).Duplicate());
		}
		if (!DestroyOnRevive && CustomGameManager.GetGameSettings(CustomGameSettings.DisableHydrantRevive, defaultValue: false))
		{
			InteractableComponent interactable = Interactable;
			interactable.IsVisibleAsInteractionCondition = (Func<InteractionComponent, InteractableComponent, bool>)Delegate.Combine(interactable.IsVisibleAsInteractionCondition, (Func<InteractionComponent, InteractableComponent, bool>)((InteractionComponent component, InteractableComponent interactableComponent) => false));
			if (LightMesh.IsValid())
			{
				((StandardMaterial3D)LightMesh.GetActiveMaterial(0)).Emission = DisabledLightColor;
			}
		}
		Entity.NetworkComponent.RegisterVar(_isMarked);
		_isMarked.OnValueChanged += delegate(bool b)
		{
			if (DestroyOnRevive)
			{
				Interactable.IsInteractable = !b;
				if (LightMesh.IsValid())
				{
					((StandardMaterial3D)LightMesh.GetActiveMaterial(0)).Emission = EnabledLightColor;
				}
			}
			else if (b)
			{
				Interactable.IsInteractable = false;
				if (LightMesh.IsValid())
				{
					((StandardMaterial3D)LightMesh.GetActiveMaterial(0)).Emission = DisabledLightColor;
				}
			}
			EnabledParticles.Emitting = b;
		};
	}

	public override void _EnterTree()
	{
		base._EnterTree();
		InteractableComponent interactable = Interactable;
		interactable.OnInteraction = (Action<InteractionComponent, InteractableComponent>)Delegate.Combine(interactable.OnInteraction, (Action<InteractionComponent, InteractableComponent>)delegate(InteractionComponent component, InteractableComponent interactableComponent)
		{
			Interactable.IsInteractable = false;
			if (Entity.NetworkComponent.HasAuthority())
			{
				component.Entity.PlayerCheckpointComponent.SetCheckpointComponent(this);
			}
		});
	}

	public void TriggerRevive(IEntity entity)
	{
		EnabledParticles.Emitting = false;
		if (ParticlesToDisable.IsValid())
		{
			ParticlesToDisable.Emitting = false;
		}
		DeferredManager.Instance.Schedule(delegate
		{
			Node3D entity2 = GetEntity<Node3D>();
			if (entity2.IsValid())
			{
				if (RespawnPoint.IsValid())
				{
					entity.PlayerReviveComponent.RequestRevive(RespawnPoint.GlobalPosition, NewHealth, freeze: true, directRevive: false, playEffects: true, byStatue: true);
				}
				else
				{
					entity.PlayerReviveComponent.RequestRevive(entity2.GlobalPosition, NewHealth, freeze: true, directRevive: false, playEffects: true, byStatue: true);
				}
				if (Entity.ChunkEntityComponent.IsValid())
				{
					Entity.ChunkEntityComponent.MarkDead();
				}
				if (DestroyOnRevive)
				{
					entity2.QueueFree();
				}
			}
		});
	}

	public void Mark()
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			Node3D entity = GetEntity<Node3D>();
			SetCheckpointSound.Play(entity.GlobalPosition);
			_isMarked.Value = true;
			if (Entity.ChunkEntityComponent.IsValid())
			{
				Entity.ChunkEntityComponent.UnRegister();
			}
		}
	}

	public void Unmark()
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			_isMarked.Value = false;
			if (Entity.ChunkEntityComponent.IsValid())
			{
				Entity.ChunkEntityComponent.Register();
			}
		}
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
			new MethodInfo(MethodName.OnReady, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._EnterTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.Mark, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.Unmark, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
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
		if (method == MethodName._EnterTree && args.Count == 0)
		{
			_EnterTree();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.Mark && args.Count == 0)
		{
			Mark();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.Unmark && args.Count == 0)
		{
			Unmark();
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
		if (method == MethodName._EnterTree)
		{
			return true;
		}
		if (method == MethodName.Mark)
		{
			return true;
		}
		if (method == MethodName.Unmark)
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
		if (name == PropertyName.Interactable)
		{
			Interactable = VariantUtils.ConvertTo<InteractableComponent>(in value);
			return true;
		}
		if (name == PropertyName.RespawnPoint)
		{
			RespawnPoint = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.LightMesh)
		{
			LightMesh = VariantUtils.ConvertTo<MeshInstance3D>(in value);
			return true;
		}
		if (name == PropertyName.EnabledLightColor)
		{
			EnabledLightColor = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == PropertyName.DisabledLightColor)
		{
			DisabledLightColor = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == PropertyName.NewHealth)
		{
			NewHealth = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.SetCheckpointSound)
		{
			SetCheckpointSound = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.EnabledParticles)
		{
			EnabledParticles = VariantUtils.ConvertTo<GpuParticles3D>(in value);
			return true;
		}
		if (name == PropertyName.ParticlesToDisable)
		{
			ParticlesToDisable = VariantUtils.ConvertTo<GpuParticles3D>(in value);
			return true;
		}
		if (name == PropertyName.DestroyOnRevive)
		{
			DestroyOnRevive = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Interactable)
		{
			value = VariantUtils.CreateFrom(in Interactable);
			return true;
		}
		if (name == PropertyName.RespawnPoint)
		{
			value = VariantUtils.CreateFrom(in RespawnPoint);
			return true;
		}
		if (name == PropertyName.LightMesh)
		{
			value = VariantUtils.CreateFrom(in LightMesh);
			return true;
		}
		if (name == PropertyName.EnabledLightColor)
		{
			value = VariantUtils.CreateFrom(in EnabledLightColor);
			return true;
		}
		if (name == PropertyName.DisabledLightColor)
		{
			value = VariantUtils.CreateFrom(in DisabledLightColor);
			return true;
		}
		if (name == PropertyName.NewHealth)
		{
			value = VariantUtils.CreateFrom(in NewHealth);
			return true;
		}
		if (name == PropertyName.SetCheckpointSound)
		{
			value = VariantUtils.CreateFrom(in SetCheckpointSound);
			return true;
		}
		if (name == PropertyName.EnabledParticles)
		{
			value = VariantUtils.CreateFrom(in EnabledParticles);
			return true;
		}
		if (name == PropertyName.ParticlesToDisable)
		{
			value = VariantUtils.CreateFrom(in ParticlesToDisable);
			return true;
		}
		if (name == PropertyName.DestroyOnRevive)
		{
			value = VariantUtils.CreateFrom(in DestroyOnRevive);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.Interactable, PropertyHint.NodeType, "InteractableComponent", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.RespawnPoint, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.LightMesh, PropertyHint.NodeType, "MeshInstance3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Color, PropertyName.EnabledLightColor, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Color, PropertyName.DisabledLightColor, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.NewHealth, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.SetCheckpointSound, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.EnabledParticles, PropertyHint.NodeType, "GPUParticles3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ParticlesToDisable, PropertyHint.NodeType, "GPUParticles3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.DestroyOnRevive, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Interactable, Variant.From(in Interactable));
		info.AddProperty(PropertyName.RespawnPoint, Variant.From(in RespawnPoint));
		info.AddProperty(PropertyName.LightMesh, Variant.From(in LightMesh));
		info.AddProperty(PropertyName.EnabledLightColor, Variant.From(in EnabledLightColor));
		info.AddProperty(PropertyName.DisabledLightColor, Variant.From(in DisabledLightColor));
		info.AddProperty(PropertyName.NewHealth, Variant.From(in NewHealth));
		info.AddProperty(PropertyName.SetCheckpointSound, Variant.From(in SetCheckpointSound));
		info.AddProperty(PropertyName.EnabledParticles, Variant.From(in EnabledParticles));
		info.AddProperty(PropertyName.ParticlesToDisable, Variant.From(in ParticlesToDisable));
		info.AddProperty(PropertyName.DestroyOnRevive, Variant.From(in DestroyOnRevive));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Interactable, out var value))
		{
			Interactable = value.As<InteractableComponent>();
		}
		if (info.TryGetProperty(PropertyName.RespawnPoint, out var value2))
		{
			RespawnPoint = value2.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.LightMesh, out var value3))
		{
			LightMesh = value3.As<MeshInstance3D>();
		}
		if (info.TryGetProperty(PropertyName.EnabledLightColor, out var value4))
		{
			EnabledLightColor = value4.As<Color>();
		}
		if (info.TryGetProperty(PropertyName.DisabledLightColor, out var value5))
		{
			DisabledLightColor = value5.As<Color>();
		}
		if (info.TryGetProperty(PropertyName.NewHealth, out var value6))
		{
			NewHealth = value6.As<int>();
		}
		if (info.TryGetProperty(PropertyName.SetCheckpointSound, out var value7))
		{
			SetCheckpointSound = value7.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.EnabledParticles, out var value8))
		{
			EnabledParticles = value8.As<GpuParticles3D>();
		}
		if (info.TryGetProperty(PropertyName.ParticlesToDisable, out var value9))
		{
			ParticlesToDisable = value9.As<GpuParticles3D>();
		}
		if (info.TryGetProperty(PropertyName.DestroyOnRevive, out var value10))
		{
			DestroyOnRevive = value10.As<bool>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.CheckpointStatueComponent;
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
