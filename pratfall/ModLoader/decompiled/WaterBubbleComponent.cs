using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/WaterBubbleComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class WaterBubbleComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName AreaOnBodyEntered = "AreaOnBodyEntered";

		public static readonly StringName AreaOnBodyExited = "AreaOnBodyExited";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName Area = "Area";

		public static readonly StringName PlayerEnteredSound = "PlayerEnteredSound";

		public static readonly StringName PlayerExitedSound = "PlayerExitedSound";

		public static readonly StringName SomethingEnteredSound = "SomethingEnteredSound";

		public static readonly StringName SomethingExitedSound = "SomethingExitedSound";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public Area3D Area;

	[Export(PropertyHint.None, "")]
	public AudioClip PlayerEnteredSound;

	[Export(PropertyHint.None, "")]
	public AudioClip PlayerExitedSound;

	[Export(PropertyHint.None, "")]
	public AudioClip SomethingEnteredSound;

	[Export(PropertyHint.None, "")]
	public AudioClip SomethingExitedSound;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		Area.BodyEntered += AreaOnBodyEntered;
		Area.BodyExited += AreaOnBodyExited;
	}

	public void OnDestroy()
	{
		Area.BodyEntered -= AreaOnBodyEntered;
		Area.BodyExited -= AreaOnBodyExited;
	}

	private void AreaOnBodyEntered(Node3D body)
	{
		if (!(body is RigidBody3D))
		{
			return;
		}
		Node3D entity = GetEntity<Node3D>();
		if (body is Player player)
		{
			PlayerExitedSound.Play(entity.GlobalPosition);
			if (player == Player.LocalPlayer)
			{
				WaterAudioManager.Instance.RegisterWaterArea(GetEntity<Node3D>());
			}
		}
		else
		{
			SomethingExitedSound.Play(entity.GlobalPosition);
		}
	}

	private void AreaOnBodyExited(Node3D body)
	{
		if (!(body is RigidBody3D))
		{
			return;
		}
		Node3D entity = GetEntity<Node3D>();
		if (body is Player player)
		{
			PlayerEnteredSound.Play(entity.GlobalPosition);
			if (player == Player.LocalPlayer)
			{
				WaterAudioManager.Instance.UnregisterWaterArea(GetEntity<Node3D>());
			}
		}
		else
		{
			SomethingEnteredSound.Play(entity.GlobalPosition);
		}
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(5)
		{
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.AreaOnBodyEntered, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "body", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(MethodName.AreaOnBodyExited, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "body", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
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
		if (method == MethodName.AreaOnBodyEntered && args.Count == 1)
		{
			AreaOnBodyEntered(VariantUtils.ConvertTo<Node3D>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.AreaOnBodyExited && args.Count == 1)
		{
			AreaOnBodyExited(VariantUtils.ConvertTo<Node3D>(in args[0]));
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
		if (method == MethodName.AreaOnBodyEntered)
		{
			return true;
		}
		if (method == MethodName.AreaOnBodyExited)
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
		if (name == PropertyName.Area)
		{
			Area = VariantUtils.ConvertTo<Area3D>(in value);
			return true;
		}
		if (name == PropertyName.PlayerEnteredSound)
		{
			PlayerEnteredSound = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.PlayerExitedSound)
		{
			PlayerExitedSound = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.SomethingEnteredSound)
		{
			SomethingEnteredSound = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.SomethingExitedSound)
		{
			SomethingExitedSound = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Area)
		{
			value = VariantUtils.CreateFrom(in Area);
			return true;
		}
		if (name == PropertyName.PlayerEnteredSound)
		{
			value = VariantUtils.CreateFrom(in PlayerEnteredSound);
			return true;
		}
		if (name == PropertyName.PlayerExitedSound)
		{
			value = VariantUtils.CreateFrom(in PlayerExitedSound);
			return true;
		}
		if (name == PropertyName.SomethingEnteredSound)
		{
			value = VariantUtils.CreateFrom(in SomethingEnteredSound);
			return true;
		}
		if (name == PropertyName.SomethingExitedSound)
		{
			value = VariantUtils.CreateFrom(in SomethingExitedSound);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.Area, PropertyHint.NodeType, "Area3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.PlayerEnteredSound, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.PlayerExitedSound, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.SomethingEnteredSound, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.SomethingExitedSound, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Area, Variant.From(in Area));
		info.AddProperty(PropertyName.PlayerEnteredSound, Variant.From(in PlayerEnteredSound));
		info.AddProperty(PropertyName.PlayerExitedSound, Variant.From(in PlayerExitedSound));
		info.AddProperty(PropertyName.SomethingEnteredSound, Variant.From(in SomethingEnteredSound));
		info.AddProperty(PropertyName.SomethingExitedSound, Variant.From(in SomethingExitedSound));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Area, out var value))
		{
			Area = value.As<Area3D>();
		}
		if (info.TryGetProperty(PropertyName.PlayerEnteredSound, out var value2))
		{
			PlayerEnteredSound = value2.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.PlayerExitedSound, out var value3))
		{
			PlayerExitedSound = value3.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.SomethingEnteredSound, out var value4))
		{
			SomethingEnteredSound = value4.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.SomethingExitedSound, out var value5))
		{
			SomethingExitedSound = value5.As<AudioClip>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.WaterBubbleComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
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
