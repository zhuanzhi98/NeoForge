using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/ChangeMaterialContinuouslyComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class ChangeMaterialContinuouslyComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName ChangeMaterialAt = "ChangeMaterialAt";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName InteractableComponent = "InteractableComponent";

		public static readonly StringName ChangeMaterialFrom = "ChangeMaterialFrom";

		public static readonly StringName ChangeMaterialTo = "ChangeMaterialTo";

		public static readonly StringName MaxSteps = "MaxSteps";

		public static readonly StringName ChangeActivation = "ChangeActivation";

		public static readonly StringName StepDelay = "StepDelay";

		public static readonly StringName SplashSound = "SplashSound";

		public static readonly StringName WaterSplashScene = "WaterSplashScene";

		public static readonly StringName WaterSplashEffectChance = "WaterSplashEffectChance";

		public static readonly StringName WaterSplashDensityRange = "WaterSplashDensityRange";

		public static readonly StringName _isActivated = "_isActivated";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public InteractableComponent InteractableComponent;

	[Export(PropertyHint.None, "")]
	public MaterialConfig ChangeMaterialFrom;

	[Export(PropertyHint.None, "")]
	public MaterialConfig ChangeMaterialTo;

	[Export(PropertyHint.None, "")]
	public int MaxSteps = 6;

	[Export(PropertyHint.None, "")]
	public ActivationStrategy ChangeActivation;

	[Export(PropertyHint.None, "")]
	public float StepDelay = 0.5f;

	[Export(PropertyHint.None, "")]
	public AudioClip SplashSound;

	[Export(PropertyHint.None, "")]
	public PackedScene WaterSplashScene;

	[Export(PropertyHint.None, "")]
	public float WaterSplashEffectChance = 10f;

	[Export(PropertyHint.None, "")]
	public Vector2 WaterSplashDensityRange = new Vector2(-0.2f, 0.2f);

	private bool _isActivated;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		ChangeActivation = ChangeActivation.Instantiate(Entity, InteractableComponent, delegate
		{
			InteractableComponent.IsInteractable = false;
			if (Entity.NetworkComponent.HasAuthority() && !_isActivated)
			{
				_isActivated = true;
				Entity.NetworkComponent.CanChangeOwner = false;
				Node3D entity2 = GetEntity<Node3D>();
				ChangeMaterialAt(entity2.GlobalPosition.RoundToVector3I());
			}
		});
	}

	public void OnStart()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	public void OnDestroy()
	{
		ChangeActivation.CleanupIfNotNull();
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 133)
		{
			ChangeMaterialAt(eventData.GetEvent<NetworkEvent<Vector3I>>().Value);
		}
	}

	private void GetVoxelPositions(Vector3I startPos, int maxSteps, List<Vector3I>[] positions, Queue<(Vector3I pos, int step)> queue, HashSet<Vector3I> visited)
	{
		queue.Enqueue((startPos, 0));
		visited.Add(startPos);
		VoxelField3D voxelField = ProceduralCaveComponent.Instance.VoxelField;
		while (queue.Count > 0)
		{
			var (vector3I, num) = queue.Dequeue();
			if (num >= maxSteps)
			{
				continue;
			}
			for (int i = -1; i <= 1; i++)
			{
				for (int j = -1; j <= 1; j++)
				{
					for (int k = -1; k <= 1; k++)
					{
						if (i == 0 && j == 0 && k == 0)
						{
							continue;
						}
						Vector3I vector3I2 = vector3I + new Vector3I(i, j, k);
						if (visited.Add(vector3I2))
						{
							VoxelData voxelAtWorldPosition = voxelField.GetVoxelAtWorldPosition(vector3I2);
							if (!(voxelAtWorldPosition.density > 0f) && voxelAtWorldPosition.materialId == ChangeMaterialFrom.MaterialId)
							{
								positions[num].Add(vector3I2);
								queue.Enqueue((vector3I2, num + 1));
							}
						}
					}
				}
			}
		}
	}

	private void ChangeMaterialAt(Vector3I pos)
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			Entity.NetworkComponent.SendEvent(133, new NetworkEvent<Vector3I>(pos), NetworkMessageSendOption.Reliable, "Constants.EventIdChangeMaterialAt");
		}
		RigidBody3D root = GetEntity<RigidBody3D>();
		root.Freeze = true;
		root.Visible = false;
		List<Vector3I>[] array = new List<Vector3I>[MaxSteps];
		for (int i = 0; i < MaxSteps; i++)
		{
			array[i] = new List<Vector3I>();
		}
		Queue<(Vector3I, int)> queue = new Queue<(Vector3I, int)>();
		HashSet<Vector3I> visited = new HashSet<Vector3I>();
		GetVoxelPositions(pos, MaxSteps, array, queue, visited);
		for (int j = 0; j < MaxSteps; j++)
		{
			List<Vector3I> voxelPos = array[j];
			if (voxelPos.Count == 0)
			{
				continue;
			}
			int step = j;
			WaitJob.Create(delegate
			{
				SplashSound.Play(pos);
				foreach (Vector3I item in voxelPos)
				{
					for (int k = -1; k <= 1; k++)
					{
						for (int l = -1; l <= 1; l++)
						{
							for (int m = -1; m <= 1; m++)
							{
								Vector3I vector3I = item + new Vector3I(k, l, m);
								VoxelData voxelAtWorldPosition = ProceduralCaveComponent.Instance.VoxelField.GetVoxelAtWorldPosition(vector3I);
								if (voxelAtWorldPosition.materialId == ChangeMaterialFrom.MaterialId)
								{
									voxelAtWorldPosition.materialId = ChangeMaterialTo.MaterialId;
									ProceduralCaveComponent.Instance.VoxelField.SetVoxelAt(vector3I, voxelAtWorldPosition);
								}
							}
						}
					}
					VoxelData voxelAtWorldPosition2 = ProceduralCaveComponent.Instance.VoxelField.GetVoxelAtWorldPosition(item);
					if (voxelAtWorldPosition2.density >= WaterSplashDensityRange.X && voxelAtWorldPosition2.density <= WaterSplashDensityRange.Y && (float)new Pcg32(ProceduralCaveComponent.Instance.GetPositionSeed(item) + (ulong)step).Next(0, 100) < WaterSplashEffectChance)
					{
						Node3D node3D = (Node3D)WaterSplashScene.Instantiate(PackedScene.GenEditState.Disabled);
						if (LevelManager.GetActiveWorldRoot(out var worldRoot))
						{
							worldRoot.AddChild(node3D, forceReadableName: false, InternalMode.Disabled);
							node3D.GlobalPosition = item;
						}
					}
				}
			}, StepDelay * (float)j);
		}
		WaitJob.Create(delegate
		{
			if (root.IsValid() && Entity.NetworkComponent.HasAuthority())
			{
				root.QueueFree();
			}
		}, (float)(MaxSteps + 1) * StepDelay);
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
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ChangeMaterialAt, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3I, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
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
		if (method == MethodName.OnDestroy && args.Count == 0)
		{
			OnDestroy();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ChangeMaterialAt && args.Count == 1)
		{
			ChangeMaterialAt(VariantUtils.ConvertTo<Vector3I>(in args[0]));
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
		if (method == MethodName.ChangeMaterialAt)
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
		if (name == PropertyName.InteractableComponent)
		{
			InteractableComponent = VariantUtils.ConvertTo<InteractableComponent>(in value);
			return true;
		}
		if (name == PropertyName.ChangeMaterialFrom)
		{
			ChangeMaterialFrom = VariantUtils.ConvertTo<MaterialConfig>(in value);
			return true;
		}
		if (name == PropertyName.ChangeMaterialTo)
		{
			ChangeMaterialTo = VariantUtils.ConvertTo<MaterialConfig>(in value);
			return true;
		}
		if (name == PropertyName.MaxSteps)
		{
			MaxSteps = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.ChangeActivation)
		{
			ChangeActivation = VariantUtils.ConvertTo<ActivationStrategy>(in value);
			return true;
		}
		if (name == PropertyName.StepDelay)
		{
			StepDelay = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.SplashSound)
		{
			SplashSound = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.WaterSplashScene)
		{
			WaterSplashScene = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.WaterSplashEffectChance)
		{
			WaterSplashEffectChance = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.WaterSplashDensityRange)
		{
			WaterSplashDensityRange = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == PropertyName._isActivated)
		{
			_isActivated = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.InteractableComponent)
		{
			value = VariantUtils.CreateFrom(in InteractableComponent);
			return true;
		}
		if (name == PropertyName.ChangeMaterialFrom)
		{
			value = VariantUtils.CreateFrom(in ChangeMaterialFrom);
			return true;
		}
		if (name == PropertyName.ChangeMaterialTo)
		{
			value = VariantUtils.CreateFrom(in ChangeMaterialTo);
			return true;
		}
		if (name == PropertyName.MaxSteps)
		{
			value = VariantUtils.CreateFrom(in MaxSteps);
			return true;
		}
		if (name == PropertyName.ChangeActivation)
		{
			value = VariantUtils.CreateFrom(in ChangeActivation);
			return true;
		}
		if (name == PropertyName.StepDelay)
		{
			value = VariantUtils.CreateFrom(in StepDelay);
			return true;
		}
		if (name == PropertyName.SplashSound)
		{
			value = VariantUtils.CreateFrom(in SplashSound);
			return true;
		}
		if (name == PropertyName.WaterSplashScene)
		{
			value = VariantUtils.CreateFrom(in WaterSplashScene);
			return true;
		}
		if (name == PropertyName.WaterSplashEffectChance)
		{
			value = VariantUtils.CreateFrom(in WaterSplashEffectChance);
			return true;
		}
		if (name == PropertyName.WaterSplashDensityRange)
		{
			value = VariantUtils.CreateFrom(in WaterSplashDensityRange);
			return true;
		}
		if (name == PropertyName._isActivated)
		{
			value = VariantUtils.CreateFrom(in _isActivated);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.InteractableComponent, PropertyHint.NodeType, "InteractableComponent", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ChangeMaterialFrom, PropertyHint.ResourceType, "MaterialConfig", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ChangeMaterialTo, PropertyHint.ResourceType, "MaterialConfig", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.MaxSteps, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ChangeActivation, PropertyHint.ResourceType, "ActivationStrategy", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.StepDelay, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.SplashSound, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.WaterSplashScene, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.WaterSplashEffectChance, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector2, PropertyName.WaterSplashDensityRange, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName._isActivated, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.InteractableComponent, Variant.From(in InteractableComponent));
		info.AddProperty(PropertyName.ChangeMaterialFrom, Variant.From(in ChangeMaterialFrom));
		info.AddProperty(PropertyName.ChangeMaterialTo, Variant.From(in ChangeMaterialTo));
		info.AddProperty(PropertyName.MaxSteps, Variant.From(in MaxSteps));
		info.AddProperty(PropertyName.ChangeActivation, Variant.From(in ChangeActivation));
		info.AddProperty(PropertyName.StepDelay, Variant.From(in StepDelay));
		info.AddProperty(PropertyName.SplashSound, Variant.From(in SplashSound));
		info.AddProperty(PropertyName.WaterSplashScene, Variant.From(in WaterSplashScene));
		info.AddProperty(PropertyName.WaterSplashEffectChance, Variant.From(in WaterSplashEffectChance));
		info.AddProperty(PropertyName.WaterSplashDensityRange, Variant.From(in WaterSplashDensityRange));
		info.AddProperty(PropertyName._isActivated, Variant.From(in _isActivated));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.InteractableComponent, out var value))
		{
			InteractableComponent = value.As<InteractableComponent>();
		}
		if (info.TryGetProperty(PropertyName.ChangeMaterialFrom, out var value2))
		{
			ChangeMaterialFrom = value2.As<MaterialConfig>();
		}
		if (info.TryGetProperty(PropertyName.ChangeMaterialTo, out var value3))
		{
			ChangeMaterialTo = value3.As<MaterialConfig>();
		}
		if (info.TryGetProperty(PropertyName.MaxSteps, out var value4))
		{
			MaxSteps = value4.As<int>();
		}
		if (info.TryGetProperty(PropertyName.ChangeActivation, out var value5))
		{
			ChangeActivation = value5.As<ActivationStrategy>();
		}
		if (info.TryGetProperty(PropertyName.StepDelay, out var value6))
		{
			StepDelay = value6.As<float>();
		}
		if (info.TryGetProperty(PropertyName.SplashSound, out var value7))
		{
			SplashSound = value7.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.WaterSplashScene, out var value8))
		{
			WaterSplashScene = value8.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.WaterSplashEffectChance, out var value9))
		{
			WaterSplashEffectChance = value9.As<float>();
		}
		if (info.TryGetProperty(PropertyName.WaterSplashDensityRange, out var value10))
		{
			WaterSplashDensityRange = value10.As<Vector2>();
		}
		if (info.TryGetProperty(PropertyName._isActivated, out var value11))
		{
			_isActivated = value11.As<bool>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.ChangeMaterialContinuouslyComponent;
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
