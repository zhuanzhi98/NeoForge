using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[RequireComponent<ContactListenerComponent>]
[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/CoreDeathComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class CoreDeathComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName OnHitPointsChange = "OnHitPointsChange";

		public static readonly StringName OnDeath = "OnDeath";

		public static readonly StringName SpawnDogs = "SpawnDogs";

		public static readonly StringName SpawnYarnPieces = "SpawnYarnPieces";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName DeathSound = "DeathSound";

		public static readonly StringName NodesToShow = "NodesToShow";

		public static readonly StringName NodesToHide = "NodesToHide";

		public static readonly StringName CollisionsToDisable = "CollisionsToDisable";

		public static readonly StringName DogRescuedScene = "DogRescuedScene";

		public static readonly StringName DogAmount = "DogAmount";

		public static readonly StringName SpawnRadius = "SpawnRadius";

		public static readonly StringName DogExplosionPowerRange = "DogExplosionPowerRange";

		public static readonly StringName DogSpawnPosition = "DogSpawnPosition";

		public static readonly StringName DamagedModel = "DamagedModel";

		public static readonly StringName NonDamagedModel = "NonDamagedModel";

		public static readonly StringName DamageVisualPercentage = "DamageVisualPercentage";

		public static readonly StringName DamageBreakSound = "DamageBreakSound";

		public static readonly StringName DeathParticles = "DeathParticles";

		public static readonly StringName YarnPieceAmount = "YarnPieceAmount";

		public static readonly StringName YarnExplosionPowerRange = "YarnExplosionPowerRange";

		public static readonly StringName YarnPieceScenes = "YarnPieceScenes";

		public static readonly StringName YarnSpawnPosition = "YarnSpawnPosition";

		public static readonly StringName YarnSpawnRadius = "YarnSpawnRadius";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public AudioClip DeathSound;

	[Export(PropertyHint.None, "")]
	public Node3D[] NodesToShow;

	[Export(PropertyHint.None, "")]
	public Node3D[] NodesToHide;

	[Export(PropertyHint.None, "")]
	public CollisionShape3D[] CollisionsToDisable;

	[Export(PropertyHint.None, "")]
	public PackedScene DogRescuedScene;

	[Export(PropertyHint.None, "")]
	public int DogAmount = 50;

	[Export(PropertyHint.None, "")]
	public float SpawnRadius = 3f;

	[Export(PropertyHint.None, "")]
	public Vector2 DogExplosionPowerRange = new Vector2(20f, 50f);

	[Export(PropertyHint.None, "")]
	public Node3D DogSpawnPosition;

	[Export(PropertyHint.None, "")]
	public Node3D DamagedModel;

	[Export(PropertyHint.None, "")]
	public Node3D NonDamagedModel;

	[Export(PropertyHint.None, "")]
	public float DamageVisualPercentage = 0.5f;

	[Export(PropertyHint.None, "")]
	public AudioClip DamageBreakSound;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D DeathParticles;

	[Export(PropertyHint.None, "")]
	public int YarnPieceAmount = 50;

	[Export(PropertyHint.None, "")]
	public Vector2 YarnExplosionPowerRange = new Vector2(20f, 50f);

	[Export(PropertyHint.None, "")]
	public PackedScene[] YarnPieceScenes;

	[Export(PropertyHint.None, "")]
	public Node3D YarnSpawnPosition;

	[Export(PropertyHint.None, "")]
	public float YarnSpawnRadius = 3f;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		DeathComponent deathComponent = Entity.DeathComponent;
		deathComponent.OnDeath = (Action)Delegate.Combine(deathComponent.OnDeath, new Action(OnDeath));
		HitPointsComponent hitPointsComponent = Entity.HitPointsComponent;
		hitPointsComponent.OnHitPointsChange = (Action<ushort, NetworkComponent>)Delegate.Combine(hitPointsComponent.OnHitPointsChange, new Action<ushort, NetworkComponent>(OnHitPointsChange));
	}

	public void OnDestroy()
	{
		DeathComponent deathComponent = Entity.DeathComponent;
		deathComponent.OnDeath = (Action)Delegate.Remove(deathComponent.OnDeath, new Action(OnDeath));
		HitPointsComponent hitPointsComponent = Entity.HitPointsComponent;
		hitPointsComponent.OnHitPointsChange = (Action<ushort, NetworkComponent>)Delegate.Remove(hitPointsComponent.OnHitPointsChange, new Action<ushort, NetworkComponent>(OnHitPointsChange));
	}

	private void OnHitPointsChange(ushort hitpoints, NetworkComponent origin)
	{
		float num = (float)(int)hitpoints / (float)(int)Entity.HitPointsComponent.MaxHitPoints;
		if (!DamagedModel.Visible && num <= DamageVisualPercentage)
		{
			Node3D entity = GetEntity<Node3D>();
			DamageBreakSound.Play(entity.GlobalPosition);
		}
		DamagedModel.Visible = num <= DamageVisualPercentage && hitpoints > 0;
		NonDamagedModel.Visible = num > DamageVisualPercentage && hitpoints > 0;
	}

	private void OnDeath()
	{
		MusicManager.Instance.FadeToMusic(MusicType.EndScreen);
		Node3D entity = GetEntity<Node3D>();
		DeathSound.Play(entity.GlobalPosition);
		Node3D[] nodesToShow = NodesToShow;
		for (int i = 0; i < nodesToShow.Length; i++)
		{
			nodesToShow[i].Visible = true;
		}
		nodesToShow = NodesToHide;
		for (int i = 0; i < nodesToShow.Length; i++)
		{
			nodesToShow[i].Visible = false;
		}
		CollisionShape3D[] collisionsToDisable = CollisionsToDisable;
		for (int i = 0; i < collisionsToDisable.Length; i++)
		{
			collisionsToDisable[i].Disabled = true;
		}
		DeathParticles.Emitting = true;
		SpawnDogs();
		SpawnYarnPieces();
	}

	private void SpawnDogs()
	{
		for (int i = 0; i < DogAmount; i++)
		{
			RigidBody3DEntity rigidBody3DEntity = (RigidBody3DEntity)DogRescuedScene.Instantiate(PackedScene.GenEditState.Disabled);
			LevelManager.GetActiveWorldRoot(out var worldRoot);
			worldRoot.AddChild(rigidBody3DEntity, forceReadableName: false, InternalMode.Disabled);
			Vector3 zero = Vector3.Zero;
			zero.X = (float)GD.RandRange(-1.0, 1.0);
			zero.Y = (float)GD.RandRange(0.1, 1.0);
			zero.Z = (float)GD.RandRange(-1.0, 1.0);
			zero = zero.Normalized();
			rigidBody3DEntity.GlobalPosition = DogSpawnPosition.GlobalPosition + zero * SpawnRadius;
			rigidBody3DEntity.ApplyCentralImpulseSafe(zero * (float)GD.RandRange(DogExplosionPowerRange.X, DogExplosionPowerRange.Y));
		}
	}

	private void SpawnYarnPieces()
	{
		for (int i = 0; i < YarnPieceAmount; i++)
		{
			RigidBody3DEntity rigidBody3DEntity = (RigidBody3DEntity)YarnPieceScenes[GD.RandRange(0, YarnPieceScenes.Length - 1)].Instantiate(PackedScene.GenEditState.Disabled);
			LevelManager.GetActiveWorldRoot(out var worldRoot);
			worldRoot.AddChild(rigidBody3DEntity, forceReadableName: false, InternalMode.Disabled);
			Vector3 zero = Vector3.Zero;
			zero.X = (float)GD.RandRange(-1.0, 1.0);
			zero.Y = (float)GD.RandRange(0.1, 1.0);
			zero.Z = (float)GD.RandRange(-1.0, 1.0);
			zero = zero.Normalized();
			rigidBody3DEntity.GlobalPosition = YarnSpawnPosition.GlobalPosition + zero * YarnSpawnRadius;
			rigidBody3DEntity.ApplyCentralImpulseSafe(zero * (float)GD.RandRange(YarnExplosionPowerRange.X, YarnExplosionPowerRange.Y));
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
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnHitPointsChange, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "hitpoints", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Object, "origin", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node"), exported: false)
			}, null),
			new MethodInfo(MethodName.OnDeath, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SpawnDogs, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SpawnYarnPieces, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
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
		if (method == MethodName.OnHitPointsChange && args.Count == 2)
		{
			OnHitPointsChange(VariantUtils.ConvertTo<ushort>(in args[0]), VariantUtils.ConvertTo<NetworkComponent>(in args[1]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnDeath && args.Count == 0)
		{
			OnDeath();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SpawnDogs && args.Count == 0)
		{
			SpawnDogs();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SpawnYarnPieces && args.Count == 0)
		{
			SpawnYarnPieces();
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
		if (method == MethodName.OnHitPointsChange)
		{
			return true;
		}
		if (method == MethodName.OnDeath)
		{
			return true;
		}
		if (method == MethodName.SpawnDogs)
		{
			return true;
		}
		if (method == MethodName.SpawnYarnPieces)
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
		if (name == PropertyName.DeathSound)
		{
			DeathSound = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.NodesToShow)
		{
			NodesToShow = VariantUtils.ConvertToSystemArrayOfGodotObject<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.NodesToHide)
		{
			NodesToHide = VariantUtils.ConvertToSystemArrayOfGodotObject<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.CollisionsToDisable)
		{
			CollisionsToDisable = VariantUtils.ConvertToSystemArrayOfGodotObject<CollisionShape3D>(in value);
			return true;
		}
		if (name == PropertyName.DogRescuedScene)
		{
			DogRescuedScene = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.DogAmount)
		{
			DogAmount = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.SpawnRadius)
		{
			SpawnRadius = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.DogExplosionPowerRange)
		{
			DogExplosionPowerRange = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == PropertyName.DogSpawnPosition)
		{
			DogSpawnPosition = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.DamagedModel)
		{
			DamagedModel = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.NonDamagedModel)
		{
			NonDamagedModel = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.DamageVisualPercentage)
		{
			DamageVisualPercentage = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.DamageBreakSound)
		{
			DamageBreakSound = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.DeathParticles)
		{
			DeathParticles = VariantUtils.ConvertTo<GpuParticles3D>(in value);
			return true;
		}
		if (name == PropertyName.YarnPieceAmount)
		{
			YarnPieceAmount = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.YarnExplosionPowerRange)
		{
			YarnExplosionPowerRange = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == PropertyName.YarnPieceScenes)
		{
			YarnPieceScenes = VariantUtils.ConvertToSystemArrayOfGodotObject<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.YarnSpawnPosition)
		{
			YarnSpawnPosition = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.YarnSpawnRadius)
		{
			YarnSpawnRadius = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.DeathSound)
		{
			value = VariantUtils.CreateFrom(in DeathSound);
			return true;
		}
		if (name == PropertyName.NodesToShow)
		{
			GodotObject[] nodesToShow = NodesToShow;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(nodesToShow);
			return true;
		}
		if (name == PropertyName.NodesToHide)
		{
			GodotObject[] nodesToShow = NodesToHide;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(nodesToShow);
			return true;
		}
		if (name == PropertyName.CollisionsToDisable)
		{
			GodotObject[] nodesToShow = CollisionsToDisable;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(nodesToShow);
			return true;
		}
		if (name == PropertyName.DogRescuedScene)
		{
			value = VariantUtils.CreateFrom(in DogRescuedScene);
			return true;
		}
		if (name == PropertyName.DogAmount)
		{
			value = VariantUtils.CreateFrom(in DogAmount);
			return true;
		}
		if (name == PropertyName.SpawnRadius)
		{
			value = VariantUtils.CreateFrom(in SpawnRadius);
			return true;
		}
		if (name == PropertyName.DogExplosionPowerRange)
		{
			value = VariantUtils.CreateFrom(in DogExplosionPowerRange);
			return true;
		}
		if (name == PropertyName.DogSpawnPosition)
		{
			value = VariantUtils.CreateFrom(in DogSpawnPosition);
			return true;
		}
		if (name == PropertyName.DamagedModel)
		{
			value = VariantUtils.CreateFrom(in DamagedModel);
			return true;
		}
		if (name == PropertyName.NonDamagedModel)
		{
			value = VariantUtils.CreateFrom(in NonDamagedModel);
			return true;
		}
		if (name == PropertyName.DamageVisualPercentage)
		{
			value = VariantUtils.CreateFrom(in DamageVisualPercentage);
			return true;
		}
		if (name == PropertyName.DamageBreakSound)
		{
			value = VariantUtils.CreateFrom(in DamageBreakSound);
			return true;
		}
		if (name == PropertyName.DeathParticles)
		{
			value = VariantUtils.CreateFrom(in DeathParticles);
			return true;
		}
		if (name == PropertyName.YarnPieceAmount)
		{
			value = VariantUtils.CreateFrom(in YarnPieceAmount);
			return true;
		}
		if (name == PropertyName.YarnExplosionPowerRange)
		{
			value = VariantUtils.CreateFrom(in YarnExplosionPowerRange);
			return true;
		}
		if (name == PropertyName.YarnPieceScenes)
		{
			GodotObject[] nodesToShow = YarnPieceScenes;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(nodesToShow);
			return true;
		}
		if (name == PropertyName.YarnSpawnPosition)
		{
			value = VariantUtils.CreateFrom(in YarnSpawnPosition);
			return true;
		}
		if (name == PropertyName.YarnSpawnRadius)
		{
			value = VariantUtils.CreateFrom(in YarnSpawnRadius);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.DeathSound, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Array, PropertyName.NodesToShow, PropertyHint.TypeString, "24/34:Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Array, PropertyName.NodesToHide, PropertyHint.TypeString, "24/34:Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Array, PropertyName.CollisionsToDisable, PropertyHint.TypeString, "24/34:CollisionShape3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.DogRescuedScene, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.DogAmount, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.SpawnRadius, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector2, PropertyName.DogExplosionPowerRange, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.DogSpawnPosition, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.DamagedModel, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.NonDamagedModel, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.DamageVisualPercentage, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.DamageBreakSound, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.DeathParticles, PropertyHint.NodeType, "GPUParticles3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.YarnPieceAmount, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector2, PropertyName.YarnExplosionPowerRange, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Array, PropertyName.YarnPieceScenes, PropertyHint.TypeString, "24/17:PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.YarnSpawnPosition, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.YarnSpawnRadius, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.DeathSound, Variant.From(in DeathSound));
		StringName nodesToShow = PropertyName.NodesToShow;
		GodotObject[] nodesToShow2 = NodesToShow;
		info.AddProperty(nodesToShow, Variant.CreateFrom(nodesToShow2));
		StringName nodesToHide = PropertyName.NodesToHide;
		nodesToShow2 = NodesToHide;
		info.AddProperty(nodesToHide, Variant.CreateFrom(nodesToShow2));
		StringName collisionsToDisable = PropertyName.CollisionsToDisable;
		nodesToShow2 = CollisionsToDisable;
		info.AddProperty(collisionsToDisable, Variant.CreateFrom(nodesToShow2));
		info.AddProperty(PropertyName.DogRescuedScene, Variant.From(in DogRescuedScene));
		info.AddProperty(PropertyName.DogAmount, Variant.From(in DogAmount));
		info.AddProperty(PropertyName.SpawnRadius, Variant.From(in SpawnRadius));
		info.AddProperty(PropertyName.DogExplosionPowerRange, Variant.From(in DogExplosionPowerRange));
		info.AddProperty(PropertyName.DogSpawnPosition, Variant.From(in DogSpawnPosition));
		info.AddProperty(PropertyName.DamagedModel, Variant.From(in DamagedModel));
		info.AddProperty(PropertyName.NonDamagedModel, Variant.From(in NonDamagedModel));
		info.AddProperty(PropertyName.DamageVisualPercentage, Variant.From(in DamageVisualPercentage));
		info.AddProperty(PropertyName.DamageBreakSound, Variant.From(in DamageBreakSound));
		info.AddProperty(PropertyName.DeathParticles, Variant.From(in DeathParticles));
		info.AddProperty(PropertyName.YarnPieceAmount, Variant.From(in YarnPieceAmount));
		info.AddProperty(PropertyName.YarnExplosionPowerRange, Variant.From(in YarnExplosionPowerRange));
		StringName yarnPieceScenes = PropertyName.YarnPieceScenes;
		nodesToShow2 = YarnPieceScenes;
		info.AddProperty(yarnPieceScenes, Variant.CreateFrom(nodesToShow2));
		info.AddProperty(PropertyName.YarnSpawnPosition, Variant.From(in YarnSpawnPosition));
		info.AddProperty(PropertyName.YarnSpawnRadius, Variant.From(in YarnSpawnRadius));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.DeathSound, out var value))
		{
			DeathSound = value.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.NodesToShow, out var value2))
		{
			NodesToShow = value2.AsGodotObjectArray<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.NodesToHide, out var value3))
		{
			NodesToHide = value3.AsGodotObjectArray<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.CollisionsToDisable, out var value4))
		{
			CollisionsToDisable = value4.AsGodotObjectArray<CollisionShape3D>();
		}
		if (info.TryGetProperty(PropertyName.DogRescuedScene, out var value5))
		{
			DogRescuedScene = value5.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.DogAmount, out var value6))
		{
			DogAmount = value6.As<int>();
		}
		if (info.TryGetProperty(PropertyName.SpawnRadius, out var value7))
		{
			SpawnRadius = value7.As<float>();
		}
		if (info.TryGetProperty(PropertyName.DogExplosionPowerRange, out var value8))
		{
			DogExplosionPowerRange = value8.As<Vector2>();
		}
		if (info.TryGetProperty(PropertyName.DogSpawnPosition, out var value9))
		{
			DogSpawnPosition = value9.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.DamagedModel, out var value10))
		{
			DamagedModel = value10.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.NonDamagedModel, out var value11))
		{
			NonDamagedModel = value11.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.DamageVisualPercentage, out var value12))
		{
			DamageVisualPercentage = value12.As<float>();
		}
		if (info.TryGetProperty(PropertyName.DamageBreakSound, out var value13))
		{
			DamageBreakSound = value13.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.DeathParticles, out var value14))
		{
			DeathParticles = value14.As<GpuParticles3D>();
		}
		if (info.TryGetProperty(PropertyName.YarnPieceAmount, out var value15))
		{
			YarnPieceAmount = value15.As<int>();
		}
		if (info.TryGetProperty(PropertyName.YarnExplosionPowerRange, out var value16))
		{
			YarnExplosionPowerRange = value16.As<Vector2>();
		}
		if (info.TryGetProperty(PropertyName.YarnPieceScenes, out var value17))
		{
			YarnPieceScenes = value17.AsGodotObjectArray<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.YarnSpawnPosition, out var value18))
		{
			YarnSpawnPosition = value18.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.YarnSpawnRadius, out var value19))
		{
			YarnSpawnRadius = value19.As<float>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.CoreDeathComponent;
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
