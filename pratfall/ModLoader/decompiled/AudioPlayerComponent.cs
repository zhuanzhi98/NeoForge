using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/AudioPlayerComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class AudioPlayerComponent : Node3D, IComponent, ILifecycleHandler
{
	public new class MethodName : Node3D.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName OnStart = "OnStart";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node3D.PropertyName
	{
		public static readonly StringName AudioPlayer = "AudioPlayer";

		public static readonly StringName Tracks = "Tracks";

		public static readonly StringName TargetTrackIndex = "TargetTrackIndex";

		public static readonly StringName Networked = "Networked";
	}

	public new class SignalName : Node3D.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public AudioStreamPlayer3D AudioPlayer;

	[Export(PropertyHint.None, "")]
	public AudioStream[] Tracks;

	[Export(PropertyHint.None, "")]
	public int TargetTrackIndex;

	[Export(PropertyHint.None, "")]
	public bool Networked;

	private NetworkVarInt _targetTrack = new NetworkVarInt();

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		if (Networked)
		{
			Entity.NetworkComponent.RegisterVar(_targetTrack);
		}
	}

	public void OnStart()
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			_targetTrack.Value = TargetTrackIndex;
		}
		if (Networked)
		{
			AudioPlayer.Stream = Tracks[TargetTrackIndex];
		}
		else
		{
			AudioPlayer.Stream = Tracks[(int)_targetTrack];
		}
		AudioPlayer.Play();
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
			new MethodInfo(MethodName.OnReady, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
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
		if (method == MethodName._Notification)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.AudioPlayer)
		{
			AudioPlayer = VariantUtils.ConvertTo<AudioStreamPlayer3D>(in value);
			return true;
		}
		if (name == PropertyName.Tracks)
		{
			Tracks = VariantUtils.ConvertToSystemArrayOfGodotObject<AudioStream>(in value);
			return true;
		}
		if (name == PropertyName.TargetTrackIndex)
		{
			TargetTrackIndex = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.Networked)
		{
			Networked = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.AudioPlayer)
		{
			value = VariantUtils.CreateFrom(in AudioPlayer);
			return true;
		}
		if (name == PropertyName.Tracks)
		{
			GodotObject[] tracks = Tracks;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(tracks);
			return true;
		}
		if (name == PropertyName.TargetTrackIndex)
		{
			value = VariantUtils.CreateFrom(in TargetTrackIndex);
			return true;
		}
		if (name == PropertyName.Networked)
		{
			value = VariantUtils.CreateFrom(in Networked);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.AudioPlayer, PropertyHint.NodeType, "AudioStreamPlayer3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Array, PropertyName.Tracks, PropertyHint.TypeString, "24/17:AudioStream", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.TargetTrackIndex, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.Networked, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.AudioPlayer, Variant.From(in AudioPlayer));
		StringName tracks = PropertyName.Tracks;
		GodotObject[] tracks2 = Tracks;
		info.AddProperty(tracks, Variant.CreateFrom(tracks2));
		info.AddProperty(PropertyName.TargetTrackIndex, Variant.From(in TargetTrackIndex));
		info.AddProperty(PropertyName.Networked, Variant.From(in Networked));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.AudioPlayer, out var value))
		{
			AudioPlayer = value.As<AudioStreamPlayer3D>();
		}
		if (info.TryGetProperty(PropertyName.Tracks, out var value2))
		{
			Tracks = value2.AsGodotObjectArray<AudioStream>();
		}
		if (info.TryGetProperty(PropertyName.TargetTrackIndex, out var value3))
		{
			TargetTrackIndex = value3.As<int>();
		}
		if (info.TryGetProperty(PropertyName.Networked, out var value4))
		{
			Networked = value4.As<bool>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.AudioPlayerComponent;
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
