using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/EnableInteractableOnDugOut.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class EnableInteractableOnDugOut : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName IsDugOut = "IsDugOut";

		public static readonly StringName DigOut = "DigOut";

		public static readonly StringName UpdateDugOutState = "UpdateDugOutState";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName Interactable = "Interactable";

		public static readonly StringName MarkDeadForProceduralSpawn = "MarkDeadForProceduralSpawn";

		public static readonly StringName DisableNodesOnDugOut = "DisableNodesOnDugOut";

		public static readonly StringName DugOutSound = "DugOutSound";

		public static readonly StringName DisableDigOut = "DisableDigOut";

		public static readonly StringName _isRegisteredToVoxelChanged = "_isRegisteredToVoxelChanged";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public InteractableComponent Interactable;

	[Export(PropertyHint.None, "")]
	public bool MarkDeadForProceduralSpawn = true;

	[Export(PropertyHint.None, "")]
	public Node3D[] DisableNodesOnDugOut;

	[Export(PropertyHint.None, "")]
	public AudioClip DugOutSound;

	[Export(PropertyHint.None, "")]
	public bool DisableDigOut;

	private bool _isRegisteredToVoxelChanged;

	private readonly NetworkVarBool _isDugOut = new NetworkVarBool();

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_isDugOut);
		_isDugOut.OnValueChanged += delegate
		{
			if (this.IsValid())
			{
				UpdateDugOutState();
			}
		};
	}

	public void OnStart()
	{
		RigidBody3D root = GetEntity<RigidBody3D>();
		Vector3I pos = root.GlobalPosition.RoundToVector3I();
		if (ProceduralCaveComponent.Instance.IsValid() && ProceduralCaveComponent.Instance.VoxelField != null)
		{
			_isRegisteredToVoxelChanged = true;
			ProceduralCaveComponent.Instance.VoxelField.AddVoxelChangedNotification(pos, 1, OnVoxelChanged);
		}
		if (!Entity.PickaxeHittableComponent.IsValid())
		{
			return;
		}
		PickaxeHittableComponent pickaxeHittableComponent = Entity.PickaxeHittableComponent;
		pickaxeHittableComponent.OnHit = (Action<Vector3, IEntity>)Delegate.Combine(pickaxeHittableComponent.OnHit, (Action<Vector3, IEntity>)delegate
		{
			if (!_isDugOut)
			{
				if (IsDugOut())
				{
					_isDugOut.Value = true;
				}
				if (root.IsValid())
				{
					DigOut(checkForAuth: false);
				}
			}
		});
	}

	public void OnDestroy()
	{
		if (ProceduralCaveComponent.Instance.IsValid() && ProceduralCaveComponent.Instance.VoxelField != null && _isRegisteredToVoxelChanged)
		{
			_isRegisteredToVoxelChanged = false;
			ProceduralCaveComponent.Instance.VoxelField.RemoveVoxelChangedNotification(OnVoxelChanged);
		}
	}

	private bool IsDugOut()
	{
		Vector3I vector3I = GetEntity<RigidBody3D>().GlobalPosition.RoundToVector3I();
		return ProceduralCaveComponent.Instance.VoxelField.GetVoxelAtWorldPosition(vector3I).density > 0f;
	}

	private void DigOut(bool checkForAuth)
	{
		if (DisableDigOut || !ProceduralCaveComponent.Instance.IsValid() || ProceduralCaveComponent.Instance.VoxelField == null)
		{
			return;
		}
		RigidBody3D entity = GetEntity<RigidBody3D>();
		if (!checkForAuth || LevelManager.Instance.NetworkComponent.HasAuthority())
		{
			VoxelData voxelAtWorldPosition = ProceduralCaveComponent.Instance.VoxelField.GetVoxelAtWorldPosition(entity.GlobalPosition);
			Vector3 normal = ProceduralCaveComponent.Instance.VoxelField.VoxelNormalFunction(entity.GlobalPosition.X, entity.GlobalPosition.Y, entity.GlobalPosition.Z);
			if (normal.IsZeroApprox())
			{
				normal = Vector3.Up;
			}
			ExplosionManager.Instance.DoShovel(entity.GlobalPosition, normal, voxelAtWorldPosition.materialId, 1f, spawnChunk: false);
		}
	}

	private void UpdateDugOutState()
	{
		if (!_isDugOut)
		{
			return;
		}
		DigOut(checkForAuth: true);
		RigidBody3D entity = GetEntity<RigidBody3D>();
		entity.Freeze = false;
		DugOutSound.Play(entity.GlobalPosition);
		if (ProceduralCaveComponent.Instance.IsValid() && ProceduralCaveComponent.Instance.VoxelField != null)
		{
			ProceduralCaveComponent.Instance.VoxelField.RemoveVoxelChangedNotification(OnVoxelChanged);
		}
		Interactable.IsInteractable = true;
		if (MarkDeadForProceduralSpawn)
		{
			Entity.ChunkEntityComponent.MarkDead();
		}
		if (DisableNodesOnDugOut != null)
		{
			Node3D[] disableNodesOnDugOut = DisableNodesOnDugOut;
			for (int i = 0; i < disableNodesOnDugOut.Length; i++)
			{
				disableNodesOnDugOut[i].Visible = false;
			}
		}
		if (Entity.ChunkEntityComponent.IsValid())
		{
			Entity.ChunkEntityComponent.UnRegister();
		}
	}

	private void OnVoxelChanged(Vector3 pos, VoxelData value)
	{
		if (Entity.NetworkComponent.HasAuthority() && !_isDugOut && IsDugOut())
		{
			_isDugOut.Value = true;
		}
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
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.IsDugOut, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.DigOut, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "checkForAuth", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.UpdateDugOutState, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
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
		if (method == MethodName.IsDugOut && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<bool>(IsDugOut());
			return true;
		}
		if (method == MethodName.DigOut && args.Count == 1)
		{
			DigOut(VariantUtils.ConvertTo<bool>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UpdateDugOutState && args.Count == 0)
		{
			UpdateDugOutState();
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
		if (method == MethodName.IsDugOut)
		{
			return true;
		}
		if (method == MethodName.DigOut)
		{
			return true;
		}
		if (method == MethodName.UpdateDugOutState)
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
		if (name == PropertyName.MarkDeadForProceduralSpawn)
		{
			MarkDeadForProceduralSpawn = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.DisableNodesOnDugOut)
		{
			DisableNodesOnDugOut = VariantUtils.ConvertToSystemArrayOfGodotObject<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.DugOutSound)
		{
			DugOutSound = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.DisableDigOut)
		{
			DisableDigOut = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._isRegisteredToVoxelChanged)
		{
			_isRegisteredToVoxelChanged = VariantUtils.ConvertTo<bool>(in value);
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
		if (name == PropertyName.MarkDeadForProceduralSpawn)
		{
			value = VariantUtils.CreateFrom(in MarkDeadForProceduralSpawn);
			return true;
		}
		if (name == PropertyName.DisableNodesOnDugOut)
		{
			GodotObject[] disableNodesOnDugOut = DisableNodesOnDugOut;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(disableNodesOnDugOut);
			return true;
		}
		if (name == PropertyName.DugOutSound)
		{
			value = VariantUtils.CreateFrom(in DugOutSound);
			return true;
		}
		if (name == PropertyName.DisableDigOut)
		{
			value = VariantUtils.CreateFrom(in DisableDigOut);
			return true;
		}
		if (name == PropertyName._isRegisteredToVoxelChanged)
		{
			value = VariantUtils.CreateFrom(in _isRegisteredToVoxelChanged);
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
			new PropertyInfo(Variant.Type.Bool, PropertyName.MarkDeadForProceduralSpawn, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Array, PropertyName.DisableNodesOnDugOut, PropertyHint.TypeString, "24/34:Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.DugOutSound, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.DisableDigOut, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName._isRegisteredToVoxelChanged, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Interactable, Variant.From(in Interactable));
		info.AddProperty(PropertyName.MarkDeadForProceduralSpawn, Variant.From(in MarkDeadForProceduralSpawn));
		StringName disableNodesOnDugOut = PropertyName.DisableNodesOnDugOut;
		GodotObject[] disableNodesOnDugOut2 = DisableNodesOnDugOut;
		info.AddProperty(disableNodesOnDugOut, Variant.CreateFrom(disableNodesOnDugOut2));
		info.AddProperty(PropertyName.DugOutSound, Variant.From(in DugOutSound));
		info.AddProperty(PropertyName.DisableDigOut, Variant.From(in DisableDigOut));
		info.AddProperty(PropertyName._isRegisteredToVoxelChanged, Variant.From(in _isRegisteredToVoxelChanged));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Interactable, out var value))
		{
			Interactable = value.As<InteractableComponent>();
		}
		if (info.TryGetProperty(PropertyName.MarkDeadForProceduralSpawn, out var value2))
		{
			MarkDeadForProceduralSpawn = value2.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.DisableNodesOnDugOut, out var value3))
		{
			DisableNodesOnDugOut = value3.AsGodotObjectArray<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.DugOutSound, out var value4))
		{
			DugOutSound = value4.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.DisableDigOut, out var value5))
		{
			DisableDigOut = value5.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._isRegisteredToVoxelChanged, out var value6))
		{
			_isRegisteredToVoxelChanged = value6.As<bool>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.EnableInteractableOnDugOut;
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
