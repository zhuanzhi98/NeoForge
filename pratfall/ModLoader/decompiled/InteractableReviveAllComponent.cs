using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/interaction/interactables/InteractableReviveAllComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class InteractableReviveAllComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName AnyPlayerDead = "AnyPlayerDead";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName Enabled = "Enabled";

		public static readonly StringName Interactable = "Interactable";

		public static readonly StringName LightMesh = "LightMesh";

		public static readonly StringName DisabledLightColor = "DisabledLightColor";

		public static readonly StringName RevivePoint = "RevivePoint";

		public static readonly StringName OnlyOnce = "OnlyOnce";

		public static readonly StringName ErrorSound = "ErrorSound";

		public static readonly StringName ParticlesToDisable = "ParticlesToDisable";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public bool Enabled = true;

	[Export(PropertyHint.None, "")]
	public InteractableComponent Interactable;

	[Export(PropertyHint.None, "")]
	public MeshInstance3D LightMesh;

	[Export(PropertyHint.None, "")]
	public Color DisabledLightColor = Colors.Gray;

	[Export(PropertyHint.None, "")]
	public Node3D RevivePoint;

	[Export(PropertyHint.None, "")]
	public bool OnlyOnce = true;

	[Export(PropertyHint.None, "")]
	public AudioClip ErrorSound;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D ParticlesToDisable;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		if (!Enabled)
		{
			return;
		}
		LightMesh.SetSurfaceOverrideMaterial(0, (StandardMaterial3D)LightMesh.GetActiveMaterial(0).Duplicate());
		if (CustomGameManager.GetGameSettings(CustomGameSettings.DisableHydrantRevive, defaultValue: false))
		{
			InteractableComponent interactable = Interactable;
			interactable.IsVisibleAsInteractionCondition = (Func<InteractionComponent, InteractableComponent, bool>)Delegate.Combine(interactable.IsVisibleAsInteractionCondition, (Func<InteractionComponent, InteractableComponent, bool>)((InteractionComponent component, InteractableComponent interactableComponent) => false));
			((StandardMaterial3D)LightMesh.GetActiveMaterial(0)).Emission = DisabledLightColor;
		}
		InteractableComponent interactable2 = Interactable;
		interactable2.OnInteraction = (Action<InteractionComponent, InteractableComponent>)Delegate.Combine(interactable2.OnInteraction, (Action<InteractionComponent, InteractableComponent>)delegate
		{
			if (!AnyPlayerDead())
			{
				Node3D entity = GetEntity<Node3D>();
				ErrorSound.Play(entity.GlobalPosition);
			}
			else
			{
				if (OnlyOnce)
				{
					Interactable.IsInteractable = false;
					ParticlesToDisable.Emitting = false;
					((StandardMaterial3D)LightMesh.GetActiveMaterial(0)).Emission = DisabledLightColor;
				}
				if (Player.LocalPlayer.DeathComponent.IsDead())
				{
					Player.LocalPlayer.PlayerReviveComponent.RequestRevive(RevivePoint.GlobalPosition, 50, freeze: true, directRevive: false, playEffects: true);
				}
			}
		});
	}

	private bool AnyPlayerDead()
	{
		foreach (Player item in PlayerManager.Instance.GetAllPlayer())
		{
			if (item.DeathComponent.IsDead())
			{
				return true;
			}
		}
		return false;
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
			new MethodInfo(MethodName.AnyPlayerDead, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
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
		if (method == MethodName.AnyPlayerDead && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<bool>(AnyPlayerDead());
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
		if (method == MethodName.AnyPlayerDead)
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
		if (name == PropertyName.Enabled)
		{
			Enabled = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.Interactable)
		{
			Interactable = VariantUtils.ConvertTo<InteractableComponent>(in value);
			return true;
		}
		if (name == PropertyName.LightMesh)
		{
			LightMesh = VariantUtils.ConvertTo<MeshInstance3D>(in value);
			return true;
		}
		if (name == PropertyName.DisabledLightColor)
		{
			DisabledLightColor = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == PropertyName.RevivePoint)
		{
			RevivePoint = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.OnlyOnce)
		{
			OnlyOnce = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.ErrorSound)
		{
			ErrorSound = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.ParticlesToDisable)
		{
			ParticlesToDisable = VariantUtils.ConvertTo<GpuParticles3D>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Enabled)
		{
			value = VariantUtils.CreateFrom(in Enabled);
			return true;
		}
		if (name == PropertyName.Interactable)
		{
			value = VariantUtils.CreateFrom(in Interactable);
			return true;
		}
		if (name == PropertyName.LightMesh)
		{
			value = VariantUtils.CreateFrom(in LightMesh);
			return true;
		}
		if (name == PropertyName.DisabledLightColor)
		{
			value = VariantUtils.CreateFrom(in DisabledLightColor);
			return true;
		}
		if (name == PropertyName.RevivePoint)
		{
			value = VariantUtils.CreateFrom(in RevivePoint);
			return true;
		}
		if (name == PropertyName.OnlyOnce)
		{
			value = VariantUtils.CreateFrom(in OnlyOnce);
			return true;
		}
		if (name == PropertyName.ErrorSound)
		{
			value = VariantUtils.CreateFrom(in ErrorSound);
			return true;
		}
		if (name == PropertyName.ParticlesToDisable)
		{
			value = VariantUtils.CreateFrom(in ParticlesToDisable);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Bool, PropertyName.Enabled, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Interactable, PropertyHint.NodeType, "InteractableComponent", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.LightMesh, PropertyHint.NodeType, "MeshInstance3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Color, PropertyName.DisabledLightColor, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.RevivePoint, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.OnlyOnce, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ErrorSound, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ParticlesToDisable, PropertyHint.NodeType, "GPUParticles3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Enabled, Variant.From(in Enabled));
		info.AddProperty(PropertyName.Interactable, Variant.From(in Interactable));
		info.AddProperty(PropertyName.LightMesh, Variant.From(in LightMesh));
		info.AddProperty(PropertyName.DisabledLightColor, Variant.From(in DisabledLightColor));
		info.AddProperty(PropertyName.RevivePoint, Variant.From(in RevivePoint));
		info.AddProperty(PropertyName.OnlyOnce, Variant.From(in OnlyOnce));
		info.AddProperty(PropertyName.ErrorSound, Variant.From(in ErrorSound));
		info.AddProperty(PropertyName.ParticlesToDisable, Variant.From(in ParticlesToDisable));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Enabled, out var value))
		{
			Enabled = value.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.Interactable, out var value2))
		{
			Interactable = value2.As<InteractableComponent>();
		}
		if (info.TryGetProperty(PropertyName.LightMesh, out var value3))
		{
			LightMesh = value3.As<MeshInstance3D>();
		}
		if (info.TryGetProperty(PropertyName.DisabledLightColor, out var value4))
		{
			DisabledLightColor = value4.As<Color>();
		}
		if (info.TryGetProperty(PropertyName.RevivePoint, out var value5))
		{
			RevivePoint = value5.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.OnlyOnce, out var value6))
		{
			OnlyOnce = value6.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.ErrorSound, out var value7))
		{
			ErrorSound = value7.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.ParticlesToDisable, out var value8))
		{
			ParticlesToDisable = value8.As<GpuParticles3D>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.InteractableReviveAllComponent;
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
