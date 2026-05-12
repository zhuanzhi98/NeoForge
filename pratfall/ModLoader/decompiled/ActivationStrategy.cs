using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/activations/ActivationStrategy.cs")]
public abstract class ActivationStrategy : Resource
{
	public new class MethodName : Resource.MethodName
	{
		public static readonly StringName Cleanup = "Cleanup";

		public static readonly StringName CallActivate = "CallActivate";

		public static readonly StringName OnCleanup = "OnCleanup";
	}

	public new class PropertyName : Resource.PropertyName
	{
		public static readonly StringName ActivationDelay = "ActivationDelay";
	}

	public new class SignalName : Resource.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public float ActivationDelay = -1f;

	public Action<IEntity, ActivationStrategy> OnActivate;

	protected IEntity Entity;

	public void Setup(IEntity entity, IComponent component)
	{
		Entity = entity;
		OnSetup(component);
	}

	public void Cleanup()
	{
		OnCleanup();
	}

	protected void CallActivate()
	{
		if (ActivationDelay < 0f)
		{
			OnActivate?.Invoke(Entity, this);
			return;
		}
		WaitJob.Create(delegate
		{
			if (Entity.IsEntityValid())
			{
				OnActivate?.Invoke(Entity, this);
			}
		}, ActivationDelay);
	}

	protected virtual void OnSetup(IComponent component)
	{
	}

	protected virtual void OnCleanup()
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(3)
		{
			new MethodInfo(MethodName.Cleanup, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.CallActivate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnCleanup, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.Cleanup && args.Count == 0)
		{
			Cleanup();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.CallActivate && args.Count == 0)
		{
			CallActivate();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnCleanup && args.Count == 0)
		{
			OnCleanup();
			ret = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName.Cleanup)
		{
			return true;
		}
		if (method == MethodName.CallActivate)
		{
			return true;
		}
		if (method == MethodName.OnCleanup)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.ActivationDelay)
		{
			ActivationDelay = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.ActivationDelay)
		{
			value = VariantUtils.CreateFrom(in ActivationDelay);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, PropertyName.ActivationDelay, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.ActivationDelay, Variant.From(in ActivationDelay));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.ActivationDelay, out var value))
		{
			ActivationDelay = value.As<float>();
		}
	}
}
