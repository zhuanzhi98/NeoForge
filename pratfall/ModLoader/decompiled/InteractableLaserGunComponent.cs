using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[ScriptPath("res://scripts/gameplay/interaction/interactables/InteractableLaserGunComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class InteractableLaserGunComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName Shoot = "Shoot";

		public static readonly StringName ShootBeam = "ShootBeam";

		public static readonly StringName SpawnLaserLine = "SpawnLaserLine";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName Interactable = "Interactable";

		public static readonly StringName Ammo = "Ammo";

		public static readonly StringName AmmoLabel = "AmmoLabel";

		public static readonly StringName ShootAudio = "ShootAudio";

		public static readonly StringName LaserAudio = "LaserAudio";

		public static readonly StringName EmptyAudio = "EmptyAudio";

		public static readonly StringName HitAudio = "HitAudio";

		public static readonly StringName LaserLineScene = "LaserLineScene";

		public static readonly StringName LaserBeamOrigin = "LaserBeamOrigin";

		public static readonly StringName AmmoNodes = "AmmoNodes";

		public static readonly StringName Bounces = "Bounces";

		public static readonly StringName BeamDelay = "BeamDelay";

		public static readonly StringName BeamLifetime = "BeamLifetime";

		public static readonly StringName ExplosionDelay = "ExplosionDelay";

		public static readonly StringName ExplosionRadius = "ExplosionRadius";

		public static readonly StringName ExplosionDamage = "ExplosionDamage";

		public static readonly StringName InfiniteAmmoCooldown = "InfiniteAmmoCooldown";

		public static readonly StringName _lastShootTime = "_lastShootTime";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public InteractableComponent Interactable;

	[Export(PropertyHint.None, "")]
	public int Ammo = 3;

	[Export(PropertyHint.None, "")]
	public Label3D AmmoLabel;

	[Export(PropertyHint.None, "")]
	public AudioClip ShootAudio;

	[Export(PropertyHint.None, "")]
	public AudioClip LaserAudio;

	[Export(PropertyHint.None, "")]
	public AudioClip EmptyAudio;

	[Export(PropertyHint.None, "")]
	public AudioClip HitAudio;

	[Export(PropertyHint.None, "")]
	public PackedScene LaserLineScene;

	[Export(PropertyHint.None, "")]
	public Node3D LaserBeamOrigin;

	[Export(PropertyHint.None, "")]
	public Node3D[] AmmoNodes;

	[Export(PropertyHint.None, "")]
	public int Bounces = 3;

	[Export(PropertyHint.None, "")]
	public float BeamDelay = 0.2f;

	[Export(PropertyHint.None, "")]
	public float BeamLifetime = 0.3f;

	[Export(PropertyHint.None, "")]
	public float ExplosionDelay = 1f;

	[Export(PropertyHint.None, "")]
	public float ExplosionRadius = 2f;

	[Export(PropertyHint.None, "")]
	public float ExplosionDamage = 300f;

	[Export(PropertyHint.None, "")]
	public float InfiniteAmmoCooldown = 0.5f;

	private readonly NetworkVarInt _currentAmmo = new NetworkVarInt();

	private double _lastShootTime;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_currentAmmo);
		_currentAmmo.OnValueChanged += delegate(int newValue)
		{
			AmmoLabel.Text = $"{newValue}";
			if (AmmoNodes != null)
			{
				for (int i = 0; i < AmmoNodes.Length; i++)
				{
					AmmoNodes[i].Visible = i < newValue;
				}
			}
		};
	}

	public void OnStart()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
		if (Entity.NetworkComponent.HasAuthority())
		{
			_currentAmmo.Value = Ammo;
		}
		InteractableComponent interactable = Interactable;
		interactable.OnPrimaryAction = (Action<InteractionComponent, InteractableComponent>)Delegate.Combine(interactable.OnPrimaryAction, (Action<InteractionComponent, InteractableComponent>)delegate
		{
			bool gameSettings = CustomGameManager.GetGameSettings(CustomGameSettings.InfiniteAmmo, defaultValue: false);
			if (!gameSettings || !((double)Time.GetTicksMsec() - _lastShootTime < (double)(InfiniteAmmoCooldown * 1000f)))
			{
				RigidBody3D entity = GetEntity<RigidBody3D>();
				if (_currentAmmo.Value > 0)
				{
					ShootAudio.Play(entity.GlobalPosition);
					if (Entity.NetworkComponent.HasAuthority() && Shoot())
					{
						_lastShootTime = Time.GetTicksMsec();
						if (!gameSettings)
						{
							_currentAmmo.Value--;
						}
					}
				}
				else
				{
					EmptyAudio.Play(entity.GlobalPosition);
				}
			}
		});
	}

	public void OnDestroy()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 124)
		{
			NetworkEvent<Vector3, Vector3> networkEvent = eventData.GetEvent<NetworkEvent<Vector3, Vector3>>();
			LaserAudio.Play((networkEvent.Value1 + networkEvent.Value2) / 2f);
		}
	}

	private bool Shoot()
	{
		if (!Interactable.IsValid() || !Interactable.CurrentInteractableHolder.IsValid())
		{
			return false;
		}
		Node3D holdTransform = Interactable.CurrentInteractableHolder.HoldTransform;
		if (!holdTransform.IsValid())
		{
			return false;
		}
		if (!ShootBeam(holdTransform.GlobalPosition, holdTransform.GlobalBasis.Z, Bounces))
		{
			return false;
		}
		return true;
	}

	private bool ShootBeam(Vector3 from, Vector3 dir, int beams)
	{
		bool flag = beams == Bounces;
		beams--;
		if (beams < 0)
		{
			return true;
		}
		RigidBody3D entity = GetEntity<RigidBody3D>();
		Vector3 to = from + dir * 100f;
		if (PhysicsHelper.RaycastGround(entity.GetWorld3D().DirectSpaceState, from, to, out var hitPoint, out var normal, out var _, collideEverything: false, collidePlayers: true))
		{
			if (flag)
			{
				from = LaserBeamOrigin.GlobalPosition;
			}
			SpawnLaserLine(from, hitPoint);
			HitAudio.Play(hitPoint);
			WaitJob.Create(delegate
			{
				if (this.IsValid())
				{
					ExplosionManager.Instance.SpawnExplosionInNetwork(hitPoint, ExplosionRadius, ExplosionDamage, 1f);
				}
			}, ExplosionDelay);
			Vector3 newNormal = dir.Bounce(normal);
			WaitJob.Create(delegate
			{
				if (this.IsValid())
				{
					ShootBeam(hitPoint, newNormal, beams);
				}
			}, BeamDelay);
			return true;
		}
		SpawnLaserLine(from, to);
		return false;
	}

	private void SpawnLaserLine(Vector3 from, Vector3 to)
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			Entity.NetworkComponent.SendEvent(124, new NetworkEvent<Vector3, Vector3>(from, to), NetworkMessageSendOption.Reliable, "Constants.EventIdLaserBeamSpawn");
		}
		NetworkSpawnResult networkSpawnResult = Network.ComponentManager.SpawnNetworkPrefab(LaserLineScene);
		Node3D node = networkSpawnResult.RootNode as Node3D;
		IEntity obj = networkSpawnResult.RootNode as IEntity;
		obj.LineComponent.StartPosition.Value = from;
		obj.LineComponent.EndPosition.Value = to;
		LaserAudio.Play((from + to) / 2f);
		WaitJob.Create(delegate
		{
			if (node.IsValid())
			{
				node.QueueFree();
			}
		}, BeamLifetime);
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
			new MethodInfo(MethodName.Shoot, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ShootBeam, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "from", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "dir", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "beams", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SpawnLaserLine, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "from", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "to", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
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
		if (method == MethodName.Shoot && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<bool>(Shoot());
			return true;
		}
		if (method == MethodName.ShootBeam && args.Count == 3)
		{
			ret = VariantUtils.CreateFrom<bool>(ShootBeam(VariantUtils.ConvertTo<Vector3>(in args[0]), VariantUtils.ConvertTo<Vector3>(in args[1]), VariantUtils.ConvertTo<int>(in args[2])));
			return true;
		}
		if (method == MethodName.SpawnLaserLine && args.Count == 2)
		{
			SpawnLaserLine(VariantUtils.ConvertTo<Vector3>(in args[0]), VariantUtils.ConvertTo<Vector3>(in args[1]));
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
		if (method == MethodName.Shoot)
		{
			return true;
		}
		if (method == MethodName.ShootBeam)
		{
			return true;
		}
		if (method == MethodName.SpawnLaserLine)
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
		if (name == PropertyName.Ammo)
		{
			Ammo = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.AmmoLabel)
		{
			AmmoLabel = VariantUtils.ConvertTo<Label3D>(in value);
			return true;
		}
		if (name == PropertyName.ShootAudio)
		{
			ShootAudio = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.LaserAudio)
		{
			LaserAudio = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.EmptyAudio)
		{
			EmptyAudio = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.HitAudio)
		{
			HitAudio = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.LaserLineScene)
		{
			LaserLineScene = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.LaserBeamOrigin)
		{
			LaserBeamOrigin = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.AmmoNodes)
		{
			AmmoNodes = VariantUtils.ConvertToSystemArrayOfGodotObject<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.Bounces)
		{
			Bounces = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.BeamDelay)
		{
			BeamDelay = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.BeamLifetime)
		{
			BeamLifetime = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.ExplosionDelay)
		{
			ExplosionDelay = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.ExplosionRadius)
		{
			ExplosionRadius = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.ExplosionDamage)
		{
			ExplosionDamage = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.InfiniteAmmoCooldown)
		{
			InfiniteAmmoCooldown = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._lastShootTime)
		{
			_lastShootTime = VariantUtils.ConvertTo<double>(in value);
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
		if (name == PropertyName.Ammo)
		{
			value = VariantUtils.CreateFrom(in Ammo);
			return true;
		}
		if (name == PropertyName.AmmoLabel)
		{
			value = VariantUtils.CreateFrom(in AmmoLabel);
			return true;
		}
		if (name == PropertyName.ShootAudio)
		{
			value = VariantUtils.CreateFrom(in ShootAudio);
			return true;
		}
		if (name == PropertyName.LaserAudio)
		{
			value = VariantUtils.CreateFrom(in LaserAudio);
			return true;
		}
		if (name == PropertyName.EmptyAudio)
		{
			value = VariantUtils.CreateFrom(in EmptyAudio);
			return true;
		}
		if (name == PropertyName.HitAudio)
		{
			value = VariantUtils.CreateFrom(in HitAudio);
			return true;
		}
		if (name == PropertyName.LaserLineScene)
		{
			value = VariantUtils.CreateFrom(in LaserLineScene);
			return true;
		}
		if (name == PropertyName.LaserBeamOrigin)
		{
			value = VariantUtils.CreateFrom(in LaserBeamOrigin);
			return true;
		}
		if (name == PropertyName.AmmoNodes)
		{
			GodotObject[] ammoNodes = AmmoNodes;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(ammoNodes);
			return true;
		}
		if (name == PropertyName.Bounces)
		{
			value = VariantUtils.CreateFrom(in Bounces);
			return true;
		}
		if (name == PropertyName.BeamDelay)
		{
			value = VariantUtils.CreateFrom(in BeamDelay);
			return true;
		}
		if (name == PropertyName.BeamLifetime)
		{
			value = VariantUtils.CreateFrom(in BeamLifetime);
			return true;
		}
		if (name == PropertyName.ExplosionDelay)
		{
			value = VariantUtils.CreateFrom(in ExplosionDelay);
			return true;
		}
		if (name == PropertyName.ExplosionRadius)
		{
			value = VariantUtils.CreateFrom(in ExplosionRadius);
			return true;
		}
		if (name == PropertyName.ExplosionDamage)
		{
			value = VariantUtils.CreateFrom(in ExplosionDamage);
			return true;
		}
		if (name == PropertyName.InfiniteAmmoCooldown)
		{
			value = VariantUtils.CreateFrom(in InfiniteAmmoCooldown);
			return true;
		}
		if (name == PropertyName._lastShootTime)
		{
			value = VariantUtils.CreateFrom(in _lastShootTime);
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
			new PropertyInfo(Variant.Type.Int, PropertyName.Ammo, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.AmmoLabel, PropertyHint.NodeType, "Label3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ShootAudio, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.LaserAudio, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.EmptyAudio, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.HitAudio, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.LaserLineScene, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.LaserBeamOrigin, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Array, PropertyName.AmmoNodes, PropertyHint.TypeString, "24/34:Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.Bounces, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.BeamDelay, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.BeamLifetime, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.ExplosionDelay, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.ExplosionRadius, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.ExplosionDamage, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.InfiniteAmmoCooldown, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName._lastShootTime, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Interactable, Variant.From(in Interactable));
		info.AddProperty(PropertyName.Ammo, Variant.From(in Ammo));
		info.AddProperty(PropertyName.AmmoLabel, Variant.From(in AmmoLabel));
		info.AddProperty(PropertyName.ShootAudio, Variant.From(in ShootAudio));
		info.AddProperty(PropertyName.LaserAudio, Variant.From(in LaserAudio));
		info.AddProperty(PropertyName.EmptyAudio, Variant.From(in EmptyAudio));
		info.AddProperty(PropertyName.HitAudio, Variant.From(in HitAudio));
		info.AddProperty(PropertyName.LaserLineScene, Variant.From(in LaserLineScene));
		info.AddProperty(PropertyName.LaserBeamOrigin, Variant.From(in LaserBeamOrigin));
		StringName ammoNodes = PropertyName.AmmoNodes;
		GodotObject[] ammoNodes2 = AmmoNodes;
		info.AddProperty(ammoNodes, Variant.CreateFrom(ammoNodes2));
		info.AddProperty(PropertyName.Bounces, Variant.From(in Bounces));
		info.AddProperty(PropertyName.BeamDelay, Variant.From(in BeamDelay));
		info.AddProperty(PropertyName.BeamLifetime, Variant.From(in BeamLifetime));
		info.AddProperty(PropertyName.ExplosionDelay, Variant.From(in ExplosionDelay));
		info.AddProperty(PropertyName.ExplosionRadius, Variant.From(in ExplosionRadius));
		info.AddProperty(PropertyName.ExplosionDamage, Variant.From(in ExplosionDamage));
		info.AddProperty(PropertyName.InfiniteAmmoCooldown, Variant.From(in InfiniteAmmoCooldown));
		info.AddProperty(PropertyName._lastShootTime, Variant.From(in _lastShootTime));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Interactable, out var value))
		{
			Interactable = value.As<InteractableComponent>();
		}
		if (info.TryGetProperty(PropertyName.Ammo, out var value2))
		{
			Ammo = value2.As<int>();
		}
		if (info.TryGetProperty(PropertyName.AmmoLabel, out var value3))
		{
			AmmoLabel = value3.As<Label3D>();
		}
		if (info.TryGetProperty(PropertyName.ShootAudio, out var value4))
		{
			ShootAudio = value4.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.LaserAudio, out var value5))
		{
			LaserAudio = value5.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.EmptyAudio, out var value6))
		{
			EmptyAudio = value6.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.HitAudio, out var value7))
		{
			HitAudio = value7.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.LaserLineScene, out var value8))
		{
			LaserLineScene = value8.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.LaserBeamOrigin, out var value9))
		{
			LaserBeamOrigin = value9.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.AmmoNodes, out var value10))
		{
			AmmoNodes = value10.AsGodotObjectArray<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.Bounces, out var value11))
		{
			Bounces = value11.As<int>();
		}
		if (info.TryGetProperty(PropertyName.BeamDelay, out var value12))
		{
			BeamDelay = value12.As<float>();
		}
		if (info.TryGetProperty(PropertyName.BeamLifetime, out var value13))
		{
			BeamLifetime = value13.As<float>();
		}
		if (info.TryGetProperty(PropertyName.ExplosionDelay, out var value14))
		{
			ExplosionDelay = value14.As<float>();
		}
		if (info.TryGetProperty(PropertyName.ExplosionRadius, out var value15))
		{
			ExplosionRadius = value15.As<float>();
		}
		if (info.TryGetProperty(PropertyName.ExplosionDamage, out var value16))
		{
			ExplosionDamage = value16.As<float>();
		}
		if (info.TryGetProperty(PropertyName.InfiniteAmmoCooldown, out var value17))
		{
			InfiniteAmmoCooldown = value17.As<float>();
		}
		if (info.TryGetProperty(PropertyName._lastShootTime, out var value18))
		{
			_lastShootTime = value18.As<double>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.InteractableLaserGunComponent;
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
