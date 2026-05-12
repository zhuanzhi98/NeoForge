using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/interaction/interactables/GenerateBlobOnContactComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class GenerateBlobOnContactComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName Activate = "Activate";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName GenerateBlob = "GenerateBlob";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName Interactable = "Interactable";

		public static readonly StringName Radius = "Radius";

		public static readonly StringName BlobMesh = "BlobMesh";

		public static readonly StringName Particles3D = "Particles3D";

		public static readonly StringName _isActive = "_isActive";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public InteractableComponent Interactable;

	[Export(PropertyHint.None, "")]
	public float Radius = 1f;

	[Export(PropertyHint.None, "")]
	public MeshInstance3D BlobMesh;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D Particles3D;

	public NetworkVarByte MaterialId = new NetworkVarByte(0);

	private bool _isActive;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(MaterialId);
	}

	public void OnStart()
	{
		ContactListenerComponent contactListenerComponent = Entity.ContactListenerComponent;
		contactListenerComponent.OnNewContact = (Action<PhysicsContact>)Delegate.Combine(contactListenerComponent.OnNewContact, new Action<PhysicsContact>(OnNewContact));
		InteractableComponent interactable = Interactable;
		interactable.OnDropped = (Action<InteractableComponent, InteractableHolderComponent, bool>)Delegate.Combine(interactable.OnDropped, (Action<InteractableComponent, InteractableHolderComponent, bool>)delegate(InteractableComponent component, InteractableHolderComponent interactableComponent, bool wasThrown)
		{
			if (wasThrown)
			{
				Interactable.IsInteractable = false;
				Activate();
			}
		});
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
		MaterialConfig materialForId = ProceduralCaveComponent.Instance.GetMaterialForId(MaterialId.Value);
		StandardMaterial3D standardMaterial3D = (StandardMaterial3D)BlobMesh.GetSurfaceOverrideMaterial(0).Duplicate();
		standardMaterial3D.AlbedoColor = materialForId.ParticleColor;
		BlobMesh.SetSurfaceOverrideMaterial(0, standardMaterial3D);
		Mesh drawPassMesh = Particles3D.GetDrawPassMesh(0);
		StandardMaterial3D standardMaterial3D2 = (StandardMaterial3D)drawPassMesh.SurfaceGetMaterial(0).Duplicate();
		standardMaterial3D2.AlbedoColor = materialForId.ParticleColor;
		drawPassMesh.SurfaceSetMaterial(0, standardMaterial3D2);
	}

	public void Activate()
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			_isActive = true;
		}
	}

	public void OnDestroy()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 113)
		{
			GenerateBlob(eventData.GetEvent<NetworkEvent<Vector3>>().Value);
		}
	}

	private void OnNewContact(PhysicsContact contact)
	{
		if (_isActive && this.IsValid() && Entity.NetworkComponent.HasAuthority())
		{
			GenerateBlob(contact.Position);
			Entity.NetworkComponent.SendEvent(113, new NetworkEvent<Vector3>(contact.Position), NetworkMessageSendOption.Reliable, "Constants.EventIdExplode");
			GetEntity<Node3D>().QueueFree();
		}
	}

	private void GenerateBlob(Vector3 pos)
	{
		if (ProceduralCaveComponent.Instance.IsValid() && ProceduralCaveComponent.Instance.VoxelField != null)
		{
			MaterialConfig materialForId = ProceduralCaveComponent.Instance.GetMaterialForId(MaterialId.Value);
			ProceduralCaveComponent.Instance.VoxelField.AddSphere(pos, Radius, materialForId, cut: false, null, isSetup: false, null, useCustomGameSettings: false);
		}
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
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.Activate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GenerateBlob, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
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
		if (method == MethodName.Activate && args.Count == 0)
		{
			Activate();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnDestroy && args.Count == 0)
		{
			OnDestroy();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GenerateBlob && args.Count == 1)
		{
			GenerateBlob(VariantUtils.ConvertTo<Vector3>(in args[0]));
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
		if (method == MethodName.Activate)
		{
			return true;
		}
		if (method == MethodName.OnDestroy)
		{
			return true;
		}
		if (method == MethodName.GenerateBlob)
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
		if (name == PropertyName.Radius)
		{
			Radius = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.BlobMesh)
		{
			BlobMesh = VariantUtils.ConvertTo<MeshInstance3D>(in value);
			return true;
		}
		if (name == PropertyName.Particles3D)
		{
			Particles3D = VariantUtils.ConvertTo<GpuParticles3D>(in value);
			return true;
		}
		if (name == PropertyName._isActive)
		{
			_isActive = VariantUtils.ConvertTo<bool>(in value);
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
		if (name == PropertyName.Radius)
		{
			value = VariantUtils.CreateFrom(in Radius);
			return true;
		}
		if (name == PropertyName.BlobMesh)
		{
			value = VariantUtils.CreateFrom(in BlobMesh);
			return true;
		}
		if (name == PropertyName.Particles3D)
		{
			value = VariantUtils.CreateFrom(in Particles3D);
			return true;
		}
		if (name == PropertyName._isActive)
		{
			value = VariantUtils.CreateFrom(in _isActive);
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
			new PropertyInfo(Variant.Type.Float, PropertyName.Radius, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.BlobMesh, PropertyHint.NodeType, "MeshInstance3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Particles3D, PropertyHint.NodeType, "GPUParticles3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName._isActive, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Interactable, Variant.From(in Interactable));
		info.AddProperty(PropertyName.Radius, Variant.From(in Radius));
		info.AddProperty(PropertyName.BlobMesh, Variant.From(in BlobMesh));
		info.AddProperty(PropertyName.Particles3D, Variant.From(in Particles3D));
		info.AddProperty(PropertyName._isActive, Variant.From(in _isActive));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Interactable, out var value))
		{
			Interactable = value.As<InteractableComponent>();
		}
		if (info.TryGetProperty(PropertyName.Radius, out var value2))
		{
			Radius = value2.As<float>();
		}
		if (info.TryGetProperty(PropertyName.BlobMesh, out var value3))
		{
			BlobMesh = value3.As<MeshInstance3D>();
		}
		if (info.TryGetProperty(PropertyName.Particles3D, out var value4))
		{
			Particles3D = value4.As<GpuParticles3D>();
		}
		if (info.TryGetProperty(PropertyName._isActive, out var value5))
		{
			_isActive = value5.As<bool>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.GenerateBlobOnContactComponent;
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
