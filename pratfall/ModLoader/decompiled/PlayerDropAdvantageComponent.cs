using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/PlayerDropAdvantageComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class PlayerDropAdvantageComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName OnUpdate = "OnUpdate";

		public static readonly StringName GetCurrentAdvantage = "GetCurrentAdvantage";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName DropType = "DropType";

		public static readonly StringName AdvantageDistance = "AdvantageDistance";

		public static readonly StringName DisadvantageDistance = "DisadvantageDistance";

		public static readonly StringName _currentTimer = "_currentTimer";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public float AdvantageDistance = 70f;

	[Export(PropertyHint.None, "")]
	public float DisadvantageDistance = 70f;

	private NetworkVarInt _currentAdvantage = new NetworkVarInt();

	private double _currentTimer;

	private IEntity __internalEntity;

	public DropType DropType => (DropType)_currentAdvantage.Value;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_currentAdvantage);
		_currentAdvantage.OnValueChanged += delegate
		{
			Entity.NetworkComponent.HasAuthority();
		};
	}

	public void OnUpdate(double delta)
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			_currentTimer += delta;
			if (_currentTimer > 5.0)
			{
				_currentTimer = 0.0;
				_currentAdvantage.Value = (int)GetCurrentAdvantage();
			}
		}
	}

	private DropType GetCurrentAdvantage()
	{
		if (GameModeManager.Instance.IsValid())
		{
			GameModeBaseConfig currentMode = GameModeManager.Instance.GetCurrentMode();
			if (currentMode.IsValid() && currentMode.ModeType == GameModeType.Speedrun)
			{
				return DropType.Normal;
			}
		}
		List<Player> allPlayer = PlayerManager.Instance.GetAllPlayer();
		if (allPlayer.Count == 1)
		{
			return DropType.Normal;
		}
		int num = 0;
		foreach (Player item in allPlayer)
		{
			if (item != Player.LocalPlayer && !item.DeathComponent.IsDead())
			{
				num++;
			}
		}
		if (num == 0)
		{
			return DropType.Normal;
		}
		bool flag = true;
		bool flag2 = true;
		foreach (Player item2 in allPlayer)
		{
			if (item2 != Player.LocalPlayer && !item2.DeathComponent.IsDead())
			{
				if (item2.GlobalPosition.Y < Player.LocalPlayer.GlobalPosition.Y)
				{
					flag = false;
				}
				if (item2.GlobalPosition.Y > Player.LocalPlayer.GlobalPosition.Y)
				{
					flag2 = false;
				}
			}
		}
		float num2 = float.MaxValue;
		foreach (Player item3 in allPlayer)
		{
			if (item3 != Player.LocalPlayer && !item3.DeathComponent.IsDead())
			{
				float num3 = Mathf.Abs(item3.GlobalPosition.Y - Player.LocalPlayer.GlobalPosition.Y);
				if (num3 < num2)
				{
					num2 = num3;
				}
			}
		}
		if (flag && num2 > DisadvantageDistance)
		{
			return DropType.Disadvantage;
		}
		if (flag2 && num2 > AdvantageDistance)
		{
			return DropType.Advantage;
		}
		return DropType.Normal;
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
			new MethodInfo(MethodName.OnReady, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.GetCurrentAdvantage, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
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
		if (method == MethodName.OnUpdate && args.Count == 1)
		{
			OnUpdate(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GetCurrentAdvantage && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<DropType>(GetCurrentAdvantage());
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
		if (method == MethodName.OnUpdate)
		{
			return true;
		}
		if (method == MethodName.GetCurrentAdvantage)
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
		if (name == PropertyName.AdvantageDistance)
		{
			AdvantageDistance = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.DisadvantageDistance)
		{
			DisadvantageDistance = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._currentTimer)
		{
			_currentTimer = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.DropType)
		{
			value = VariantUtils.CreateFrom<DropType>(DropType);
			return true;
		}
		if (name == PropertyName.AdvantageDistance)
		{
			value = VariantUtils.CreateFrom(in AdvantageDistance);
			return true;
		}
		if (name == PropertyName.DisadvantageDistance)
		{
			value = VariantUtils.CreateFrom(in DisadvantageDistance);
			return true;
		}
		if (name == PropertyName._currentTimer)
		{
			value = VariantUtils.CreateFrom(in _currentTimer);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, PropertyName.AdvantageDistance, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.DisadvantageDistance, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.DropType, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._currentTimer, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.AdvantageDistance, Variant.From(in AdvantageDistance));
		info.AddProperty(PropertyName.DisadvantageDistance, Variant.From(in DisadvantageDistance));
		info.AddProperty(PropertyName._currentTimer, Variant.From(in _currentTimer));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.AdvantageDistance, out var value))
		{
			AdvantageDistance = value.As<float>();
		}
		if (info.TryGetProperty(PropertyName.DisadvantageDistance, out var value2))
		{
			DisadvantageDistance = value2.As<float>();
		}
		if (info.TryGetProperty(PropertyName._currentTimer, out var value3))
		{
			_currentTimer = value3.As<double>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.PlayerDropAdvantageComponent;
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
