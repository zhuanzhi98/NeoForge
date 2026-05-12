using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/GoblinSpawnComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class GoblinSpawnComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnUpdate = "OnUpdate";

		public static readonly StringName DespawnGoblin = "DespawnGoblin";

		public static readonly StringName TriggerGoblin = "TriggerGoblin";

		public static readonly StringName KillGoblin = "KillGoblin";

		public static readonly StringName SpawnGoblin = "SpawnGoblin";

		public static readonly StringName GetFurthestPlayer = "GetFurthestPlayer";

		public static readonly StringName GetClosestPlayerDistance = "GetClosestPlayerDistance";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName GoblinScene = "GoblinScene";

		public static readonly StringName Spawn = "Spawn";

		public static readonly StringName SpawnRadius = "SpawnRadius";

		public static readonly StringName SpawnDepth = "SpawnDepth";

		public static readonly StringName GoblinSpawnDepth = "GoblinSpawnDepth";

		public static readonly StringName GoblinRespawnDepth = "GoblinRespawnDepth";

		public static readonly StringName DespawnRange = "DespawnRange";

		public static readonly StringName _goblin = "_goblin";

		public static readonly StringName _nextGoblinSpawnDepth = "_nextGoblinSpawnDepth";

		public static readonly StringName _checkTimer = "_checkTimer";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public PackedScene GoblinScene;

	[Export(PropertyHint.None, "")]
	public bool Spawn = true;

	[Export(PropertyHint.None, "")]
	public float SpawnRadius = 20f;

	[Export(PropertyHint.None, "")]
	public float SpawnDepth = 10f;

	[Export(PropertyHint.None, "")]
	public Vector2 GoblinSpawnDepth = new Vector2(20f, 100f);

	[Export(PropertyHint.None, "")]
	public Vector2 GoblinRespawnDepth = new Vector2(10f, 50f);

	[Export(PropertyHint.None, "")]
	public float DespawnRange = 50f;

	private RigidBody3DEntity _goblin;

	private float _nextGoblinSpawnDepth;

	private float _checkTimer;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		_nextGoblinSpawnDepth = (float)GD.RandRange(GoblinSpawnDepth.X, GoblinSpawnDepth.Y);
	}

	public void OnUpdate(double delta)
	{
		if (!Spawn || !Entity.NetworkComponent.HasAuthority())
		{
			return;
		}
		_checkTimer -= (float)delta;
		if (!(_checkTimer < 0f))
		{
			return;
		}
		_checkTimer = 1f;
		if (!_goblin.IsValid())
		{
			Player furthestPlayer = GetFurthestPlayer();
			if (furthestPlayer != null && furthestPlayer.GlobalPosition.Y < 0f - _nextGoblinSpawnDepth)
			{
				TriggerGoblin();
			}
		}
		else if (GetClosestPlayerDistance() > DespawnRange)
		{
			DespawnGoblin();
		}
	}

	private void DespawnGoblin()
	{
		bool flag = true;
		if (_goblin.GoblinMovementComponent.Mode == GoblinMovementMode.RunAway)
		{
			flag = false;
		}
		_goblin.QueueFree();
		if (flag)
		{
			Player furthestPlayer = GetFurthestPlayer();
			_nextGoblinSpawnDepth = 0f - furthestPlayer.GlobalPosition.Y + (float)GD.RandRange(GoblinRespawnDepth.X, GoblinRespawnDepth.Y);
		}
		else
		{
			_nextGoblinSpawnDepth = float.MaxValue;
		}
	}

	[DebugAction("Goblin")]
	private void TriggerGoblin()
	{
		if (!_goblin.IsValid() && GetRandomPositionAroundPlayers(out var pos))
		{
			SpawnGoblin(pos);
		}
	}

	[DebugAction("Goblin")]
	private void KillGoblin()
	{
		if (_goblin.IsValid())
		{
			_goblin.QueueFree();
			_nextGoblinSpawnDepth = float.MaxValue;
		}
	}

	private void SpawnGoblin(Vector3 pos)
	{
		(_goblin = Network.ComponentManager.SpawnNetworkPrefab(GoblinScene).RootNode as RigidBody3DEntity).GlobalPosition = pos;
		ExplosionManager.Instance.DoShovel(pos, Vector3.Up, 0, 2f, spawnChunk: false);
		DeathComponent deathComponent = _goblin.DeathComponent;
		deathComponent.OnDeath = (Action)Delegate.Combine(deathComponent.OnDeath, (Action)delegate
		{
			if (this.IsValid())
			{
				_nextGoblinSpawnDepth = float.MaxValue;
			}
		});
	}

	private bool GetRandomPositionAroundPlayers(out Vector3 pos)
	{
		Player furthestPlayer = GetFurthestPlayer();
		for (int i = 0; i < 10; i++)
		{
			pos = furthestPlayer.GlobalPosition + new Vector3(0f, 0f - SpawnDepth, 0f);
			pos += Basis.FromEuler(new Vector3(0f, GD.RandRange(0, 360), 0f), EulerOrder.Yxz) * new Vector3(SpawnRadius, 0f, 0f);
			if (ProceduralCaveComponent.Instance.VoxelField.GetVoxelAtWorldPosition(pos).density > 0f)
			{
				return true;
			}
		}
		pos = Vector3.Zero;
		return false;
	}

	private Player GetFurthestPlayer()
	{
		Player result = null;
		float num = 0f;
		foreach (Player item in PlayerManager.Instance.GetAllPlayer())
		{
			if (0f - item.GlobalPosition.Y > num)
			{
				num = 0f - item.GlobalPosition.Y;
				result = item;
			}
		}
		return result;
	}

	private float GetClosestPlayerDistance()
	{
		float num = float.MaxValue;
		foreach (Player item in PlayerManager.Instance.GetAllPlayer())
		{
			float num2 = item.GlobalPosition.DistanceTo(_goblin.GlobalPosition);
			if (num2 < num)
			{
				num = num2;
			}
		}
		return num;
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(9)
		{
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.DespawnGoblin, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.TriggerGoblin, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.KillGoblin, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SpawnGoblin, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.GetFurthestPlayer, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("RigidBody3D"), exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetClosestPlayerDistance, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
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
		if (method == MethodName.OnUpdate && args.Count == 1)
		{
			OnUpdate(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.DespawnGoblin && args.Count == 0)
		{
			DespawnGoblin();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.TriggerGoblin && args.Count == 0)
		{
			TriggerGoblin();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.KillGoblin && args.Count == 0)
		{
			KillGoblin();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SpawnGoblin && args.Count == 1)
		{
			SpawnGoblin(VariantUtils.ConvertTo<Vector3>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GetFurthestPlayer && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<Player>(GetFurthestPlayer());
			return true;
		}
		if (method == MethodName.GetClosestPlayerDistance && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<float>(GetClosestPlayerDistance());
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
		if (method == MethodName.OnUpdate)
		{
			return true;
		}
		if (method == MethodName.DespawnGoblin)
		{
			return true;
		}
		if (method == MethodName.TriggerGoblin)
		{
			return true;
		}
		if (method == MethodName.KillGoblin)
		{
			return true;
		}
		if (method == MethodName.SpawnGoblin)
		{
			return true;
		}
		if (method == MethodName.GetFurthestPlayer)
		{
			return true;
		}
		if (method == MethodName.GetClosestPlayerDistance)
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
		if (name == PropertyName.GoblinScene)
		{
			GoblinScene = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.Spawn)
		{
			Spawn = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.SpawnRadius)
		{
			SpawnRadius = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.SpawnDepth)
		{
			SpawnDepth = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.GoblinSpawnDepth)
		{
			GoblinSpawnDepth = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == PropertyName.GoblinRespawnDepth)
		{
			GoblinRespawnDepth = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == PropertyName.DespawnRange)
		{
			DespawnRange = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._goblin)
		{
			_goblin = VariantUtils.ConvertTo<RigidBody3DEntity>(in value);
			return true;
		}
		if (name == PropertyName._nextGoblinSpawnDepth)
		{
			_nextGoblinSpawnDepth = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._checkTimer)
		{
			_checkTimer = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.GoblinScene)
		{
			value = VariantUtils.CreateFrom(in GoblinScene);
			return true;
		}
		if (name == PropertyName.Spawn)
		{
			value = VariantUtils.CreateFrom(in Spawn);
			return true;
		}
		if (name == PropertyName.SpawnRadius)
		{
			value = VariantUtils.CreateFrom(in SpawnRadius);
			return true;
		}
		if (name == PropertyName.SpawnDepth)
		{
			value = VariantUtils.CreateFrom(in SpawnDepth);
			return true;
		}
		if (name == PropertyName.GoblinSpawnDepth)
		{
			value = VariantUtils.CreateFrom(in GoblinSpawnDepth);
			return true;
		}
		if (name == PropertyName.GoblinRespawnDepth)
		{
			value = VariantUtils.CreateFrom(in GoblinRespawnDepth);
			return true;
		}
		if (name == PropertyName.DespawnRange)
		{
			value = VariantUtils.CreateFrom(in DespawnRange);
			return true;
		}
		if (name == PropertyName._goblin)
		{
			value = VariantUtils.CreateFrom(in _goblin);
			return true;
		}
		if (name == PropertyName._nextGoblinSpawnDepth)
		{
			value = VariantUtils.CreateFrom(in _nextGoblinSpawnDepth);
			return true;
		}
		if (name == PropertyName._checkTimer)
		{
			value = VariantUtils.CreateFrom(in _checkTimer);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.GoblinScene, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.Spawn, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.SpawnRadius, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.SpawnDepth, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector2, PropertyName.GoblinSpawnDepth, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector2, PropertyName.GoblinRespawnDepth, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.DespawnRange, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName._goblin, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._nextGoblinSpawnDepth, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._checkTimer, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.GoblinScene, Variant.From(in GoblinScene));
		info.AddProperty(PropertyName.Spawn, Variant.From(in Spawn));
		info.AddProperty(PropertyName.SpawnRadius, Variant.From(in SpawnRadius));
		info.AddProperty(PropertyName.SpawnDepth, Variant.From(in SpawnDepth));
		info.AddProperty(PropertyName.GoblinSpawnDepth, Variant.From(in GoblinSpawnDepth));
		info.AddProperty(PropertyName.GoblinRespawnDepth, Variant.From(in GoblinRespawnDepth));
		info.AddProperty(PropertyName.DespawnRange, Variant.From(in DespawnRange));
		info.AddProperty(PropertyName._goblin, Variant.From(in _goblin));
		info.AddProperty(PropertyName._nextGoblinSpawnDepth, Variant.From(in _nextGoblinSpawnDepth));
		info.AddProperty(PropertyName._checkTimer, Variant.From(in _checkTimer));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.GoblinScene, out var value))
		{
			GoblinScene = value.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.Spawn, out var value2))
		{
			Spawn = value2.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.SpawnRadius, out var value3))
		{
			SpawnRadius = value3.As<float>();
		}
		if (info.TryGetProperty(PropertyName.SpawnDepth, out var value4))
		{
			SpawnDepth = value4.As<float>();
		}
		if (info.TryGetProperty(PropertyName.GoblinSpawnDepth, out var value5))
		{
			GoblinSpawnDepth = value5.As<Vector2>();
		}
		if (info.TryGetProperty(PropertyName.GoblinRespawnDepth, out var value6))
		{
			GoblinRespawnDepth = value6.As<Vector2>();
		}
		if (info.TryGetProperty(PropertyName.DespawnRange, out var value7))
		{
			DespawnRange = value7.As<float>();
		}
		if (info.TryGetProperty(PropertyName._goblin, out var value8))
		{
			_goblin = value8.As<RigidBody3DEntity>();
		}
		if (info.TryGetProperty(PropertyName._nextGoblinSpawnDepth, out var value9))
		{
			_nextGoblinSpawnDepth = value9.As<float>();
		}
		if (info.TryGetProperty(PropertyName._checkTimer, out var value10))
		{
			_checkTimer = value10.As<float>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.GoblinSpawnComponent;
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
