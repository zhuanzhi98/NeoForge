using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/WormMovementComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class WormMovementComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName OnAreaEntered = "OnAreaEntered";

		public static readonly StringName OnPhysicsUpdate = "OnPhysicsUpdate";

		public static readonly StringName GetClosestPointOnWorm = "GetClosestPointOnWorm";

		public static readonly StringName UpdateWormPosition = "UpdateWormPosition";

		public static readonly StringName SpawnRandomParticle = "SpawnRandomParticle";

		public static readonly StringName GetBiomeMaterialAt = "GetBiomeMaterialAt";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName Speed = "Speed";

		public static readonly StringName Gravity = "Gravity";

		public static readonly StringName DigDistance = "DigDistance";

		public static readonly StringName DigRadius = "DigRadius";

		public static readonly StringName RecordingInterval = "RecordingInterval";

		public static readonly StringName LifeTimeAfterTargetReached = "LifeTimeAfterTargetReached";

		public static readonly StringName SegmentAmount = "SegmentAmount";

		public static readonly StringName SegmentScene = "SegmentScene";

		public static readonly StringName HeadSegmentScene = "HeadSegmentScene";

		public static readonly StringName TaildSegmentScene = "TaildSegmentScene";

		public static readonly StringName ParticleSystem = "ParticleSystem";

		public static readonly StringName ParticleSpawnInterval = "ParticleSpawnInterval";

		public static readonly StringName BuryParticleAmount = "BuryParticleAmount";

		public static readonly StringName DigParticleAmount = "DigParticleAmount";

		public static readonly StringName DigSegmentsParticleChance = "DigSegmentsParticleChance";

		public static readonly StringName DigParticleDistanceToPlayer = "DigParticleDistanceToPlayer";

		public static readonly StringName Damage = "Damage";

		public static readonly StringName KnockbackForce = "KnockbackForce";

		public static readonly StringName HomingDistance = "HomingDistance";

		public static readonly StringName HomingAccuracy = "HomingAccuracy";

		public static readonly StringName WormSoundPlayer = "WormSoundPlayer";

		public static readonly StringName Target = "Target";

		public static readonly StringName _lastDigPosition = "_lastDigPosition";

		public static readonly StringName _lastPosition = "_lastPosition";

		public static readonly StringName _particleSpawnTime = "_particleSpawnTime";

		public static readonly StringName _isHoming = "_isHoming";

		public static readonly StringName _startPosition = "_startPosition";

		public static readonly StringName _timeTargetReached = "_timeTargetReached";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public float Speed = 5f;

	[Export(PropertyHint.None, "")]
	public Vector3 Gravity = new Vector3(0f, -0.98100007f, 0f);

	[Export(PropertyHint.None, "")]
	public float DigDistance = 1f;

	[Export(PropertyHint.None, "")]
	public float DigRadius = 1.5f;

	[Export(PropertyHint.None, "")]
	public float RecordingInterval = 0.3f;

	[Export(PropertyHint.None, "")]
	public float LifeTimeAfterTargetReached = 10f;

	[Export(PropertyHint.None, "")]
	public int SegmentAmount = 20;

	[Export(PropertyHint.None, "")]
	public PackedScene SegmentScene;

	[Export(PropertyHint.None, "")]
	public PackedScene HeadSegmentScene;

	[Export(PropertyHint.None, "")]
	public PackedScene TaildSegmentScene;

	[Export(PropertyHint.None, "")]
	public DynamicParticleSystem ParticleSystem;

	[Export(PropertyHint.None, "")]
	public float ParticleSpawnInterval = 0.5f;

	[Export(PropertyHint.None, "")]
	public int BuryParticleAmount = 5;

	[Export(PropertyHint.None, "")]
	public int DigParticleAmount = 20;

	[Export(PropertyHint.None, "")]
	public float DigSegmentsParticleChance = 3f;

	[Export(PropertyHint.None, "")]
	public float DigParticleDistanceToPlayer = 20f;

	[Export(PropertyHint.None, "")]
	public ushort Damage = 500;

	[Export(PropertyHint.None, "")]
	public float KnockbackForce = 10f;

	[Export(PropertyHint.None, "")]
	public float HomingDistance = 5f;

	[Export(PropertyHint.None, "")]
	public float HomingAccuracy = 2f;

	[Export(PropertyHint.None, "")]
	public AudioStreamPlayer3D WormSoundPlayer;

	public Node3D Target;

	private Vector3 _lastDigPosition;

	private Vector3 _lastPosition;

	private List<Node3D> _segments = new List<Node3D>();

	private List<CollisionShape3D> _segmentColliders = new List<CollisionShape3D>();

	private List<Area3D> _segmentAreas = new List<Area3D>();

	private float _particleSpawnTime;

	private List<(Vector3, Basis, float)> _segmentHistory = new List<(Vector3, Basis, float)>();

	private List<(double, int)> _segmentTimes = new List<(double, int)>();

	private NetworkVarVector3 _currentPosition = new NetworkVarVector3();

	private NetworkVarVector3 _velocity = new NetworkVarVector3();

	private NetworkVarBool _isEnding = new NetworkVarBool();

	private NetworkVarFloat _currentTime = new NetworkVarFloat();

	private bool _isHoming = true;

	private Vector3 _startPosition;

	private double _timeTargetReached;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_currentPosition);
		Entity.NetworkComponent.RegisterVar(_isEnding);
		Entity.NetworkComponent.RegisterVar(_velocity);
		Entity.NetworkComponent.RegisterVar(_currentTime);
		_currentPosition.OnRemoteValueChanged += delegate(Vector3 vector3)
		{
			GetEntity<Node3D>().GlobalPosition = vector3;
		};
	}

	public void OnStart()
	{
		Node3D entity = GetEntity<Node3D>();
		_lastDigPosition = entity.GlobalPosition;
		_lastPosition = entity.GlobalPosition;
		_startPosition = entity.GlobalPosition;
		_isHoming = true;
		if (Entity.NetworkComponent.HasAuthority())
		{
			_velocity.Value = (Target.GlobalPosition - entity.GlobalPosition).Normalized() * Speed;
		}
		for (int i = 0; i < SegmentAmount; i++)
		{
			PackedScene packedScene = SegmentScene;
			if (i == 0)
			{
				packedScene = HeadSegmentScene;
			}
			if (i == SegmentAmount - 1)
			{
				packedScene = TaildSegmentScene;
			}
			Node3D node3D = (Node3D)packedScene.Instantiate(PackedScene.GenEditState.Disabled);
			_segments.Add(node3D);
			entity.AddChild(node3D, forceReadableName: false, InternalMode.Disabled);
			CollisionShape3D childOfType = Helper.GetChildOfType<CollisionShape3D>(node3D);
			_segmentColliders.Add(childOfType);
			childOfType.Reparent(entity);
			Area3D childOfType2 = Helper.GetChildOfType<Area3D>(node3D);
			childOfType2.BodyEntered += OnAreaEntered;
			_segmentAreas.Add(childOfType2);
			childOfType2.Reparent(entity);
			_segmentTimes.Add((0.0, 0));
		}
		_segmentHistory.Insert(0, (_startPosition, default(Basis).LookingAtSafe(Vector3.Zero, _velocity, Vector3.Up), _currentTime.Value));
	}

	public void OnDestroy()
	{
	}

	private void OnAreaEntered(Node3D obj)
	{
		if (obj is Player player && player.NetworkComponent.HasAuthority())
		{
			player.HitPointsComponent.TakeDamage(Damage);
			Vector3 vector = obj.Position - player.GlobalPosition;
			vector.Y = 0f;
			vector = vector.Normalized();
			vector.Y = 0.5f;
			vector = vector.Normalized();
			Vector3 vector2 = vector * KnockbackForce;
			player.ApplyCentralImpulseSafe(vector2 * player.Mass);
		}
	}

	public void OnPhysicsUpdate(double delta)
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			_currentTime.Value += (float)delta;
		}
		UpdateWormPosition(delta);
		if (!Player.LocalPlayer.IsValid())
		{
			return;
		}
		Node3D entity = GetEntity<Node3D>();
		_particleSpawnTime += (float)delta;
		if (_particleSpawnTime >= ParticleSpawnInterval)
		{
			_particleSpawnTime -= ParticleSpawnInterval;
			List<(double, int)> segmentTimes = _segmentTimes;
			if (segmentTimes[segmentTimes.Count - 1].Item2 == 0)
			{
				ParticleSystem.NumParticles = BuryParticleAmount;
				SpawnRandomParticle(_startPosition);
			}
			if ((bool)_isEnding)
			{
				ParticleSystem.NumParticles = BuryParticleAmount;
				SpawnRandomParticle(entity.GlobalPosition);
			}
		}
	}

	public Vector3 GetClosestPointOnWorm(Vector3 pos)
	{
		Node3D node3D = null;
		float num = float.MaxValue;
		for (int i = 0; i < _segments.Count; i++)
		{
			Node3D node3D2 = _segments[i];
			float num2 = node3D2.GlobalPosition.DistanceSquaredTo(pos);
			if (num2 < num)
			{
				num = num2;
				node3D = node3D2;
			}
		}
		return node3D?.GlobalPosition ?? GetEntity<Node3D>().GlobalPosition;
	}

	private void UpdateWormPosition(double delta)
	{
		Node3D entity = GetEntity<Node3D>();
		if (Entity.NetworkComponent.HasAuthority() && !_isEnding)
		{
			if (!Target.IsValid())
			{
				_isHoming = false;
				_timeTargetReached = (float)_currentTime;
			}
			if (_isHoming)
			{
				if (Target.GlobalPosition.DistanceTo(entity.GlobalPosition) > HomingDistance)
				{
					Vector3 to = (Target.GlobalPosition - entity.GlobalPosition).Normalized() * Speed;
					_velocity.Value = _velocity.Value.Lerp(to, HomingAccuracy * (float)delta);
				}
				else
				{
					_isHoming = false;
					_timeTargetReached = (float)_currentTime;
				}
			}
			if (!_isHoming)
			{
				_velocity.Value += Gravity * (float)delta;
			}
			if (_velocity.Value.Length() > Speed)
			{
				_velocity.Value = _velocity.Value.Normalized() * Speed;
			}
			entity.GlobalPosition += _velocity.Value * (float)delta;
			_currentPosition.Value = entity.GlobalPosition;
		}
		Vector3 globalPosition = entity.GlobalPosition;
		entity.LookAtSafe(entity.GlobalPosition - _velocity, Vector3.Up);
		if (!_isEnding)
		{
			float num = _currentTime;
			List<(Vector3, Basis, float)> segmentHistory = _segmentHistory;
			if (num - segmentHistory[segmentHistory.Count - 1].Item3 >= RecordingInterval)
			{
				_segmentHistory.Add((globalPosition, entity.GlobalBasis, _currentTime));
				_lastPosition = globalPosition;
			}
		}
		for (int i = 0; i < _segments.Count; i++)
		{
			Node3D node3D = _segments[i];
			CollisionShape3D collisionShape3D = _segmentColliders[i];
			Area3D area3D = _segmentAreas[i];
			if (_segmentHistory.Count <= i + 1)
			{
				node3D.GlobalPosition = _startPosition;
				collisionShape3D.GlobalPosition = _startPosition;
				area3D.GlobalPosition = _startPosition;
				continue;
			}
			(double, int) tuple = _segmentTimes[i];
			int num2 = tuple.Item2;
			_segmentTimes[i] = (tuple.Item1 + delta, tuple.Item2);
			if (num2 < _segmentHistory.Count - 2 && _segmentTimes[i].Item1 > (double)_segmentHistory[num2 + 1].Item3)
			{
				num2++;
				_segmentTimes[i] = (_segmentTimes[i].Item1, num2);
			}
			if (num2 >= _segmentHistory.Count - 1)
			{
				num2 = _segmentHistory.Count - 2;
			}
			double num3 = _segmentHistory[num2 + 1].Item3;
			double num4 = _segmentHistory[num2].Item3;
			Basis basis = _segmentHistory[num2 + 1].Item2.Orthonormalized();
			Basis target = _segmentHistory[num2].Item2.Orthonormalized();
			Vector3 item = _segmentHistory[num2 + 1].Item1;
			Vector3 item2 = _segmentHistory[num2].Item1;
			float value = (float)(_segmentTimes[i].Item1 - num3) / (float)(num4 - num3);
			value = Mathf.Clamp(value, 0f, 1f);
			Vector3 globalPosition2 = (collisionShape3D.GlobalPosition = (node3D.GlobalPosition = item.Lerp(item2, value)));
			area3D.GlobalPosition = globalPosition2;
			Basis globalBasis = basis.Slerp(target, value).Orthonormalized();
			if (globalBasis.IsFinite())
			{
				node3D.GlobalBasis = globalBasis;
			}
			collisionShape3D.GlobalRotation = node3D.GlobalRotation;
			area3D.GlobalRotation = node3D.GlobalRotation;
		}
		if (Player.LocalPlayer.IsValid())
		{
			WormSoundPlayer.GlobalPosition = GetClosestPointOnWorm(Player.LocalPlayer.CameraShakeComponent.GetCurrentCameraPosition());
		}
		if (Entity.NetworkComponent.HasAuthority() && !_isHoming)
		{
			if (!_isEnding && (double)(float)_currentTime - _timeTargetReached > (double)LifeTimeAfterTargetReached && (ProceduralCaveComponent.Instance.VoxelField.GetVoxelAtWorldPosition(entity.GlobalPosition + _velocity.Value.Normalized() * DigRadius * 1.5f).density < 0f || (double)(float)_currentTime - _timeTargetReached > (double)(LifeTimeAfterTargetReached * 3f)))
			{
				_isEnding.Value = true;
			}
			List<(double, int)> segmentTimes = _segmentTimes;
			double item3 = segmentTimes[segmentTimes.Count - 1].Item1;
			List<(Vector3, Basis, float)> segmentHistory2 = _segmentHistory;
			if (item3 > (double)segmentHistory2[segmentHistory2.Count - 1].Item3)
			{
				entity.QueueFree();
				return;
			}
		}
		if (!(globalPosition.DistanceSquaredTo(_lastDigPosition) > DigDistance * DigDistance))
		{
			return;
		}
		if (Player.LocalPlayer.IsValid() && Player.LocalPlayer.GlobalPosition.DistanceTo(globalPosition) < DigParticleDistanceToPlayer)
		{
			if (ProceduralCaveComponent.Instance.VoxelField.GetVoxelAtWorldPosition(globalPosition).density < 0f)
			{
				ParticleSystem.NumParticles = DigParticleAmount;
				SpawnRandomParticle(globalPosition);
			}
			for (int j = 0; j < _segments.Count; j++)
			{
				if ((float)GD.RandRange(0, 100) < DigSegmentsParticleChance)
				{
					ParticleSystem.NumParticles = DigParticleAmount;
					SpawnRandomParticle(_segments[j].GlobalPosition);
				}
			}
		}
		ProceduralCaveComponent.Instance.VoxelField.AddSphere(globalPosition, DigRadius, null, cut: true);
		ProceduralCaveComponent.Instance.VoxelField.ClearInstancedMeshesAtPosition(globalPosition, DigRadius + 1f);
		_lastDigPosition = globalPosition;
	}

	private void SpawnRandomParticle(Vector3 pos)
	{
		StandardMaterial3D obj = (StandardMaterial3D)ParticleSystem.Material;
		MaterialConfig biomeMaterialAt = GetBiomeMaterialAt(pos);
		obj.AlbedoColor = biomeMaterialAt.ParticleColor;
		DynamicParticleManager.Instance.SpawnParticleSystem(ParticleSystem, pos);
	}

	private MaterialConfig GetBiomeMaterialAt(Vector3 pos)
	{
		int indexForDepthPosition = ProceduralCaveComponent.Instance.GetIndexForDepthPosition(pos.RoundToVector3I());
		BiomeDepthMapping biomeMappingForDepthIndex = ProceduralCaveComponent.Instance.GetBiomeMappingForDepthIndex(indexForDepthPosition);
		if (biomeMappingForDepthIndex.IsValid())
		{
			return biomeMappingForDepthIndex.Biome.DefaultBiomeMaterial;
		}
		return ProceduralCaveComponent.Instance.GetMaterialForId(0);
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(10)
		{
			new MethodInfo(MethodName.OnReady, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnAreaEntered, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "obj", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(MethodName.OnPhysicsUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.GetClosestPointOnWorm, new PropertyInfo(Variant.Type.Vector3, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.UpdateWormPosition, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SpawnRandomParticle, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.GetBiomeMaterialAt, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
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
		if (method == MethodName.OnDestroy && args.Count == 0)
		{
			OnDestroy();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnAreaEntered && args.Count == 1)
		{
			OnAreaEntered(VariantUtils.ConvertTo<Node3D>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnPhysicsUpdate && args.Count == 1)
		{
			OnPhysicsUpdate(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GetClosestPointOnWorm && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<Vector3>(GetClosestPointOnWorm(VariantUtils.ConvertTo<Vector3>(in args[0])));
			return true;
		}
		if (method == MethodName.UpdateWormPosition && args.Count == 1)
		{
			UpdateWormPosition(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SpawnRandomParticle && args.Count == 1)
		{
			SpawnRandomParticle(VariantUtils.ConvertTo<Vector3>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GetBiomeMaterialAt && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<MaterialConfig>(GetBiomeMaterialAt(VariantUtils.ConvertTo<Vector3>(in args[0])));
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
		if (method == MethodName.OnAreaEntered)
		{
			return true;
		}
		if (method == MethodName.OnPhysicsUpdate)
		{
			return true;
		}
		if (method == MethodName.GetClosestPointOnWorm)
		{
			return true;
		}
		if (method == MethodName.UpdateWormPosition)
		{
			return true;
		}
		if (method == MethodName.SpawnRandomParticle)
		{
			return true;
		}
		if (method == MethodName.GetBiomeMaterialAt)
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
		if (name == PropertyName.Speed)
		{
			Speed = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.Gravity)
		{
			Gravity = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == PropertyName.DigDistance)
		{
			DigDistance = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.DigRadius)
		{
			DigRadius = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.RecordingInterval)
		{
			RecordingInterval = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.LifeTimeAfterTargetReached)
		{
			LifeTimeAfterTargetReached = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.SegmentAmount)
		{
			SegmentAmount = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.SegmentScene)
		{
			SegmentScene = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.HeadSegmentScene)
		{
			HeadSegmentScene = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.TaildSegmentScene)
		{
			TaildSegmentScene = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.ParticleSystem)
		{
			ParticleSystem = VariantUtils.ConvertTo<DynamicParticleSystem>(in value);
			return true;
		}
		if (name == PropertyName.ParticleSpawnInterval)
		{
			ParticleSpawnInterval = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.BuryParticleAmount)
		{
			BuryParticleAmount = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.DigParticleAmount)
		{
			DigParticleAmount = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.DigSegmentsParticleChance)
		{
			DigSegmentsParticleChance = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.DigParticleDistanceToPlayer)
		{
			DigParticleDistanceToPlayer = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.Damage)
		{
			Damage = VariantUtils.ConvertTo<ushort>(in value);
			return true;
		}
		if (name == PropertyName.KnockbackForce)
		{
			KnockbackForce = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.HomingDistance)
		{
			HomingDistance = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.HomingAccuracy)
		{
			HomingAccuracy = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.WormSoundPlayer)
		{
			WormSoundPlayer = VariantUtils.ConvertTo<AudioStreamPlayer3D>(in value);
			return true;
		}
		if (name == PropertyName.Target)
		{
			Target = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName._lastDigPosition)
		{
			_lastDigPosition = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == PropertyName._lastPosition)
		{
			_lastPosition = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == PropertyName._particleSpawnTime)
		{
			_particleSpawnTime = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._isHoming)
		{
			_isHoming = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._startPosition)
		{
			_startPosition = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == PropertyName._timeTargetReached)
		{
			_timeTargetReached = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Speed)
		{
			value = VariantUtils.CreateFrom(in Speed);
			return true;
		}
		if (name == PropertyName.Gravity)
		{
			value = VariantUtils.CreateFrom(in Gravity);
			return true;
		}
		if (name == PropertyName.DigDistance)
		{
			value = VariantUtils.CreateFrom(in DigDistance);
			return true;
		}
		if (name == PropertyName.DigRadius)
		{
			value = VariantUtils.CreateFrom(in DigRadius);
			return true;
		}
		if (name == PropertyName.RecordingInterval)
		{
			value = VariantUtils.CreateFrom(in RecordingInterval);
			return true;
		}
		if (name == PropertyName.LifeTimeAfterTargetReached)
		{
			value = VariantUtils.CreateFrom(in LifeTimeAfterTargetReached);
			return true;
		}
		if (name == PropertyName.SegmentAmount)
		{
			value = VariantUtils.CreateFrom(in SegmentAmount);
			return true;
		}
		if (name == PropertyName.SegmentScene)
		{
			value = VariantUtils.CreateFrom(in SegmentScene);
			return true;
		}
		if (name == PropertyName.HeadSegmentScene)
		{
			value = VariantUtils.CreateFrom(in HeadSegmentScene);
			return true;
		}
		if (name == PropertyName.TaildSegmentScene)
		{
			value = VariantUtils.CreateFrom(in TaildSegmentScene);
			return true;
		}
		if (name == PropertyName.ParticleSystem)
		{
			value = VariantUtils.CreateFrom(in ParticleSystem);
			return true;
		}
		if (name == PropertyName.ParticleSpawnInterval)
		{
			value = VariantUtils.CreateFrom(in ParticleSpawnInterval);
			return true;
		}
		if (name == PropertyName.BuryParticleAmount)
		{
			value = VariantUtils.CreateFrom(in BuryParticleAmount);
			return true;
		}
		if (name == PropertyName.DigParticleAmount)
		{
			value = VariantUtils.CreateFrom(in DigParticleAmount);
			return true;
		}
		if (name == PropertyName.DigSegmentsParticleChance)
		{
			value = VariantUtils.CreateFrom(in DigSegmentsParticleChance);
			return true;
		}
		if (name == PropertyName.DigParticleDistanceToPlayer)
		{
			value = VariantUtils.CreateFrom(in DigParticleDistanceToPlayer);
			return true;
		}
		if (name == PropertyName.Damage)
		{
			value = VariantUtils.CreateFrom(in Damage);
			return true;
		}
		if (name == PropertyName.KnockbackForce)
		{
			value = VariantUtils.CreateFrom(in KnockbackForce);
			return true;
		}
		if (name == PropertyName.HomingDistance)
		{
			value = VariantUtils.CreateFrom(in HomingDistance);
			return true;
		}
		if (name == PropertyName.HomingAccuracy)
		{
			value = VariantUtils.CreateFrom(in HomingAccuracy);
			return true;
		}
		if (name == PropertyName.WormSoundPlayer)
		{
			value = VariantUtils.CreateFrom(in WormSoundPlayer);
			return true;
		}
		if (name == PropertyName.Target)
		{
			value = VariantUtils.CreateFrom(in Target);
			return true;
		}
		if (name == PropertyName._lastDigPosition)
		{
			value = VariantUtils.CreateFrom(in _lastDigPosition);
			return true;
		}
		if (name == PropertyName._lastPosition)
		{
			value = VariantUtils.CreateFrom(in _lastPosition);
			return true;
		}
		if (name == PropertyName._particleSpawnTime)
		{
			value = VariantUtils.CreateFrom(in _particleSpawnTime);
			return true;
		}
		if (name == PropertyName._isHoming)
		{
			value = VariantUtils.CreateFrom(in _isHoming);
			return true;
		}
		if (name == PropertyName._startPosition)
		{
			value = VariantUtils.CreateFrom(in _startPosition);
			return true;
		}
		if (name == PropertyName._timeTargetReached)
		{
			value = VariantUtils.CreateFrom(in _timeTargetReached);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, PropertyName.Speed, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector3, PropertyName.Gravity, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.DigDistance, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.DigRadius, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.RecordingInterval, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.LifeTimeAfterTargetReached, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.SegmentAmount, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.SegmentScene, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.HeadSegmentScene, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.TaildSegmentScene, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ParticleSystem, PropertyHint.ResourceType, "DynamicParticleSystem", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.ParticleSpawnInterval, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.BuryParticleAmount, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.DigParticleAmount, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.DigSegmentsParticleChance, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.DigParticleDistanceToPlayer, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.Damage, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.KnockbackForce, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.HomingDistance, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.HomingAccuracy, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.WormSoundPlayer, PropertyHint.NodeType, "AudioStreamPlayer3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Target, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, PropertyName._lastDigPosition, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, PropertyName._lastPosition, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._particleSpawnTime, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName._isHoming, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, PropertyName._startPosition, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._timeTargetReached, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Speed, Variant.From(in Speed));
		info.AddProperty(PropertyName.Gravity, Variant.From(in Gravity));
		info.AddProperty(PropertyName.DigDistance, Variant.From(in DigDistance));
		info.AddProperty(PropertyName.DigRadius, Variant.From(in DigRadius));
		info.AddProperty(PropertyName.RecordingInterval, Variant.From(in RecordingInterval));
		info.AddProperty(PropertyName.LifeTimeAfterTargetReached, Variant.From(in LifeTimeAfterTargetReached));
		info.AddProperty(PropertyName.SegmentAmount, Variant.From(in SegmentAmount));
		info.AddProperty(PropertyName.SegmentScene, Variant.From(in SegmentScene));
		info.AddProperty(PropertyName.HeadSegmentScene, Variant.From(in HeadSegmentScene));
		info.AddProperty(PropertyName.TaildSegmentScene, Variant.From(in TaildSegmentScene));
		info.AddProperty(PropertyName.ParticleSystem, Variant.From(in ParticleSystem));
		info.AddProperty(PropertyName.ParticleSpawnInterval, Variant.From(in ParticleSpawnInterval));
		info.AddProperty(PropertyName.BuryParticleAmount, Variant.From(in BuryParticleAmount));
		info.AddProperty(PropertyName.DigParticleAmount, Variant.From(in DigParticleAmount));
		info.AddProperty(PropertyName.DigSegmentsParticleChance, Variant.From(in DigSegmentsParticleChance));
		info.AddProperty(PropertyName.DigParticleDistanceToPlayer, Variant.From(in DigParticleDistanceToPlayer));
		info.AddProperty(PropertyName.Damage, Variant.From(in Damage));
		info.AddProperty(PropertyName.KnockbackForce, Variant.From(in KnockbackForce));
		info.AddProperty(PropertyName.HomingDistance, Variant.From(in HomingDistance));
		info.AddProperty(PropertyName.HomingAccuracy, Variant.From(in HomingAccuracy));
		info.AddProperty(PropertyName.WormSoundPlayer, Variant.From(in WormSoundPlayer));
		info.AddProperty(PropertyName.Target, Variant.From(in Target));
		info.AddProperty(PropertyName._lastDigPosition, Variant.From(in _lastDigPosition));
		info.AddProperty(PropertyName._lastPosition, Variant.From(in _lastPosition));
		info.AddProperty(PropertyName._particleSpawnTime, Variant.From(in _particleSpawnTime));
		info.AddProperty(PropertyName._isHoming, Variant.From(in _isHoming));
		info.AddProperty(PropertyName._startPosition, Variant.From(in _startPosition));
		info.AddProperty(PropertyName._timeTargetReached, Variant.From(in _timeTargetReached));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Speed, out var value))
		{
			Speed = value.As<float>();
		}
		if (info.TryGetProperty(PropertyName.Gravity, out var value2))
		{
			Gravity = value2.As<Vector3>();
		}
		if (info.TryGetProperty(PropertyName.DigDistance, out var value3))
		{
			DigDistance = value3.As<float>();
		}
		if (info.TryGetProperty(PropertyName.DigRadius, out var value4))
		{
			DigRadius = value4.As<float>();
		}
		if (info.TryGetProperty(PropertyName.RecordingInterval, out var value5))
		{
			RecordingInterval = value5.As<float>();
		}
		if (info.TryGetProperty(PropertyName.LifeTimeAfterTargetReached, out var value6))
		{
			LifeTimeAfterTargetReached = value6.As<float>();
		}
		if (info.TryGetProperty(PropertyName.SegmentAmount, out var value7))
		{
			SegmentAmount = value7.As<int>();
		}
		if (info.TryGetProperty(PropertyName.SegmentScene, out var value8))
		{
			SegmentScene = value8.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.HeadSegmentScene, out var value9))
		{
			HeadSegmentScene = value9.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.TaildSegmentScene, out var value10))
		{
			TaildSegmentScene = value10.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.ParticleSystem, out var value11))
		{
			ParticleSystem = value11.As<DynamicParticleSystem>();
		}
		if (info.TryGetProperty(PropertyName.ParticleSpawnInterval, out var value12))
		{
			ParticleSpawnInterval = value12.As<float>();
		}
		if (info.TryGetProperty(PropertyName.BuryParticleAmount, out var value13))
		{
			BuryParticleAmount = value13.As<int>();
		}
		if (info.TryGetProperty(PropertyName.DigParticleAmount, out var value14))
		{
			DigParticleAmount = value14.As<int>();
		}
		if (info.TryGetProperty(PropertyName.DigSegmentsParticleChance, out var value15))
		{
			DigSegmentsParticleChance = value15.As<float>();
		}
		if (info.TryGetProperty(PropertyName.DigParticleDistanceToPlayer, out var value16))
		{
			DigParticleDistanceToPlayer = value16.As<float>();
		}
		if (info.TryGetProperty(PropertyName.Damage, out var value17))
		{
			Damage = value17.As<ushort>();
		}
		if (info.TryGetProperty(PropertyName.KnockbackForce, out var value18))
		{
			KnockbackForce = value18.As<float>();
		}
		if (info.TryGetProperty(PropertyName.HomingDistance, out var value19))
		{
			HomingDistance = value19.As<float>();
		}
		if (info.TryGetProperty(PropertyName.HomingAccuracy, out var value20))
		{
			HomingAccuracy = value20.As<float>();
		}
		if (info.TryGetProperty(PropertyName.WormSoundPlayer, out var value21))
		{
			WormSoundPlayer = value21.As<AudioStreamPlayer3D>();
		}
		if (info.TryGetProperty(PropertyName.Target, out var value22))
		{
			Target = value22.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName._lastDigPosition, out var value23))
		{
			_lastDigPosition = value23.As<Vector3>();
		}
		if (info.TryGetProperty(PropertyName._lastPosition, out var value24))
		{
			_lastPosition = value24.As<Vector3>();
		}
		if (info.TryGetProperty(PropertyName._particleSpawnTime, out var value25))
		{
			_particleSpawnTime = value25.As<float>();
		}
		if (info.TryGetProperty(PropertyName._isHoming, out var value26))
		{
			_isHoming = value26.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._startPosition, out var value27))
		{
			_startPosition = value27.As<Vector3>();
		}
		if (info.TryGetProperty(PropertyName._timeTargetReached, out var value28))
		{
			_timeTargetReached = value28.As<double>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.WormMovementComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public LifecycleUpdateType GetUpdateType()
	{
		return LifecycleUpdateType.PhysicUpdate;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ProcessNotification(int what)
	{
		LifecycleHelper.ProcessNotification(this, this, what);
	}
}
