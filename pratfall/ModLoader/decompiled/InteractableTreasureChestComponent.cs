using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/interaction/interactables/InteractableTreasureChestComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class InteractableTreasureChestComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName OnStart = "OnStart";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName OpenChestInteractable = "OpenChestInteractable";

		public static readonly StringName DropPool = "DropPool";

		public static readonly StringName SpawnPushForce = "SpawnPushForce";

		public static readonly StringName SpawnPushSpread = "SpawnPushSpread";

		public static readonly StringName SpawnSpinForce = "SpawnSpinForce";

		public static readonly StringName _seed = "_seed";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public InteractableComponent OpenChestInteractable;

	[Export(PropertyHint.None, "")]
	public RandomWeightedDropPool DropPool;

	[Export(PropertyHint.None, "")]
	public float SpawnPushForce = 2f;

	[Export(PropertyHint.None, "")]
	public float SpawnPushSpread = 0.6f;

	[Export(PropertyHint.None, "")]
	public float SpawnSpinForce = 2f;

	public NetworkVarInt SeedOffset = new NetworkVarInt();

	public NetworkVarBool MakeInteractableImmediately = new NetworkVarBool();

	private ulong _seed;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(MakeInteractableImmediately);
		Entity.NetworkComponent.RegisterVar(SeedOffset);
		MakeInteractableImmediately.OnValueChanged += delegate(bool b)
		{
			if (b)
			{
				if (Entity.ChunkEntityComponent.IsValid())
				{
					Entity.ChunkEntityComponent.SkipChunkCheck = true;
				}
				if (Entity.InteractableComponent.IsValid())
				{
					Entity.InteractableComponent.IsInteractable = true;
				}
			}
		};
	}

	private DropType GetCurrentDropType(IEntity toEntity)
	{
		if (toEntity.PlayerDropAdvantageComponent.IsValid())
		{
			return toEntity.PlayerDropAdvantageComponent.DropType;
		}
		return DropType.Normal;
	}

	public void OnStart()
	{
		if (ProceduralCaveComponent.Instance.IsValid())
		{
			Node3D entity = GetEntity<Node3D>();
			_seed = ProceduralCaveComponent.Instance.GetPositionSeed(entity.GlobalPosition.RoundToVector3I()) + (ulong)SeedOffset.Value;
		}
		InteractableComponent openChestInteractable = OpenChestInteractable;
		openChestInteractable.OnInteraction = (Action<InteractionComponent, InteractableComponent>)Delegate.Combine(openChestInteractable.OnInteraction, (Action<InteractionComponent, InteractableComponent>)delegate(InteractionComponent component, InteractableComponent interactableComponent)
		{
			GameEventBus.Instance.SendEvent(GameplayTags.Stats_Gameplay_Open_Package, new GameEvent<IEntity>(component.Entity));
			OpenChestInteractable.IsInteractable = false;
			if (component.Entity.NetworkComponent.HasAuthority())
			{
				PackedScene randomScene = DropPool.GetRandomScene(_seed, GetCurrentDropType(component.Entity));
				if (randomScene.IsValid())
				{
					IEntity entityInParent = Helper.GetEntityInParent(GetEntity<Node3D>());
					RigidBody3DEntity obj = Network.ComponentManager.SpawnNetworkPrefab(randomScene, entityInParent as Node3D).RootNode as RigidBody3DEntity;
					obj.GlobalPosition = GetEntity<RigidBody3DEntity>().GlobalPosition + Vector3.Up * 0.5f;
					Vector3 up = Vector3.Up;
					up.X += (float)GD.RandRange(0f - SpawnPushSpread, SpawnPushSpread);
					up.Z += (float)GD.RandRange(0f - SpawnPushSpread, SpawnPushSpread);
					up = up.Normalized();
					obj.LinearVelocity = up * SpawnPushForce;
					obj.AngularVelocity = new Vector3((float)GD.RandRange(0f - SpawnSpinForce, SpawnSpinForce), (float)GD.RandRange(0f - SpawnSpinForce, SpawnSpinForce), (float)GD.RandRange(0f - SpawnSpinForce, SpawnSpinForce));
				}
			}
			WaitFrameJob.Create(delegate
			{
				if (Entity.IsEntityValid() && Entity.NetworkComponent.HasAuthority())
				{
					RigidBody3DEntity entity2 = GetEntity<RigidBody3DEntity>();
					if (entity2.IsValid())
					{
						entity2.QueueFree();
					}
				}
			}, 1uL);
		});
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(3)
		{
			new MethodInfo(MethodName.OnReady, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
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
		if (method == MethodName._Notification)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.OpenChestInteractable)
		{
			OpenChestInteractable = VariantUtils.ConvertTo<InteractableComponent>(in value);
			return true;
		}
		if (name == PropertyName.DropPool)
		{
			DropPool = VariantUtils.ConvertTo<RandomWeightedDropPool>(in value);
			return true;
		}
		if (name == PropertyName.SpawnPushForce)
		{
			SpawnPushForce = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.SpawnPushSpread)
		{
			SpawnPushSpread = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.SpawnSpinForce)
		{
			SpawnSpinForce = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._seed)
		{
			_seed = VariantUtils.ConvertTo<ulong>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.OpenChestInteractable)
		{
			value = VariantUtils.CreateFrom(in OpenChestInteractable);
			return true;
		}
		if (name == PropertyName.DropPool)
		{
			value = VariantUtils.CreateFrom(in DropPool);
			return true;
		}
		if (name == PropertyName.SpawnPushForce)
		{
			value = VariantUtils.CreateFrom(in SpawnPushForce);
			return true;
		}
		if (name == PropertyName.SpawnPushSpread)
		{
			value = VariantUtils.CreateFrom(in SpawnPushSpread);
			return true;
		}
		if (name == PropertyName.SpawnSpinForce)
		{
			value = VariantUtils.CreateFrom(in SpawnSpinForce);
			return true;
		}
		if (name == PropertyName._seed)
		{
			value = VariantUtils.CreateFrom(in _seed);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.OpenChestInteractable, PropertyHint.NodeType, "InteractableComponent", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.DropPool, PropertyHint.ResourceType, "RandomWeightedDropPool", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.SpawnPushForce, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.SpawnPushSpread, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.SpawnSpinForce, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName._seed, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.OpenChestInteractable, Variant.From(in OpenChestInteractable));
		info.AddProperty(PropertyName.DropPool, Variant.From(in DropPool));
		info.AddProperty(PropertyName.SpawnPushForce, Variant.From(in SpawnPushForce));
		info.AddProperty(PropertyName.SpawnPushSpread, Variant.From(in SpawnPushSpread));
		info.AddProperty(PropertyName.SpawnSpinForce, Variant.From(in SpawnSpinForce));
		info.AddProperty(PropertyName._seed, Variant.From(in _seed));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.OpenChestInteractable, out var value))
		{
			OpenChestInteractable = value.As<InteractableComponent>();
		}
		if (info.TryGetProperty(PropertyName.DropPool, out var value2))
		{
			DropPool = value2.As<RandomWeightedDropPool>();
		}
		if (info.TryGetProperty(PropertyName.SpawnPushForce, out var value3))
		{
			SpawnPushForce = value3.As<float>();
		}
		if (info.TryGetProperty(PropertyName.SpawnPushSpread, out var value4))
		{
			SpawnPushSpread = value4.As<float>();
		}
		if (info.TryGetProperty(PropertyName.SpawnSpinForce, out var value5))
		{
			SpawnSpinForce = value5.As<float>();
		}
		if (info.TryGetProperty(PropertyName._seed, out var value6))
		{
			_seed = value6.As<ulong>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.InteractableTreasureChestComponent;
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
