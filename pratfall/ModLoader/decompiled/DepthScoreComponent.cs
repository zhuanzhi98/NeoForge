using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/DepthScoreComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class DepthScoreComponent : Node3D, IComponent, ILifecycleHandler
{
	public new class MethodName : Node3D.MethodName
	{
		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName OnUpdate = "OnUpdate";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node3D.PropertyName
	{
		public static readonly StringName MaxDepth = "MaxDepth";

		public static readonly StringName _startingDepth = "_startingDepth";

		public static readonly StringName _maxDepth = "_maxDepth";

		public static readonly StringName _lastDepth = "_lastDepth";

		public static readonly StringName _lastRecordedDepth = "_lastRecordedDepth";
	}

	public new class SignalName : Node3D.SignalName
	{
	}

	private float _startingDepth;

	private float _maxDepth;

	private int _lastDepth = int.MinValue;

	private int _lastRecordedDepth;

	private IEntity __internalEntity;

	public float MaxDepth => _maxDepth;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		RigidBody3D entity = GetEntity<RigidBody3D>();
		_startingDepth = entity.GlobalPosition.Y;
		GameEventBus.OnGameEventReceived += OnGameEventReceived;
	}

	private void OnGameEventReceived(GameplayTag tag, IGameEvent eventData)
	{
		if (tag == GameplayTags.Game_Restart)
		{
			_maxDepth = _startingDepth;
			_lastRecordedDepth = 0;
		}
	}

	public void OnDestroy()
	{
		GameEventBus.OnGameEventReceived -= OnGameEventReceived;
	}

	public void OnUpdate(double delta)
	{
		if (!Entity.NetworkComponent.HasAuthority())
		{
			return;
		}
		RigidBody3D entity = GetEntity<RigidBody3D>();
		if (entity.LinearVelocity.Y > -1f && !Entity.PlayerUnconsciousComponent.IsUnconscious)
		{
			float num = _startingDepth - entity.GlobalPosition.Y;
			if (num > _maxDepth)
			{
				_maxDepth = num;
				GameEventBus.Instance.SendEvent(GameplayTags.Stats_Gameplay_Depth_Reached, new GameEvent<IEntity, float>(Entity, num));
			}
		}
		int num2 = (int)_maxDepth;
		if (num2 != _lastDepth)
		{
			if (num2 / 50 != _lastDepth / 50)
			{
				Game.Platform.SetRichPresence("depth", $"{num2 / 50 * 50}");
			}
			_lastDepth = num2;
		}
		if (!WorldEntity.Instance.GameHasEnded && !WorldEntity.Instance.IsHub && !Entity.PlayerUnconsciousComponent.IsUnconscious && num2 - _lastRecordedDepth >= 10)
		{
			GameEventBus.Instance.SendEvent(GameplayTags.Stats_Gameplay_New_Depth, new GameEvent<IEntity, int>(Entity, num2 - _lastRecordedDepth));
			_lastRecordedDepth = num2;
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
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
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
		if (method == MethodName.OnStart)
		{
			return true;
		}
		if (method == MethodName.OnDestroy)
		{
			return true;
		}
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
		if (name == PropertyName._startingDepth)
		{
			_startingDepth = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._maxDepth)
		{
			_maxDepth = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._lastDepth)
		{
			_lastDepth = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName._lastRecordedDepth)
		{
			_lastRecordedDepth = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.MaxDepth)
		{
			value = VariantUtils.CreateFrom<float>(MaxDepth);
			return true;
		}
		if (name == PropertyName._startingDepth)
		{
			value = VariantUtils.CreateFrom(in _startingDepth);
			return true;
		}
		if (name == PropertyName._maxDepth)
		{
			value = VariantUtils.CreateFrom(in _maxDepth);
			return true;
		}
		if (name == PropertyName._lastDepth)
		{
			value = VariantUtils.CreateFrom(in _lastDepth);
			return true;
		}
		if (name == PropertyName._lastRecordedDepth)
		{
			value = VariantUtils.CreateFrom(in _lastRecordedDepth);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, PropertyName.MaxDepth, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._startingDepth, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._maxDepth, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName._lastDepth, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName._lastRecordedDepth, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName._startingDepth, Variant.From(in _startingDepth));
		info.AddProperty(PropertyName._maxDepth, Variant.From(in _maxDepth));
		info.AddProperty(PropertyName._lastDepth, Variant.From(in _lastDepth));
		info.AddProperty(PropertyName._lastRecordedDepth, Variant.From(in _lastRecordedDepth));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName._startingDepth, out var value))
		{
			_startingDepth = value.As<float>();
		}
		if (info.TryGetProperty(PropertyName._maxDepth, out var value2))
		{
			_maxDepth = value2.As<float>();
		}
		if (info.TryGetProperty(PropertyName._lastDepth, out var value3))
		{
			_lastDepth = value3.As<int>();
		}
		if (info.TryGetProperty(PropertyName._lastRecordedDepth, out var value4))
		{
			_lastRecordedDepth = value4.As<int>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.DepthScoreComponent;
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
