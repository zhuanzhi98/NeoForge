using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[ScriptPath("res://scripts/gameplay/interaction/interactables/InteractableFoodVoiceModifierComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class InteractableFoodVoiceModifierComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnStart = "OnStart";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName Duration = "Duration";

		public static readonly StringName AudioBus = "AudioBus";

		public static readonly StringName VoiceEffectType = "VoiceEffectType";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public int Duration = 60;

	[Export(PropertyHint.None, "")]
	public StringName AudioBus;

	[Export(PropertyHint.None, "")]
	public VoiceEffectType VoiceEffectType;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		InteractableHealthPotionComponent interactableHealthPotionComponent = Entity.InteractableHealthPotionComponent;
		interactableHealthPotionComponent.OnApplyHealthPotion = (Action<IEntity>)Delegate.Combine(interactableHealthPotionComponent.OnApplyHealthPotion, (Action<IEntity>)delegate(IEntity entity)
		{
			if (entity.NetworkComponent.HasAuthority())
			{
				if (VoiceEffectType != VoiceEffectType.Normal)
				{
					entity.NetworkVoicePlayerComponent.SetVoiceEffect(VoiceEffectType, force: false, Duration);
				}
				else
				{
					entity.NetworkVoicePlayerComponent.SetAudioBus(AudioBus, force: false, Duration);
				}
			}
		});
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
		if (name == PropertyName.Duration)
		{
			Duration = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.AudioBus)
		{
			AudioBus = VariantUtils.ConvertTo<StringName>(in value);
			return true;
		}
		if (name == PropertyName.VoiceEffectType)
		{
			VoiceEffectType = VariantUtils.ConvertTo<VoiceEffectType>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Duration)
		{
			value = VariantUtils.CreateFrom(in Duration);
			return true;
		}
		if (name == PropertyName.AudioBus)
		{
			value = VariantUtils.CreateFrom(in AudioBus);
			return true;
		}
		if (name == PropertyName.VoiceEffectType)
		{
			value = VariantUtils.CreateFrom(in VoiceEffectType);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, PropertyName.Duration, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.StringName, PropertyName.AudioBus, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.VoiceEffectType, PropertyHint.Enum, "Normal,High,Low", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Duration, Variant.From(in Duration));
		info.AddProperty(PropertyName.AudioBus, Variant.From(in AudioBus));
		info.AddProperty(PropertyName.VoiceEffectType, Variant.From(in VoiceEffectType));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Duration, out var value))
		{
			Duration = value.As<int>();
		}
		if (info.TryGetProperty(PropertyName.AudioBus, out var value2))
		{
			AudioBus = value2.As<StringName>();
		}
		if (info.TryGetProperty(PropertyName.VoiceEffectType, out var value3))
		{
			VoiceEffectType = value3.As<VoiceEffectType>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.InteractableFoodVoiceModifierComponent;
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
