using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[ScriptPath("res://scripts/gameplay/interaction/interactables/InteractableBatteryComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class InteractableBatteryComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName TurnOff = "TurnOff";

		public static readonly StringName OnUpdate = "OnUpdate";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName Interactable = "Interactable";

		public static readonly StringName Duration = "Duration";

		public static readonly StringName Toggleable = "Toggleable";

		public static readonly StringName NodesToDisable = "NodesToDisable";

		public static readonly StringName TurnOffSound = "TurnOffSound";

		public static readonly StringName ToggleSound = "ToggleSound";

		public static readonly StringName _localTime = "_localTime";

		public static readonly StringName _wasTurnedOff = "_wasTurnedOff";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public InteractableComponent Interactable;

	[Export(PropertyHint.None, "")]
	public int Duration = 60;

	[Export(PropertyHint.None, "")]
	public bool Toggleable;

	[Export(PropertyHint.None, "")]
	public Node3D[] NodesToDisable;

	[Export(PropertyHint.None, "")]
	public AudioClip TurnOffSound;

	[Export(PropertyHint.None, "")]
	public AudioClip ToggleSound;

	private NetworkVarInt _currentDuration = new NetworkVarInt();

	private NetworkVarBool _isOn = new NetworkVarBool();

	private float _localTime;

	private bool _wasTurnedOff;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_currentDuration);
		Entity.NetworkComponent.RegisterVar(_isOn);
		_isOn.OnValueChanged += delegate(bool b)
		{
			Node3D[] nodesToDisable = NodesToDisable;
			for (int i = 0; i < nodesToDisable.Length; i++)
			{
				nodesToDisable[i].Visible = b;
			}
			Node3D entity = GetEntity<Node3D>();
			ToggleSound.Play(entity.GlobalPosition);
		};
		_currentDuration.OnValueChanged += delegate(int i)
		{
			if (!_wasTurnedOff && i >= Duration)
			{
				_wasTurnedOff = true;
				TurnOff();
			}
		};
	}

	public void OnStart()
	{
		if (!Toggleable)
		{
			return;
		}
		InteractableComponent interactable = Interactable;
		interactable.OnPrimaryAction = (Action<InteractionComponent, InteractableComponent>)Delegate.Combine(interactable.OnPrimaryAction, (Action<InteractionComponent, InteractableComponent>)delegate
		{
			if (Entity.NetworkComponent.HasAuthority() && _currentDuration.Value < Duration)
			{
				_isOn.Value = !_isOn.Value;
			}
		});
	}

	private void TurnOff()
	{
		Node3D[] nodesToDisable = NodesToDisable;
		for (int i = 0; i < nodesToDisable.Length; i++)
		{
			nodesToDisable[i].Visible = false;
		}
		Node3D entity = GetEntity<Node3D>();
		TurnOffSound.Play(entity.GlobalPosition);
	}

	public void OnUpdate(double delta)
	{
		if (Entity.NetworkComponent.HasAuthority() && GetEntity<Node3D>().Visible && (!Toggleable || _isOn.Value) && _currentDuration.Value < Duration)
		{
			_localTime += (float)delta;
			if (_localTime >= 1f)
			{
				_localTime -= 1f;
				_currentDuration.Value++;
			}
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
			new MethodInfo(MethodName.OnReady, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.TurnOff, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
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
		if (method == MethodName.TurnOff && args.Count == 0)
		{
			TurnOff();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnUpdate && args.Count == 1)
		{
			OnUpdate(VariantUtils.ConvertTo<double>(in args[0]));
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
		if (method == MethodName.TurnOff)
		{
			return true;
		}
		if (method == MethodName.OnUpdate)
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
		if (name == PropertyName.Duration)
		{
			Duration = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.Toggleable)
		{
			Toggleable = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.NodesToDisable)
		{
			NodesToDisable = VariantUtils.ConvertToSystemArrayOfGodotObject<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.TurnOffSound)
		{
			TurnOffSound = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.ToggleSound)
		{
			ToggleSound = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName._localTime)
		{
			_localTime = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._wasTurnedOff)
		{
			_wasTurnedOff = VariantUtils.ConvertTo<bool>(in value);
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
		if (name == PropertyName.Duration)
		{
			value = VariantUtils.CreateFrom(in Duration);
			return true;
		}
		if (name == PropertyName.Toggleable)
		{
			value = VariantUtils.CreateFrom(in Toggleable);
			return true;
		}
		if (name == PropertyName.NodesToDisable)
		{
			GodotObject[] nodesToDisable = NodesToDisable;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(nodesToDisable);
			return true;
		}
		if (name == PropertyName.TurnOffSound)
		{
			value = VariantUtils.CreateFrom(in TurnOffSound);
			return true;
		}
		if (name == PropertyName.ToggleSound)
		{
			value = VariantUtils.CreateFrom(in ToggleSound);
			return true;
		}
		if (name == PropertyName._localTime)
		{
			value = VariantUtils.CreateFrom(in _localTime);
			return true;
		}
		if (name == PropertyName._wasTurnedOff)
		{
			value = VariantUtils.CreateFrom(in _wasTurnedOff);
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
			new PropertyInfo(Variant.Type.Int, PropertyName.Duration, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.Toggleable, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Array, PropertyName.NodesToDisable, PropertyHint.TypeString, "24/34:Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.TurnOffSound, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ToggleSound, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName._localTime, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName._wasTurnedOff, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Interactable, Variant.From(in Interactable));
		info.AddProperty(PropertyName.Duration, Variant.From(in Duration));
		info.AddProperty(PropertyName.Toggleable, Variant.From(in Toggleable));
		StringName nodesToDisable = PropertyName.NodesToDisable;
		GodotObject[] nodesToDisable2 = NodesToDisable;
		info.AddProperty(nodesToDisable, Variant.CreateFrom(nodesToDisable2));
		info.AddProperty(PropertyName.TurnOffSound, Variant.From(in TurnOffSound));
		info.AddProperty(PropertyName.ToggleSound, Variant.From(in ToggleSound));
		info.AddProperty(PropertyName._localTime, Variant.From(in _localTime));
		info.AddProperty(PropertyName._wasTurnedOff, Variant.From(in _wasTurnedOff));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Interactable, out var value))
		{
			Interactable = value.As<InteractableComponent>();
		}
		if (info.TryGetProperty(PropertyName.Duration, out var value2))
		{
			Duration = value2.As<int>();
		}
		if (info.TryGetProperty(PropertyName.Toggleable, out var value3))
		{
			Toggleable = value3.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.NodesToDisable, out var value4))
		{
			NodesToDisable = value4.AsGodotObjectArray<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.TurnOffSound, out var value5))
		{
			TurnOffSound = value5.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.ToggleSound, out var value6))
		{
			ToggleSound = value6.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName._localTime, out var value7))
		{
			_localTime = value7.As<float>();
		}
		if (info.TryGetProperty(PropertyName._wasTurnedOff, out var value8))
		{
			_wasTurnedOff = value8.As<bool>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.InteractableBatteryComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public LifecycleUpdateType GetUpdateType()
	{
		return LifecycleUpdateType.Update;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ProcessNotification(int what)
	{
		LifecycleHelper.ProcessNotification(this, this, what);
	}
}
