using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/crowdcontrol/CrowdControlManager.cs")]
public class CrowdControlManager : Node, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName OnDestroy = "OnDestroy";

		public new static readonly StringName Connect = "Connect";

		public new static readonly StringName Disconnect = "Disconnect";

		public static readonly StringName IsLoggedIn = "IsLoggedIn";

		public new static readonly StringName IsConnected = "IsConnected";

		public static readonly StringName LoginWithPlatform = "LoginWithPlatform";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName EffectTriggeredSound = "EffectTriggeredSound";

		public static readonly StringName CrowdControlEffectMapping = "CrowdControlEffectMapping";

		public static readonly StringName _ccConn = "_ccConn";
	}

	public new class SignalName : Node.SignalName
	{
	}

	public static CrowdControlManager Instance;

	[Export(PropertyHint.None, "")]
	public AudioClip EffectTriggeredSound;

	[Export(PropertyHint.None, "")]
	public CrowdControlEffectMapping CrowdControlEffectMapping;

	public Action OnReadyToLogin;

	public Action OnLoggedIn;

	private CrowdControlConnection _ccConn;

	public void OnReady()
	{
		Instance = this;
		CrowdControlEffectMapping.LogJson();
	}

	public void OnDestroy()
	{
		if (IsConnected())
		{
			_ccConn.StopSession();
		}
	}

	public void Connect()
	{
		_ccConn = new CrowdControlConnection("Pratfall", CrowdControlEffectMapping);
		CrowdControlConnection ccConn = _ccConn;
		ccConn.OnReadyToLogin = (Action)Delegate.Combine(ccConn.OnReadyToLogin, (Action)delegate
		{
			OnReadyToLogin?.Invoke();
		});
		CrowdControlConnection ccConn2 = _ccConn;
		ccConn2.OnLoggedIn = (Action)Delegate.Combine(ccConn2.OnLoggedIn, (Action)delegate
		{
			OnLoggedIn?.Invoke();
		});
		AddChild(_ccConn, forceReadableName: false, InternalMode.Disabled);
	}

	public void Disconnect()
	{
		if (!_ccConn.IsValid())
		{
			return;
		}
		_ccConn.StopSession();
		WaitJob.Create(delegate
		{
			if (_ccConn.IsValid())
			{
				_ccConn.QueueFree();
			}
		}, 1.0);
	}

	public bool IsLoggedIn()
	{
		if (_ccConn.IsValid())
		{
			return _ccConn.IsLoggedIn;
		}
		return false;
	}

	public bool IsConnected()
	{
		return _ccConn.IsValid();
	}

	public void LoginWithPlatform(string platform)
	{
		if (_ccConn.IsValid())
		{
			_ccConn.LoginWith(platform);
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
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.Connect, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.Disconnect, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.IsLoggedIn, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.IsConnected, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.LoginWithPlatform, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "platform", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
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
		if (method == MethodName.IsLoggedIn && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<bool>(IsLoggedIn());
			return true;
		}
		if (method == MethodName.IsConnected && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<bool>(IsConnected());
			return true;
		}
		if (method == MethodName.LoginWithPlatform && args.Count == 1)
		{
			LoginWithPlatform(VariantUtils.ConvertTo<string>(in args[0]));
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
		if (method == MethodName.IsLoggedIn)
		{
			return true;
		}
		if (method == MethodName.IsConnected)
		{
			return true;
		}
		if (method == MethodName.LoginWithPlatform)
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
			_ccConn = VariantUtils.ConvertTo<CrowdControlConnection>(in value);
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
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.EffectTriggeredSound, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.CrowdControlEffectMapping, PropertyHint.ResourceType, "CrowdControlEffectMapping", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName._ccConn, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.EffectTriggeredSound, Variant.From(in EffectTriggeredSound));
		info.AddProperty(PropertyName.CrowdControlEffectMapping, Variant.From(in CrowdControlEffectMapping));
		info.AddProperty(PropertyName._ccConn, Variant.From(in _ccConn));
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
			_ccConn = value3.As<CrowdControlConnection>();
		}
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
