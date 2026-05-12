using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/interaction/interactables/InteractablePickupItemComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class InteractablePickupItemComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnStart = "OnStart";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName Interactables = "Interactables";

		public static readonly StringName InteractableVisuals = "InteractableVisuals";

		public static readonly StringName ItemScene = "ItemScene";

		public static readonly StringName DropOnDeath = "DropOnDeath";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public InteractableComponent[] Interactables;

	[Export(PropertyHint.None, "")]
	public Node3D[] InteractableVisuals;

	[Export(PropertyHint.None, "")]
	public PackedScene ItemScene;

	[Export(PropertyHint.None, "")]
	public bool DropOnDeath = true;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		for (int i = 0; i < Interactables.Length; i++)
		{
			int index = i;
			InteractableComponent obj = Interactables[i];
			obj.OnLocalInteraction = (Action<InteractionComponent, InteractableComponent>)Delegate.Combine(obj.OnLocalInteraction, (Action<InteractionComponent, InteractableComponent>)delegate(InteractionComponent component, InteractableComponent interactableComponent)
			{
				IEntity entity = Network.ComponentManager.SpawnNetworkPrefab(ItemScene).RootNode as IEntity;
				component.InteractableHolder.PickupInteractable(entity.InteractableComponent);
			});
			obj.OnInteraction = (Action<InteractionComponent, InteractableComponent>)Delegate.Combine(obj.OnInteraction, (Action<InteractionComponent, InteractableComponent>)delegate
			{
				Interactables[index].IsInteractable = false;
				InteractableVisuals[index].Visible = false;
			});
		}
		if (!DropOnDeath)
		{
			return;
		}
		DeathComponent deathComponent = Entity.DeathComponent;
		deathComponent.OnDeath = (Action)Delegate.Combine(deathComponent.OnDeath, (Action)delegate
		{
			if (Entity.NetworkComponent.HasAuthority())
			{
				for (int j = 0; j < Interactables.Length; j++)
				{
					if (Interactables[j].IsInteractable)
					{
						Node3D node3D = Network.ComponentManager.SpawnNetworkPrefab(ItemScene).RootNode as Node3D;
						if (InteractableVisuals[j].GlobalPosition.IsFinite())
						{
							node3D.GlobalPosition = InteractableVisuals[j].GlobalPosition;
						}
					}
				}
			}
		});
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
		if (name == PropertyName.Interactables)
		{
			Interactables = VariantUtils.ConvertToSystemArrayOfGodotObject<InteractableComponent>(in value);
			return true;
		}
		if (name == PropertyName.InteractableVisuals)
		{
			InteractableVisuals = VariantUtils.ConvertToSystemArrayOfGodotObject<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.ItemScene)
		{
			ItemScene = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.DropOnDeath)
		{
			DropOnDeath = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Interactables)
		{
			GodotObject[] interactables = Interactables;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(interactables);
			return true;
		}
		if (name == PropertyName.InteractableVisuals)
		{
			GodotObject[] interactables = InteractableVisuals;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(interactables);
			return true;
		}
		if (name == PropertyName.ItemScene)
		{
			value = VariantUtils.CreateFrom(in ItemScene);
			return true;
		}
		if (name == PropertyName.DropOnDeath)
		{
			value = VariantUtils.CreateFrom(in DropOnDeath);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Array, PropertyName.Interactables, PropertyHint.TypeString, "24/34:InteractableComponent", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Array, PropertyName.InteractableVisuals, PropertyHint.TypeString, "24/34:Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ItemScene, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.DropOnDeath, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		StringName interactables = PropertyName.Interactables;
		GodotObject[] interactables2 = Interactables;
		info.AddProperty(interactables, Variant.CreateFrom(interactables2));
		StringName interactableVisuals = PropertyName.InteractableVisuals;
		interactables2 = InteractableVisuals;
		info.AddProperty(interactableVisuals, Variant.CreateFrom(interactables2));
		info.AddProperty(PropertyName.ItemScene, Variant.From(in ItemScene));
		info.AddProperty(PropertyName.DropOnDeath, Variant.From(in DropOnDeath));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Interactables, out var value))
		{
			Interactables = value.AsGodotObjectArray<InteractableComponent>();
		}
		if (info.TryGetProperty(PropertyName.InteractableVisuals, out var value2))
		{
			InteractableVisuals = value2.AsGodotObjectArray<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.ItemScene, out var value3))
		{
			ItemScene = value3.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.DropOnDeath, out var value4))
		{
			DropOnDeath = value4.As<bool>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.InteractablePickupItemComponent;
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
