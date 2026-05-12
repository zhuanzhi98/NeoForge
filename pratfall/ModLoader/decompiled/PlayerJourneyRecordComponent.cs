using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/PlayerJourneyRecordComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class PlayerJourneyRecordComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName GetTotalTime = "GetTotalTime";

		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnDestroy = "OnDestroy";

		public new static readonly StringName _Process = "_Process";

		public static readonly StringName RecordCurrentPosition = "RecordCurrentPosition";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName RecordInterval = "RecordInterval";

		public static readonly StringName _currentDelay = "_currentDelay";

		public static readonly StringName _totalTime = "_totalTime";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public float RecordInterval = 5f;

	public List<List<(Vector4, bool)>> PositionsGraphs = new List<List<(Vector4, bool)>>();

	private float _currentDelay;

	private float _totalTime;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public float GetTotalTime()
	{
		return _totalTime;
	}

	public void OnStart()
	{
		GameEventBus.OnGameEventReceived += OnGameEventReceived;
		DeathComponent deathComponent = Entity.DeathComponent;
		deathComponent.OnResurrect = (Action)Delegate.Combine(deathComponent.OnResurrect, (Action)delegate
		{
			PositionsGraphs.Add(new List<(Vector4, bool)>());
		});
		DeathComponent deathComponent2 = Entity.DeathComponent;
		deathComponent2.OnDeath = (Action)Delegate.Combine(deathComponent2.OnDeath, (Action)delegate
		{
			RecordCurrentPosition();
		});
		PositionsGraphs.Add(new List<(Vector4, bool)>());
	}

	public void OnDestroy()
	{
		GameEventBus.OnGameEventReceived -= OnGameEventReceived;
	}

	private void OnGameEventReceived(GameplayTag tag, IGameEvent eventData)
	{
		if (tag == GameplayTags.Game_Restart)
		{
			PositionsGraphs.Clear();
			PositionsGraphs.Add(new List<(Vector4, bool)>());
			_currentDelay = 0f;
			_totalTime = 0f;
		}
		if (tag == GameplayTags.Stats_Gameplay_Win)
		{
			RecordCurrentPosition();
		}
	}

	public override void _Process(double delta)
	{
		base._Process(delta);
		_currentDelay += (float)delta;
		_totalTime += (float)delta;
		if (_currentDelay >= RecordInterval)
		{
			_currentDelay -= RecordInterval;
			RecordCurrentPosition();
		}
	}

	private void RecordCurrentPosition()
	{
		if (PositionsGraphs.Count > 0)
		{
			List<(Vector4, bool)> list = PositionsGraphs[PositionsGraphs.Count - 1];
			RigidBody3DEntity entity = GetEntity<RigidBody3DEntity>();
			(Vector4, bool) item = (new Vector4(entity.GlobalPosition.X, entity.GlobalPosition.Y, entity.GlobalPosition.Z, _totalTime), entity.DeathComponent.IsDead());
			list.Add(item);
		}
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(6)
		{
			new MethodInfo(MethodName.GetTotalTime, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Process, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.RecordCurrentPosition, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Notification, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "what", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.GetTotalTime && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<float>(GetTotalTime());
			return true;
		}
		if (method == MethodName.OnStart && args.Count == 0)
		{
			OnStart();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnDestroy && args.Count == 0)
		{
			OnDestroy();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._Process && args.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.RecordCurrentPosition && args.Count == 0)
		{
			RecordCurrentPosition();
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
		if (method == MethodName.GetTotalTime)
		{
			return true;
		}
		if (method == MethodName.OnStart)
		{
			return true;
		}
		if (method == MethodName.OnDestroy)
		{
			return true;
		}
		if (method == MethodName._Process)
		{
			return true;
		}
		if (method == MethodName.RecordCurrentPosition)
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
		if (name == PropertyName.RecordInterval)
		{
			RecordInterval = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._currentDelay)
		{
			_currentDelay = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._totalTime)
		{
			_totalTime = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.RecordInterval)
		{
			value = VariantUtils.CreateFrom(in RecordInterval);
			return true;
		}
		if (name == PropertyName._currentDelay)
		{
			value = VariantUtils.CreateFrom(in _currentDelay);
			return true;
		}
		if (name == PropertyName._totalTime)
		{
			value = VariantUtils.CreateFrom(in _totalTime);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, PropertyName.RecordInterval, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName._currentDelay, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._totalTime, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.RecordInterval, Variant.From(in RecordInterval));
		info.AddProperty(PropertyName._currentDelay, Variant.From(in _currentDelay));
		info.AddProperty(PropertyName._totalTime, Variant.From(in _totalTime));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.RecordInterval, out var value))
		{
			RecordInterval = value.As<float>();
		}
		if (info.TryGetProperty(PropertyName._currentDelay, out var value2))
		{
			_currentDelay = value2.As<float>();
		}
		if (info.TryGetProperty(PropertyName._totalTime, out var value3))
		{
			_totalTime = value3.As<float>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.PlayerJourneyRecordComponent;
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
