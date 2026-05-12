using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/BossHealthComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class BossHealthComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName TriggerOnBodyEntered = "TriggerOnBodyEntered";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName Trigger = "Trigger";

		public static readonly StringName HealthPerPlayer = "HealthPerPlayer";

		public static readonly StringName _isTriggered = "_isTriggered";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public Area3D Trigger;

	[Export(PropertyHint.None, "")]
	public int HealthPerPlayer = 200;

	private bool _isTriggered;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		int count = PlayerManager.Instance.GetAllPlayer().Count;
		Entity.HitPointsComponent.MaxHitPoints = (ushort)(HealthPerPlayer * count);
		Entity.HitPointsComponent.StartHitPoints = (ushort)(HealthPerPlayer * count);
	}

	public void OnStart()
	{
		Trigger.BodyEntered += TriggerOnBodyEntered;
		DeathComponent deathComponent = Entity.DeathComponent;
		deathComponent.OnDeath = (Action)Delegate.Combine(deathComponent.OnDeath, (Action)delegate
		{
			PlayerHudController.Instance.BossHealthBar.Visible = false;
		});
	}

	public void OnDestroy()
	{
		if (PlayerHudController.Instance.IsValid())
		{
			PlayerHudController.Instance.BossHealthBar.Visible = false;
		}
	}

	private void TriggerOnBodyEntered(Node3D body)
	{
		if (_isTriggered || !(body is Player))
		{
			return;
		}
		_isTriggered = true;
		PlayerHudController.Instance.BossHealthBar.SetTargetEntity(Entity);
		PlayerHudController.Instance.BossHealthBar.Visible = true;
		PlayerHudController.Instance.BossHealthBar.Label.Text = Localization.EnemyEvilYarnball;
		PlayerHudController.Instance.BossHealthBar.Modulate = Colors.Transparent;
		LerpJob.Create(delegate(LerpJob j, float p)
		{
			if (this.IsValid())
			{
				PlayerHudController.Instance.BossHealthBar.Modulate = Colors.Transparent.Lerp(Colors.White, p);
			}
		}, null, 0.5);
		PlayerHudController.Instance.BossHealthBar.AnimateSize(800f, 2000f, 5f);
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
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.TriggerOnBodyEntered, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "body", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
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
		if (method == MethodName.OnDestroy && args.Count == 0)
		{
			OnDestroy();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.TriggerOnBodyEntered && args.Count == 1)
		{
			TriggerOnBodyEntered(VariantUtils.ConvertTo<Node3D>(in args[0]));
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
		if (method == MethodName.OnDestroy)
		{
			return true;
		}
		if (method == MethodName.TriggerOnBodyEntered)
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
		if (name == PropertyName.Trigger)
		{
			Trigger = VariantUtils.ConvertTo<Area3D>(in value);
			return true;
		}
		if (name == PropertyName.HealthPerPlayer)
		{
			HealthPerPlayer = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName._isTriggered)
		{
			_isTriggered = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Trigger)
		{
			value = VariantUtils.CreateFrom(in Trigger);
			return true;
		}
		if (name == PropertyName.HealthPerPlayer)
		{
			value = VariantUtils.CreateFrom(in HealthPerPlayer);
			return true;
		}
		if (name == PropertyName._isTriggered)
		{
			value = VariantUtils.CreateFrom(in _isTriggered);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.Trigger, PropertyHint.NodeType, "Area3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.HealthPerPlayer, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName._isTriggered, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Trigger, Variant.From(in Trigger));
		info.AddProperty(PropertyName.HealthPerPlayer, Variant.From(in HealthPerPlayer));
		info.AddProperty(PropertyName._isTriggered, Variant.From(in _isTriggered));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Trigger, out var value))
		{
			Trigger = value.As<Area3D>();
		}
		if (info.TryGetProperty(PropertyName.HealthPerPlayer, out var value2))
		{
			HealthPerPlayer = value2.As<int>();
		}
		if (info.TryGetProperty(PropertyName._isTriggered, out var value3))
		{
			_isTriggered = value3.As<bool>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.BossHealthComponent;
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
