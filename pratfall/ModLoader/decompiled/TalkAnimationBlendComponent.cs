using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/TalkAnimationBlendComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class TalkAnimationBlendComponent : Node, IComponent
{
	public new class MethodName : Node.MethodName
	{
		public new static readonly StringName _Process = "_Process";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName TargetTree = "TargetTree";

		public static readonly StringName SpectatorTargetTree = "SpectatorTargetTree";

		public static readonly StringName RandomIntensity = "RandomIntensity";

		public static readonly StringName LerpSpeed = "LerpSpeed";

		public static readonly StringName MinVolume = "MinVolume";

		public static readonly StringName RandomizeInterval = "RandomizeInterval";

		public static readonly StringName DelayRange = "DelayRange";

		public static readonly StringName ShowMouthOpenABit = "ShowMouthOpenABit";

		public static readonly StringName _currentTarget = "_currentTarget";

		public static readonly StringName _currentBlend = "_currentBlend";

		public static readonly StringName _time = "_time";
	}

	public new class SignalName : Node.SignalName
	{
	}

	private static readonly StringName BlendAmountParam = new StringName("parameters/talk/blend_position");

	[Export(PropertyHint.None, "")]
	public AnimationTree TargetTree;

	[Export(PropertyHint.None, "")]
	public AnimationTree SpectatorTargetTree;

	[Export(PropertyHint.None, "")]
	public float RandomIntensity = 0.7f;

	[Export(PropertyHint.None, "")]
	public float LerpSpeed = 30f;

	[Export(PropertyHint.None, "")]
	public float MinVolume = 0.1f;

	[Export(PropertyHint.None, "")]
	public float RandomizeInterval = 0.05f;

	[Export(PropertyHint.None, "")]
	public Vector2 DelayRange = new Vector2(0f, 0.05f);

	public bool ShowMouthOpenABit;

	private float _currentTarget;

	private float _currentBlend;

	private float _time;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public override void _Process(double delta)
	{
		base._Process(delta);
		_time += (float)delta;
		if (_time > RandomizeInterval)
		{
			_time -= RandomizeInterval;
			_currentTarget = (float)GD.RandRange(-1.0, 1.0) * RandomIntensity;
			_time -= (float)GD.RandRange(DelayRange.X, DelayRange.Y);
		}
		float num = Entity.NetworkVoicePlayerComponent.NormalizedVoiceLevel;
		if (num > MinVolume)
		{
			num += _currentTarget;
		}
		num = Mathf.Clamp(num, 0f, 1f);
		_currentBlend = Mathf.Lerp(_currentBlend, num, (float)delta * LerpSpeed);
		if (ShowMouthOpenABit)
		{
			num = Mathf.Max(0.3f, num);
		}
		TargetTree.Set(BlendAmountParam, Mathf.Remap(num, 0f, 1f, -1f, 1f));
		SpectatorTargetTree.Set(BlendAmountParam, Mathf.Remap(num, 0f, 1f, -1f, 1f));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(1)
		{
			new MethodInfo(MethodName._Process, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName._Process && args.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName._Process)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.TargetTree)
		{
			TargetTree = VariantUtils.ConvertTo<AnimationTree>(in value);
			return true;
		}
		if (name == PropertyName.SpectatorTargetTree)
		{
			SpectatorTargetTree = VariantUtils.ConvertTo<AnimationTree>(in value);
			return true;
		}
		if (name == PropertyName.RandomIntensity)
		{
			RandomIntensity = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.LerpSpeed)
		{
			LerpSpeed = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.MinVolume)
		{
			MinVolume = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.RandomizeInterval)
		{
			RandomizeInterval = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.DelayRange)
		{
			DelayRange = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == PropertyName.ShowMouthOpenABit)
		{
			ShowMouthOpenABit = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._currentTarget)
		{
			_currentTarget = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._currentBlend)
		{
			_currentBlend = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._time)
		{
			_time = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.TargetTree)
		{
			value = VariantUtils.CreateFrom(in TargetTree);
			return true;
		}
		if (name == PropertyName.SpectatorTargetTree)
		{
			value = VariantUtils.CreateFrom(in SpectatorTargetTree);
			return true;
		}
		if (name == PropertyName.RandomIntensity)
		{
			value = VariantUtils.CreateFrom(in RandomIntensity);
			return true;
		}
		if (name == PropertyName.LerpSpeed)
		{
			value = VariantUtils.CreateFrom(in LerpSpeed);
			return true;
		}
		if (name == PropertyName.MinVolume)
		{
			value = VariantUtils.CreateFrom(in MinVolume);
			return true;
		}
		if (name == PropertyName.RandomizeInterval)
		{
			value = VariantUtils.CreateFrom(in RandomizeInterval);
			return true;
		}
		if (name == PropertyName.DelayRange)
		{
			value = VariantUtils.CreateFrom(in DelayRange);
			return true;
		}
		if (name == PropertyName.ShowMouthOpenABit)
		{
			value = VariantUtils.CreateFrom(in ShowMouthOpenABit);
			return true;
		}
		if (name == PropertyName._currentTarget)
		{
			value = VariantUtils.CreateFrom(in _currentTarget);
			return true;
		}
		if (name == PropertyName._currentBlend)
		{
			value = VariantUtils.CreateFrom(in _currentBlend);
			return true;
		}
		if (name == PropertyName._time)
		{
			value = VariantUtils.CreateFrom(in _time);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.TargetTree, PropertyHint.NodeType, "AnimationTree", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.SpectatorTargetTree, PropertyHint.NodeType, "AnimationTree", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.RandomIntensity, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.LerpSpeed, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.MinVolume, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.RandomizeInterval, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector2, PropertyName.DelayRange, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.ShowMouthOpenABit, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._currentTarget, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._currentBlend, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._time, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.TargetTree, Variant.From(in TargetTree));
		info.AddProperty(PropertyName.SpectatorTargetTree, Variant.From(in SpectatorTargetTree));
		info.AddProperty(PropertyName.RandomIntensity, Variant.From(in RandomIntensity));
		info.AddProperty(PropertyName.LerpSpeed, Variant.From(in LerpSpeed));
		info.AddProperty(PropertyName.MinVolume, Variant.From(in MinVolume));
		info.AddProperty(PropertyName.RandomizeInterval, Variant.From(in RandomizeInterval));
		info.AddProperty(PropertyName.DelayRange, Variant.From(in DelayRange));
		info.AddProperty(PropertyName.ShowMouthOpenABit, Variant.From(in ShowMouthOpenABit));
		info.AddProperty(PropertyName._currentTarget, Variant.From(in _currentTarget));
		info.AddProperty(PropertyName._currentBlend, Variant.From(in _currentBlend));
		info.AddProperty(PropertyName._time, Variant.From(in _time));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.TargetTree, out var value))
		{
			TargetTree = value.As<AnimationTree>();
		}
		if (info.TryGetProperty(PropertyName.SpectatorTargetTree, out var value2))
		{
			SpectatorTargetTree = value2.As<AnimationTree>();
		}
		if (info.TryGetProperty(PropertyName.RandomIntensity, out var value3))
		{
			RandomIntensity = value3.As<float>();
		}
		if (info.TryGetProperty(PropertyName.LerpSpeed, out var value4))
		{
			LerpSpeed = value4.As<float>();
		}
		if (info.TryGetProperty(PropertyName.MinVolume, out var value5))
		{
			MinVolume = value5.As<float>();
		}
		if (info.TryGetProperty(PropertyName.RandomizeInterval, out var value6))
		{
			RandomizeInterval = value6.As<float>();
		}
		if (info.TryGetProperty(PropertyName.DelayRange, out var value7))
		{
			DelayRange = value7.As<Vector2>();
		}
		if (info.TryGetProperty(PropertyName.ShowMouthOpenABit, out var value8))
		{
			ShowMouthOpenABit = value8.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._currentTarget, out var value9))
		{
			_currentTarget = value9.As<float>();
		}
		if (info.TryGetProperty(PropertyName._currentBlend, out var value10))
		{
			_currentBlend = value10.As<float>();
		}
		if (info.TryGetProperty(PropertyName._time, out var value11))
		{
			_time = value11.As<float>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.TalkAnimationBlendComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}
}
