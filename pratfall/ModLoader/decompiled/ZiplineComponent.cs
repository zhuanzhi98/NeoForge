using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/ZiplineComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class ZiplineComponent : Node3D, IComponent, ILifecycleHandler
{
	public new class MethodName : Node3D.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName AnimateShot = "AnimateShot";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node3D.PropertyName
	{
		public static readonly StringName Interactable = "Interactable";

		public static readonly StringName RopeSlack = "RopeSlack";

		public static readonly StringName RopeStraight = "RopeStraight";

		public static readonly StringName StartPole = "StartPole";

		public static readonly StringName Projectile = "Projectile";

		public static readonly StringName HitParticles = "HitParticles";

		public static readonly StringName ShootAnimationDuration = "ShootAnimationDuration";

		public static readonly StringName ShootCurve = "ShootCurve";

		public static readonly StringName FlyingAudioPlayer = "FlyingAudioPlayer";

		public static readonly StringName ImpactSound = "ImpactSound";
	}

	public new class SignalName : Node3D.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public InteractableComponent Interactable;

	[Export(PropertyHint.None, "")]
	public Node3D RopeSlack;

	[Export(PropertyHint.None, "")]
	public Node3D RopeStraight;

	[Export(PropertyHint.None, "")]
	public Node3D StartPole;

	[Export(PropertyHint.None, "")]
	public Node3D Projectile;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D HitParticles;

	[Export(PropertyHint.None, "")]
	public float ShootAnimationDuration = 1f;

	[Export(PropertyHint.None, "")]
	public Curve ShootCurve;

	[Export(PropertyHint.None, "")]
	public AudioStreamPlayer3D FlyingAudioPlayer;

	[Export(PropertyHint.None, "")]
	public AudioClip ImpactSound;

	public NetworkVarVector3 StartPosition = new NetworkVarVector3();

	public NetworkVarVector3 EndPosition = new NetworkVarVector3();

	public NetworkVarBool IsEnabled = new NetworkVarBool();

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(StartPosition);
		Entity.NetworkComponent.RegisterVar(EndPosition);
		Entity.NetworkComponent.RegisterVar(IsEnabled);
	}

	public void OnStart()
	{
		Node3D entity = GetEntity<Node3D>();
		entity.GlobalPosition = (StartPosition.Value + EndPosition.Value) / 2f;
		entity.LookAtSafe(EndPosition.Value, Vector3.Up);
		Entity.LineComponent.StartPosition.Value = StartPosition.Value;
		Entity.LineComponent.EndPosition.Value = EndPosition.Value;
		Projectile.GlobalPosition = StartPosition.Value;
		StartPole.GlobalPosition = StartPosition.Value;
		InteractableComponent interactable = Interactable;
		interactable.IsVisibleAsInteractionCondition = (Func<InteractionComponent, InteractableComponent, bool>)Delegate.Combine(interactable.IsVisibleAsInteractionCondition, (Func<InteractionComponent, InteractableComponent, bool>)((InteractionComponent component, InteractableComponent interactableComponent) => IsEnabled.Value && component.Entity.ZiplineUserComponent.CurrentZipline != this));
		InteractableComponent interactable2 = Interactable;
		interactable2.OnLocalInteraction = (Action<InteractionComponent, InteractableComponent>)Delegate.Combine(interactable2.OnLocalInteraction, (Action<InteractionComponent, InteractableComponent>)delegate(InteractionComponent component, InteractableComponent interactableComponent)
		{
			if (IsEnabled.Value)
			{
				component.Entity.ZiplineUserComponent.StartZipline(this);
			}
		});
		AnimateShot();
	}

	private void AnimateShot()
	{
		RopeSlack.Visible = true;
		RopeStraight.Visible = false;
		if (Entity.NetworkComponent.HasAuthority())
		{
			IsEnabled.Value = false;
		}
		Entity.LineComponent.UpdateVisualProgress(0f);
		LerpJob.Create(delegate(LerpJob j, float p)
		{
			if (this.IsValid())
			{
				Entity.LineComponent.UpdateVisualProgress(ShootCurve.Sample(p));
				Projectile.GlobalPosition = StartPosition.Value.Lerp(EndPosition.Value, p);
			}
		}, delegate
		{
			if (this.IsValid())
			{
				Entity.LineComponent.UpdateVisualProgress(1f);
				if (Entity.NetworkComponent.HasAuthority())
				{
					IsEnabled.Value = true;
				}
				HitParticles.GlobalPosition = EndPosition.Value;
				HitParticles.Emitting = true;
				RopeSlack.Visible = false;
				RopeStraight.Visible = true;
				ImpactSound.Play(EndPosition.Value);
				FlyingAudioPlayer.Stop();
			}
		}, ShootAnimationDuration);
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(4)
		{
			new MethodInfo(MethodName.OnReady, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.AnimateShot, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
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
		if (method == MethodName.AnimateShot && args.Count == 0)
		{
			AnimateShot();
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
		if (method == MethodName.AnimateShot)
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
		if (name == PropertyName.Interactable)
		{
			Interactable = VariantUtils.ConvertTo<InteractableComponent>(in value);
			return true;
		}
		if (name == PropertyName.RopeSlack)
		{
			RopeSlack = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.RopeStraight)
		{
			RopeStraight = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.StartPole)
		{
			StartPole = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.Projectile)
		{
			Projectile = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.HitParticles)
		{
			HitParticles = VariantUtils.ConvertTo<GpuParticles3D>(in value);
			return true;
		}
		if (name == PropertyName.ShootAnimationDuration)
		{
			ShootAnimationDuration = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.ShootCurve)
		{
			ShootCurve = VariantUtils.ConvertTo<Curve>(in value);
			return true;
		}
		if (name == PropertyName.FlyingAudioPlayer)
		{
			FlyingAudioPlayer = VariantUtils.ConvertTo<AudioStreamPlayer3D>(in value);
			return true;
		}
		if (name == PropertyName.ImpactSound)
		{
			ImpactSound = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Interactable)
		{
			value = VariantUtils.CreateFrom(in Interactable);
			return true;
		}
		if (name == PropertyName.RopeSlack)
		{
			value = VariantUtils.CreateFrom(in RopeSlack);
			return true;
		}
		if (name == PropertyName.RopeStraight)
		{
			value = VariantUtils.CreateFrom(in RopeStraight);
			return true;
		}
		if (name == PropertyName.StartPole)
		{
			value = VariantUtils.CreateFrom(in StartPole);
			return true;
		}
		if (name == PropertyName.Projectile)
		{
			value = VariantUtils.CreateFrom(in Projectile);
			return true;
		}
		if (name == PropertyName.HitParticles)
		{
			value = VariantUtils.CreateFrom(in HitParticles);
			return true;
		}
		if (name == PropertyName.ShootAnimationDuration)
		{
			value = VariantUtils.CreateFrom(in ShootAnimationDuration);
			return true;
		}
		if (name == PropertyName.ShootCurve)
		{
			value = VariantUtils.CreateFrom(in ShootCurve);
			return true;
		}
		if (name == PropertyName.FlyingAudioPlayer)
		{
			value = VariantUtils.CreateFrom(in FlyingAudioPlayer);
			return true;
		}
		if (name == PropertyName.ImpactSound)
		{
			value = VariantUtils.CreateFrom(in ImpactSound);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.Interactable, PropertyHint.NodeType, "InteractableComponent", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.RopeSlack, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.RopeStraight, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.StartPole, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Projectile, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.HitParticles, PropertyHint.NodeType, "GPUParticles3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.ShootAnimationDuration, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ShootCurve, PropertyHint.ResourceType, "Curve", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.FlyingAudioPlayer, PropertyHint.NodeType, "AudioStreamPlayer3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ImpactSound, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Interactable, Variant.From(in Interactable));
		info.AddProperty(PropertyName.RopeSlack, Variant.From(in RopeSlack));
		info.AddProperty(PropertyName.RopeStraight, Variant.From(in RopeStraight));
		info.AddProperty(PropertyName.StartPole, Variant.From(in StartPole));
		info.AddProperty(PropertyName.Projectile, Variant.From(in Projectile));
		info.AddProperty(PropertyName.HitParticles, Variant.From(in HitParticles));
		info.AddProperty(PropertyName.ShootAnimationDuration, Variant.From(in ShootAnimationDuration));
		info.AddProperty(PropertyName.ShootCurve, Variant.From(in ShootCurve));
		info.AddProperty(PropertyName.FlyingAudioPlayer, Variant.From(in FlyingAudioPlayer));
		info.AddProperty(PropertyName.ImpactSound, Variant.From(in ImpactSound));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Interactable, out var value))
		{
			Interactable = value.As<InteractableComponent>();
		}
		if (info.TryGetProperty(PropertyName.RopeSlack, out var value2))
		{
			RopeSlack = value2.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.RopeStraight, out var value3))
		{
			RopeStraight = value3.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.StartPole, out var value4))
		{
			StartPole = value4.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.Projectile, out var value5))
		{
			Projectile = value5.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.HitParticles, out var value6))
		{
			HitParticles = value6.As<GpuParticles3D>();
		}
		if (info.TryGetProperty(PropertyName.ShootAnimationDuration, out var value7))
		{
			ShootAnimationDuration = value7.As<float>();
		}
		if (info.TryGetProperty(PropertyName.ShootCurve, out var value8))
		{
			ShootCurve = value8.As<Curve>();
		}
		if (info.TryGetProperty(PropertyName.FlyingAudioPlayer, out var value9))
		{
			FlyingAudioPlayer = value9.As<AudioStreamPlayer3D>();
		}
		if (info.TryGetProperty(PropertyName.ImpactSound, out var value10))
		{
			ImpactSound = value10.As<AudioClip>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.ZiplineComponent;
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
