using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/PlayerMonitorComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class PlayerMonitorComponent : Node3D, IComponent, ILifecycleHandler
{
	public new class MethodName : Node3D.MethodName
	{
		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName OnUpdate = "OnUpdate";

		public static readonly StringName CheckForDespawn = "CheckForDespawn";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node3D.PropertyName
	{
		public static readonly StringName DespawnDistance = "DespawnDistance";

		public static readonly StringName CheckDelay = "CheckDelay";

		public static readonly StringName _currentDelay = "_currentDelay";
	}

	public new class SignalName : Node3D.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public float DespawnDistance = 50f;

	[Export(PropertyHint.None, "")]
	public float CheckDelay = 10f;

	public Action OnDespawn;

	private float _currentDelay;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public static PlayerMonitorComponent SpawnMonitor(Vector3 position, Action onDespawn, float despawnDistance = 50f)
	{
		Node3DEntity node3DEntity = new Node3DEntity();
		PlayerMonitorComponent playerMonitorComponent = new PlayerMonitorComponent();
		playerMonitorComponent.DespawnDistance = despawnDistance;
		node3DEntity.AddChild(playerMonitorComponent, forceReadableName: false, InternalMode.Disabled);
		if (LevelManager.GetActiveWorldRoot(out var worldRoot))
		{
			worldRoot.AddChild(node3DEntity, forceReadableName: false, InternalMode.Disabled);
		}
		node3DEntity.GlobalPosition = position;
		playerMonitorComponent.OnDespawn = (Action)Delegate.Combine(playerMonitorComponent.OnDespawn, (Action)delegate
		{
			onDespawn?.Invoke();
		});
		return playerMonitorComponent;
	}

	public void OnDestroy()
	{
		OnDespawn?.Invoke();
	}

	public void OnUpdate(double delta)
	{
		_currentDelay += (float)delta;
		if (_currentDelay >= CheckDelay)
		{
			_currentDelay -= CheckDelay;
			CheckForDespawn();
		}
	}

	private void CheckForDespawn()
	{
		float num = float.MaxValue;
		foreach (Player item in PlayerManager.Instance.GetAllPlayer())
		{
			float num2 = item.GlobalPosition.DistanceSquaredTo(base.GlobalPosition);
			if (num2 < num)
			{
				num = num2;
			}
		}
		if (num > DespawnDistance * DespawnDistance)
		{
			GetEntity<Node3D>().QueueFree();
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
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.CheckForDespawn, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Notification, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "what", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.OnDestroy && args.Count == 0)
		{
			OnDestroy();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnUpdate && args.Count == 1)
		{
			OnUpdate(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.CheckForDespawn && args.Count == 0)
		{
			CheckForDespawn();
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
		if (method == MethodName.OnDestroy)
		{
			return true;
		}
		if (method == MethodName.OnUpdate)
		{
			return true;
		}
		if (method == MethodName.CheckForDespawn)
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
		if (name == PropertyName.DespawnDistance)
		{
			DespawnDistance = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.CheckDelay)
		{
			CheckDelay = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._currentDelay)
		{
			_currentDelay = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.DespawnDistance)
		{
			value = VariantUtils.CreateFrom(in DespawnDistance);
			return true;
		}
		if (name == PropertyName.CheckDelay)
		{
			value = VariantUtils.CreateFrom(in CheckDelay);
			return true;
		}
		if (name == PropertyName._currentDelay)
		{
			value = VariantUtils.CreateFrom(in _currentDelay);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, PropertyName.DespawnDistance, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.CheckDelay, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName._currentDelay, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.DespawnDistance, Variant.From(in DespawnDistance));
		info.AddProperty(PropertyName.CheckDelay, Variant.From(in CheckDelay));
		info.AddProperty(PropertyName._currentDelay, Variant.From(in _currentDelay));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.DespawnDistance, out var value))
		{
			DespawnDistance = value.As<float>();
		}
		if (info.TryGetProperty(PropertyName.CheckDelay, out var value2))
		{
			CheckDelay = value2.As<float>();
		}
		if (info.TryGetProperty(PropertyName._currentDelay, out var value3))
		{
			_currentDelay = value3.As<float>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.PlayerMonitorComponent;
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
