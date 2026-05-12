using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/DeathComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class DeathComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName OnMissionStart = "OnMissionStart";

		public static readonly StringName OnMissionEnd = "OnMissionEnd";

		public static readonly StringName Kill = "Kill";

		public static readonly StringName Resurrect = "Resurrect";

		public static readonly StringName IsDead = "IsDead";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName CanDie = "CanDie";

		public static readonly StringName CanResurrect = "CanResurrect";

		public static readonly StringName IsNetworked = "IsNetworked";

		public static readonly StringName DeathClip = "DeathClip";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[ExportGroup("Settings", "")]
	[Export(PropertyHint.None, "")]
	public bool CanDie = true;

	[Export(PropertyHint.None, "")]
	public bool CanResurrect = true;

	[Export(PropertyHint.None, "")]
	public bool IsNetworked = true;

	[Export(PropertyHint.None, "")]
	public AudioClip DeathClip;

	public Action OnDeath;

	public Action OnResurrect;

	private readonly NetworkVarBool _isDead = new NetworkVarBool();

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		if (IsNetworked)
		{
			Entity.NetworkComponent.RegisterVar(_isDead);
		}
		_isDead.OnValueChanged += delegate(bool newValue)
		{
			if (newValue)
			{
				Node3D entity = GetEntity<Node3D>();
				DeathClip.Play(entity.GlobalPosition);
				OnDeath?.Invoke();
			}
			else
			{
				OnResurrect?.Invoke();
			}
		};
	}

	private void OnMissionStart()
	{
		if (IsDead() && (!IsNetworked || Entity.NetworkComponent.HasAuthority()))
		{
			Resurrect();
		}
	}

	private void OnMissionEnd(bool obj)
	{
		if (IsDead() && (!IsNetworked || Entity.NetworkComponent.HasAuthority()))
		{
			Resurrect();
		}
	}

	public void Kill()
	{
		if (!_isDead.Value && CanDie)
		{
			_isDead.Value = true;
		}
	}

	public void Resurrect()
	{
		if (_isDead.Value && CanResurrect)
		{
			_isDead.Value = false;
		}
	}

	public bool IsDead()
	{
		return _isDead.Value;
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
			new MethodInfo(MethodName.OnMissionStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnMissionEnd, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "obj", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.Kill, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.Resurrect, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.IsDead, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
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
		if (method == MethodName.OnMissionStart && args.Count == 0)
		{
			OnMissionStart();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnMissionEnd && args.Count == 1)
		{
			OnMissionEnd(VariantUtils.ConvertTo<bool>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.Kill && args.Count == 0)
		{
			Kill();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.Resurrect && args.Count == 0)
		{
			Resurrect();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.IsDead && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<bool>(IsDead());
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
		if (method == MethodName.OnMissionStart)
		{
			return true;
		}
		if (method == MethodName.OnMissionEnd)
		{
			return true;
		}
		if (method == MethodName.Kill)
		{
			return true;
		}
		if (method == MethodName.Resurrect)
		{
			return true;
		}
		if (method == MethodName.IsDead)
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
		if (name == PropertyName.CanDie)
		{
			CanDie = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.CanResurrect)
		{
			CanResurrect = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.IsNetworked)
		{
			IsNetworked = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.DeathClip)
		{
			DeathClip = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.CanDie)
		{
			value = VariantUtils.CreateFrom(in CanDie);
			return true;
		}
		if (name == PropertyName.CanResurrect)
		{
			value = VariantUtils.CreateFrom(in CanResurrect);
			return true;
		}
		if (name == PropertyName.IsNetworked)
		{
			value = VariantUtils.CreateFrom(in IsNetworked);
			return true;
		}
		if (name == PropertyName.DeathClip)
		{
			value = VariantUtils.CreateFrom(in DeathClip);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Nil, "Settings", PropertyHint.None, "", PropertyUsageFlags.Group, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.CanDie, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.CanResurrect, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.IsNetworked, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.DeathClip, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.CanDie, Variant.From(in CanDie));
		info.AddProperty(PropertyName.CanResurrect, Variant.From(in CanResurrect));
		info.AddProperty(PropertyName.IsNetworked, Variant.From(in IsNetworked));
		info.AddProperty(PropertyName.DeathClip, Variant.From(in DeathClip));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.CanDie, out var value))
		{
			CanDie = value.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.CanResurrect, out var value2))
		{
			CanResurrect = value2.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.IsNetworked, out var value3))
		{
			IsNetworked = value3.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.DeathClip, out var value4))
		{
			DeathClip = value4.As<AudioClip>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.DeathComponent;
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
