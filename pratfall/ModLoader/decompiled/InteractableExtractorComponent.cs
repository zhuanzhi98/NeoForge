using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/interaction/interactables/InteractableExtractorComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class InteractableExtractorComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName SpawnClods = "SpawnClods";

		public static readonly StringName SpawnClodsWithMaterial = "SpawnClodsWithMaterial";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName Interactable = "Interactable";

		public static readonly StringName ClodAmount = "ClodAmount";

		public static readonly StringName ThrowParticles = "ThrowParticles";

		public static readonly StringName DisappearParticles = "DisappearParticles";

		public static readonly StringName SpawnTransform = "SpawnTransform";

		public static readonly StringName ThrowClip = "ThrowClip";

		public static readonly StringName ThrowDelay = "ThrowDelay";

		public static readonly StringName ThrowPower = "ThrowPower";

		public static readonly StringName Spin = "Spin";

		public static readonly StringName RandomSpin = "RandomSpin";

		public static readonly StringName InitialDelay = "InitialDelay";

		public static readonly StringName DisappearDelay = "DisappearDelay";

		public static readonly StringName _isSpawningClods = "_isSpawningClods";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public InteractableComponent Interactable;

	[Export(PropertyHint.None, "")]
	public int ClodAmount = 3;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D ThrowParticles;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D DisappearParticles;

	[Export(PropertyHint.None, "")]
	public Node3D SpawnTransform;

	[Export(PropertyHint.None, "")]
	public AudioClip ThrowClip;

	[Export(PropertyHint.None, "")]
	public float ThrowDelay = 0.2f;

	[Export(PropertyHint.None, "")]
	public float ThrowPower = 10f;

	[Export(PropertyHint.None, "")]
	public Vector3 Spin = new Vector3(5f, 5f, 5f);

	[Export(PropertyHint.None, "")]
	public Vector3 RandomSpin = new Vector3(3f, 3f, 3f);

	[Export(PropertyHint.None, "")]
	public float InitialDelay = 1f;

	[Export(PropertyHint.None, "")]
	public float DisappearDelay = 1f;

	private bool _isSpawningClods;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		StickyComponent stickyComponent = Entity.StickyComponent;
		stickyComponent.OnStuck = (Action<StickyComponent>)Delegate.Combine(stickyComponent.OnStuck, (Action<StickyComponent>)delegate
		{
			if (Entity.NetworkComponent.HasAuthority())
			{
				Entity.NetworkComponent.CanChangeOwner = false;
				Interactable.IsInteractable = false;
				SpawnClods();
			}
		});
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	public void OnDestroy()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 146)
		{
			SpawnClods();
		}
	}

	private void SpawnClods()
	{
		if (_isSpawningClods)
		{
			return;
		}
		_isSpawningClods = true;
		if (Entity.NetworkComponent.HasAuthority())
		{
			Entity.NetworkComponent.SendEvent(146, default(NetworkEvent), NetworkMessageSendOption.Reliable, "Constants.EventIdTriggerExtractor");
			Vector3 globalPosition = GetEntity<Node3D>().GlobalPosition;
			Vector3 vector = ProceduralCaveComponent.Instance.VoxelField.VoxelNormalFunction(globalPosition.X, globalPosition.Y, globalPosition.Z);
			if (vector.IsZeroApprox())
			{
				vector = Vector3.Down;
			}
			ProceduralCaveComponent.Instance.VoxelField.RaycastMaterialId(globalPosition - vector * 0.1f, vector * 0.2f, out var materialId);
			MaterialConfig materialForId = ProceduralCaveComponent.Instance.GetMaterialForId(materialId);
			SpawnClodsWithMaterial(materialForId);
		}
		else
		{
			SpawnClodsWithMaterial(null);
		}
	}

	private void SpawnClodsWithMaterial(MaterialConfig material)
	{
		for (int i = 0; i < ClodAmount; i++)
		{
			int index = i;
			WaitJob.Create(delegate
			{
				if (ThrowParticles.IsValid())
				{
					ThrowParticles.Restart();
				}
				if (SpawnTransform.IsValid())
				{
					if (ThrowClip.IsValid())
					{
						ThrowClip.Play(SpawnTransform.GlobalPosition);
					}
					if (Entity.IsEntityValid() && Entity.NetworkComponent.HasAuthority())
					{
						RigidBody3D rigidBody3D = Network.ComponentManager.SpawnNetworkPrefab(material.ExtractorChunkScene).RootNode as RigidBody3D;
						IEntity entity = rigidBody3D as IEntity;
						rigidBody3D.GlobalPosition = SpawnTransform.GlobalPosition;
						rigidBody3D.GlobalRotation = SpawnTransform.GlobalRotation;
						rigidBody3D.LookAtSafe(rigidBody3D.GlobalPosition - rigidBody3D.GlobalBasis.Z, Vector3.Up);
						rigidBody3D.LinearVelocity = rigidBody3D.GlobalBasis.Z * ThrowPower;
						Vector3 zero = Vector3.Zero;
						zero.X = (float)GD.RandRange(0f - RandomSpin.X, RandomSpin.X) + (float)((GD.RandRange(0, 100) >= 50) ? 1 : (-1)) * Spin.X;
						zero.Y = (float)GD.RandRange(0f - RandomSpin.Y, RandomSpin.Y) + (float)((GD.RandRange(0, 100) >= 50) ? 1 : (-1)) * Spin.Y;
						zero.Z = (float)GD.RandRange(0f - RandomSpin.Z, RandomSpin.Z) + (float)((GD.RandRange(0, 100) >= 50) ? 1 : (-1)) * Spin.Z;
						rigidBody3D.AngularVelocity = zero;
						if (entity.GenerateBlobOnContactComponent.IsValid())
						{
							entity.GenerateBlobOnContactComponent.MaterialId.Value = material.MaterialId;
						}
						Node3D root = GetEntity<Node3D>();
						if (root.IsValid() && index == ClodAmount - 1)
						{
							WaitJob.Create(delegate
							{
								if (DisappearParticles.IsValid())
								{
									DisappearParticles.Reparent(root.GetParentNode3D());
									DisappearParticles.Restart();
								}
								root.Visible = false;
								WaitJob.Create(delegate
								{
									if (DisappearParticles.IsValid())
									{
										DisappearParticles.QueueFree();
									}
									if (Entity.IsEntityValid() && Entity.NetworkComponent.HasAuthority() && root.IsValid())
									{
										root.QueueFree();
									}
								}, 1.0);
							}, DisappearDelay);
						}
					}
				}
			}, ThrowDelay * (float)i + InitialDelay);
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
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SpawnClods, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SpawnClodsWithMaterial, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "material", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false)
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
		if (method == MethodName.SpawnClods && args.Count == 0)
		{
			SpawnClods();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SpawnClodsWithMaterial && args.Count == 1)
		{
			SpawnClodsWithMaterial(VariantUtils.ConvertTo<MaterialConfig>(in args[0]));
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
		if (method == MethodName.OnDestroy)
		{
			return true;
		}
		if (method == MethodName.SpawnClods)
		{
			return true;
		}
		if (method == MethodName.SpawnClodsWithMaterial)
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
		if (name == PropertyName.ClodAmount)
		{
			ClodAmount = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.ThrowParticles)
		{
			ThrowParticles = VariantUtils.ConvertTo<GpuParticles3D>(in value);
			return true;
		}
		if (name == PropertyName.DisappearParticles)
		{
			DisappearParticles = VariantUtils.ConvertTo<GpuParticles3D>(in value);
			return true;
		}
		if (name == PropertyName.SpawnTransform)
		{
			SpawnTransform = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.ThrowClip)
		{
			ThrowClip = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.ThrowDelay)
		{
			ThrowDelay = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.ThrowPower)
		{
			ThrowPower = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.Spin)
		{
			Spin = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == PropertyName.RandomSpin)
		{
			RandomSpin = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == PropertyName.InitialDelay)
		{
			InitialDelay = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.DisappearDelay)
		{
			DisappearDelay = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._isSpawningClods)
		{
			_isSpawningClods = VariantUtils.ConvertTo<bool>(in value);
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
		if (name == PropertyName.ClodAmount)
		{
			value = VariantUtils.CreateFrom(in ClodAmount);
			return true;
		}
		if (name == PropertyName.ThrowParticles)
		{
			value = VariantUtils.CreateFrom(in ThrowParticles);
			return true;
		}
		if (name == PropertyName.DisappearParticles)
		{
			value = VariantUtils.CreateFrom(in DisappearParticles);
			return true;
		}
		if (name == PropertyName.SpawnTransform)
		{
			value = VariantUtils.CreateFrom(in SpawnTransform);
			return true;
		}
		if (name == PropertyName.ThrowClip)
		{
			value = VariantUtils.CreateFrom(in ThrowClip);
			return true;
		}
		if (name == PropertyName.ThrowDelay)
		{
			value = VariantUtils.CreateFrom(in ThrowDelay);
			return true;
		}
		if (name == PropertyName.ThrowPower)
		{
			value = VariantUtils.CreateFrom(in ThrowPower);
			return true;
		}
		if (name == PropertyName.Spin)
		{
			value = VariantUtils.CreateFrom(in Spin);
			return true;
		}
		if (name == PropertyName.RandomSpin)
		{
			value = VariantUtils.CreateFrom(in RandomSpin);
			return true;
		}
		if (name == PropertyName.InitialDelay)
		{
			value = VariantUtils.CreateFrom(in InitialDelay);
			return true;
		}
		if (name == PropertyName.DisappearDelay)
		{
			value = VariantUtils.CreateFrom(in DisappearDelay);
			return true;
		}
		if (name == PropertyName._isSpawningClods)
		{
			value = VariantUtils.CreateFrom(in _isSpawningClods);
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
			new PropertyInfo(Variant.Type.Int, PropertyName.ClodAmount, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ThrowParticles, PropertyHint.NodeType, "GPUParticles3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.DisappearParticles, PropertyHint.NodeType, "GPUParticles3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.SpawnTransform, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ThrowClip, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.ThrowDelay, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.ThrowPower, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector3, PropertyName.Spin, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector3, PropertyName.RandomSpin, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.InitialDelay, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.DisappearDelay, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName._isSpawningClods, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Interactable, Variant.From(in Interactable));
		info.AddProperty(PropertyName.ClodAmount, Variant.From(in ClodAmount));
		info.AddProperty(PropertyName.ThrowParticles, Variant.From(in ThrowParticles));
		info.AddProperty(PropertyName.DisappearParticles, Variant.From(in DisappearParticles));
		info.AddProperty(PropertyName.SpawnTransform, Variant.From(in SpawnTransform));
		info.AddProperty(PropertyName.ThrowClip, Variant.From(in ThrowClip));
		info.AddProperty(PropertyName.ThrowDelay, Variant.From(in ThrowDelay));
		info.AddProperty(PropertyName.ThrowPower, Variant.From(in ThrowPower));
		info.AddProperty(PropertyName.Spin, Variant.From(in Spin));
		info.AddProperty(PropertyName.RandomSpin, Variant.From(in RandomSpin));
		info.AddProperty(PropertyName.InitialDelay, Variant.From(in InitialDelay));
		info.AddProperty(PropertyName.DisappearDelay, Variant.From(in DisappearDelay));
		info.AddProperty(PropertyName._isSpawningClods, Variant.From(in _isSpawningClods));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Interactable, out var value))
		{
			Interactable = value.As<InteractableComponent>();
		}
		if (info.TryGetProperty(PropertyName.ClodAmount, out var value2))
		{
			ClodAmount = value2.As<int>();
		}
		if (info.TryGetProperty(PropertyName.ThrowParticles, out var value3))
		{
			ThrowParticles = value3.As<GpuParticles3D>();
		}
		if (info.TryGetProperty(PropertyName.DisappearParticles, out var value4))
		{
			DisappearParticles = value4.As<GpuParticles3D>();
		}
		if (info.TryGetProperty(PropertyName.SpawnTransform, out var value5))
		{
			SpawnTransform = value5.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.ThrowClip, out var value6))
		{
			ThrowClip = value6.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.ThrowDelay, out var value7))
		{
			ThrowDelay = value7.As<float>();
		}
		if (info.TryGetProperty(PropertyName.ThrowPower, out var value8))
		{
			ThrowPower = value8.As<float>();
		}
		if (info.TryGetProperty(PropertyName.Spin, out var value9))
		{
			Spin = value9.As<Vector3>();
		}
		if (info.TryGetProperty(PropertyName.RandomSpin, out var value10))
		{
			RandomSpin = value10.As<Vector3>();
		}
		if (info.TryGetProperty(PropertyName.InitialDelay, out var value11))
		{
			InitialDelay = value11.As<float>();
		}
		if (info.TryGetProperty(PropertyName.DisappearDelay, out var value12))
		{
			DisappearDelay = value12.As<float>();
		}
		if (info.TryGetProperty(PropertyName._isSpawningClods, out var value13))
		{
			_isSpawningClods = value13.As<bool>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.InteractableExtractorComponent;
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
