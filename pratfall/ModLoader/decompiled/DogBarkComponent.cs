using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/DogBarkComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class DogBarkComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName PlayBarkAt = "PlayBarkAt";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName Barks = "Barks";

		public static readonly StringName Cooldown = "Cooldown";

		public static readonly StringName AudioPlayer = "AudioPlayer";

		public static readonly StringName _lastBarkTime = "_lastBarkTime";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public AudioStream[] Barks;

	[Export(PropertyHint.None, "")]
	public float Cooldown = 5f;

	[Export(PropertyHint.None, "")]
	public AudioStreamPlayer3D AudioPlayer;

	private ulong _lastBarkTime;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void PlayBarkAt(Vector3 position, bool ignoreCooldown = false)
	{
		if (position.IsFinite() && (ignoreCooldown || !((float)(Time.GetTicksMsec() - _lastBarkTime) < Cooldown * 1000f)))
		{
			_lastBarkTime = Time.GetTicksMsec();
			AudioPlayer.Stream = Barks[GD.RandRange(0, Barks.Length - 1)];
			AudioPlayer.GlobalPosition = position;
			AudioPlayer.Play();
		}
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(2)
		{
			new MethodInfo(MethodName.PlayBarkAt, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "position", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "ignoreCooldown", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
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
		if (method == MethodName.PlayBarkAt && args.Count == 2)
		{
			PlayBarkAt(VariantUtils.ConvertTo<Vector3>(in args[0]), VariantUtils.ConvertTo<bool>(in args[1]));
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
		if (method == MethodName.PlayBarkAt)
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
		if (name == PropertyName.Barks)
		{
			Barks = VariantUtils.ConvertToSystemArrayOfGodotObject<AudioStream>(in value);
			return true;
		}
		if (name == PropertyName.Cooldown)
		{
			Cooldown = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.AudioPlayer)
		{
			AudioPlayer = VariantUtils.ConvertTo<AudioStreamPlayer3D>(in value);
			return true;
		}
		if (name == PropertyName._lastBarkTime)
		{
			_lastBarkTime = VariantUtils.ConvertTo<ulong>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Barks)
		{
			GodotObject[] barks = Barks;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(barks);
			return true;
		}
		if (name == PropertyName.Cooldown)
		{
			value = VariantUtils.CreateFrom(in Cooldown);
			return true;
		}
		if (name == PropertyName.AudioPlayer)
		{
			value = VariantUtils.CreateFrom(in AudioPlayer);
			return true;
		}
		if (name == PropertyName._lastBarkTime)
		{
			value = VariantUtils.CreateFrom(in _lastBarkTime);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Array, PropertyName.Barks, PropertyHint.TypeString, "24/17:AudioStream", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.Cooldown, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.AudioPlayer, PropertyHint.NodeType, "AudioStreamPlayer3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName._lastBarkTime, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		StringName barks = PropertyName.Barks;
		GodotObject[] barks2 = Barks;
		info.AddProperty(barks, Variant.CreateFrom(barks2));
		info.AddProperty(PropertyName.Cooldown, Variant.From(in Cooldown));
		info.AddProperty(PropertyName.AudioPlayer, Variant.From(in AudioPlayer));
		info.AddProperty(PropertyName._lastBarkTime, Variant.From(in _lastBarkTime));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Barks, out var value))
		{
			Barks = value.AsGodotObjectArray<AudioStream>();
		}
		if (info.TryGetProperty(PropertyName.Cooldown, out var value2))
		{
			Cooldown = value2.As<float>();
		}
		if (info.TryGetProperty(PropertyName.AudioPlayer, out var value3))
		{
			AudioPlayer = value3.As<AudioStreamPlayer3D>();
		}
		if (info.TryGetProperty(PropertyName._lastBarkTime, out var value4))
		{
			_lastBarkTime = value4.As<ulong>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.DogBarkComponent;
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
