using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/ui/hud/FlareBarUIController.cs")]
public class FlareBarUIController : Node, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnUpdate = "OnUpdate";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName ProgressBar = "ProgressBar";

		public static readonly StringName Flare1 = "Flare1";

		public static readonly StringName Flare2 = "Flare2";

		public static readonly StringName Flare3 = "Flare3";

		public static readonly StringName _initialFlareColor = "_initialFlareColor";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public Control ProgressBar;

	[Export(PropertyHint.None, "")]
	public Control Flare1;

	[Export(PropertyHint.None, "")]
	public Control Flare2;

	[Export(PropertyHint.None, "")]
	public Control Flare3;

	private Color _initialFlareColor;

	public void OnStart()
	{
		_initialFlareColor = Flare1.SelfModulate;
	}

	public void OnUpdate(double delta)
	{
		if (Player.LocalPlayer.IsValid())
		{
			ThrowFlareComponent throwFlareComponent = Player.LocalPlayer.ThrowFlareComponent;
			Flare1.SelfModulate = ((throwFlareComponent.CurrentFlares >= 1) ? _initialFlareColor : Colors.Transparent);
			Flare2.SelfModulate = ((throwFlareComponent.CurrentFlares >= 2) ? _initialFlareColor : Colors.Transparent);
			Flare3.SelfModulate = ((throwFlareComponent.CurrentFlares >= 3) ? _initialFlareColor : Colors.Transparent);
			float num = throwFlareComponent.FlareRecoverySeconds * (float)throwFlareComponent.CurrentFlares + throwFlareComponent.CurrentFlareRecoveryTime;
			ProgressBar.CustomMinimumSize = new Vector2(48f, num / (throwFlareComponent.FlareRecoverySeconds * (float)throwFlareComponent.MaxFlares) * 156f);
		}
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(3)
		{
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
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
		if (method == MethodName.OnUpdate && args.Count == 1)
		{
			OnUpdate(VariantUtils.ConvertTo<double>(in args[0]));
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
		if (method == MethodName.OnUpdate)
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
		if (name == PropertyName.ProgressBar)
		{
			ProgressBar = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.Flare1)
		{
			Flare1 = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.Flare2)
		{
			Flare2 = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.Flare3)
		{
			Flare3 = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName._initialFlareColor)
		{
			_initialFlareColor = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.ProgressBar)
		{
			value = VariantUtils.CreateFrom(in ProgressBar);
			return true;
		}
		if (name == PropertyName.Flare1)
		{
			value = VariantUtils.CreateFrom(in Flare1);
			return true;
		}
		if (name == PropertyName.Flare2)
		{
			value = VariantUtils.CreateFrom(in Flare2);
			return true;
		}
		if (name == PropertyName.Flare3)
		{
			value = VariantUtils.CreateFrom(in Flare3);
			return true;
		}
		if (name == PropertyName._initialFlareColor)
		{
			value = VariantUtils.CreateFrom(in _initialFlareColor);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.ProgressBar, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Flare1, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Flare2, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Flare3, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Color, PropertyName._initialFlareColor, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.ProgressBar, Variant.From(in ProgressBar));
		info.AddProperty(PropertyName.Flare1, Variant.From(in Flare1));
		info.AddProperty(PropertyName.Flare2, Variant.From(in Flare2));
		info.AddProperty(PropertyName.Flare3, Variant.From(in Flare3));
		info.AddProperty(PropertyName._initialFlareColor, Variant.From(in _initialFlareColor));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.ProgressBar, out var value))
		{
			ProgressBar = value.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.Flare1, out var value2))
		{
			Flare1 = value2.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.Flare2, out var value3))
		{
			Flare2 = value3.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.Flare3, out var value4))
		{
			Flare3 = value4.As<Control>();
		}
		if (info.TryGetProperty(PropertyName._initialFlareColor, out var value5))
		{
			_initialFlareColor = value5.As<Color>();
		}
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
