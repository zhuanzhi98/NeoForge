using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/HideDogIfTooCloseComponent.cs")]
public class HideDogIfTooCloseComponent : Node3D, ILifecycleHandler
{
	public new class MethodName : Node3D.MethodName
	{
		public static readonly StringName OnStart = "OnStart";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node3D.PropertyName
	{
		public static readonly StringName Area = "Area";

		public static readonly StringName DogVisuals = "DogVisuals";

		public static readonly StringName DisappearClip = "DisappearClip";

		public static readonly StringName DogCollider = "DogCollider";

		public static readonly StringName StuckParticles = "StuckParticles";

		public static readonly StringName DisappearParticles = "DisappearParticles";

		public static readonly StringName DogAnimationPlayer = "DogAnimationPlayer";

		public static readonly StringName StruggleAudioPlayer = "StruggleAudioPlayer";

		public static readonly StringName HideDogDelay = "HideDogDelay";
	}

	public new class SignalName : Node3D.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public Area3D Area;

	[Export(PropertyHint.None, "")]
	public Node3D DogVisuals;

	[Export(PropertyHint.None, "")]
	public AudioClip DisappearClip;

	[Export(PropertyHint.None, "")]
	public CollisionShape3D DogCollider;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D StuckParticles;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D DisappearParticles;

	[Export(PropertyHint.None, "")]
	public AnimationPlayer DogAnimationPlayer;

	[Export(PropertyHint.None, "")]
	public AudioStreamPlayer3D StruggleAudioPlayer;

	[Export(PropertyHint.None, "")]
	public float HideDogDelay = 1f;

	private static StringName StuckAnimationName = new StringName("stuck_in_hole");

	private static StringName DisappearAnimationName = new StringName("disappear_into_hole");

	public void OnStart()
	{
		DogAnimationPlayer.Play(StuckAnimationName);
		Area.BodyEntered += delegate(Node3D body)
		{
			if ((body as Player).IsValid() && DogVisuals.Visible)
			{
				DogCollider.Disabled = true;
				DisappearClip.Play(base.GlobalPosition);
				StruggleAudioPlayer.Stop();
				StuckParticles.Emitting = false;
				DisappearParticles.Emitting = true;
				DogAnimationPlayer.Play(DisappearAnimationName);
				WaitJob.Create(delegate
				{
					if (this.IsValid() && DogVisuals.IsValid())
					{
						DogVisuals.Visible = false;
					}
				}, HideDogDelay);
			}
		};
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
		if (name == PropertyName.Area)
		{
			Area = VariantUtils.ConvertTo<Area3D>(in value);
			return true;
		}
		if (name == PropertyName.DogVisuals)
		{
			DogVisuals = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.DisappearClip)
		{
			DisappearClip = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.DogCollider)
		{
			DogCollider = VariantUtils.ConvertTo<CollisionShape3D>(in value);
			return true;
		}
		if (name == PropertyName.StuckParticles)
		{
			StuckParticles = VariantUtils.ConvertTo<GpuParticles3D>(in value);
			return true;
		}
		if (name == PropertyName.DisappearParticles)
		{
			DisappearParticles = VariantUtils.ConvertTo<GpuParticles3D>(in value);
			return true;
		}
		if (name == PropertyName.DogAnimationPlayer)
		{
			DogAnimationPlayer = VariantUtils.ConvertTo<AnimationPlayer>(in value);
			return true;
		}
		if (name == PropertyName.StruggleAudioPlayer)
		{
			StruggleAudioPlayer = VariantUtils.ConvertTo<AudioStreamPlayer3D>(in value);
			return true;
		}
		if (name == PropertyName.HideDogDelay)
		{
			HideDogDelay = VariantUtils.ConvertTo<float>(in value);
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
		if (name == PropertyName.DogVisuals)
		{
			value = VariantUtils.CreateFrom(in DogVisuals);
			return true;
		}
		if (name == PropertyName.DisappearClip)
		{
			value = VariantUtils.CreateFrom(in DisappearClip);
			return true;
		}
		if (name == PropertyName.DogCollider)
		{
			value = VariantUtils.CreateFrom(in DogCollider);
			return true;
		}
		if (name == PropertyName.StuckParticles)
		{
			value = VariantUtils.CreateFrom(in StuckParticles);
			return true;
		}
		if (name == PropertyName.DisappearParticles)
		{
			value = VariantUtils.CreateFrom(in DisappearParticles);
			return true;
		}
		if (name == PropertyName.DogAnimationPlayer)
		{
			value = VariantUtils.CreateFrom(in DogAnimationPlayer);
			return true;
		}
		if (name == PropertyName.StruggleAudioPlayer)
		{
			value = VariantUtils.CreateFrom(in StruggleAudioPlayer);
			return true;
		}
		if (name == PropertyName.HideDogDelay)
		{
			value = VariantUtils.CreateFrom(in HideDogDelay);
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
			new PropertyInfo(Variant.Type.Object, PropertyName.DogVisuals, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.DisappearClip, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.DogCollider, PropertyHint.NodeType, "CollisionShape3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.StuckParticles, PropertyHint.NodeType, "GPUParticles3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.DisappearParticles, PropertyHint.NodeType, "GPUParticles3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.DogAnimationPlayer, PropertyHint.NodeType, "AnimationPlayer", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.StruggleAudioPlayer, PropertyHint.NodeType, "AudioStreamPlayer3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.HideDogDelay, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Area, Variant.From(in Area));
		info.AddProperty(PropertyName.DogVisuals, Variant.From(in DogVisuals));
		info.AddProperty(PropertyName.DisappearClip, Variant.From(in DisappearClip));
		info.AddProperty(PropertyName.DogCollider, Variant.From(in DogCollider));
		info.AddProperty(PropertyName.StuckParticles, Variant.From(in StuckParticles));
		info.AddProperty(PropertyName.DisappearParticles, Variant.From(in DisappearParticles));
		info.AddProperty(PropertyName.DogAnimationPlayer, Variant.From(in DogAnimationPlayer));
		info.AddProperty(PropertyName.StruggleAudioPlayer, Variant.From(in StruggleAudioPlayer));
		info.AddProperty(PropertyName.HideDogDelay, Variant.From(in HideDogDelay));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Area, out var value))
		{
			Area = value.As<Area3D>();
		}
		if (info.TryGetProperty(PropertyName.DogVisuals, out var value2))
		{
			DogVisuals = value2.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.DisappearClip, out var value3))
		{
			DisappearClip = value3.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.DogCollider, out var value4))
		{
			DogCollider = value4.As<CollisionShape3D>();
		}
		if (info.TryGetProperty(PropertyName.StuckParticles, out var value5))
		{
			StuckParticles = value5.As<GpuParticles3D>();
		}
		if (info.TryGetProperty(PropertyName.DisappearParticles, out var value6))
		{
			DisappearParticles = value6.As<GpuParticles3D>();
		}
		if (info.TryGetProperty(PropertyName.DogAnimationPlayer, out var value7))
		{
			DogAnimationPlayer = value7.As<AnimationPlayer>();
		}
		if (info.TryGetProperty(PropertyName.StruggleAudioPlayer, out var value8))
		{
			StruggleAudioPlayer = value8.As<AudioStreamPlayer3D>();
		}
		if (info.TryGetProperty(PropertyName.HideDogDelay, out var value9))
		{
			HideDogDelay = value9.As<float>();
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
