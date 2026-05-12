using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/DestroyConditionalComponent.cs")]
public class DestroyConditionalComponent : Node, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public new static readonly StringName _Notification = "_Notification";

		public static readonly StringName DestroyTarget = "DestroyTarget";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName Target = "Target";

		public static readonly StringName DestroyInBuild = "DestroyInBuild";

		public static readonly StringName DestroyInEditor = "DestroyInEditor";

		public static readonly StringName DestroyInDemo = "DestroyInDemo";

		public static readonly StringName DestroyInPlaytest = "DestroyInPlaytest";

		public static readonly StringName DestroyInDebug = "DestroyInDebug";

		public static readonly StringName DestroyInRelease = "DestroyInRelease";

		public static readonly StringName DestroyInSteam = "DestroyInSteam";

		public static readonly StringName DestroyInNonSteam = "DestroyInNonSteam";

		public static readonly StringName DestroyInOfflineMode = "DestroyInOfflineMode";

		public static readonly StringName DestroyInOnline = "DestroyInOnline";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public Node Target;

	[ExportGroup("Build", "")]
	[Export(PropertyHint.None, "")]
	public bool DestroyInBuild;

	[Export(PropertyHint.None, "")]
	public bool DestroyInEditor;

	[Export(PropertyHint.None, "")]
	public bool DestroyInDemo;

	[Export(PropertyHint.None, "")]
	public bool DestroyInPlaytest;

	[Export(PropertyHint.None, "")]
	public bool DestroyInDebug;

	[Export(PropertyHint.None, "")]
	public bool DestroyInRelease;

	[Export(PropertyHint.None, "")]
	public bool DestroyInSteam;

	[Export(PropertyHint.None, "")]
	public bool DestroyInNonSteam;

	[ExportGroup("Network", "")]
	[Export(PropertyHint.None, "")]
	public bool DestroyInOfflineMode;

	[Export(PropertyHint.None, "")]
	public bool DestroyInOnline;

	public void OnReady()
	{
		base._Ready();
		if (DestroyInBuild)
		{
			DestroyTarget();
		}
		if (DestroyInRelease)
		{
			DestroyTarget();
		}
		if (DestroyInSteam)
		{
			DestroyTarget();
		}
		if (DestroyInOfflineMode && !Network.LobbyManager.IsSupportingMultiplayer())
		{
			DestroyTarget();
		}
		if (DestroyInOnline && Network.LobbyManager.IsSupportingMultiplayer())
		{
			DestroyTarget();
		}
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	private void DestroyTarget()
	{
		if (Target.IsValid())
		{
			Target.QueueFree();
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(3)
		{
			new MethodInfo(MethodName.OnReady, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Notification, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "what", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.DestroyTarget, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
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
		if (method == MethodName._Notification && args.Count == 1)
		{
			_Notification(VariantUtils.ConvertTo<int>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.DestroyTarget && args.Count == 0)
		{
			DestroyTarget();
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
		if (method == MethodName._Notification)
		{
			return true;
		}
		if (method == MethodName.DestroyTarget)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.Target)
		{
			Target = VariantUtils.ConvertTo<Node>(in value);
			return true;
		}
		if (name == PropertyName.DestroyInBuild)
		{
			DestroyInBuild = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.DestroyInEditor)
		{
			DestroyInEditor = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.DestroyInDemo)
		{
			DestroyInDemo = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.DestroyInPlaytest)
		{
			DestroyInPlaytest = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.DestroyInDebug)
		{
			DestroyInDebug = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.DestroyInRelease)
		{
			DestroyInRelease = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.DestroyInSteam)
		{
			DestroyInSteam = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.DestroyInNonSteam)
		{
			DestroyInNonSteam = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.DestroyInOfflineMode)
		{
			DestroyInOfflineMode = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.DestroyInOnline)
		{
			DestroyInOnline = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Target)
		{
			value = VariantUtils.CreateFrom(in Target);
			return true;
		}
		if (name == PropertyName.DestroyInBuild)
		{
			value = VariantUtils.CreateFrom(in DestroyInBuild);
			return true;
		}
		if (name == PropertyName.DestroyInEditor)
		{
			value = VariantUtils.CreateFrom(in DestroyInEditor);
			return true;
		}
		if (name == PropertyName.DestroyInDemo)
		{
			value = VariantUtils.CreateFrom(in DestroyInDemo);
			return true;
		}
		if (name == PropertyName.DestroyInPlaytest)
		{
			value = VariantUtils.CreateFrom(in DestroyInPlaytest);
			return true;
		}
		if (name == PropertyName.DestroyInDebug)
		{
			value = VariantUtils.CreateFrom(in DestroyInDebug);
			return true;
		}
		if (name == PropertyName.DestroyInRelease)
		{
			value = VariantUtils.CreateFrom(in DestroyInRelease);
			return true;
		}
		if (name == PropertyName.DestroyInSteam)
		{
			value = VariantUtils.CreateFrom(in DestroyInSteam);
			return true;
		}
		if (name == PropertyName.DestroyInNonSteam)
		{
			value = VariantUtils.CreateFrom(in DestroyInNonSteam);
			return true;
		}
		if (name == PropertyName.DestroyInOfflineMode)
		{
			value = VariantUtils.CreateFrom(in DestroyInOfflineMode);
			return true;
		}
		if (name == PropertyName.DestroyInOnline)
		{
			value = VariantUtils.CreateFrom(in DestroyInOnline);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.Target, PropertyHint.NodeType, "Node", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Nil, "Build", PropertyHint.None, "", PropertyUsageFlags.Group, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.DestroyInBuild, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.DestroyInEditor, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.DestroyInDemo, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.DestroyInPlaytest, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.DestroyInDebug, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.DestroyInRelease, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.DestroyInSteam, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.DestroyInNonSteam, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Nil, "Network", PropertyHint.None, "", PropertyUsageFlags.Group, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.DestroyInOfflineMode, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.DestroyInOnline, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Target, Variant.From(in Target));
		info.AddProperty(PropertyName.DestroyInBuild, Variant.From(in DestroyInBuild));
		info.AddProperty(PropertyName.DestroyInEditor, Variant.From(in DestroyInEditor));
		info.AddProperty(PropertyName.DestroyInDemo, Variant.From(in DestroyInDemo));
		info.AddProperty(PropertyName.DestroyInPlaytest, Variant.From(in DestroyInPlaytest));
		info.AddProperty(PropertyName.DestroyInDebug, Variant.From(in DestroyInDebug));
		info.AddProperty(PropertyName.DestroyInRelease, Variant.From(in DestroyInRelease));
		info.AddProperty(PropertyName.DestroyInSteam, Variant.From(in DestroyInSteam));
		info.AddProperty(PropertyName.DestroyInNonSteam, Variant.From(in DestroyInNonSteam));
		info.AddProperty(PropertyName.DestroyInOfflineMode, Variant.From(in DestroyInOfflineMode));
		info.AddProperty(PropertyName.DestroyInOnline, Variant.From(in DestroyInOnline));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Target, out var value))
		{
			Target = value.As<Node>();
		}
		if (info.TryGetProperty(PropertyName.DestroyInBuild, out var value2))
		{
			DestroyInBuild = value2.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.DestroyInEditor, out var value3))
		{
			DestroyInEditor = value3.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.DestroyInDemo, out var value4))
		{
			DestroyInDemo = value4.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.DestroyInPlaytest, out var value5))
		{
			DestroyInPlaytest = value5.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.DestroyInDebug, out var value6))
		{
			DestroyInDebug = value6.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.DestroyInRelease, out var value7))
		{
			DestroyInRelease = value7.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.DestroyInSteam, out var value8))
		{
			DestroyInSteam = value8.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.DestroyInNonSteam, out var value9))
		{
			DestroyInNonSteam = value9.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.DestroyInOfflineMode, out var value10))
		{
			DestroyInOfflineMode = value10.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.DestroyInOnline, out var value11))
		{
			DestroyInOnline = value11.As<bool>();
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
