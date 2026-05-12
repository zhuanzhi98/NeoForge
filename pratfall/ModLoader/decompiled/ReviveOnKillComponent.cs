using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/ReviveOnKillComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class ReviveOnKillComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public new static readonly StringName _EnterTree = "_EnterTree";

		public static readonly StringName GetRandomDeadPlayer = "GetRandomDeadPlayer";

		public static readonly StringName ReviveRandomPlayer = "ReviveRandomPlayer";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName Interactable = "Interactable";

		public static readonly StringName RespawnPoint = "RespawnPoint";

		public static readonly StringName NewHealth = "NewHealth";

		public static readonly StringName NoBodyDeadSound = "NoBodyDeadSound";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public InteractableComponent Interactable;

	[Export(PropertyHint.None, "")]
	public Node3D RespawnPoint;

	[Export(PropertyHint.None, "")]
	public int NewHealth = 50;

	[Export(PropertyHint.None, "")]
	public AudioClip NoBodyDeadSound;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public override void _EnterTree()
	{
		base._EnterTree();
		InteractableComponent interactable = Interactable;
		interactable.OnInteraction = (Action<InteractionComponent, InteractableComponent>)Delegate.Combine(interactable.OnInteraction, (Action<InteractionComponent, InteractableComponent>)delegate
		{
			Node3D entity = GetEntity<Node3D>();
			if (Entity.NetworkComponent.HasAuthority())
			{
				if (GetRandomDeadPlayer() != null)
				{
					Entity.DeathComponent.Kill();
				}
				else
				{
					NoBodyDeadSound.Play(entity.GlobalPosition);
				}
			}
			else if (GetRandomDeadPlayer() == null)
			{
				NoBodyDeadSound.Play(entity.GlobalPosition);
			}
		});
		HitPointsComponent hitPointsComponent = Entity.HitPointsComponent;
		hitPointsComponent.OnHitPointsChange = (Action<ushort, NetworkComponent>)Delegate.Combine(hitPointsComponent.OnHitPointsChange, (Action<ushort, NetworkComponent>)delegate(ushort health, NetworkComponent component)
		{
			if (health == 0)
			{
				Node3D entity = GetEntity<Node3D>();
				if (GetRandomDeadPlayer() == null)
				{
					NoBodyDeadSound.Play(entity.GlobalPosition);
				}
			}
		});
		DeathComponent deathComponent = Entity.DeathComponent;
		deathComponent.OnDeath = (Action)Delegate.Combine(deathComponent.OnDeath, (Action)delegate
		{
			if (Entity.NetworkComponent.HasAuthority())
			{
				Vector3 pos = RespawnPoint.GlobalPosition;
				int health = NewHealth;
				WaitFrameJob.Create(delegate
				{
					ReviveRandomPlayer(pos, health);
				}, 1uL);
			}
		});
	}

	private Player GetRandomDeadPlayer()
	{
		List<Player> list = new List<Player>();
		foreach (Player item in PlayerManager.Instance.GetAllPlayer())
		{
			if (item.DeathComponent.IsDead())
			{
				list.Add(item);
			}
		}
		if (list.Count > 0)
		{
			return list[GD.RandRange(0, list.Count - 1)];
		}
		return null;
	}

	private bool ReviveRandomPlayer(Vector3 pos, int newHealth)
	{
		Player randomDeadPlayer = GetRandomDeadPlayer();
		if (randomDeadPlayer != null)
		{
			randomDeadPlayer.PlayerReviveComponent.RequestRevive(pos, newHealth, freeze: true, directRevive: false, playEffects: true, byStatue: true);
			return true;
		}
		return false;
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
			new MethodInfo(MethodName._EnterTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetRandomDeadPlayer, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("RigidBody3D"), exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ReviveRandomPlayer, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "newHealth", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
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
		if (method == MethodName._EnterTree && args.Count == 0)
		{
			_EnterTree();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GetRandomDeadPlayer && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<Player>(GetRandomDeadPlayer());
			return true;
		}
		if (method == MethodName.ReviveRandomPlayer && args.Count == 2)
		{
			ret = VariantUtils.CreateFrom<bool>(ReviveRandomPlayer(VariantUtils.ConvertTo<Vector3>(in args[0]), VariantUtils.ConvertTo<int>(in args[1])));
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
		if (method == MethodName._EnterTree)
		{
			return true;
		}
		if (method == MethodName.GetRandomDeadPlayer)
		{
			return true;
		}
		if (method == MethodName.ReviveRandomPlayer)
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
		if (name == PropertyName.NewHealth)
		{
			NewHealth = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.NoBodyDeadSound)
		{
			NoBodyDeadSound = VariantUtils.ConvertTo<AudioClip>(in value);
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
		if (name == PropertyName.NewHealth)
		{
			value = VariantUtils.CreateFrom(in NewHealth);
			return true;
		}
		if (name == PropertyName.NoBodyDeadSound)
		{
			value = VariantUtils.CreateFrom(in NoBodyDeadSound);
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
			new PropertyInfo(Variant.Type.Int, PropertyName.NewHealth, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.NoBodyDeadSound, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Interactable, Variant.From(in Interactable));
		info.AddProperty(PropertyName.RespawnPoint, Variant.From(in RespawnPoint));
		info.AddProperty(PropertyName.NewHealth, Variant.From(in NewHealth));
		info.AddProperty(PropertyName.NoBodyDeadSound, Variant.From(in NoBodyDeadSound));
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
		if (info.TryGetProperty(PropertyName.NewHealth, out var value3))
		{
			NewHealth = value3.As<int>();
		}
		if (info.TryGetProperty(PropertyName.NoBodyDeadSound, out var value4))
		{
			NoBodyDeadSound = value4.As<AudioClip>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.ReviveOnKillComponent;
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
