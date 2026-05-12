using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/ui/hud/HealthBarUIController.cs")]
public class HealthBarUIController : Control, ILifecycleHandler
{
	public new class MethodName : Control.MethodName
	{
		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName SetTextureRectProgress = "SetTextureRectProgress";

		public static readonly StringName StopLerpJob = "StopLerpJob";

		public static readonly StringName AddHealth = "AddHealth";

		public static readonly StringName AddDamage = "AddDamage";

		public static readonly StringName AddDamageBig = "AddDamageBig";

		public new static readonly StringName _Process = "_Process";

		public static readonly StringName GetTotalHealth = "GetTotalHealth";

		public static readonly StringName GetMaxHealth = "GetMaxHealth";

		public static readonly StringName AnimateSize = "AnimateSize";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Control.PropertyName
	{
		public static readonly StringName ReferenceBar = "ReferenceBar";

		public static readonly StringName HitPointsBar = "HitPointsBar";

		public static readonly StringName DamageIndicator = "DamageIndicator";

		public static readonly StringName SizeAnimationContainer = "SizeAnimationContainer";

		public static readonly StringName Label = "Label";

		public static readonly StringName IsHorizontal = "IsHorizontal";

		public static readonly StringName DamageIndicatorDuration = "DamageIndicatorDuration";

		public static readonly StringName DamageIndicatorDelay = "DamageIndicatorDelay";

		public static readonly StringName _lastHitPoints = "_lastHitPoints";

		public static readonly StringName _hitPointsAtStartOfDamage = "_hitPointsAtStartOfDamage";

		public static readonly StringName _isInitialized = "_isInitialized";

		public static readonly StringName _damageIndicatorDelay = "_damageIndicatorDelay";

		public static readonly StringName _initialSize = "_initialSize";
	}

	public new class SignalName : Control.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public Control ReferenceBar;

	[Export(PropertyHint.None, "")]
	public Control HitPointsBar;

	[Export(PropertyHint.None, "")]
	public Control DamageIndicator;

	[Export(PropertyHint.None, "")]
	public Control SizeAnimationContainer;

	[Export(PropertyHint.None, "")]
	public Label Label;

	[Export(PropertyHint.None, "")]
	public bool IsHorizontal;

	[Export(PropertyHint.None, "")]
	public float DamageIndicatorDuration = 0.2f;

	[Export(PropertyHint.None, "")]
	public float DamageIndicatorDelay = 1f;

	private IEntity _targetEntity;

	private ushort _lastHitPoints;

	private ushort _hitPointsAtStartOfDamage;

	private bool _isInitialized;

	private float _damageIndicatorDelay;

	private JobHandle _lerpJob;

	private Vector2 _initialSize;

	public void OnStart()
	{
		_initialSize = SizeAnimationContainer.Size;
	}

	private IEntity GetTargetEntity()
	{
		if (_targetEntity.IsEntityValid())
		{
			return _targetEntity;
		}
		return Player.LocalPlayer;
	}

	public void SetTargetEntity(IEntity entity)
	{
		if (_targetEntity != entity && (_targetEntity != null || entity != Player.LocalPlayer))
		{
			_targetEntity = entity;
			_lastHitPoints = GetTotalHealth();
			_hitPointsAtStartOfDamage = _lastHitPoints;
			_damageIndicatorDelay = 0f;
			StopLerpJob();
		}
	}

	private void SetTextureRectProgress(Control mask, ushort fromHitPoints, ushort toHitPoints)
	{
		float num = Mathf.Clamp((float)(int)fromHitPoints / (float)(int)GetMaxHealth(), 0f, 1f);
		float num2 = Mathf.Clamp((float)(int)toHitPoints / (float)(int)GetMaxHealth(), 0f, 1f);
		if (IsHorizontal)
		{
			mask.Size = new Vector2(ReferenceBar.Size.X * (num2 - num), mask.Size.Y);
			mask.Position = new Vector2(ReferenceBar.Size.X * num, mask.Position.Y);
		}
		else
		{
			mask.Size = new Vector2(mask.Size.X, ReferenceBar.Size.Y * (num2 - num));
			mask.Position = new Vector2(mask.Position.X, ReferenceBar.Size.Y * (1f - num) - mask.Size.Y);
		}
		Control obj = (Control)mask.GetChild(0);
		obj.Size = ReferenceBar.Size;
		obj.Position = -mask.Position;
	}

	private void StopLerpJob()
	{
		Job.Cancel(ref _lerpJob);
	}

	[DebugAction("Player")]
	public void AddHealth()
	{
		GetTargetEntity().HitPointsComponent.Heal(10);
	}

	[DebugAction("Player")]
	public void AddDamage()
	{
		GetTargetEntity().HitPointsComponent.TakeDamage(10);
	}

	[DebugAction("Player")]
	public void AddDamageBig()
	{
		GetTargetEntity().HitPointsComponent.TakeDamage(90);
	}

	public override void _Process(double delta)
	{
		if (!Player.LocalPlayer.IsValid())
		{
			return;
		}
		if (!_isInitialized && GetTargetEntity().IsEntityValid())
		{
			_lastHitPoints = GetTotalHealth();
			_isInitialized = true;
		}
		if (_lastHitPoints != GetTotalHealth())
		{
			if (_damageIndicatorDelay == 0f || _hitPointsAtStartOfDamage < _lastHitPoints)
			{
				_hitPointsAtStartOfDamage = _lastHitPoints;
			}
			StopLerpJob();
			_damageIndicatorDelay = DamageIndicatorDelay;
			_lastHitPoints = GetTotalHealth();
		}
		if (_damageIndicatorDelay > 0f)
		{
			_damageIndicatorDelay -= (float)delta;
			if (_damageIndicatorDelay <= 0f)
			{
				_damageIndicatorDelay = 0f;
				ushort start = _hitPointsAtStartOfDamage;
				StopLerpJob();
				_lerpJob = LerpJob.Create(delegate(LerpJob j, float d)
				{
					_hitPointsAtStartOfDamage = (ushort)Mathf.Lerp((int)start, (int)_lastHitPoints, d);
				}, delegate
				{
					_lerpJob = JobHandle.Invalid;
				}, DamageIndicatorDuration);
			}
		}
		HitPointsComponent hitPointsComponent = GetTargetEntity().HitPointsComponent;
		SetTextureRectProgress(HitPointsBar, 0, hitPointsComponent.GetHitPoints());
		SetTextureRectProgress(DamageIndicator, GetTotalHealth(), _hitPointsAtStartOfDamage);
	}

	private ushort GetTotalHealth()
	{
		HitPointsComponent hitPointsComponent = GetTargetEntity().HitPointsComponent;
		if (GetTargetEntity().PlayerHealthComponent.IsValid())
		{
			return (ushort)(hitPointsComponent.GetHitPoints() + GetTargetEntity().PlayerHealthComponent.FoodValue);
		}
		return hitPointsComponent.GetHitPoints();
	}

	private ushort GetMaxHealth()
	{
		HitPointsComponent hitPointsComponent = GetTargetEntity().HitPointsComponent;
		PlayerHealthComponent playerHealthComponent = GetTargetEntity().PlayerHealthComponent;
		if (GetTargetEntity().PlayerHealthComponent.IsValid())
		{
			return (ushort)(hitPointsComponent.MaxHitPoints + playerHealthComponent.MaxFoodValue);
		}
		return hitPointsComponent.MaxHitPoints;
	}

	public void AnimateSize(float from, float to, float duration)
	{
		SizeAnimationContainer.Size = _initialSize;
		Vector2 size = _initialSize;
		SizeAnimationContainer.Size = new Vector2(from, size.Y);
		LerpJob.Create(delegate(LerpJob j, float p)
		{
			if (this.IsValid())
			{
				float x = Mathf.Lerp(from, to, p);
				SizeAnimationContainer.SetCustomMinimumSize(new Vector2(x, size.Y));
			}
		}, null, duration);
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(11)
		{
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SetTextureRectProgress, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "mask", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false),
				new PropertyInfo(Variant.Type.Int, "fromHitPoints", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "toHitPoints", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.StopLerpJob, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.AddHealth, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.AddDamage, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.AddDamageBig, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Process, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.GetTotalHealth, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetMaxHealth, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.AnimateSize, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "from", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "to", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "duration", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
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
		if (method == MethodName.SetTextureRectProgress && args.Count == 3)
		{
			SetTextureRectProgress(VariantUtils.ConvertTo<Control>(in args[0]), VariantUtils.ConvertTo<ushort>(in args[1]), VariantUtils.ConvertTo<ushort>(in args[2]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.StopLerpJob && args.Count == 0)
		{
			StopLerpJob();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.AddHealth && args.Count == 0)
		{
			AddHealth();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.AddDamage && args.Count == 0)
		{
			AddDamage();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.AddDamageBig && args.Count == 0)
		{
			AddDamageBig();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._Process && args.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GetTotalHealth && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<ushort>(GetTotalHealth());
			return true;
		}
		if (method == MethodName.GetMaxHealth && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<ushort>(GetMaxHealth());
			return true;
		}
		if (method == MethodName.AnimateSize && args.Count == 3)
		{
			AnimateSize(VariantUtils.ConvertTo<float>(in args[0]), VariantUtils.ConvertTo<float>(in args[1]), VariantUtils.ConvertTo<float>(in args[2]));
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
		if (method == MethodName.SetTextureRectProgress)
		{
			return true;
		}
		if (method == MethodName.StopLerpJob)
		{
			return true;
		}
		if (method == MethodName.AddHealth)
		{
			return true;
		}
		if (method == MethodName.AddDamage)
		{
			return true;
		}
		if (method == MethodName.AddDamageBig)
		{
			return true;
		}
		if (method == MethodName._Process)
		{
			return true;
		}
		if (method == MethodName.GetTotalHealth)
		{
			return true;
		}
		if (method == MethodName.GetMaxHealth)
		{
			return true;
		}
		if (method == MethodName.AnimateSize)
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
		if (name == PropertyName.ReferenceBar)
		{
			ReferenceBar = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.HitPointsBar)
		{
			HitPointsBar = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.DamageIndicator)
		{
			DamageIndicator = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.SizeAnimationContainer)
		{
			SizeAnimationContainer = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.Label)
		{
			Label = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == PropertyName.IsHorizontal)
		{
			IsHorizontal = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.DamageIndicatorDuration)
		{
			DamageIndicatorDuration = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.DamageIndicatorDelay)
		{
			DamageIndicatorDelay = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._lastHitPoints)
		{
			_lastHitPoints = VariantUtils.ConvertTo<ushort>(in value);
			return true;
		}
		if (name == PropertyName._hitPointsAtStartOfDamage)
		{
			_hitPointsAtStartOfDamage = VariantUtils.ConvertTo<ushort>(in value);
			return true;
		}
		if (name == PropertyName._isInitialized)
		{
			_isInitialized = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._damageIndicatorDelay)
		{
			_damageIndicatorDelay = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._initialSize)
		{
			_initialSize = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.ReferenceBar)
		{
			value = VariantUtils.CreateFrom(in ReferenceBar);
			return true;
		}
		if (name == PropertyName.HitPointsBar)
		{
			value = VariantUtils.CreateFrom(in HitPointsBar);
			return true;
		}
		if (name == PropertyName.DamageIndicator)
		{
			value = VariantUtils.CreateFrom(in DamageIndicator);
			return true;
		}
		if (name == PropertyName.SizeAnimationContainer)
		{
			value = VariantUtils.CreateFrom(in SizeAnimationContainer);
			return true;
		}
		if (name == PropertyName.Label)
		{
			value = VariantUtils.CreateFrom(in Label);
			return true;
		}
		if (name == PropertyName.IsHorizontal)
		{
			value = VariantUtils.CreateFrom(in IsHorizontal);
			return true;
		}
		if (name == PropertyName.DamageIndicatorDuration)
		{
			value = VariantUtils.CreateFrom(in DamageIndicatorDuration);
			return true;
		}
		if (name == PropertyName.DamageIndicatorDelay)
		{
			value = VariantUtils.CreateFrom(in DamageIndicatorDelay);
			return true;
		}
		if (name == PropertyName._lastHitPoints)
		{
			value = VariantUtils.CreateFrom(in _lastHitPoints);
			return true;
		}
		if (name == PropertyName._hitPointsAtStartOfDamage)
		{
			value = VariantUtils.CreateFrom(in _hitPointsAtStartOfDamage);
			return true;
		}
		if (name == PropertyName._isInitialized)
		{
			value = VariantUtils.CreateFrom(in _isInitialized);
			return true;
		}
		if (name == PropertyName._damageIndicatorDelay)
		{
			value = VariantUtils.CreateFrom(in _damageIndicatorDelay);
			return true;
		}
		if (name == PropertyName._initialSize)
		{
			value = VariantUtils.CreateFrom(in _initialSize);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.ReferenceBar, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.HitPointsBar, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.DamageIndicator, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.SizeAnimationContainer, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Label, PropertyHint.NodeType, "Label", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.IsHorizontal, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.DamageIndicatorDuration, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.DamageIndicatorDelay, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName._lastHitPoints, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName._hitPointsAtStartOfDamage, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName._isInitialized, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._damageIndicatorDelay, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, PropertyName._initialSize, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.ReferenceBar, Variant.From(in ReferenceBar));
		info.AddProperty(PropertyName.HitPointsBar, Variant.From(in HitPointsBar));
		info.AddProperty(PropertyName.DamageIndicator, Variant.From(in DamageIndicator));
		info.AddProperty(PropertyName.SizeAnimationContainer, Variant.From(in SizeAnimationContainer));
		info.AddProperty(PropertyName.Label, Variant.From(in Label));
		info.AddProperty(PropertyName.IsHorizontal, Variant.From(in IsHorizontal));
		info.AddProperty(PropertyName.DamageIndicatorDuration, Variant.From(in DamageIndicatorDuration));
		info.AddProperty(PropertyName.DamageIndicatorDelay, Variant.From(in DamageIndicatorDelay));
		info.AddProperty(PropertyName._lastHitPoints, Variant.From(in _lastHitPoints));
		info.AddProperty(PropertyName._hitPointsAtStartOfDamage, Variant.From(in _hitPointsAtStartOfDamage));
		info.AddProperty(PropertyName._isInitialized, Variant.From(in _isInitialized));
		info.AddProperty(PropertyName._damageIndicatorDelay, Variant.From(in _damageIndicatorDelay));
		info.AddProperty(PropertyName._initialSize, Variant.From(in _initialSize));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.ReferenceBar, out var value))
		{
			ReferenceBar = value.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.HitPointsBar, out var value2))
		{
			HitPointsBar = value2.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.DamageIndicator, out var value3))
		{
			DamageIndicator = value3.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.SizeAnimationContainer, out var value4))
		{
			SizeAnimationContainer = value4.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.Label, out var value5))
		{
			Label = value5.As<Label>();
		}
		if (info.TryGetProperty(PropertyName.IsHorizontal, out var value6))
		{
			IsHorizontal = value6.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.DamageIndicatorDuration, out var value7))
		{
			DamageIndicatorDuration = value7.As<float>();
		}
		if (info.TryGetProperty(PropertyName.DamageIndicatorDelay, out var value8))
		{
			DamageIndicatorDelay = value8.As<float>();
		}
		if (info.TryGetProperty(PropertyName._lastHitPoints, out var value9))
		{
			_lastHitPoints = value9.As<ushort>();
		}
		if (info.TryGetProperty(PropertyName._hitPointsAtStartOfDamage, out var value10))
		{
			_hitPointsAtStartOfDamage = value10.As<ushort>();
		}
		if (info.TryGetProperty(PropertyName._isInitialized, out var value11))
		{
			_isInitialized = value11.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._damageIndicatorDelay, out var value12))
		{
			_damageIndicatorDelay = value12.As<float>();
		}
		if (info.TryGetProperty(PropertyName._initialSize, out var value13))
		{
			_initialSize = value13.As<Vector2>();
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
