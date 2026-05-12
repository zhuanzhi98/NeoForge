using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/interaction/interactables/InteractableGravityModifierComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class InteractableGravityModifierComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName OnUpdate = "OnUpdate";

		public static readonly StringName ClearGravity = "ClearGravity";

		public static readonly StringName OnDestroy = "OnDestroy";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName Interactable = "Interactable";

		public static readonly StringName Duration = "Duration";

		public static readonly StringName Gravity = "Gravity";

		public static readonly StringName NodesToScale = "NodesToScale";

		public static readonly StringName Scale = "Scale";

		public static readonly StringName SoundPlayer = "SoundPlayer";

		public static readonly StringName _lastAffectedPlayer = "_lastAffectedPlayer";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public InteractableComponent Interactable;

	[Export(PropertyHint.None, "")]
	public float Duration = 5f;

	[Export(PropertyHint.None, "")]
	public float Gravity = -0.3f;

	[Export(PropertyHint.None, "")]
	public Node3D[] NodesToScale;

	[Export(PropertyHint.None, "")]
	public Vector3 Scale;

	[Export(PropertyHint.None, "")]
	public AudioStreamPlayer3D SoundPlayer;

	private NetworkVarFloat _currentDuration = new NetworkVarFloat();

	private NetworkVarBool _isActive = new NetworkVarBool();

	private Player _lastAffectedPlayer;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_currentDuration);
		Entity.NetworkComponent.RegisterVar(_isActive);
		_currentDuration.OnValueChanged += delegate(float f)
		{
			if (this.IsValid())
			{
				Node3D[] nodesToScale = NodesToScale;
				foreach (Node3D node3D in nodesToScale)
				{
					if (node3D.IsValid())
					{
						Vector3 scale = Scale * Mathf.Lerp(1f, 0f, Mathf.Clamp(f / Duration, 0f, 1f));
						scale.X = Mathf.Max(scale.X, 0.01f);
						scale.Y = Mathf.Max(scale.X, 0.01f);
						scale.Z = Mathf.Max(scale.X, 0.01f);
						node3D.Scale = scale;
					}
				}
			}
		};
		_isActive.OnValueChanged += delegate(bool b)
		{
			if (this.IsValid())
			{
				if (SoundPlayer.IsValid())
				{
					if (b)
					{
						if (!SoundPlayer.IsPlaying())
						{
							SoundPlayer.Play();
						}
					}
					else if (SoundPlayer.IsPlaying())
					{
						SoundPlayer.Stop();
					}
				}
				if (Entity.NetworkComponent.HasAuthority() && Interactable.IsValid() && Interactable.CurrentInteractableHolder.IsValid())
				{
					Player entity = Interactable.CurrentInteractableHolder.GetEntity<Player>();
					if (entity.IsValid() && entity.NetworkComponent.HasAuthority())
					{
						if (b)
						{
							entity.GravityScale = Gravity;
							_lastAffectedPlayer = entity;
						}
						else
						{
							entity.GravityScale = 1f;
							_lastAffectedPlayer = null;
						}
					}
				}
			}
		};
		InteractableComponent interactable = Interactable;
		interactable.OnPickedUp = (Action<InteractableComponent, InteractableHolderComponent>)Delegate.Combine(interactable.OnPickedUp, (Action<InteractableComponent, InteractableHolderComponent>)delegate
		{
			if (this.IsValid() && Entity.NetworkComponent.HasAuthority())
			{
				_isActive.Value = true;
			}
		});
		InteractableComponent interactable2 = Interactable;
		interactable2.OnEnabled = (Action<InteractableComponent, InteractableHolderComponent>)Delegate.Combine(interactable2.OnEnabled, (Action<InteractableComponent, InteractableHolderComponent>)delegate
		{
			if (this.IsValid() && Entity.NetworkComponent.HasAuthority())
			{
				_isActive.Value = true;
			}
		});
		InteractableComponent interactable3 = Interactable;
		interactable3.OnDropped = (Action<InteractableComponent, InteractableHolderComponent, bool>)Delegate.Combine(interactable3.OnDropped, (Action<InteractableComponent, InteractableHolderComponent, bool>)delegate
		{
			if (this.IsValid())
			{
				if (Entity.NetworkComponent.HasAuthority())
				{
					_isActive.Value = false;
				}
				ClearGravity();
			}
		});
		InteractableComponent interactable4 = Interactable;
		interactable4.OnDisabled = (Action<InteractableComponent, InteractableHolderComponent>)Delegate.Combine(interactable4.OnDisabled, (Action<InteractableComponent, InteractableHolderComponent>)delegate
		{
			if (this.IsValid() && Entity.NetworkComponent.HasAuthority())
			{
				_isActive.Value = false;
			}
		});
	}

	public void OnUpdate(double delta)
	{
		if (Entity.NetworkComponent.HasAuthority() && _isActive.Value)
		{
			_currentDuration.Value += (float)delta;
			if (_currentDuration.Value >= Duration)
			{
				_isActive.Value = false;
				GetEntity<RigidBody3D>().QueueFree();
			}
		}
	}

	private void ClearGravity()
	{
		if (_lastAffectedPlayer.IsValid())
		{
			if (_lastAffectedPlayer.NetworkComponent.HasAuthority())
			{
				_lastAffectedPlayer.GravityScale = 1f;
			}
			_lastAffectedPlayer = null;
		}
	}

	public void OnDestroy()
	{
		ClearGravity();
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
			new MethodInfo(MethodName.OnUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.ClearGravity, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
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
		if (method == MethodName.OnUpdate && args.Count == 1)
		{
			OnUpdate(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ClearGravity && args.Count == 0)
		{
			ClearGravity();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnDestroy && args.Count == 0)
		{
			OnDestroy();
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
		if (method == MethodName.OnUpdate)
		{
			return true;
		}
		if (method == MethodName.ClearGravity)
		{
			return true;
		}
		if (method == MethodName.OnDestroy)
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
			Duration = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.Gravity)
		{
			Gravity = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.NodesToScale)
		{
			NodesToScale = VariantUtils.ConvertToSystemArrayOfGodotObject<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.Scale)
		{
			Scale = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == PropertyName.SoundPlayer)
		{
			SoundPlayer = VariantUtils.ConvertTo<AudioStreamPlayer3D>(in value);
			return true;
		}
		if (name == PropertyName._lastAffectedPlayer)
		{
			_lastAffectedPlayer = VariantUtils.ConvertTo<Player>(in value);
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
		if (name == PropertyName.Gravity)
		{
			value = VariantUtils.CreateFrom(in Gravity);
			return true;
		}
		if (name == PropertyName.NodesToScale)
		{
			GodotObject[] nodesToScale = NodesToScale;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(nodesToScale);
			return true;
		}
		if (name == PropertyName.Scale)
		{
			value = VariantUtils.CreateFrom(in Scale);
			return true;
		}
		if (name == PropertyName.SoundPlayer)
		{
			value = VariantUtils.CreateFrom(in SoundPlayer);
			return true;
		}
		if (name == PropertyName._lastAffectedPlayer)
		{
			value = VariantUtils.CreateFrom(in _lastAffectedPlayer);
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
			new PropertyInfo(Variant.Type.Float, PropertyName.Duration, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.Gravity, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Array, PropertyName.NodesToScale, PropertyHint.TypeString, "24/34:Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector3, PropertyName.Scale, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.SoundPlayer, PropertyHint.NodeType, "AudioStreamPlayer3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName._lastAffectedPlayer, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Interactable, Variant.From(in Interactable));
		info.AddProperty(PropertyName.Duration, Variant.From(in Duration));
		info.AddProperty(PropertyName.Gravity, Variant.From(in Gravity));
		StringName nodesToScale = PropertyName.NodesToScale;
		GodotObject[] nodesToScale2 = NodesToScale;
		info.AddProperty(nodesToScale, Variant.CreateFrom(nodesToScale2));
		info.AddProperty(PropertyName.Scale, Variant.From(in Scale));
		info.AddProperty(PropertyName.SoundPlayer, Variant.From(in SoundPlayer));
		info.AddProperty(PropertyName._lastAffectedPlayer, Variant.From(in _lastAffectedPlayer));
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
			Duration = value2.As<float>();
		}
		if (info.TryGetProperty(PropertyName.Gravity, out var value3))
		{
			Gravity = value3.As<float>();
		}
		if (info.TryGetProperty(PropertyName.NodesToScale, out var value4))
		{
			NodesToScale = value4.AsGodotObjectArray<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.Scale, out var value5))
		{
			Scale = value5.As<Vector3>();
		}
		if (info.TryGetProperty(PropertyName.SoundPlayer, out var value6))
		{
			SoundPlayer = value6.As<AudioStreamPlayer3D>();
		}
		if (info.TryGetProperty(PropertyName._lastAffectedPlayer, out var value7))
		{
			_lastAffectedPlayer = value7.As<Player>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.InteractableGravityModifierComponent;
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
