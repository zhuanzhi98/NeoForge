using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/audio/WaterAudioManager.cs")]
public class WaterAudioManager : Node, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName RegisterWaterArea = "RegisterWaterArea";

		public static readonly StringName UnregisterWaterArea = "UnregisterWaterArea";

		public static readonly StringName UpdateWaterAudioEffect = "UpdateWaterAudioEffect";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName GameBusIndex = "GameBusIndex";

		public static readonly StringName WaterEffectBusIndex = "WaterEffectBusIndex";
	}

	public new class SignalName : Node.SignalName
	{
	}

	public static WaterAudioManager Instance;

	[Export(PropertyHint.None, "")]
	public int GameBusIndex = 1;

	[Export(PropertyHint.None, "")]
	public int WaterEffectBusIndex = 1;

	private List<Node3D> _waterBubbles = new List<Node3D>();

	public void OnReady()
	{
		Instance = this;
	}

	public void OnStart()
	{
		UpdateWaterAudioEffect();
	}

	public void OnDestroy()
	{
		UpdateWaterAudioEffect();
	}

	public void RegisterWaterArea(Node3D waterArea)
	{
		if (!_waterBubbles.Contains(waterArea))
		{
			_waterBubbles.Add(waterArea);
		}
		UpdateWaterAudioEffect();
	}

	public void UnregisterWaterArea(Node3D waterArea)
	{
		_waterBubbles.Remove(waterArea);
		UpdateWaterAudioEffect();
	}

	private void UpdateWaterAudioEffect()
	{
		for (int i = 0; i < _waterBubbles.Count; i++)
		{
			if (!_waterBubbles[i].IsValid())
			{
				_waterBubbles.RemoveAt(i--);
			}
		}
		AudioServer.SetBusEffectEnabled(GameBusIndex, WaterEffectBusIndex, _waterBubbles.Count > 0);
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(7)
		{
			new MethodInfo(MethodName.OnReady, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.RegisterWaterArea, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "waterArea", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(MethodName.UnregisterWaterArea, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "waterArea", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(MethodName.UpdateWaterAudioEffect, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Notification, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "what", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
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
		if (method == MethodName.RegisterWaterArea && args.Count == 1)
		{
			RegisterWaterArea(VariantUtils.ConvertTo<Node3D>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UnregisterWaterArea && args.Count == 1)
		{
			UnregisterWaterArea(VariantUtils.ConvertTo<Node3D>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UpdateWaterAudioEffect && args.Count == 0)
		{
			UpdateWaterAudioEffect();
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
		if (method == MethodName.OnReady)
		{
			return true;
		}
		if (method == MethodName.OnStart)
		{
			return true;
		}
		if (method == MethodName.OnDestroy)
		{
			return true;
		}
		if (method == MethodName.RegisterWaterArea)
		{
			return true;
		}
		if (method == MethodName.UnregisterWaterArea)
		{
			return true;
		}
		if (method == MethodName.UpdateWaterAudioEffect)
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
		if (name == PropertyName.GameBusIndex)
		{
			GameBusIndex = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.WaterEffectBusIndex)
		{
			WaterEffectBusIndex = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.GameBusIndex)
		{
			value = VariantUtils.CreateFrom(in GameBusIndex);
			return true;
		}
		if (name == PropertyName.WaterEffectBusIndex)
		{
			value = VariantUtils.CreateFrom(in WaterEffectBusIndex);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, PropertyName.GameBusIndex, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.WaterEffectBusIndex, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.GameBusIndex, Variant.From(in GameBusIndex));
		info.AddProperty(PropertyName.WaterEffectBusIndex, Variant.From(in WaterEffectBusIndex));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.GameBusIndex, out var value))
		{
			GameBusIndex = value.As<int>();
		}
		if (info.TryGetProperty(PropertyName.WaterEffectBusIndex, out var value2))
		{
			WaterEffectBusIndex = value2.As<int>();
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
