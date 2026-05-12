using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/crowdcontrol/ChaosTricksManager.cs")]
public class ChaosTricksManager : Node, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName OnDestroy = "OnDestroy";

		public new static readonly StringName Connect = "Connect";

		public new static readonly StringName Disconnect = "Disconnect";

		public static readonly StringName OnUpdate = "OnUpdate";

		public new static readonly StringName IsConnected = "IsConnected";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName EffectTriggeredSound = "EffectTriggeredSound";

		public static readonly StringName CrowdControlEffectMapping = "CrowdControlEffectMapping";

		public static readonly StringName _ccConn = "_ccConn";

		public static readonly StringName _wasConnected = "_wasConnected";
	}

	public new class SignalName : Node.SignalName
	{
	}

	public static ChaosTricksManager Instance;

	[Export(PropertyHint.None, "")]
	public AudioClip EffectTriggeredSound;

	[Export(PropertyHint.None, "")]
	public CrowdControlEffectMapping CrowdControlEffectMapping;

	public Action OnConnectionChanged;

	private ChaosTricksConnection _ccConn;

	private bool _wasConnected;

	public void OnReady()
	{
		Instance = this;
	}

	public void OnDestroy()
	{
		if (IsConnected())
		{
			Disconnect();
		}
	}

	public void Connect()
	{
		if (IsConnected())
		{
			Disconnect();
		}
		_ccConn = new ChaosTricksConnection("pratfall", CrowdControlEffectMapping);
		AddChild(_ccConn, forceReadableName: false, InternalMode.Disabled);
	}

	public void Disconnect()
	{
		if (_ccConn.IsValid())
		{
			_ccConn.QueueFree();
		}
	}

	public void OnUpdate(double delta)
	{
		if (_wasConnected != IsConnected())
		{
			_wasConnected = IsConnected();
			OnConnectionChanged?.Invoke();
			if (!IsConnected() && _ccConn.IsValid() && _ccConn.IsInsideTree())
			{
				ToastUIController.Instance.Show(Localization.ChaosTricksDisconnectToast, -1.0, playSound: false);
			}
		}
	}

	public bool IsConnected()
	{
		if (_ccConn.IsValid())
		{
			return _ccConn.IsConnected();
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
		return new List<MethodInfo>(7)
		{
			new MethodInfo(MethodName.OnReady, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.Connect, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.Disconnect, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.IsConnected, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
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
		if (method == MethodName.OnDestroy && args.Count == 0)
		{
			OnDestroy();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.Connect && args.Count == 0)
		{
			Connect();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.Disconnect && args.Count == 0)
		{
			Disconnect();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnUpdate && args.Count == 1)
		{
			OnUpdate(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.IsConnected && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<bool>(IsConnected());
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
		if (method == MethodName.OnDestroy)
		{
			return true;
		}
		if (method == MethodName.Connect)
		{
			return true;
		}
		if (method == MethodName.Disconnect)
		{
			return true;
		}
		if (method == MethodName.OnUpdate)
		{
			return true;
		}
		if (method == MethodName.IsConnected)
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
		if (name == PropertyName.EffectTriggeredSound)
		{
			EffectTriggeredSound = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.CrowdControlEffectMapping)
		{
			CrowdControlEffectMapping = VariantUtils.ConvertTo<CrowdControlEffectMapping>(in value);
			return true;
		}
		if (name == PropertyName._ccConn)
		{
			_ccConn = VariantUtils.ConvertTo<ChaosTricksConnection>(in value);
			return true;
		}
		if (name == PropertyName._wasConnected)
		{
			_wasConnected = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.EffectTriggeredSound)
		{
			value = VariantUtils.CreateFrom(in EffectTriggeredSound);
			return true;
		}
		if (name == PropertyName.CrowdControlEffectMapping)
		{
			value = VariantUtils.CreateFrom(in CrowdControlEffectMapping);
			return true;
		}
		if (name == PropertyName._ccConn)
		{
			value = VariantUtils.CreateFrom(in _ccConn);
			return true;
		}
		if (name == PropertyName._wasConnected)
		{
			value = VariantUtils.CreateFrom(in _wasConnected);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.EffectTriggeredSound, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.CrowdControlEffectMapping, PropertyHint.ResourceType, "CrowdControlEffectMapping", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName._ccConn, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName._wasConnected, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.EffectTriggeredSound, Variant.From(in EffectTriggeredSound));
		info.AddProperty(PropertyName.CrowdControlEffectMapping, Variant.From(in CrowdControlEffectMapping));
		info.AddProperty(PropertyName._ccConn, Variant.From(in _ccConn));
		info.AddProperty(PropertyName._wasConnected, Variant.From(in _wasConnected));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.EffectTriggeredSound, out var value))
		{
			EffectTriggeredSound = value.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.CrowdControlEffectMapping, out var value2))
		{
			CrowdControlEffectMapping = value2.As<CrowdControlEffectMapping>();
		}
		if (info.TryGetProperty(PropertyName._ccConn, out var value3))
		{
			_ccConn = value3.As<ChaosTricksConnection>();
		}
		if (info.TryGetProperty(PropertyName._wasConnected, out var value4))
		{
			_wasConnected = value4.As<bool>();
		}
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
