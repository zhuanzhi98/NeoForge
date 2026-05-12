using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/FlagPoleItemSpawnComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class FlagPoleItemSpawnComponent : Node3D, IComponent, ILifecycleHandler
{
	public new class MethodName : Node3D.MethodName
	{
		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName SpawnItems = "SpawnItems";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node3D.PropertyName
	{
		public static readonly StringName InteractableComponent = "InteractableComponent";

		public static readonly StringName SpawnTransform = "SpawnTransform";

		public static readonly StringName LightMesh = "LightMesh";

		public static readonly StringName DisabledLightColor = "DisabledLightColor";

		public static readonly StringName ThrowPower = "ThrowPower";

		public static readonly StringName ThrowDelay = "ThrowDelay";

		public static readonly StringName ThrowClip = "ThrowClip";

		public static readonly StringName ThrowParticles = "ThrowParticles";

		public static readonly StringName Spin = "Spin";

		public static readonly StringName RandomSpin = "RandomSpin";

		public static readonly StringName RewardSparkleParticles = "RewardSparkleParticles";

		public static readonly StringName ChestScene = "ChestScene";

		public static readonly StringName FoodScene = "FoodScene";
	}

	public new class SignalName : Node3D.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public InteractableComponent InteractableComponent;

	[Export(PropertyHint.None, "")]
	public Node3D SpawnTransform;

	[Export(PropertyHint.None, "")]
	public MeshInstance3D LightMesh;

	[Export(PropertyHint.None, "")]
	public Color DisabledLightColor = Colors.Gray;

	[Export(PropertyHint.None, "")]
	public float ThrowPower = 5f;

	[Export(PropertyHint.None, "")]
	public float ThrowDelay = 1f;

	[Export(PropertyHint.None, "")]
	public AudioClip ThrowClip;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D ThrowParticles;

	[Export(PropertyHint.None, "")]
	public Vector3 Spin = new Vector3(5f, 5f, 5f);

	[Export(PropertyHint.None, "")]
	public Vector3 RandomSpin = new Vector3(3f, 3f, 3f);

	[Export(PropertyHint.None, "")]
	public GpuParticles3D RewardSparkleParticles;

	[Export(PropertyHint.None, "")]
	public PackedScene ChestScene;

	[Export(PropertyHint.None, "")]
	public PackedScene FoodScene;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		LightMesh.SetSurfaceOverrideMaterial(0, (StandardMaterial3D)LightMesh.GetActiveMaterial(0).Duplicate());
		InteractableComponent interactableComponent = InteractableComponent;
		interactableComponent.OnInteraction = (Action<InteractionComponent, InteractableComponent>)Delegate.Combine(interactableComponent.OnInteraction, (Action<InteractionComponent, InteractableComponent>)delegate
		{
			((StandardMaterial3D)LightMesh.GetActiveMaterial(0)).Emission = DisabledLightColor;
			InteractableComponent.IsInteractable = false;
			RewardSparkleParticles.Emitting = false;
			SpawnItems();
			if (LiveSplitManager.Instance.IsConnectedAndEnabled)
			{
				Node3D entity = GetEntity<Node3D>();
				int indexForDepthPosition = ProceduralCaveComponent.Instance.GetIndexForDepthPosition(entity.GlobalPosition.RoundToVector3I() + Vector3I.Up * 3);
				LiveSplitManager.Instance.Split(ProceduralCaveComponent.Instance.GetBiomeMappingForDepthIndex(indexForDepthPosition).Biome.Name);
			}
			GameModeBaseConfig currentMode = GameModeManager.Instance.GetCurrentMode();
			if (currentMode.IsValid() && currentMode.ModeType == GameModeType.Speedrun)
			{
				GameModeManager.Instance.OnGameModeEnd(success: true);
				WorldEntity.Instance.GameOverOnAllPlayersDeadComponent.TriggerGameOverFromOutside(success: true);
			}
			if (currentMode.IsValid() && currentMode.ModeType == GameModeType.Custom && CustomGameManager.GetGameSettings(CustomGameSettings.SingleBiome, CustomGameSettingsSingleBiome.AllBiomes) != CustomGameSettingsSingleBiome.AllBiomes)
			{
				GameModeManager.Instance.OnGameModeEnd(success: true);
				WorldEntity.Instance.GameOverOnAllPlayersDeadComponent.TriggerGameOverFromOutside(success: true);
			}
		});
	}

	private void SpawnItems()
	{
		List<PackedScene> list = new List<PackedScene>();
		list.Add(ChestScene);
		list.Add(FoodScene);
		list.Add(ChestScene);
		for (int i = 1; i < PlayerManager.Instance.GetAllPlayer().Count; i++)
		{
			list.Add(FoodScene);
		}
		for (int j = 0; j < list.Count; j++)
		{
			PackedScene scene = list[j];
			int treasureIndex = j;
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
						RigidBody3D rigidBody3D = Network.ComponentManager.SpawnNetworkPrefab(scene).RootNode as RigidBody3D;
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
						if (entity.InteractableTreasureChestComponent.IsValid())
						{
							entity.InteractableTreasureChestComponent.MakeInteractableImmediately.Value = true;
							entity.InteractableTreasureChestComponent.SeedOffset.Value = treasureIndex;
						}
					}
				}
			}, ThrowDelay * (float)j);
		}
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(3)
		{
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SpawnItems, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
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
		if (method == MethodName.SpawnItems && args.Count == 0)
		{
			SpawnItems();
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
		if (method == MethodName.SpawnItems)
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
		if (name == PropertyName.SpawnTransform)
		{
			SpawnTransform = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.LightMesh)
		{
			LightMesh = VariantUtils.ConvertTo<MeshInstance3D>(in value);
			return true;
		}
		if (name == PropertyName.DisabledLightColor)
		{
			DisabledLightColor = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == PropertyName.ThrowPower)
		{
			ThrowPower = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.ThrowDelay)
		{
			ThrowDelay = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.ThrowClip)
		{
			ThrowClip = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.ThrowParticles)
		{
			ThrowParticles = VariantUtils.ConvertTo<GpuParticles3D>(in value);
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
		if (name == PropertyName.RewardSparkleParticles)
		{
			RewardSparkleParticles = VariantUtils.ConvertTo<GpuParticles3D>(in value);
			return true;
		}
		if (name == PropertyName.ChestScene)
		{
			ChestScene = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.FoodScene)
		{
			FoodScene = VariantUtils.ConvertTo<PackedScene>(in value);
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
		if (name == PropertyName.SpawnTransform)
		{
			value = VariantUtils.CreateFrom(in SpawnTransform);
			return true;
		}
		if (name == PropertyName.LightMesh)
		{
			value = VariantUtils.CreateFrom(in LightMesh);
			return true;
		}
		if (name == PropertyName.DisabledLightColor)
		{
			value = VariantUtils.CreateFrom(in DisabledLightColor);
			return true;
		}
		if (name == PropertyName.ThrowPower)
		{
			value = VariantUtils.CreateFrom(in ThrowPower);
			return true;
		}
		if (name == PropertyName.ThrowDelay)
		{
			value = VariantUtils.CreateFrom(in ThrowDelay);
			return true;
		}
		if (name == PropertyName.ThrowClip)
		{
			value = VariantUtils.CreateFrom(in ThrowClip);
			return true;
		}
		if (name == PropertyName.ThrowParticles)
		{
			value = VariantUtils.CreateFrom(in ThrowParticles);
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
		if (name == PropertyName.RewardSparkleParticles)
		{
			value = VariantUtils.CreateFrom(in RewardSparkleParticles);
			return true;
		}
		if (name == PropertyName.ChestScene)
		{
			value = VariantUtils.CreateFrom(in ChestScene);
			return true;
		}
		if (name == PropertyName.FoodScene)
		{
			value = VariantUtils.CreateFrom(in FoodScene);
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
			new PropertyInfo(Variant.Type.Object, PropertyName.SpawnTransform, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.LightMesh, PropertyHint.NodeType, "MeshInstance3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Color, PropertyName.DisabledLightColor, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.ThrowPower, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.ThrowDelay, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ThrowClip, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ThrowParticles, PropertyHint.NodeType, "GPUParticles3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector3, PropertyName.Spin, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector3, PropertyName.RandomSpin, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.RewardSparkleParticles, PropertyHint.NodeType, "GPUParticles3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ChestScene, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.FoodScene, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.InteractableComponent, Variant.From(in InteractableComponent));
		info.AddProperty(PropertyName.SpawnTransform, Variant.From(in SpawnTransform));
		info.AddProperty(PropertyName.LightMesh, Variant.From(in LightMesh));
		info.AddProperty(PropertyName.DisabledLightColor, Variant.From(in DisabledLightColor));
		info.AddProperty(PropertyName.ThrowPower, Variant.From(in ThrowPower));
		info.AddProperty(PropertyName.ThrowDelay, Variant.From(in ThrowDelay));
		info.AddProperty(PropertyName.ThrowClip, Variant.From(in ThrowClip));
		info.AddProperty(PropertyName.ThrowParticles, Variant.From(in ThrowParticles));
		info.AddProperty(PropertyName.Spin, Variant.From(in Spin));
		info.AddProperty(PropertyName.RandomSpin, Variant.From(in RandomSpin));
		info.AddProperty(PropertyName.RewardSparkleParticles, Variant.From(in RewardSparkleParticles));
		info.AddProperty(PropertyName.ChestScene, Variant.From(in ChestScene));
		info.AddProperty(PropertyName.FoodScene, Variant.From(in FoodScene));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.InteractableComponent, out var value))
		{
			InteractableComponent = value.As<InteractableComponent>();
		}
		if (info.TryGetProperty(PropertyName.SpawnTransform, out var value2))
		{
			SpawnTransform = value2.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.LightMesh, out var value3))
		{
			LightMesh = value3.As<MeshInstance3D>();
		}
		if (info.TryGetProperty(PropertyName.DisabledLightColor, out var value4))
		{
			DisabledLightColor = value4.As<Color>();
		}
		if (info.TryGetProperty(PropertyName.ThrowPower, out var value5))
		{
			ThrowPower = value5.As<float>();
		}
		if (info.TryGetProperty(PropertyName.ThrowDelay, out var value6))
		{
			ThrowDelay = value6.As<float>();
		}
		if (info.TryGetProperty(PropertyName.ThrowClip, out var value7))
		{
			ThrowClip = value7.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.ThrowParticles, out var value8))
		{
			ThrowParticles = value8.As<GpuParticles3D>();
		}
		if (info.TryGetProperty(PropertyName.Spin, out var value9))
		{
			Spin = value9.As<Vector3>();
		}
		if (info.TryGetProperty(PropertyName.RandomSpin, out var value10))
		{
			RandomSpin = value10.As<Vector3>();
		}
		if (info.TryGetProperty(PropertyName.RewardSparkleParticles, out var value11))
		{
			RewardSparkleParticles = value11.As<GpuParticles3D>();
		}
		if (info.TryGetProperty(PropertyName.ChestScene, out var value12))
		{
			ChestScene = value12.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.FoodScene, out var value13))
		{
			FoodScene = value13.As<PackedScene>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.FlagPoleItemSpawnComponent;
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
