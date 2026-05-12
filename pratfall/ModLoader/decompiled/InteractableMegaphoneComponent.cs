using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[ScriptPath("res://scripts/gameplay/interaction/interactables/InteractableMegaphoneComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class InteractableMegaphoneComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName ClearAudioEffect = "ClearAudioEffect";

		public static readonly StringName SetAudioEffect = "SetAudioEffect";

		public static readonly StringName OnUpdate = "OnUpdate";

		public static readonly StringName OnDestroy = "OnDestroy";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName Interactable = "Interactable";

		public static readonly StringName IndicatorMesh = "IndicatorMesh";

		public static readonly StringName IndicatorColorActive = "IndicatorColorActive";

		public static readonly StringName IndicatorColorInactive = "IndicatorColorInactive";

		public static readonly StringName _lastAffectedPlayer = "_lastAffectedPlayer";

		public static readonly StringName _indicatorMaterial = "_indicatorMaterial";

		public static readonly StringName _isIndicating = "_isIndicating";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public InteractableComponent Interactable;

	[Export(PropertyHint.None, "")]
	public MeshInstance3D IndicatorMesh;

	[Export(PropertyHint.None, "")]
	public Color IndicatorColorActive = Colors.Red;

	[Export(PropertyHint.None, "")]
	public Color IndicatorColorInactive = Colors.Gray;

	private NetworkVarBool _isActive = new NetworkVarBool();

	private Player _lastAffectedPlayer;

	private StandardMaterial3D _indicatorMaterial;

	private bool _isIndicating;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		_indicatorMaterial = (StandardMaterial3D)IndicatorMesh.GetActiveMaterial(0).Duplicate();
		IndicatorMesh.SetSurfaceOverrideMaterial(0, _indicatorMaterial);
		Entity.NetworkComponent.RegisterVar(_isActive);
		_isActive.OnValueChanged += delegate(bool b)
		{
			if (this.IsValid() && Entity.NetworkComponent.HasAuthority() && Interactable.CurrentInteractableHolder.IsValid())
			{
				Player entity = Interactable.CurrentInteractableHolder.GetEntity<Player>();
				if (entity.NetworkComponent.HasAuthority())
				{
					if (b)
					{
						SetAudioEffect(entity, enabled: true);
						_lastAffectedPlayer = entity;
					}
					else
					{
						SetAudioEffect(entity, enabled: false);
						_lastAffectedPlayer = null;
					}
				}
			}
		};
		InteractableComponent interactable = Interactable;
		interactable.OnPickedUp = (Action<InteractableComponent, InteractableHolderComponent>)Delegate.Combine(interactable.OnPickedUp, (Action<InteractableComponent, InteractableHolderComponent>)delegate
		{
			if (Entity.NetworkComponent.HasAuthority())
			{
				_isActive.Value = true;
			}
		});
		InteractableComponent interactable2 = Interactable;
		interactable2.OnEnabled = (Action<InteractableComponent, InteractableHolderComponent>)Delegate.Combine(interactable2.OnEnabled, (Action<InteractableComponent, InteractableHolderComponent>)delegate
		{
			if (Entity.NetworkComponent.HasAuthority())
			{
				_isActive.Value = true;
			}
		});
		InteractableComponent interactable3 = Interactable;
		interactable3.OnDropped = (Action<InteractableComponent, InteractableHolderComponent, bool>)Delegate.Combine(interactable3.OnDropped, (Action<InteractableComponent, InteractableHolderComponent, bool>)delegate
		{
			if (Entity.NetworkComponent.HasAuthority())
			{
				_isActive.Value = false;
			}
			ClearAudioEffect();
		});
		InteractableComponent interactable4 = Interactable;
		interactable4.OnDisabled = (Action<InteractableComponent, InteractableHolderComponent>)Delegate.Combine(interactable4.OnDisabled, (Action<InteractableComponent, InteractableHolderComponent>)delegate
		{
			if (Entity.NetworkComponent.HasAuthority())
			{
				_isActive.Value = false;
			}
		});
	}

	private void ClearAudioEffect()
	{
		if (_lastAffectedPlayer.IsValid())
		{
			SetAudioEffect(_lastAffectedPlayer, enabled: false);
			_lastAffectedPlayer = null;
		}
	}

	private void SetAudioEffect(Player player, bool enabled)
	{
		if (player.IsValid() && player.NetworkComponent.IsValid() && player.NetworkVoicePlayerComponent.IsValid() && player.NetworkComponent.HasAuthority())
		{
			player.NetworkVoicePlayerComponent.SetMegaphoneActive(enabled);
		}
	}

	public void OnUpdate(double delta)
	{
		bool flag = false;
		if (Interactable.CurrentInteractableHolder.IsValid())
		{
			Player entity = Interactable.CurrentInteractableHolder.GetEntity<Player>();
			if (entity.IsValid() && entity.NetworkVoicePlayerComponent.HasVoiceData)
			{
				flag = true;
			}
		}
		if (_isIndicating != flag)
		{
			_isIndicating = flag;
			_indicatorMaterial.AlbedoColor = (flag ? IndicatorColorActive : IndicatorColorInactive);
		}
	}

	public void OnDestroy()
	{
		ClearAudioEffect();
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(6)
		{
			new MethodInfo(MethodName.OnReady, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ClearAudioEffect, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SetAudioEffect, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "player", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("RigidBody3D"), exported: false),
				new PropertyInfo(Variant.Type.Bool, "enabled", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.OnUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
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
		if (method == MethodName.ClearAudioEffect && args.Count == 0)
		{
			ClearAudioEffect();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetAudioEffect && args.Count == 2)
		{
			SetAudioEffect(VariantUtils.ConvertTo<Player>(in args[0]), VariantUtils.ConvertTo<bool>(in args[1]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnUpdate && args.Count == 1)
		{
			OnUpdate(VariantUtils.ConvertTo<double>(in args[0]));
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
		if (method == MethodName.ClearAudioEffect)
		{
			return true;
		}
		if (method == MethodName.SetAudioEffect)
		{
			return true;
		}
		if (method == MethodName.OnUpdate)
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
		if (name == PropertyName.IndicatorMesh)
		{
			IndicatorMesh = VariantUtils.ConvertTo<MeshInstance3D>(in value);
			return true;
		}
		if (name == PropertyName.IndicatorColorActive)
		{
			IndicatorColorActive = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == PropertyName.IndicatorColorInactive)
		{
			IndicatorColorInactive = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == PropertyName._lastAffectedPlayer)
		{
			_lastAffectedPlayer = VariantUtils.ConvertTo<Player>(in value);
			return true;
		}
		if (name == PropertyName._indicatorMaterial)
		{
			_indicatorMaterial = VariantUtils.ConvertTo<StandardMaterial3D>(in value);
			return true;
		}
		if (name == PropertyName._isIndicating)
		{
			_isIndicating = VariantUtils.ConvertTo<bool>(in value);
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
		if (name == PropertyName.IndicatorMesh)
		{
			value = VariantUtils.CreateFrom(in IndicatorMesh);
			return true;
		}
		if (name == PropertyName.IndicatorColorActive)
		{
			value = VariantUtils.CreateFrom(in IndicatorColorActive);
			return true;
		}
		if (name == PropertyName.IndicatorColorInactive)
		{
			value = VariantUtils.CreateFrom(in IndicatorColorInactive);
			return true;
		}
		if (name == PropertyName._lastAffectedPlayer)
		{
			value = VariantUtils.CreateFrom(in _lastAffectedPlayer);
			return true;
		}
		if (name == PropertyName._indicatorMaterial)
		{
			value = VariantUtils.CreateFrom(in _indicatorMaterial);
			return true;
		}
		if (name == PropertyName._isIndicating)
		{
			value = VariantUtils.CreateFrom(in _isIndicating);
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
			new PropertyInfo(Variant.Type.Object, PropertyName.IndicatorMesh, PropertyHint.NodeType, "MeshInstance3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Color, PropertyName.IndicatorColorActive, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Color, PropertyName.IndicatorColorInactive, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName._lastAffectedPlayer, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._indicatorMaterial, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName._isIndicating, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Interactable, Variant.From(in Interactable));
		info.AddProperty(PropertyName.IndicatorMesh, Variant.From(in IndicatorMesh));
		info.AddProperty(PropertyName.IndicatorColorActive, Variant.From(in IndicatorColorActive));
		info.AddProperty(PropertyName.IndicatorColorInactive, Variant.From(in IndicatorColorInactive));
		info.AddProperty(PropertyName._lastAffectedPlayer, Variant.From(in _lastAffectedPlayer));
		info.AddProperty(PropertyName._indicatorMaterial, Variant.From(in _indicatorMaterial));
		info.AddProperty(PropertyName._isIndicating, Variant.From(in _isIndicating));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Interactable, out var value))
		{
			Interactable = value.As<InteractableComponent>();
		}
		if (info.TryGetProperty(PropertyName.IndicatorMesh, out var value2))
		{
			IndicatorMesh = value2.As<MeshInstance3D>();
		}
		if (info.TryGetProperty(PropertyName.IndicatorColorActive, out var value3))
		{
			IndicatorColorActive = value3.As<Color>();
		}
		if (info.TryGetProperty(PropertyName.IndicatorColorInactive, out var value4))
		{
			IndicatorColorInactive = value4.As<Color>();
		}
		if (info.TryGetProperty(PropertyName._lastAffectedPlayer, out var value5))
		{
			_lastAffectedPlayer = value5.As<Player>();
		}
		if (info.TryGetProperty(PropertyName._indicatorMaterial, out var value6))
		{
			_indicatorMaterial = value6.As<StandardMaterial3D>();
		}
		if (info.TryGetProperty(PropertyName._isIndicating, out var value7))
		{
			_isIndicating = value7.As<bool>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.InteractableMegaphoneComponent;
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
