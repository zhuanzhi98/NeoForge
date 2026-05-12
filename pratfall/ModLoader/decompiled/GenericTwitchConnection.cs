using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.Collections;
using Godot.NativeInterop;

[ScriptPath("res://addons/crowdcontrol/GenericTwitchConnection.cs")]
public class GenericTwitchConnection : Node
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName ShouldPing = "ShouldPing";

		public new static readonly StringName _EnterTree = "_EnterTree";

		public static readonly StringName ConnectSocket = "ConnectSocket";

		public new static readonly StringName _Process = "_Process";

		public new static readonly StringName _ExitTree = "_ExitTree";

		public static readonly StringName GetEffectForId = "GetEffectForId";

		public static readonly StringName ClearQueuedEffects = "ClearQueuedEffects";

		public static readonly StringName FinishEffect = "FinishEffect";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName _effectDelay = "_effectDelay";

		public static readonly StringName gameId = "gameId";

		public static readonly StringName _currentEffectDelay = "_currentEffectDelay";

		public static readonly StringName _timeSincePing = "_timeSincePing";

		public static readonly StringName effectMapping = "effectMapping";
	}

	public new class SignalName : Node.SignalName
	{
	}

	public WebSocketClientThreaded webSocket;

	private double _effectDelay = 1.0;

	protected string gameId;

	private double _currentEffectDelay;

	protected List<CCEffectInstance> _effectInstances = new List<CCEffectInstance>();

	private double _timeSincePing;

	private CrowdControlEffectMapping effectMapping;

	public GenericTwitchConnection()
	{
	}

	public GenericTwitchConnection(string id, CrowdControlEffectMapping mapping)
	{
		gameId = id;
		effectMapping = mapping;
	}

	protected virtual bool ShouldPing()
	{
		return true;
	}

	public override void _EnterTree()
	{
		base._EnterTree();
		if (webSocket == null)
		{
			webSocket = new WebSocketClientThreaded();
			WebSocketClientThreaded webSocketClientThreaded = webSocket;
			webSocketClientThreaded.OnReceived = (Action<WebSocketClientThreaded, string>)Delegate.Combine(webSocketClientThreaded.OnReceived, new Action<WebSocketClientThreaded, string>(OnReceived));
			ConnectSocket();
		}
	}

	protected virtual void ConnectSocket()
	{
	}

	public override void _Process(double delta)
	{
		base._Process(delta);
		webSocket.Update();
		if (ShouldPing())
		{
			_timeSincePing += delta;
			if (_timeSincePing > 10.0)
			{
				_timeSincePing = 0.0;
				webSocket.Send("{ \"action\": \"ping\" }");
			}
		}
		if (_currentEffectDelay > 0.0)
		{
			_currentEffectDelay -= delta;
			return;
		}
		for (int i = 0; i < _effectInstances.Count; i++)
		{
			if (HandleEffectShouldRemove(_effectInstances[i], delta, out var success))
			{
				_effectInstances.RemoveAt(i--);
				if (success)
				{
					_currentEffectDelay = _effectDelay;
					break;
				}
			}
		}
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		ClearQueuedEffects();
		webSocket.Stop();
	}

	protected virtual void OnReceived(WebSocketClientThreaded socket, string msg)
	{
	}

	private bool HandleEffectShouldRemove(CCEffectInstance effect, double delta, out bool success)
	{
		success = false;
		if (effect.Time > 0.0)
		{
			effect.Time -= delta;
			if (effect.Time > 0.0)
			{
				return false;
			}
		}
		switch (effect.Effect.Trigger(effect.Username))
		{
		case CCEffectResult.SUCCESS:
			FinishEffect(effect.Effect, effect.Payload, "success");
			success = true;
			return true;
		case CCEffectResult.FAILURE:
			FinishEffect(effect.Effect, effect.Payload, "failTemporary");
			return true;
		case CCEffectResult.RETRY:
			effect.RetryCount++;
			if (effect.RetryCount >= effect.Effect.RetryCount)
			{
				FinishEffect(effect.Effect, effect.Payload, "failTemporary");
				return true;
			}
			effect.Time = effect.Effect.RetryDelay;
			return false;
		default:
			return true;
		}
	}

	protected CCEffect GetEffectForId(string id)
	{
		CCGenericEffect[] effects = effectMapping.Effects;
		foreach (CCGenericEffect cCGenericEffect in effects)
		{
			if (cCGenericEffect.Id == id || cCGenericEffect.TricksId == id)
			{
				return cCGenericEffect;
			}
		}
		return null;
	}

	protected void ClearQueuedEffects()
	{
		foreach (CCEffectInstance effectInstance in _effectInstances)
		{
			FinishEffect(effectInstance.Effect, effectInstance.Payload, "failTemporary");
		}
		_effectInstances.Clear();
	}

	protected virtual void FinishEffect(CCEffect effect, Dictionary payload, string status)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(8)
		{
			new MethodInfo(MethodName.ShouldPing, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._EnterTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ConnectSocket, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Process, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName._ExitTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetEffectForId, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "id", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.ClearQueuedEffects, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.FinishEffect, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "effect", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false),
				new PropertyInfo(Variant.Type.Dictionary, "payload", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "status", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.ShouldPing && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<bool>(ShouldPing());
			return true;
		}
		if (method == MethodName._EnterTree && args.Count == 0)
		{
			_EnterTree();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ConnectSocket && args.Count == 0)
		{
			ConnectSocket();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._Process && args.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._ExitTree && args.Count == 0)
		{
			_ExitTree();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GetEffectForId && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<CCEffect>(GetEffectForId(VariantUtils.ConvertTo<string>(in args[0])));
			return true;
		}
		if (method == MethodName.ClearQueuedEffects && args.Count == 0)
		{
			ClearQueuedEffects();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.FinishEffect && args.Count == 3)
		{
			FinishEffect(VariantUtils.ConvertTo<CCEffect>(in args[0]), VariantUtils.ConvertTo<Dictionary>(in args[1]), VariantUtils.ConvertTo<string>(in args[2]));
			ret = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName.ShouldPing)
		{
			return true;
		}
		if (method == MethodName._EnterTree)
		{
			return true;
		}
		if (method == MethodName.ConnectSocket)
		{
			return true;
		}
		if (method == MethodName._Process)
		{
			return true;
		}
		if (method == MethodName._ExitTree)
		{
			return true;
		}
		if (method == MethodName.GetEffectForId)
		{
			return true;
		}
		if (method == MethodName.ClearQueuedEffects)
		{
			return true;
		}
		if (method == MethodName.FinishEffect)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName._effectDelay)
		{
			_effectDelay = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == PropertyName.gameId)
		{
			gameId = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == PropertyName._currentEffectDelay)
		{
			_currentEffectDelay = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == PropertyName._timeSincePing)
		{
			_timeSincePing = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == PropertyName.effectMapping)
		{
			effectMapping = VariantUtils.ConvertTo<CrowdControlEffectMapping>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName._effectDelay)
		{
			value = VariantUtils.CreateFrom(in _effectDelay);
			return true;
		}
		if (name == PropertyName.gameId)
		{
			value = VariantUtils.CreateFrom(in gameId);
			return true;
		}
		if (name == PropertyName._currentEffectDelay)
		{
			value = VariantUtils.CreateFrom(in _currentEffectDelay);
			return true;
		}
		if (name == PropertyName._timeSincePing)
		{
			value = VariantUtils.CreateFrom(in _timeSincePing);
			return true;
		}
		if (name == PropertyName.effectMapping)
		{
			value = VariantUtils.CreateFrom(in effectMapping);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, PropertyName._effectDelay, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, PropertyName.gameId, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._currentEffectDelay, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._timeSincePing, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName.effectMapping, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName._effectDelay, Variant.From(in _effectDelay));
		info.AddProperty(PropertyName.gameId, Variant.From(in gameId));
		info.AddProperty(PropertyName._currentEffectDelay, Variant.From(in _currentEffectDelay));
		info.AddProperty(PropertyName._timeSincePing, Variant.From(in _timeSincePing));
		info.AddProperty(PropertyName.effectMapping, Variant.From(in effectMapping));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName._effectDelay, out var value))
		{
			_effectDelay = value.As<double>();
		}
		if (info.TryGetProperty(PropertyName.gameId, out var value2))
		{
			gameId = value2.As<string>();
		}
		if (info.TryGetProperty(PropertyName._currentEffectDelay, out var value3))
		{
			_currentEffectDelay = value3.As<double>();
		}
		if (info.TryGetProperty(PropertyName._timeSincePing, out var value4))
		{
			_timeSincePing = value4.As<double>();
		}
		if (info.TryGetProperty(PropertyName.effectMapping, out var value5))
		{
			effectMapping = value5.As<CrowdControlEffectMapping>();
		}
	}
}
