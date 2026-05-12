using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[Tool]
[GlobalClass]
[ScriptPath("res://addons/tdd_noise_graph/NoiseNodeResource_Cache.cs")]
public class NoiseNodeResource_Cache : NoiseNodeResource_OneInputOneOutput
{
	public new class MethodName : NoiseNodeResource_OneInputOneOutput.MethodName
	{
	}

	public new class PropertyName : NoiseNodeResource_OneInputOneOutput.PropertyName
	{
		public static readonly StringName _lastX = "_lastX";

		public static readonly StringName _lastY = "_lastY";

		public static readonly StringName _lastZ = "_lastZ";

		public static readonly StringName _cachedValue = "_cachedValue";

		public static readonly StringName _cachedMaterial = "_cachedMaterial";
	}

	public new class SignalName : NoiseNodeResource_OneInputOneOutput.SignalName
	{
	}

	private float _lastX = -10000f;

	private float _lastY = -10000f;

	private float _lastZ = -10000f;

	private float _cachedValue;

	private byte _cachedMaterial;

	public NoiseNodeResource_Cache()
	{
		base.TypeName = "Cache";
	}

	public override (float, float) GetValue2D(NoiseGraphResource noiseGraph, float x, float y, float z)
	{
		var (item, item2) = GetValue3DOfInputIndex(noiseGraph, 0, x, y, z, 0f);
		return (item, item2);
	}

	public override (float, float) GetValue3D(NoiseGraphResource noiseGraph, float x, float y, float z, float yBiomeOffset)
	{
		if (x.ApproximatelyEqual(_lastX) && y.ApproximatelyEqual(_lastY) && z.ApproximatelyEqual(_lastZ))
		{
			return (_cachedValue, (int)_cachedMaterial);
		}
		(float, float) value3DOfInputIndex = GetValue3DOfInputIndex(noiseGraph, 0, x, y, z, yBiomeOffset);
		float item = value3DOfInputIndex.Item1;
		float item2 = value3DOfInputIndex.Item2;
		_lastX = x;
		_lastY = y;
		_lastZ = z;
		_cachedValue = item;
		return (item, item2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName._lastX)
		{
			_lastX = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._lastY)
		{
			_lastY = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._lastZ)
		{
			_lastZ = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._cachedValue)
		{
			_cachedValue = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._cachedMaterial)
		{
			_cachedMaterial = VariantUtils.ConvertTo<byte>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName._lastX)
		{
			value = VariantUtils.CreateFrom(in _lastX);
			return true;
		}
		if (name == PropertyName._lastY)
		{
			value = VariantUtils.CreateFrom(in _lastY);
			return true;
		}
		if (name == PropertyName._lastZ)
		{
			value = VariantUtils.CreateFrom(in _lastZ);
			return true;
		}
		if (name == PropertyName._cachedValue)
		{
			value = VariantUtils.CreateFrom(in _cachedValue);
			return true;
		}
		if (name == PropertyName._cachedMaterial)
		{
			value = VariantUtils.CreateFrom(in _cachedMaterial);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, PropertyName._lastX, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._lastY, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._lastZ, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._cachedValue, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName._cachedMaterial, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName._lastX, Variant.From(in _lastX));
		info.AddProperty(PropertyName._lastY, Variant.From(in _lastY));
		info.AddProperty(PropertyName._lastZ, Variant.From(in _lastZ));
		info.AddProperty(PropertyName._cachedValue, Variant.From(in _cachedValue));
		info.AddProperty(PropertyName._cachedMaterial, Variant.From(in _cachedMaterial));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName._lastX, out var value))
		{
			_lastX = value.As<float>();
		}
		if (info.TryGetProperty(PropertyName._lastY, out var value2))
		{
			_lastY = value2.As<float>();
		}
		if (info.TryGetProperty(PropertyName._lastZ, out var value3))
		{
			_lastZ = value3.As<float>();
		}
		if (info.TryGetProperty(PropertyName._cachedValue, out var value4))
		{
			_cachedValue = value4.As<float>();
		}
		if (info.TryGetProperty(PropertyName._cachedMaterial, out var value5))
		{
			_cachedMaterial = value5.As<byte>();
		}
	}
}
