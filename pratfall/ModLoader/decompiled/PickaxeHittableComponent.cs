using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/PickaxeHittableComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class PickaxeHittableComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName HitSound = "HitSound";

		public static readonly StringName DestroySelfOnHit = "DestroySelfOnHit";

		public static readonly StringName SkipDecalOnHit = "SkipDecalOnHit";

		public static readonly StringName CanBreak = "CanBreak";

		public static readonly StringName UseOverrideMaterial = "UseOverrideMaterial";

		public static readonly StringName OverrideMaterial = "OverrideMaterial";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public AudioClip HitSound;

	[Export(PropertyHint.None, "")]
	public bool DestroySelfOnHit;

	[Export(PropertyHint.None, "")]
	public bool SkipDecalOnHit;

	[Export(PropertyHint.None, "")]
	public bool CanBreak = true;

	[Export(PropertyHint.None, "")]
	public bool UseOverrideMaterial;

	[Export(PropertyHint.None, "")]
	public MaterialConfig OverrideMaterial;

	public Action<Vector3, IEntity> OnHit;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void TriggerHit(Vector3 pos, IEntity entity)
	{
		OnHit?.Invoke(pos, entity);
		if (!DestroySelfOnHit || (Entity.NetworkComponent.IsValid() && !Entity.NetworkComponent.HasAuthority()))
		{
			return;
		}
		WaitFrameJob.Create(delegate
		{
			if (Entity.IsEntityValid())
			{
				GetEntity<Node>().QueueFree();
			}
		}, 1uL);
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(1)
		{
			new MethodInfo(MethodName._Notification, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "what", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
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
		if (method == MethodName._Notification)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.HitSound)
		{
			HitSound = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.DestroySelfOnHit)
		{
			DestroySelfOnHit = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.SkipDecalOnHit)
		{
			SkipDecalOnHit = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.CanBreak)
		{
			CanBreak = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.UseOverrideMaterial)
		{
			UseOverrideMaterial = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.OverrideMaterial)
		{
			OverrideMaterial = VariantUtils.ConvertTo<MaterialConfig>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.HitSound)
		{
			value = VariantUtils.CreateFrom(in HitSound);
			return true;
		}
		if (name == PropertyName.DestroySelfOnHit)
		{
			value = VariantUtils.CreateFrom(in DestroySelfOnHit);
			return true;
		}
		if (name == PropertyName.SkipDecalOnHit)
		{
			value = VariantUtils.CreateFrom(in SkipDecalOnHit);
			return true;
		}
		if (name == PropertyName.CanBreak)
		{
			value = VariantUtils.CreateFrom(in CanBreak);
			return true;
		}
		if (name == PropertyName.UseOverrideMaterial)
		{
			value = VariantUtils.CreateFrom(in UseOverrideMaterial);
			return true;
		}
		if (name == PropertyName.OverrideMaterial)
		{
			value = VariantUtils.CreateFrom(in OverrideMaterial);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.HitSound, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.DestroySelfOnHit, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.SkipDecalOnHit, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.CanBreak, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.UseOverrideMaterial, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.OverrideMaterial, PropertyHint.ResourceType, "MaterialConfig", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.HitSound, Variant.From(in HitSound));
		info.AddProperty(PropertyName.DestroySelfOnHit, Variant.From(in DestroySelfOnHit));
		info.AddProperty(PropertyName.SkipDecalOnHit, Variant.From(in SkipDecalOnHit));
		info.AddProperty(PropertyName.CanBreak, Variant.From(in CanBreak));
		info.AddProperty(PropertyName.UseOverrideMaterial, Variant.From(in UseOverrideMaterial));
		info.AddProperty(PropertyName.OverrideMaterial, Variant.From(in OverrideMaterial));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.HitSound, out var value))
		{
			HitSound = value.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.DestroySelfOnHit, out var value2))
		{
			DestroySelfOnHit = value2.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.SkipDecalOnHit, out var value3))
		{
			SkipDecalOnHit = value3.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.CanBreak, out var value4))
		{
			CanBreak = value4.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.UseOverrideMaterial, out var value5))
		{
			UseOverrideMaterial = value5.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.OverrideMaterial, out var value6))
		{
			OverrideMaterial = value6.As<MaterialConfig>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.PickaxeHittableComponent;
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
