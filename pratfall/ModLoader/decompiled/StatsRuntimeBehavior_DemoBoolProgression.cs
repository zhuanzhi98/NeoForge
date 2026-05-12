using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[Tool]
[GlobalClass]
[ScriptPath("res://scripts/stats/StatsRuntimeBehavior_DemoBoolProgression.cs")]
public class StatsRuntimeBehavior_DemoBoolProgression : StatsRuntimeBehavior_Bool
{
	public new class MethodName : StatsRuntimeBehavior_Bool.MethodName
	{
		public new static readonly StringName OnStart = "OnStart";

		public new static readonly StringName OnUnlocked = "OnUnlocked";

		public static readonly StringName SaveDemoWinState = "SaveDemoWinState";

		public static readonly StringName HasDemoWinState = "HasDemoWinState";
	}

	public new class PropertyName : StatsRuntimeBehavior_Bool.PropertyName
	{
		public static readonly StringName Filename = "Filename";
	}

	public new class SignalName : StatsRuntimeBehavior_Bool.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public string Filename = "demo_won_no_eating.sav";

	protected override void OnStart()
	{
		base.OnStart();
		if (StatsRuntimeComponent.Entity.NetworkComponent.HasAuthority() && HasDemoWinState())
		{
			SetUnlocked(unlocked: true);
		}
	}

	protected override void OnUnlocked()
	{
		base.OnUnlocked();
		if (StatsRuntimeComponent.Entity.NetworkComponent.HasAuthority())
		{
			SaveDemoWinState();
		}
	}

	private void SaveDemoWinState()
	{
		using Godot.FileAccess fileAccess = Godot.FileAccess.Open("user://save_data/" + Filename, Godot.FileAccess.ModeFlags.Write);
		fileAccess?.StoreString("");
	}

	private bool HasDemoWinState()
	{
		try
		{
			return File.Exists(Path.Combine(System.Environment.GetFolderPath(System.Environment.SpecialFolder.ApplicationData), "Pratfall Demo\\save_data\\" + Filename));
		}
		catch (Exception)
		{
		}
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(4)
		{
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnUnlocked, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SaveDemoWinState, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.HasDemoWinState, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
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
		if (method == MethodName.OnUnlocked && args.Count == 0)
		{
			OnUnlocked();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SaveDemoWinState && args.Count == 0)
		{
			SaveDemoWinState();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.HasDemoWinState && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<bool>(HasDemoWinState());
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
		if (method == MethodName.OnUnlocked)
		{
			return true;
		}
		if (method == MethodName.SaveDemoWinState)
		{
			return true;
		}
		if (method == MethodName.HasDemoWinState)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.Filename)
		{
			Filename = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Filename)
		{
			value = VariantUtils.CreateFrom(in Filename);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.String, PropertyName.Filename, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Filename, Variant.From(in Filename));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Filename, out var value))
		{
			Filename = value.As<string>();
		}
	}
}
