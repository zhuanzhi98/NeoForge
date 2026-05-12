using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/PlayerCrownComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class PlayerCrownComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName OnNodesHiddenLocally = "OnNodesHiddenLocally";

		public static readonly StringName UpdateCrownVisibility = "UpdateCrownVisibility";

		public static readonly StringName OnRagdollChanged = "OnRagdollChanged";

		public static readonly StringName TakeCrown = "TakeCrown";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName CrownVisual = "CrownVisual";

		public static readonly StringName FakeCrownVisual = "FakeCrownVisual";

		public static readonly StringName CrownScene = "CrownScene";

		public static readonly StringName PickupLocalCrownSound = "PickupLocalCrownSound";

		public static readonly StringName PickupNonLocalCrownSound = "PickupNonLocalCrownSound";

		public static readonly StringName DropLocalCrownSound = "DropLocalCrownSound";

		public static readonly StringName DropNonLocalCrownSound = "DropNonLocalCrownSound";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public Node3D CrownVisual;

	[Export(PropertyHint.None, "")]
	public Node3D FakeCrownVisual;

	[Export(PropertyHint.None, "")]
	public PackedScene CrownScene;

	[Export(PropertyHint.None, "")]
	public AudioClip PickupLocalCrownSound;

	[Export(PropertyHint.None, "")]
	public AudioClip PickupNonLocalCrownSound;

	[Export(PropertyHint.None, "")]
	public AudioClip DropLocalCrownSound;

	[Export(PropertyHint.None, "")]
	public AudioClip DropNonLocalCrownSound;

	private NetworkVarBool _hasCrown = new NetworkVarBool();

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_hasCrown);
		_hasCrown.OnValueChanged += delegate(bool b)
		{
			if (b)
			{
				Node3D entity = GetEntity<Node3D>();
				if (Entity.NetworkComponent.HasAuthority())
				{
					PickupLocalCrownSound.Play(entity.GlobalPosition);
				}
				else
				{
					PickupNonLocalCrownSound.Play(entity.GlobalPosition);
				}
			}
			else
			{
				Node3D entity2 = GetEntity<Node3D>();
				if (Entity.NetworkComponent.HasAuthority())
				{
					DropLocalCrownSound.Play(entity2.GlobalPosition);
				}
				else
				{
					DropNonLocalCrownSound.Play(entity2.GlobalPosition);
				}
			}
			UpdateCrownVisibility();
		};
	}

	public void OnStart()
	{
		RagdollComponent ragdollComponent = Entity.RagdollComponent;
		ragdollComponent.OnRagdollChanged = (Action<bool>)Delegate.Combine(ragdollComponent.OnRagdollChanged, new Action<bool>(OnRagdollChanged));
		Player entity = GetEntity<Player>();
		entity.OnNodesHiddenLocally = (Action<bool>)Delegate.Combine(entity.OnNodesHiddenLocally, new Action<bool>(OnNodesHiddenLocally));
	}

	public void OnDestroy()
	{
		Player entity = GetEntity<Player>();
		entity.OnNodesHiddenLocally = (Action<bool>)Delegate.Remove(entity.OnNodesHiddenLocally, new Action<bool>(OnNodesHiddenLocally));
		RagdollComponent ragdollComponent = Entity.RagdollComponent;
		ragdollComponent.OnRagdollChanged = (Action<bool>)Delegate.Remove(ragdollComponent.OnRagdollChanged, new Action<bool>(OnRagdollChanged));
	}

	private void OnNodesHiddenLocally(bool obj)
	{
		UpdateCrownVisibility();
	}

	private void UpdateCrownVisibility()
	{
		CrownVisual.Visible = _hasCrown.Value;
		if (Entity.NetworkComponent.HasAuthority())
		{
			if (!_hasCrown.Value)
			{
				FakeCrownVisual.Visible = false;
				return;
			}
			Player entity = GetEntity<Player>();
			FakeCrownVisual.Visible = entity.NodesHiddenLocallyVisiblity;
			CrownVisual.Visible = !FakeCrownVisual.Visible;
		}
	}

	private void OnRagdollChanged(bool obj)
	{
		if (obj && _hasCrown.Value && Entity.NetworkComponent.HasAuthority())
		{
			_hasCrown.Value = false;
			RigidBody3D obj2 = Network.ComponentManager.SpawnNetworkPrefab(CrownScene).RootNode as RigidBody3D;
			obj2.GlobalPosition = CrownVisual.GlobalPosition;
			obj2.GlobalRotation = CrownVisual.GlobalRotation;
		}
	}

	public void TakeCrown()
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			_hasCrown.Value = true;
		}
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(8)
		{
			new MethodInfo(MethodName.OnReady, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnNodesHiddenLocally, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "obj", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.UpdateCrownVisibility, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnRagdollChanged, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "obj", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.TakeCrown, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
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
		if (method == MethodName.OnDestroy && args.Count == 0)
		{
			OnDestroy();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnNodesHiddenLocally && args.Count == 1)
		{
			OnNodesHiddenLocally(VariantUtils.ConvertTo<bool>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UpdateCrownVisibility && args.Count == 0)
		{
			UpdateCrownVisibility();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnRagdollChanged && args.Count == 1)
		{
			OnRagdollChanged(VariantUtils.ConvertTo<bool>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.TakeCrown && args.Count == 0)
		{
			TakeCrown();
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
		if (method == MethodName.OnDestroy)
		{
			return true;
		}
		if (method == MethodName.OnNodesHiddenLocally)
		{
			return true;
		}
		if (method == MethodName.UpdateCrownVisibility)
		{
			return true;
		}
		if (method == MethodName.OnRagdollChanged)
		{
			return true;
		}
		if (method == MethodName.TakeCrown)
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
		if (name == PropertyName.CrownVisual)
		{
			CrownVisual = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.FakeCrownVisual)
		{
			FakeCrownVisual = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.CrownScene)
		{
			CrownScene = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.PickupLocalCrownSound)
		{
			PickupLocalCrownSound = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.PickupNonLocalCrownSound)
		{
			PickupNonLocalCrownSound = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.DropLocalCrownSound)
		{
			DropLocalCrownSound = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.DropNonLocalCrownSound)
		{
			DropNonLocalCrownSound = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.CrownVisual)
		{
			value = VariantUtils.CreateFrom(in CrownVisual);
			return true;
		}
		if (name == PropertyName.FakeCrownVisual)
		{
			value = VariantUtils.CreateFrom(in FakeCrownVisual);
			return true;
		}
		if (name == PropertyName.CrownScene)
		{
			value = VariantUtils.CreateFrom(in CrownScene);
			return true;
		}
		if (name == PropertyName.PickupLocalCrownSound)
		{
			value = VariantUtils.CreateFrom(in PickupLocalCrownSound);
			return true;
		}
		if (name == PropertyName.PickupNonLocalCrownSound)
		{
			value = VariantUtils.CreateFrom(in PickupNonLocalCrownSound);
			return true;
		}
		if (name == PropertyName.DropLocalCrownSound)
		{
			value = VariantUtils.CreateFrom(in DropLocalCrownSound);
			return true;
		}
		if (name == PropertyName.DropNonLocalCrownSound)
		{
			value = VariantUtils.CreateFrom(in DropNonLocalCrownSound);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.CrownVisual, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.FakeCrownVisual, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.CrownScene, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.PickupLocalCrownSound, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.PickupNonLocalCrownSound, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.DropLocalCrownSound, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.DropNonLocalCrownSound, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.CrownVisual, Variant.From(in CrownVisual));
		info.AddProperty(PropertyName.FakeCrownVisual, Variant.From(in FakeCrownVisual));
		info.AddProperty(PropertyName.CrownScene, Variant.From(in CrownScene));
		info.AddProperty(PropertyName.PickupLocalCrownSound, Variant.From(in PickupLocalCrownSound));
		info.AddProperty(PropertyName.PickupNonLocalCrownSound, Variant.From(in PickupNonLocalCrownSound));
		info.AddProperty(PropertyName.DropLocalCrownSound, Variant.From(in DropLocalCrownSound));
		info.AddProperty(PropertyName.DropNonLocalCrownSound, Variant.From(in DropNonLocalCrownSound));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.CrownVisual, out var value))
		{
			CrownVisual = value.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.FakeCrownVisual, out var value2))
		{
			FakeCrownVisual = value2.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.CrownScene, out var value3))
		{
			CrownScene = value3.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.PickupLocalCrownSound, out var value4))
		{
			PickupLocalCrownSound = value4.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.PickupNonLocalCrownSound, out var value5))
		{
			PickupNonLocalCrownSound = value5.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.DropLocalCrownSound, out var value6))
		{
			DropLocalCrownSound = value6.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.DropNonLocalCrownSound, out var value7))
		{
			DropNonLocalCrownSound = value7.As<AudioClip>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.PlayerCrownComponent;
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
