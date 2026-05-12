using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/LoadLevelVolumeComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class LoadLevelVolumeComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName GetMaxPlayers = "GetMaxPlayers";

		public static readonly StringName OnUpdate = "OnUpdate";

		public static readonly StringName VolumeOnBodyEntered = "VolumeOnBodyEntered";

		public static readonly StringName VolumeOnBodyExited = "VolumeOnBodyExited";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName Volume = "Volume";

		public static readonly StringName CountdownNotAllPlayersThere = "CountdownNotAllPlayersThere";

		public static readonly StringName CountdownAllPlayersThere = "CountdownAllPlayersThere";

		public static readonly StringName _playersInVolume = "_playersInVolume";

		public static readonly StringName _lastPlayersInVolume = "_lastPlayersInVolume";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public Area3D Volume;

	[Export(PropertyHint.None, "")]
	public float CountdownNotAllPlayersThere = 30f;

	[Export(PropertyHint.None, "")]
	public float CountdownAllPlayersThere = 3f;

	private NetworkVarBool _showCountdown = new NetworkVarBool();

	private NetworkVarFloat _countdown = new NetworkVarFloat();

	private int _playersInVolume;

	private int _lastPlayersInVolume;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_showCountdown);
		Entity.NetworkComponent.RegisterVar(_countdown);
		_showCountdown.OnValueChanged += delegate(bool b)
		{
			Network.SetAcceptNewConnections(!b);
			PlayerHudController.Instance.CountdownLabel.Visible = b;
		};
		_countdown.OnValueChanged += delegate(float time)
		{
			time = Mathf.Max(0f, time);
			PlayerHudController.Instance.CountdownLabel.Text = $"{time:0}";
		};
	}

	public void OnStart()
	{
		Volume.BodyEntered += VolumeOnBodyEntered;
		Volume.BodyExited += VolumeOnBodyExited;
	}

	public void OnDestroy()
	{
		if (PlayerHudController.Instance.IsValid())
		{
			PlayerHudController.Instance.CountdownLabel.Visible = false;
		}
	}

	private int GetMaxPlayers()
	{
		return PlayerManager.Instance.GetAllPlayer().Count;
	}

	public void OnUpdate(double delta)
	{
		if (!Entity.NetworkComponent.HasAuthority())
		{
			return;
		}
		if (_lastPlayersInVolume != _playersInVolume)
		{
			_showCountdown.Value = _playersInVolume > 0;
			if (_playersInVolume > 0)
			{
				if (_lastPlayersInVolume < _playersInVolume)
				{
					if (_playersInVolume == GetMaxPlayers())
					{
						_countdown.Value = CountdownAllPlayersThere;
					}
					else if (_lastPlayersInVolume == 0)
					{
						_countdown.Value = CountdownNotAllPlayersThere;
					}
				}
				else if (_lastPlayersInVolume == GetMaxPlayers())
				{
					_countdown.Value = CountdownNotAllPlayersThere;
				}
			}
			_lastPlayersInVolume = _playersInVolume;
		}
		if (_playersInVolume > 0 && _countdown.Value > 0f)
		{
			_countdown.Value -= (float)delta;
			if (_countdown.Value <= 0f)
			{
				_showCountdown.Value = false;
				LevelManager.Instance.RequestLevelLoad(1);
			}
		}
	}

	private void VolumeOnBodyEntered(Node3D body)
	{
		if (body is Player)
		{
			_playersInVolume++;
		}
	}

	private void VolumeOnBodyExited(Node3D body)
	{
		if (body is Player)
		{
			_playersInVolume--;
		}
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(8)
		{
			new MethodInfo(MethodName.OnReady, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetMaxPlayers, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.VolumeOnBodyEntered, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "body", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(MethodName.VolumeOnBodyExited, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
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
		if (method == MethodName.GetMaxPlayers && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<int>(GetMaxPlayers());
			return true;
		}
		if (method == MethodName.OnUpdate && args.Count == 1)
		{
			OnUpdate(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.VolumeOnBodyEntered && args.Count == 1)
		{
			VolumeOnBodyEntered(VariantUtils.ConvertTo<Node3D>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.VolumeOnBodyExited && args.Count == 1)
		{
			VolumeOnBodyExited(VariantUtils.ConvertTo<Node3D>(in args[0]));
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
		if (method == MethodName.GetMaxPlayers)
		{
			return true;
		}
		if (method == MethodName.OnUpdate)
		{
			return true;
		}
		if (method == MethodName.VolumeOnBodyEntered)
		{
			return true;
		}
		if (method == MethodName.VolumeOnBodyExited)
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
		if (name == PropertyName.Volume)
		{
			Volume = VariantUtils.ConvertTo<Area3D>(in value);
			return true;
		}
		if (name == PropertyName.CountdownNotAllPlayersThere)
		{
			CountdownNotAllPlayersThere = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.CountdownAllPlayersThere)
		{
			CountdownAllPlayersThere = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._playersInVolume)
		{
			_playersInVolume = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName._lastPlayersInVolume)
		{
			_lastPlayersInVolume = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Volume)
		{
			value = VariantUtils.CreateFrom(in Volume);
			return true;
		}
		if (name == PropertyName.CountdownNotAllPlayersThere)
		{
			value = VariantUtils.CreateFrom(in CountdownNotAllPlayersThere);
			return true;
		}
		if (name == PropertyName.CountdownAllPlayersThere)
		{
			value = VariantUtils.CreateFrom(in CountdownAllPlayersThere);
			return true;
		}
		if (name == PropertyName._playersInVolume)
		{
			value = VariantUtils.CreateFrom(in _playersInVolume);
			return true;
		}
		if (name == PropertyName._lastPlayersInVolume)
		{
			value = VariantUtils.CreateFrom(in _lastPlayersInVolume);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.Volume, PropertyHint.NodeType, "Area3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.CountdownNotAllPlayersThere, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.CountdownAllPlayersThere, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName._playersInVolume, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName._lastPlayersInVolume, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Volume, Variant.From(in Volume));
		info.AddProperty(PropertyName.CountdownNotAllPlayersThere, Variant.From(in CountdownNotAllPlayersThere));
		info.AddProperty(PropertyName.CountdownAllPlayersThere, Variant.From(in CountdownAllPlayersThere));
		info.AddProperty(PropertyName._playersInVolume, Variant.From(in _playersInVolume));
		info.AddProperty(PropertyName._lastPlayersInVolume, Variant.From(in _lastPlayersInVolume));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Volume, out var value))
		{
			Volume = value.As<Area3D>();
		}
		if (info.TryGetProperty(PropertyName.CountdownNotAllPlayersThere, out var value2))
		{
			CountdownNotAllPlayersThere = value2.As<float>();
		}
		if (info.TryGetProperty(PropertyName.CountdownAllPlayersThere, out var value3))
		{
			CountdownAllPlayersThere = value3.As<float>();
		}
		if (info.TryGetProperty(PropertyName._playersInVolume, out var value4))
		{
			_playersInVolume = value4.As<int>();
		}
		if (info.TryGetProperty(PropertyName._lastPlayersInVolume, out var value5))
		{
			_lastPlayersInVolume = value5.As<int>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.LoadLevelVolumeComponent;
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
