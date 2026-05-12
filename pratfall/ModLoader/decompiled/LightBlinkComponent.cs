using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/LightBlinkComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class LightBlinkComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName OnUpdate = "OnUpdate";

		public static readonly StringName StartBlinking = "StartBlinking";

		public static readonly StringName StopBlinking = "StopBlinking";

		public static readonly StringName EnableBlinking = "EnableBlinking";

		public static readonly StringName DisableBlinking = "DisableBlinking";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName Light = "Light";

		public static readonly StringName BlinkInterval = "BlinkInterval";

		public static readonly StringName BlinkCurve = "BlinkCurve";

		public static readonly StringName Enabled = "Enabled";

		public static readonly StringName IntervalDecreasePerSecond = "IntervalDecreasePerSecond";

		public static readonly StringName MaxBeepSpeed = "MaxBeepSpeed";

		public static readonly StringName BeepSound = "BeepSound";

		public static readonly StringName _currentTime = "_currentTime";

		public static readonly StringName _startingEnergy = "_startingEnergy";

		public static readonly StringName _beepCounter = "_beepCounter";

		public static readonly StringName _currentSpeed = "_currentSpeed";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public OmniLight3D Light;

	[Export(PropertyHint.None, "")]
	public float BlinkInterval = 0.5f;

	[Export(PropertyHint.None, "")]
	public Curve BlinkCurve;

	[Export(PropertyHint.None, "")]
	public bool Enabled = true;

	[Export(PropertyHint.None, "")]
	public float IntervalDecreasePerSecond;

	[Export(PropertyHint.None, "")]
	public float MaxBeepSpeed = 10f;

	[Export(PropertyHint.None, "")]
	public AudioClip BeepSound;

	private float _currentTime;

	private float _startingEnergy;

	private int _beepCounter;

	private float _currentSpeed = 1f;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		_startingEnergy = Light.LightEnergy;
		if (Entity.ExplosionComponent.IsValid())
		{
			ExplosionComponent explosionComponent = Entity.ExplosionComponent;
			explosionComponent.OnStartDetonation = (Action<ExplosionComponent>)Delegate.Combine(explosionComponent.OnStartDetonation, new Action<ExplosionComponent>(EnableBlinking));
			ExplosionComponent explosionComponent2 = Entity.ExplosionComponent;
			explosionComponent2.OnStopDetonation = (Action<ExplosionComponent>)Delegate.Combine(explosionComponent2.OnStopDetonation, new Action<ExplosionComponent>(DisableBlinking));
			ExplosionComponent explosionComponent3 = Entity.ExplosionComponent;
			explosionComponent3.OnExplosion = (Action<ExplosionComponent>)Delegate.Combine(explosionComponent3.OnExplosion, new Action<ExplosionComponent>(DisableBlinking));
		}
	}

	public void OnDestroy()
	{
		if (Entity.ExplosionComponent.IsValid())
		{
			ExplosionComponent explosionComponent = Entity.ExplosionComponent;
			explosionComponent.OnStartDetonation = (Action<ExplosionComponent>)Delegate.Remove(explosionComponent.OnStartDetonation, new Action<ExplosionComponent>(EnableBlinking));
			ExplosionComponent explosionComponent2 = Entity.ExplosionComponent;
			explosionComponent2.OnStopDetonation = (Action<ExplosionComponent>)Delegate.Remove(explosionComponent2.OnStopDetonation, new Action<ExplosionComponent>(DisableBlinking));
			ExplosionComponent explosionComponent3 = Entity.ExplosionComponent;
			explosionComponent3.OnExplosion = (Action<ExplosionComponent>)Delegate.Remove(explosionComponent3.OnExplosion, new Action<ExplosionComponent>(DisableBlinking));
		}
	}

	public void OnUpdate(double delta)
	{
		Light.Visible = Enabled;
		if (Enabled)
		{
			_currentSpeed += (float)delta * IntervalDecreasePerSecond;
			_currentSpeed = Mathf.Clamp(_currentSpeed, 0f, MaxBeepSpeed);
			_currentTime += (float)delta * _currentSpeed;
			if (_currentTime > BlinkInterval)
			{
				_currentTime -= BlinkInterval;
				_beepCounter++;
				Node3D entity = GetEntity<Node3D>();
				BeepSound.Play(entity.GlobalPosition);
			}
			Light.LightEnergy = Mathf.Lerp(0f, _startingEnergy, BlinkCurve.Sample(_currentTime % BlinkInterval / BlinkInterval));
		}
	}

	public void StartBlinking()
	{
		Enabled = true;
	}

	public void StopBlinking()
	{
		Enabled = false;
	}

	private void EnableBlinking(ExplosionComponent obj)
	{
		Enabled = true;
	}

	private void DisableBlinking(ExplosionComponent obj)
	{
		Enabled = false;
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
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.StartBlinking, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.StopBlinking, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.EnableBlinking, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "obj", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(MethodName.DisableBlinking, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "obj", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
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
		if (method == MethodName.StartBlinking && args.Count == 0)
		{
			StartBlinking();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.StopBlinking && args.Count == 0)
		{
			StopBlinking();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.EnableBlinking && args.Count == 1)
		{
			EnableBlinking(VariantUtils.ConvertTo<ExplosionComponent>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.DisableBlinking && args.Count == 1)
		{
			DisableBlinking(VariantUtils.ConvertTo<ExplosionComponent>(in args[0]));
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
		if (method == MethodName.StartBlinking)
		{
			return true;
		}
		if (method == MethodName.StopBlinking)
		{
			return true;
		}
		if (method == MethodName.EnableBlinking)
		{
			return true;
		}
		if (method == MethodName.DisableBlinking)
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
		if (name == PropertyName.Light)
		{
			Light = VariantUtils.ConvertTo<OmniLight3D>(in value);
			return true;
		}
		if (name == PropertyName.BlinkInterval)
		{
			BlinkInterval = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.BlinkCurve)
		{
			BlinkCurve = VariantUtils.ConvertTo<Curve>(in value);
			return true;
		}
		if (name == PropertyName.Enabled)
		{
			Enabled = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.IntervalDecreasePerSecond)
		{
			IntervalDecreasePerSecond = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.MaxBeepSpeed)
		{
			MaxBeepSpeed = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.BeepSound)
		{
			BeepSound = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName._currentTime)
		{
			_currentTime = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._startingEnergy)
		{
			_startingEnergy = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._beepCounter)
		{
			_beepCounter = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName._currentSpeed)
		{
			_currentSpeed = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Light)
		{
			value = VariantUtils.CreateFrom(in Light);
			return true;
		}
		if (name == PropertyName.BlinkInterval)
		{
			value = VariantUtils.CreateFrom(in BlinkInterval);
			return true;
		}
		if (name == PropertyName.BlinkCurve)
		{
			value = VariantUtils.CreateFrom(in BlinkCurve);
			return true;
		}
		if (name == PropertyName.Enabled)
		{
			value = VariantUtils.CreateFrom(in Enabled);
			return true;
		}
		if (name == PropertyName.IntervalDecreasePerSecond)
		{
			value = VariantUtils.CreateFrom(in IntervalDecreasePerSecond);
			return true;
		}
		if (name == PropertyName.MaxBeepSpeed)
		{
			value = VariantUtils.CreateFrom(in MaxBeepSpeed);
			return true;
		}
		if (name == PropertyName.BeepSound)
		{
			value = VariantUtils.CreateFrom(in BeepSound);
			return true;
		}
		if (name == PropertyName._currentTime)
		{
			value = VariantUtils.CreateFrom(in _currentTime);
			return true;
		}
		if (name == PropertyName._startingEnergy)
		{
			value = VariantUtils.CreateFrom(in _startingEnergy);
			return true;
		}
		if (name == PropertyName._beepCounter)
		{
			value = VariantUtils.CreateFrom(in _beepCounter);
			return true;
		}
		if (name == PropertyName._currentSpeed)
		{
			value = VariantUtils.CreateFrom(in _currentSpeed);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.Light, PropertyHint.NodeType, "OmniLight3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.BlinkInterval, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.BlinkCurve, PropertyHint.ResourceType, "Curve", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.Enabled, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.IntervalDecreasePerSecond, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.MaxBeepSpeed, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.BeepSound, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName._currentTime, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._startingEnergy, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName._beepCounter, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._currentSpeed, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Light, Variant.From(in Light));
		info.AddProperty(PropertyName.BlinkInterval, Variant.From(in BlinkInterval));
		info.AddProperty(PropertyName.BlinkCurve, Variant.From(in BlinkCurve));
		info.AddProperty(PropertyName.Enabled, Variant.From(in Enabled));
		info.AddProperty(PropertyName.IntervalDecreasePerSecond, Variant.From(in IntervalDecreasePerSecond));
		info.AddProperty(PropertyName.MaxBeepSpeed, Variant.From(in MaxBeepSpeed));
		info.AddProperty(PropertyName.BeepSound, Variant.From(in BeepSound));
		info.AddProperty(PropertyName._currentTime, Variant.From(in _currentTime));
		info.AddProperty(PropertyName._startingEnergy, Variant.From(in _startingEnergy));
		info.AddProperty(PropertyName._beepCounter, Variant.From(in _beepCounter));
		info.AddProperty(PropertyName._currentSpeed, Variant.From(in _currentSpeed));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Light, out var value))
		{
			Light = value.As<OmniLight3D>();
		}
		if (info.TryGetProperty(PropertyName.BlinkInterval, out var value2))
		{
			BlinkInterval = value2.As<float>();
		}
		if (info.TryGetProperty(PropertyName.BlinkCurve, out var value3))
		{
			BlinkCurve = value3.As<Curve>();
		}
		if (info.TryGetProperty(PropertyName.Enabled, out var value4))
		{
			Enabled = value4.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.IntervalDecreasePerSecond, out var value5))
		{
			IntervalDecreasePerSecond = value5.As<float>();
		}
		if (info.TryGetProperty(PropertyName.MaxBeepSpeed, out var value6))
		{
			MaxBeepSpeed = value6.As<float>();
		}
		if (info.TryGetProperty(PropertyName.BeepSound, out var value7))
		{
			BeepSound = value7.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName._currentTime, out var value8))
		{
			_currentTime = value8.As<float>();
		}
		if (info.TryGetProperty(PropertyName._startingEnergy, out var value9))
		{
			_startingEnergy = value9.As<float>();
		}
		if (info.TryGetProperty(PropertyName._beepCounter, out var value10))
		{
			_beepCounter = value10.As<int>();
		}
		if (info.TryGetProperty(PropertyName._currentSpeed, out var value11))
		{
			_currentSpeed = value11.As<float>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.LightBlinkComponent;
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
