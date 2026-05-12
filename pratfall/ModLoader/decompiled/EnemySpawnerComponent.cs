using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/EnemySpawnerComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class EnemySpawnerComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnUpdate = "OnUpdate";

		public static readonly StringName SpawnEnemy = "SpawnEnemy";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName EnemyScene = "EnemyScene";

		public static readonly StringName MinDistanceToPlayer = "MinDistanceToPlayer";

		public static readonly StringName SpawnCheckInvterval = "SpawnCheckInvterval";

		public static readonly StringName SpawnPoint = "SpawnPoint";

		public static readonly StringName _spawnedEnemy = "_spawnedEnemy";

		public static readonly StringName _hasSpawnedEnemy = "_hasSpawnedEnemy";

		public static readonly StringName _spawnCheckTimer = "_spawnCheckTimer";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public PackedScene EnemyScene;

	[Export(PropertyHint.None, "")]
	public float MinDistanceToPlayer = 20f;

	[Export(PropertyHint.None, "")]
	public float SpawnCheckInvterval = 1f;

	[Export(PropertyHint.None, "")]
	public Node3D SpawnPoint;

	private Node3D _spawnedEnemy;

	private bool _hasSpawnedEnemy;

	private float _spawnCheckTimer;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnUpdate(double delta)
	{
		if (!Entity.NetworkComponent.HasAuthority())
		{
			return;
		}
		Node3D entity = GetEntity<Node3D>();
		if (!_hasSpawnedEnemy)
		{
			_spawnCheckTimer += (float)delta;
			if (_spawnCheckTimer > SpawnCheckInvterval)
			{
				_spawnCheckTimer -= SpawnCheckInvterval;
				if (PhysicsHelper.GetClosestPlayer(entity.GlobalPosition, MinDistanceToPlayer, out var _).IsValid())
				{
					SpawnEnemy();
				}
			}
		}
		if (_hasSpawnedEnemy && !_spawnedEnemy.IsValid())
		{
			entity.QueueFree();
		}
	}

	private void SpawnEnemy()
	{
		_hasSpawnedEnemy = true;
		_spawnedEnemy = Network.ComponentManager.SpawnNetworkPrefab(EnemyScene).RootNode as Node3D;
		_spawnedEnemy.GlobalPosition = SpawnPoint.GlobalPosition;
		DeathComponent deathComponent = (_spawnedEnemy as IEntity).DeathComponent;
		deathComponent.OnDeath = (Action)Delegate.Combine(deathComponent.OnDeath, (Action)delegate
		{
			if (this.IsValid())
			{
				_hasSpawnedEnemy = false;
				Entity.ChunkEntityComponent.MarkDead();
				GetEntity<Node3D>().QueueFree();
			}
		});
		Entity.ChunkEntityComponent.UnRegister();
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
			new MethodInfo(MethodName.OnUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SpawnEnemy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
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
		if (method == MethodName.SpawnEnemy && args.Count == 0)
		{
			SpawnEnemy();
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
		if (method == MethodName.SpawnEnemy)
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
		if (name == PropertyName.EnemyScene)
		{
			EnemyScene = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.MinDistanceToPlayer)
		{
			MinDistanceToPlayer = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.SpawnCheckInvterval)
		{
			SpawnCheckInvterval = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.SpawnPoint)
		{
			SpawnPoint = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName._spawnedEnemy)
		{
			_spawnedEnemy = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName._hasSpawnedEnemy)
		{
			_hasSpawnedEnemy = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._spawnCheckTimer)
		{
			_spawnCheckTimer = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.EnemyScene)
		{
			value = VariantUtils.CreateFrom(in EnemyScene);
			return true;
		}
		if (name == PropertyName.MinDistanceToPlayer)
		{
			value = VariantUtils.CreateFrom(in MinDistanceToPlayer);
			return true;
		}
		if (name == PropertyName.SpawnCheckInvterval)
		{
			value = VariantUtils.CreateFrom(in SpawnCheckInvterval);
			return true;
		}
		if (name == PropertyName.SpawnPoint)
		{
			value = VariantUtils.CreateFrom(in SpawnPoint);
			return true;
		}
		if (name == PropertyName._spawnedEnemy)
		{
			value = VariantUtils.CreateFrom(in _spawnedEnemy);
			return true;
		}
		if (name == PropertyName._hasSpawnedEnemy)
		{
			value = VariantUtils.CreateFrom(in _hasSpawnedEnemy);
			return true;
		}
		if (name == PropertyName._spawnCheckTimer)
		{
			value = VariantUtils.CreateFrom(in _spawnCheckTimer);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.EnemyScene, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.MinDistanceToPlayer, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.SpawnCheckInvterval, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.SpawnPoint, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName._spawnedEnemy, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName._hasSpawnedEnemy, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._spawnCheckTimer, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.EnemyScene, Variant.From(in EnemyScene));
		info.AddProperty(PropertyName.MinDistanceToPlayer, Variant.From(in MinDistanceToPlayer));
		info.AddProperty(PropertyName.SpawnCheckInvterval, Variant.From(in SpawnCheckInvterval));
		info.AddProperty(PropertyName.SpawnPoint, Variant.From(in SpawnPoint));
		info.AddProperty(PropertyName._spawnedEnemy, Variant.From(in _spawnedEnemy));
		info.AddProperty(PropertyName._hasSpawnedEnemy, Variant.From(in _hasSpawnedEnemy));
		info.AddProperty(PropertyName._spawnCheckTimer, Variant.From(in _spawnCheckTimer));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.EnemyScene, out var value))
		{
			EnemyScene = value.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.MinDistanceToPlayer, out var value2))
		{
			MinDistanceToPlayer = value2.As<float>();
		}
		if (info.TryGetProperty(PropertyName.SpawnCheckInvterval, out var value3))
		{
			SpawnCheckInvterval = value3.As<float>();
		}
		if (info.TryGetProperty(PropertyName.SpawnPoint, out var value4))
		{
			SpawnPoint = value4.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName._spawnedEnemy, out var value5))
		{
			_spawnedEnemy = value5.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName._hasSpawnedEnemy, out var value6))
		{
			_hasSpawnedEnemy = value6.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._spawnCheckTimer, out var value7))
		{
			_spawnCheckTimer = value7.As<float>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.EnemySpawnerComponent;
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
