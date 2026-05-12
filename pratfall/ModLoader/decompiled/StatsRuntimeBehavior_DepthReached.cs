using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[Tool]
[GlobalClass]
[ScriptPath("res://scripts/stats/StatsRuntimeBehavior_DepthReached.cs")]
public class StatsRuntimeBehavior_DepthReached : StatsRuntimeBehavior_FloatMax
{
	public new class MethodName : StatsRuntimeBehavior_FloatMax.MethodName
	{
		public new static readonly StringName OnStart = "OnStart";

		public new static readonly StringName OnReset = "OnReset";

		public new static readonly StringName ToString = "ToString";

		public new static readonly StringName GetEventTag = "GetEventTag";

		public new static readonly StringName GetMaxValue = "GetMaxValue";

		public new static readonly StringName OnValueChanged = "OnValueChanged";
	}

	public new class PropertyName : StatsRuntimeBehavior_FloatMax.PropertyName
	{
	}

	public new class SignalName : StatsRuntimeBehavior_FloatMax.SignalName
	{
	}

	private NetworkVarFloat _depthReached = new NetworkVarFloat();

	protected override void OnStart()
	{
		base.OnStart();
		StatsRuntimeComponent.Entity.NetworkComponent.RegisterVar(_depthReached);
	}

	protected override void OnReset()
	{
		if (StatsRuntimeComponent.Entity.NetworkComponent.HasAuthority())
		{
			_depthReached.Value = 0f;
		}
	}

	public override string ToString()
	{
		return $"({GetClass()}) {StatsConfig.Name} unlocked: {base.IsUnlocked} value: {_depthReached.Value}";
	}

	protected override GameplayTag GetEventTag()
	{
		return GameplayTags.Stats_Gameplay_Depth_Reached;
	}

	protected override float GetMaxValue()
	{
		return _depthReached.Value;
	}

	protected override void OnValueChanged(float value)
	{
		_depthReached.Value = value;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(6)
		{
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnReset, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ToString, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetEventTag, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetMaxValue, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnValueChanged, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "value", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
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
		if (method == MethodName.OnReset && args.Count == 0)
		{
			OnReset();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ToString && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<string>(ToString());
			return true;
		}
		if (method == MethodName.GetEventTag && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<GameplayTag>(GetEventTag());
			return true;
		}
		if (method == MethodName.GetMaxValue && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<float>(GetMaxValue());
			return true;
		}
		if (method == MethodName.OnValueChanged && args.Count == 1)
		{
			OnValueChanged(VariantUtils.ConvertTo<float>(in args[0]));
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
		if (method == MethodName.OnReset)
		{
			return true;
		}
		if (method == MethodName.ToString)
		{
			return true;
		}
		if (method == MethodName.GetEventTag)
		{
			return true;
		}
		if (method == MethodName.GetMaxValue)
		{
			return true;
		}
		if (method == MethodName.OnValueChanged)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
	}
}
