using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[Tool]
[GlobalClass]
[ScriptPath("res://scripts/stats/StatsRuntimeBehavior_TotalDepthProgress.cs")]
public class StatsRuntimeBehavior_TotalDepthProgress : StatsRuntimeBehavior_IntAccumulation
{
	public new class MethodName : StatsRuntimeBehavior_IntAccumulation.MethodName
	{
		public new static readonly StringName OnStart = "OnStart";

		public new static readonly StringName OnReset = "OnReset";

		public new static readonly StringName OnValueAdded = "OnValueAdded";
	}

	public new class PropertyName : StatsRuntimeBehavior_IntAccumulation.PropertyName
	{
		public new static readonly StringName SaveInIntervals = "SaveInIntervals";

		public static readonly StringName AppliesToSavegame = "AppliesToSavegame";
	}

	public new class SignalName : StatsRuntimeBehavior_IntAccumulation.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public bool AppliesToSavegame;

	protected override bool SaveInIntervals => true;

	protected override void OnStart()
	{
		base.OnStart();
		if (StatsRuntimeComponent.Entity.NetworkComponent.HasAuthority())
		{
			_accumulated.Value = SavegameManager.CurrentSavegame.DepthDescendedAmount;
		}
	}

	protected override void OnReset()
	{
		base.OnReset();
		if (StatsRuntimeComponent.Entity.NetworkComponent.HasAuthority())
		{
			_accumulated.Value = SavegameManager.CurrentSavegame.DepthDescendedAmount;
		}
	}

	protected override void OnValueAdded(int value)
	{
		if (AppliesToSavegame && StatsRuntimeComponent.Entity.NetworkComponent.HasAuthority())
		{
			SavegameManager.CurrentSavegame.DepthDescendedAmount += value;
		}
		base.OnValueAdded(value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(3)
		{
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnReset, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnValueAdded, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "value", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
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
		if (method == MethodName.OnValueAdded && args.Count == 1)
		{
			OnValueAdded(VariantUtils.ConvertTo<int>(in args[0]));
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
		if (method == MethodName.OnValueAdded)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.AppliesToSavegame)
		{
			AppliesToSavegame = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.SaveInIntervals)
		{
			value = VariantUtils.CreateFrom<bool>(SaveInIntervals);
			return true;
		}
		if (name == PropertyName.AppliesToSavegame)
		{
			value = VariantUtils.CreateFrom(in AppliesToSavegame);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Bool, PropertyName.AppliesToSavegame, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.SaveInIntervals, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.AppliesToSavegame, Variant.From(in AppliesToSavegame));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.AppliesToSavegame, out var value))
		{
			AppliesToSavegame = value.As<bool>();
		}
	}
}
