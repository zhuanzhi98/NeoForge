using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/WormSpawnComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class WormSpawnComponent : Node3D, IComponent, ILifecycleHandler
{
	public new class MethodName : Node3D.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName PrintCurrentSeedHowLongToWorm = "PrintCurrentSeedHowLongToWorm";

		public static readonly StringName PrintRandomSeedHowLongToWorm = "PrintRandomSeedHowLongToWorm";

		public static readonly StringName PrintHowLongToWorm = "PrintHowLongToWorm";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName OnUpdate = "OnUpdate";

		public static readonly StringName RollWormCheck = "RollWormCheck";

		public static readonly StringName GetRandomNextSpawnCheckInterval = "GetRandomNextSpawnCheckInterval";

		public static readonly StringName GetWormChance = "GetWormChance";

		public static readonly StringName TriggerRandomEarthquake = "TriggerRandomEarthquake";

		public static readonly StringName SpawnRandomParticle = "SpawnRandomParticle";

		public static readonly StringName GetBiomeMaterialAt = "GetBiomeMaterialAt";

		public static readonly StringName TriggerWorm = "TriggerWorm";

		public static readonly StringName SkipToNextCheck = "SkipToNextCheck";

		public static readonly StringName KillWorm = "KillWorm";

		public static readonly StringName SpawnWorm = "SpawnWorm";

		public static readonly StringName IsPositionAllowedToSpawnWorm = "IsPositionAllowedToSpawnWorm";

		public static readonly StringName IsPositionCloseToPlayer = "IsPositionCloseToPlayer";

		public static readonly StringName GetRandomPlayer = "GetRandomPlayer";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node3D.PropertyName
	{
		public static readonly StringName IsQuakeRunning = "IsQuakeRunning";

		public static readonly StringName WormScene = "WormScene";

		public static readonly StringName Spawn = "Spawn";

		public static readonly StringName SpawnRadius = "SpawnRadius";

		public static readonly StringName SpawnCheckInterval = "SpawnCheckInterval";

		public static readonly StringName WormSpawnChance = "WormSpawnChance";

		public static readonly StringName WormCooldown = "WormCooldown";

		public static readonly StringName WormAppearRange = "WormAppearRange";

		public static readonly StringName WormAppearInterval = "WormAppearInterval";

		public static readonly StringName WormSpawnAwayRadius = "WormSpawnAwayRadius";

		public static readonly StringName EarthquakeDuration = "EarthquakeDuration";

		public static readonly StringName FakeShakeLowerIntensityChance = "FakeShakeLowerIntensityChance";

		public static readonly StringName LowerIntensityRange = "LowerIntensityRange";

		public static readonly StringName ParticleSystem = "ParticleSystem";

		public static readonly StringName ParticleSpawnDistance = "ParticleSpawnDistance";

		public static readonly StringName ParticleSpawnRadius = "ParticleSpawnRadius";

		public static readonly StringName ParticleSpawnInterval = "ParticleSpawnInterval";

		public static readonly StringName ParticleAmountBase = "ParticleAmountBase";

		public static readonly StringName ParticleAmountByDistance = "ParticleAmountByDistance";

		public static readonly StringName QuakeSoundPlayer = "QuakeSoundPlayer";

		public static readonly StringName _worm = "_worm";

		public static readonly StringName _timeUntilNextCheck = "_timeUntilNextCheck";

		public static readonly StringName _wormAppearCount = "_wormAppearCount";

		public static readonly StringName _wormAppearDelay = "_wormAppearDelay";

		public static readonly StringName particleSpawnTime = "particleSpawnTime";

		public static readonly StringName _wormWasValid = "_wormWasValid";

		public static readonly StringName _wormFrequency = "_wormFrequency";
	}

	public new class SignalName : Node3D.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public PackedScene WormScene;

	[Export(PropertyHint.None, "")]
	public bool Spawn = true;

	[Export(PropertyHint.None, "")]
	public float SpawnRadius = 50f;

	[Export(PropertyHint.None, "")]
	public Vector2 SpawnCheckInterval = new Vector2(180f, 480f);

	[Export(PropertyHint.None, "")]
	public float WormSpawnChance = 30f;

	[Export(PropertyHint.None, "")]
	public float WormCooldown = 900f;

	[Export(PropertyHint.None, "")]
	public Vector2 WormAppearRange = new Vector2(1f, 3f);

	[Export(PropertyHint.None, "")]
	public Vector2 WormAppearInterval = new Vector2(20f, 60f);

	[Export(PropertyHint.None, "")]
	public float WormSpawnAwayRadius = 10f;

	[Export(PropertyHint.None, "")]
	public Vector2 EarthquakeDuration = new Vector2(20f, 30f);

	[Export(PropertyHint.None, "")]
	public float FakeShakeLowerIntensityChance = 75f;

	[Export(PropertyHint.None, "")]
	public Vector2 LowerIntensityRange = new Vector2(0.1f, 0.4f);

	[Export(PropertyHint.None, "")]
	public DynamicParticleSystem ParticleSystem;

	[Export(PropertyHint.None, "")]
	public float ParticleSpawnDistance = 20f;

	[Export(PropertyHint.None, "")]
	public float ParticleSpawnRadius = 3f;

	[Export(PropertyHint.None, "")]
	public float ParticleSpawnInterval = 0.5f;

	[Export(PropertyHint.None, "")]
	public float ParticleAmountBase = 10f;

	[Export(PropertyHint.None, "")]
	public float ParticleAmountByDistance = -0.1f;

	[Export(PropertyHint.None, "")]
	public AudioStreamPlayer3D QuakeSoundPlayer;

	private StaticBody3DEntity _worm;

	private Pcg32 _random;

	private float _timeUntilNextCheck = -1f;

	private int _wormAppearCount;

	private float _wormAppearDelay;

	private float particleSpawnTime;

	private bool _wormWasValid;

	private NetworkVarBool _isEarthquakeTriggered = new NetworkVarBool();

	private NetworkVarVector3 _quakePosition = new NetworkVarVector3();

	private CustomGameSettingsOffLowDefaultHigh _wormFrequency;

	private IEntity __internalEntity;

	public bool IsQuakeRunning => _isEarthquakeTriggered;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		_wormFrequency = CustomGameManager.GetGameSettings(CustomGameSettings.WormSpawnFrequency, CustomGameSettingsOffLowDefaultHigh.Default);
		Entity.NetworkComponent.RegisterVar(_isEarthquakeTriggered);
		Entity.NetworkComponent.RegisterVar(_quakePosition);
		_quakePosition.OnValueChanged += delegate(Vector3 pos)
		{
			QuakeSoundPlayer.GlobalPosition = pos;
		};
		_isEarthquakeTriggered.OnValueChanged += delegate(bool b)
		{
			if (b && !QuakeSoundPlayer.IsPlaying())
			{
				QuakeSoundPlayer.Play();
			}
			else if (!b && QuakeSoundPlayer.IsPlaying())
			{
				QuakeSoundPlayer.Stop();
			}
			if (!b && Player.LocalPlayer.IsValid())
			{
				Player.LocalPlayer.CameraShakeComponent.StopShake();
			}
		};
	}

	public void OnStart()
	{
		_random = new Pcg32((ulong)ProceduralCaveComponent.Instance.WorldSeed);
		_timeUntilNextCheck = GetRandomNextSpawnCheckInterval();
	}

	[DebugAction("Worm")]
	private void PrintCurrentSeedHowLongToWorm()
	{
		PrintHowLongToWorm((ulong)ProceduralCaveComponent.Instance.WorldSeed);
	}

	[DebugAction("Worm")]
	private void PrintRandomSeedHowLongToWorm()
	{
		PrintHowLongToWorm((ulong)GD.RandRange(-10000, 10000));
	}

	private void PrintHowLongToWorm(ulong seed)
	{
		Pcg32 pcg = new Pcg32(seed);
		float num = pcg.Next(SpawnCheckInterval.X, SpawnCheckInterval.Y);
		int num2 = 0;
		while (!((float)pcg.Next(0, 100) < GetWormChance()))
		{
			num2++;
			pcg.Next(SpawnCheckInterval.X, SpawnCheckInterval.Y);
			num += num;
			pcg.Next(EarthquakeDuration.X, EarthquakeDuration.Y);
			Vector3 zero = Vector3.Zero;
			zero.X = pcg.Next(-1f, 1f);
			zero.Y = pcg.Next(-0.2f, 0.2f);
			zero.Z = pcg.Next(-1f, 1f);
			zero = zero.Normalized();
			_ = Vector3.Zero;
			if ((float)pcg.Next(0, 100) < FakeShakeLowerIntensityChance)
			{
				float num3 = pcg.Next(LowerIntensityRange.X, LowerIntensityRange.Y);
				_ = Vector3.Down * 30f * (1f - num3);
			}
			pcg.Next(0, PlayerManager.Instance.GetAllPlayer().Count);
		}
		_ = WormCooldown;
		pcg.Next(SpawnCheckInterval.X, SpawnCheckInterval.Y);
		for (float num4 = pcg.Next((int)WormAppearRange.X, (int)WormAppearRange.Y + 1); num4 > 0f; num4 -= 1f)
		{
			pcg.Next((int)WormAppearInterval.X, (int)WormAppearInterval.Y);
			pcg.Next(0, PlayerManager.Instance.GetAllPlayer().Count);
		}
	}

	public void OnDestroy()
	{
		if (Player.LocalPlayer.IsValid())
		{
			Player.LocalPlayer.CameraShakeComponent.StopShake();
		}
	}

	public void OnUpdate(double delta)
	{
		if ((WorldEntity.Instance.IsValid() && WorldEntity.Instance.IsHub) || !Player.LocalPlayer.IsValid() || _wormFrequency == CustomGameSettingsOffLowDefaultHigh.Off)
		{
			return;
		}
		if (Entity.NetworkComponent.HasAuthority())
		{
			_timeUntilNextCheck -= (float)delta;
			if (_timeUntilNextCheck < 0f)
			{
				RollWormCheck();
			}
			if (!_worm.IsValid())
			{
				if (_wormWasValid)
				{
					_wormWasValid = false;
					if ((bool)_isEarthquakeTriggered)
					{
						_isEarthquakeTriggered.Value = false;
					}
				}
				if (_wormAppearCount > 0)
				{
					_wormAppearDelay -= (float)delta;
					if (_wormAppearDelay < 0f)
					{
						_wormAppearDelay = _random.Next((int)WormAppearInterval.X, (int)WormAppearInterval.Y);
						if (GetRandomPositionAroundPlayers(out var pos, out var player))
						{
							SpawnWorm(pos, player);
							_wormAppearCount--;
						}
					}
				}
			}
			else
			{
				_quakePosition.Value = _worm.WormMovementComponent.GetClosestPointOnWorm(Player.LocalPlayer.CameraShakeComponent.GetCurrentCameraPosition());
			}
		}
		if (!_isEarthquakeTriggered || !Player.LocalPlayer.IsValid())
		{
			return;
		}
		particleSpawnTime += (float)delta;
		Vector3 vector = _quakePosition;
		Player.LocalPlayer.CameraShakeComponent.Shake(vector, 1f);
		if (!(particleSpawnTime >= ParticleSpawnInterval))
		{
			return;
		}
		particleSpawnTime -= ParticleSpawnInterval;
		float num = Player.LocalPlayer.CameraShakeComponent.GetCurrentCameraPosition().DistanceTo(vector);
		if (num < ParticleSpawnDistance)
		{
			Vector3 currentCameraPosition = Player.LocalPlayer.CameraShakeComponent.GetCurrentCameraPosition();
			currentCameraPosition.X += (float)GD.RandRange(0f - ParticleSpawnRadius, ParticleSpawnRadius);
			currentCameraPosition.Y += (float)GD.RandRange(0f - ParticleSpawnRadius, ParticleSpawnRadius);
			currentCameraPosition.Z += (float)GD.RandRange(0f - ParticleSpawnRadius, ParticleSpawnRadius);
			float num2 = ParticleAmountBase + num * ParticleAmountByDistance;
			if ((int)num2 > 0)
			{
				ParticleSystem.NumParticles = (int)num2;
				SpawnRandomParticle(currentCameraPosition);
			}
		}
	}

	private void RollWormCheck()
	{
		if (!((float)_random.Next(0, 1000) < GetWormChance() * 10f))
		{
			_timeUntilNextCheck = GetRandomNextSpawnCheckInterval();
			TriggerRandomEarthquake();
		}
		else
		{
			_timeUntilNextCheck = WormCooldown + GetRandomNextSpawnCheckInterval();
			_wormAppearCount = _random.Next((int)WormAppearRange.X, (int)WormAppearRange.Y + 1);
			_wormAppearDelay = 0f;
		}
	}

	private float GetRandomNextSpawnCheckInterval()
	{
		Vector2 spawnCheckInterval = SpawnCheckInterval;
		if (_wormFrequency == CustomGameSettingsOffLowDefaultHigh.Low)
		{
			spawnCheckInterval *= CustomGameManager.WormFrequencySpawnIntervalLowMultiplier;
		}
		if (_wormFrequency == CustomGameSettingsOffLowDefaultHigh.High)
		{
			spawnCheckInterval *= CustomGameManager.WormFrequencySpawnIntervalHighMultiplier;
		}
		return _random.Next(spawnCheckInterval.X, spawnCheckInterval.Y);
	}

	private float GetWormChance()
	{
		float num = WormSpawnChance;
		if (_wormFrequency == CustomGameSettingsOffLowDefaultHigh.Low)
		{
			num *= CustomGameManager.WormFrequencyChanceLowMultiplier;
		}
		if (_wormFrequency == CustomGameSettingsOffLowDefaultHigh.High)
		{
			num *= CustomGameManager.WormFrequencyChanceHighMultiplier;
		}
		return num;
	}

	[DebugAction("Worm")]
	private void TriggerRandomEarthquake()
	{
		float num = _random.Next(EarthquakeDuration.X, EarthquakeDuration.Y);
		if (!Entity.NetworkComponent.HasAuthority())
		{
			return;
		}
		Vector3 zero = Vector3.Zero;
		zero.X = _random.Next(-1f, 1f);
		zero.Y = _random.Next(-0.2f, 0.2f);
		zero.Z = _random.Next(-1f, 1f);
		zero = zero.Normalized();
		Vector3 vector = Vector3.Zero;
		if ((float)_random.Next(0, 100) < FakeShakeLowerIntensityChance)
		{
			float num2 = _random.Next(LowerIntensityRange.X, LowerIntensityRange.Y);
			vector = Vector3.Down * 30f * (1f - num2);
		}
		float num3 = 40f;
		Vector3 quakeOrigin = -zero * num3 + vector;
		Vector3 quakeTarget = zero * num3 + vector;
		Player randomPlayer = GetRandomPlayer();
		if (!randomPlayer.IsValid())
		{
			randomPlayer = Player.LocalPlayer;
		}
		if (!randomPlayer.IsValid())
		{
			return;
		}
		_isEarthquakeTriggered.Value = true;
		Vector3 originalPlayerPos = randomPlayer.GlobalPosition;
		LerpJob.Create(delegate(LerpJob j, float p)
		{
			if (this.IsValid())
			{
				Vector3 value = quakeOrigin.Lerp(quakeTarget, p);
				if (randomPlayer.IsValid())
				{
					value += randomPlayer.GlobalPosition;
				}
				else
				{
					value += originalPlayerPos;
				}
				_quakePosition.Value = value;
			}
		}, delegate
		{
			_isEarthquakeTriggered.Value = false;
		}, num);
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

	[DebugAction("Worm")]
	public void TriggerWorm()
	{
		if (!_worm.IsValid() && GetRandomPositionAroundPlayers(out var pos, out var player))
		{
			SpawnWorm(pos, player);
		}
	}

	[DebugAction("Worm")]
	private void SkipToNextCheck()
	{
		if (_wormAppearCount > 0)
		{
			_wormAppearDelay = 0f;
		}
		else
		{
			_timeUntilNextCheck = 0f;
		}
	}

	[DebugAction("Worm")]
	private void KillWorm()
	{
		if (_worm.IsValid())
		{
			_worm.QueueFree();
		}
	}

	private void SpawnWorm(Vector3 pos, Player target)
	{
		_isEarthquakeTriggered.Value = true;
		_wormWasValid = true;
		StaticBody3DEntity staticBody3DEntity = (_worm = Network.ComponentManager.SpawnNetworkPrefab(WormScene).RootNode as StaticBody3DEntity);
		if (_worm.IsValid())
		{
			staticBody3DEntity.GlobalPosition = pos;
			_worm.WormMovementComponent.Target = target;
		}
	}

	private bool GetRandomPositionAroundPlayers(out Vector3 pos, out Player player)
	{
		pos = Vector3.Zero;
		player = GetRandomPlayer();
		if (player == null)
		{
			return false;
		}
		ulong positionSeed = ProceduralCaveComponent.Instance.GetPositionSeed(pos.RoundToVector3I());
		Pcg32 pcg = new Pcg32(positionSeed);
		for (int i = 0; i < 30; i++)
		{
			pos = player.GlobalPosition;
			pos += Basis.FromEuler(new Vector3(pcg.Next(0, 360), pcg.Next(0, 360), pcg.Next(0, 360)), EulerOrder.Yxz) * new Vector3(SpawnRadius, 0f, 0f);
			if (ProceduralCaveComponent.Instance.VoxelField.GetVoxelAtWorldPosition(pos).density < 0f && !IsPositionCloseToPlayer(pos, WormSpawnAwayRadius) && IsPositionAllowedToSpawnWorm(pos))
			{
				return true;
			}
		}
		return false;
	}

	private bool IsPositionAllowedToSpawnWorm(Vector3 pos)
	{
		int indexForDepthPosition = ProceduralCaveComponent.Instance.GetIndexForDepthPosition(pos.RoundToVector3I());
		BiomeDepthMapping biomeMappingForDepthIndex = ProceduralCaveComponent.Instance.GetBiomeMappingForDepthIndex(indexForDepthPosition);
		if (biomeMappingForDepthIndex.IsValid() && biomeMappingForDepthIndex.Biome.AllowWormSpawn)
		{
			return true;
		}
		return false;
	}

	private bool IsPositionCloseToPlayer(Vector3 pos, float radius)
	{
		foreach (Player item in PlayerManager.Instance.GetAllPlayer())
		{
			if (item.IsValid() && item.GlobalPosition.DistanceTo(pos) < radius)
			{
				return true;
			}
		}
		return false;
	}

	private Player GetRandomPlayer()
	{
		List<Player> allPlayer = PlayerManager.Instance.GetAllPlayer();
		int num = _random.Next(0, allPlayer.Count);
		for (int i = 0; i < allPlayer.Count; i++)
		{
			Player player = allPlayer[(i + num) % allPlayer.Count];
			if (player.IsValid() && !player.DeathComponent.IsDead() && IsPositionAllowedToSpawnWorm(player.GlobalPosition))
			{
				return player;
			}
		}
		return null;
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(21)
		{
			new MethodInfo(MethodName.OnReady, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.PrintCurrentSeedHowLongToWorm, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.PrintRandomSeedHowLongToWorm, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.PrintHowLongToWorm, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "seed", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.RollWormCheck, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetRandomNextSpawnCheckInterval, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetWormChance, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.TriggerRandomEarthquake, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SpawnRandomParticle, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.GetBiomeMaterialAt, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.TriggerWorm, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SkipToNextCheck, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.KillWorm, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SpawnWorm, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Object, "target", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("RigidBody3D"), exported: false)
			}, null),
			new MethodInfo(MethodName.IsPositionAllowedToSpawnWorm, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.IsPositionCloseToPlayer, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "radius", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.GetRandomPlayer, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("RigidBody3D"), exported: false), MethodFlags.Normal, null, null),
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
		if (method == MethodName.PrintCurrentSeedHowLongToWorm && args.Count == 0)
		{
			PrintCurrentSeedHowLongToWorm();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.PrintRandomSeedHowLongToWorm && args.Count == 0)
		{
			PrintRandomSeedHowLongToWorm();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.PrintHowLongToWorm && args.Count == 1)
		{
			PrintHowLongToWorm(VariantUtils.ConvertTo<ulong>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnDestroy && args.Count == 0)
		{
			OnDestroy();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnUpdate && args.Count == 1)
		{
			OnUpdate(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.RollWormCheck && args.Count == 0)
		{
			RollWormCheck();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GetRandomNextSpawnCheckInterval && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<float>(GetRandomNextSpawnCheckInterval());
			return true;
		}
		if (method == MethodName.GetWormChance && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<float>(GetWormChance());
			return true;
		}
		if (method == MethodName.TriggerRandomEarthquake && args.Count == 0)
		{
			TriggerRandomEarthquake();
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
		if (method == MethodName.TriggerWorm && args.Count == 0)
		{
			TriggerWorm();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SkipToNextCheck && args.Count == 0)
		{
			SkipToNextCheck();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.KillWorm && args.Count == 0)
		{
			KillWorm();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SpawnWorm && args.Count == 2)
		{
			SpawnWorm(VariantUtils.ConvertTo<Vector3>(in args[0]), VariantUtils.ConvertTo<Player>(in args[1]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.IsPositionAllowedToSpawnWorm && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<bool>(IsPositionAllowedToSpawnWorm(VariantUtils.ConvertTo<Vector3>(in args[0])));
			return true;
		}
		if (method == MethodName.IsPositionCloseToPlayer && args.Count == 2)
		{
			ret = VariantUtils.CreateFrom<bool>(IsPositionCloseToPlayer(VariantUtils.ConvertTo<Vector3>(in args[0]), VariantUtils.ConvertTo<float>(in args[1])));
			return true;
		}
		if (method == MethodName.GetRandomPlayer && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<Player>(GetRandomPlayer());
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
		if (method == MethodName.PrintCurrentSeedHowLongToWorm)
		{
			return true;
		}
		if (method == MethodName.PrintRandomSeedHowLongToWorm)
		{
			return true;
		}
		if (method == MethodName.PrintHowLongToWorm)
		{
			return true;
		}
		if (method == MethodName.OnDestroy)
		{
			return true;
		}
		if (method == MethodName.OnUpdate)
		{
			return true;
		}
		if (method == MethodName.RollWormCheck)
		{
			return true;
		}
		if (method == MethodName.GetRandomNextSpawnCheckInterval)
		{
			return true;
		}
		if (method == MethodName.GetWormChance)
		{
			return true;
		}
		if (method == MethodName.TriggerRandomEarthquake)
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
		if (method == MethodName.TriggerWorm)
		{
			return true;
		}
		if (method == MethodName.SkipToNextCheck)
		{
			return true;
		}
		if (method == MethodName.KillWorm)
		{
			return true;
		}
		if (method == MethodName.SpawnWorm)
		{
			return true;
		}
		if (method == MethodName.IsPositionAllowedToSpawnWorm)
		{
			return true;
		}
		if (method == MethodName.IsPositionCloseToPlayer)
		{
			return true;
		}
		if (method == MethodName.GetRandomPlayer)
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
		if (name == PropertyName.WormScene)
		{
			WormScene = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.Spawn)
		{
			Spawn = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.SpawnRadius)
		{
			SpawnRadius = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.SpawnCheckInterval)
		{
			SpawnCheckInterval = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == PropertyName.WormSpawnChance)
		{
			WormSpawnChance = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.WormCooldown)
		{
			WormCooldown = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.WormAppearRange)
		{
			WormAppearRange = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == PropertyName.WormAppearInterval)
		{
			WormAppearInterval = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == PropertyName.WormSpawnAwayRadius)
		{
			WormSpawnAwayRadius = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.EarthquakeDuration)
		{
			EarthquakeDuration = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == PropertyName.FakeShakeLowerIntensityChance)
		{
			FakeShakeLowerIntensityChance = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.LowerIntensityRange)
		{
			LowerIntensityRange = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == PropertyName.ParticleSystem)
		{
			ParticleSystem = VariantUtils.ConvertTo<DynamicParticleSystem>(in value);
			return true;
		}
		if (name == PropertyName.ParticleSpawnDistance)
		{
			ParticleSpawnDistance = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.ParticleSpawnRadius)
		{
			ParticleSpawnRadius = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.ParticleSpawnInterval)
		{
			ParticleSpawnInterval = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.ParticleAmountBase)
		{
			ParticleAmountBase = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.ParticleAmountByDistance)
		{
			ParticleAmountByDistance = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.QuakeSoundPlayer)
		{
			QuakeSoundPlayer = VariantUtils.ConvertTo<AudioStreamPlayer3D>(in value);
			return true;
		}
		if (name == PropertyName._worm)
		{
			_worm = VariantUtils.ConvertTo<StaticBody3DEntity>(in value);
			return true;
		}
		if (name == PropertyName._timeUntilNextCheck)
		{
			_timeUntilNextCheck = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._wormAppearCount)
		{
			_wormAppearCount = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName._wormAppearDelay)
		{
			_wormAppearDelay = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.particleSpawnTime)
		{
			particleSpawnTime = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._wormWasValid)
		{
			_wormWasValid = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._wormFrequency)
		{
			_wormFrequency = VariantUtils.ConvertTo<CustomGameSettingsOffLowDefaultHigh>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.IsQuakeRunning)
		{
			value = VariantUtils.CreateFrom<bool>(IsQuakeRunning);
			return true;
		}
		if (name == PropertyName.WormScene)
		{
			value = VariantUtils.CreateFrom(in WormScene);
			return true;
		}
		if (name == PropertyName.Spawn)
		{
			value = VariantUtils.CreateFrom(in Spawn);
			return true;
		}
		if (name == PropertyName.SpawnRadius)
		{
			value = VariantUtils.CreateFrom(in SpawnRadius);
			return true;
		}
		if (name == PropertyName.SpawnCheckInterval)
		{
			value = VariantUtils.CreateFrom(in SpawnCheckInterval);
			return true;
		}
		if (name == PropertyName.WormSpawnChance)
		{
			value = VariantUtils.CreateFrom(in WormSpawnChance);
			return true;
		}
		if (name == PropertyName.WormCooldown)
		{
			value = VariantUtils.CreateFrom(in WormCooldown);
			return true;
		}
		if (name == PropertyName.WormAppearRange)
		{
			value = VariantUtils.CreateFrom(in WormAppearRange);
			return true;
		}
		if (name == PropertyName.WormAppearInterval)
		{
			value = VariantUtils.CreateFrom(in WormAppearInterval);
			return true;
		}
		if (name == PropertyName.WormSpawnAwayRadius)
		{
			value = VariantUtils.CreateFrom(in WormSpawnAwayRadius);
			return true;
		}
		if (name == PropertyName.EarthquakeDuration)
		{
			value = VariantUtils.CreateFrom(in EarthquakeDuration);
			return true;
		}
		if (name == PropertyName.FakeShakeLowerIntensityChance)
		{
			value = VariantUtils.CreateFrom(in FakeShakeLowerIntensityChance);
			return true;
		}
		if (name == PropertyName.LowerIntensityRange)
		{
			value = VariantUtils.CreateFrom(in LowerIntensityRange);
			return true;
		}
		if (name == PropertyName.ParticleSystem)
		{
			value = VariantUtils.CreateFrom(in ParticleSystem);
			return true;
		}
		if (name == PropertyName.ParticleSpawnDistance)
		{
			value = VariantUtils.CreateFrom(in ParticleSpawnDistance);
			return true;
		}
		if (name == PropertyName.ParticleSpawnRadius)
		{
			value = VariantUtils.CreateFrom(in ParticleSpawnRadius);
			return true;
		}
		if (name == PropertyName.ParticleSpawnInterval)
		{
			value = VariantUtils.CreateFrom(in ParticleSpawnInterval);
			return true;
		}
		if (name == PropertyName.ParticleAmountBase)
		{
			value = VariantUtils.CreateFrom(in ParticleAmountBase);
			return true;
		}
		if (name == PropertyName.ParticleAmountByDistance)
		{
			value = VariantUtils.CreateFrom(in ParticleAmountByDistance);
			return true;
		}
		if (name == PropertyName.QuakeSoundPlayer)
		{
			value = VariantUtils.CreateFrom(in QuakeSoundPlayer);
			return true;
		}
		if (name == PropertyName._worm)
		{
			value = VariantUtils.CreateFrom(in _worm);
			return true;
		}
		if (name == PropertyName._timeUntilNextCheck)
		{
			value = VariantUtils.CreateFrom(in _timeUntilNextCheck);
			return true;
		}
		if (name == PropertyName._wormAppearCount)
		{
			value = VariantUtils.CreateFrom(in _wormAppearCount);
			return true;
		}
		if (name == PropertyName._wormAppearDelay)
		{
			value = VariantUtils.CreateFrom(in _wormAppearDelay);
			return true;
		}
		if (name == PropertyName.particleSpawnTime)
		{
			value = VariantUtils.CreateFrom(in particleSpawnTime);
			return true;
		}
		if (name == PropertyName._wormWasValid)
		{
			value = VariantUtils.CreateFrom(in _wormWasValid);
			return true;
		}
		if (name == PropertyName._wormFrequency)
		{
			value = VariantUtils.CreateFrom(in _wormFrequency);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.WormScene, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.Spawn, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.SpawnRadius, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector2, PropertyName.SpawnCheckInterval, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.WormSpawnChance, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.WormCooldown, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector2, PropertyName.WormAppearRange, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector2, PropertyName.WormAppearInterval, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.WormSpawnAwayRadius, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector2, PropertyName.EarthquakeDuration, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.FakeShakeLowerIntensityChance, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector2, PropertyName.LowerIntensityRange, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ParticleSystem, PropertyHint.ResourceType, "DynamicParticleSystem", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.ParticleSpawnDistance, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.ParticleSpawnRadius, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.ParticleSpawnInterval, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.ParticleAmountBase, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.ParticleAmountByDistance, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.QuakeSoundPlayer, PropertyHint.NodeType, "AudioStreamPlayer3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.IsQuakeRunning, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._worm, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._timeUntilNextCheck, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName._wormAppearCount, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._wormAppearDelay, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName.particleSpawnTime, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName._wormWasValid, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName._wormFrequency, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.WormScene, Variant.From(in WormScene));
		info.AddProperty(PropertyName.Spawn, Variant.From(in Spawn));
		info.AddProperty(PropertyName.SpawnRadius, Variant.From(in SpawnRadius));
		info.AddProperty(PropertyName.SpawnCheckInterval, Variant.From(in SpawnCheckInterval));
		info.AddProperty(PropertyName.WormSpawnChance, Variant.From(in WormSpawnChance));
		info.AddProperty(PropertyName.WormCooldown, Variant.From(in WormCooldown));
		info.AddProperty(PropertyName.WormAppearRange, Variant.From(in WormAppearRange));
		info.AddProperty(PropertyName.WormAppearInterval, Variant.From(in WormAppearInterval));
		info.AddProperty(PropertyName.WormSpawnAwayRadius, Variant.From(in WormSpawnAwayRadius));
		info.AddProperty(PropertyName.EarthquakeDuration, Variant.From(in EarthquakeDuration));
		info.AddProperty(PropertyName.FakeShakeLowerIntensityChance, Variant.From(in FakeShakeLowerIntensityChance));
		info.AddProperty(PropertyName.LowerIntensityRange, Variant.From(in LowerIntensityRange));
		info.AddProperty(PropertyName.ParticleSystem, Variant.From(in ParticleSystem));
		info.AddProperty(PropertyName.ParticleSpawnDistance, Variant.From(in ParticleSpawnDistance));
		info.AddProperty(PropertyName.ParticleSpawnRadius, Variant.From(in ParticleSpawnRadius));
		info.AddProperty(PropertyName.ParticleSpawnInterval, Variant.From(in ParticleSpawnInterval));
		info.AddProperty(PropertyName.ParticleAmountBase, Variant.From(in ParticleAmountBase));
		info.AddProperty(PropertyName.ParticleAmountByDistance, Variant.From(in ParticleAmountByDistance));
		info.AddProperty(PropertyName.QuakeSoundPlayer, Variant.From(in QuakeSoundPlayer));
		info.AddProperty(PropertyName._worm, Variant.From(in _worm));
		info.AddProperty(PropertyName._timeUntilNextCheck, Variant.From(in _timeUntilNextCheck));
		info.AddProperty(PropertyName._wormAppearCount, Variant.From(in _wormAppearCount));
		info.AddProperty(PropertyName._wormAppearDelay, Variant.From(in _wormAppearDelay));
		info.AddProperty(PropertyName.particleSpawnTime, Variant.From(in particleSpawnTime));
		info.AddProperty(PropertyName._wormWasValid, Variant.From(in _wormWasValid));
		info.AddProperty(PropertyName._wormFrequency, Variant.From(in _wormFrequency));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.WormScene, out var value))
		{
			WormScene = value.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.Spawn, out var value2))
		{
			Spawn = value2.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.SpawnRadius, out var value3))
		{
			SpawnRadius = value3.As<float>();
		}
		if (info.TryGetProperty(PropertyName.SpawnCheckInterval, out var value4))
		{
			SpawnCheckInterval = value4.As<Vector2>();
		}
		if (info.TryGetProperty(PropertyName.WormSpawnChance, out var value5))
		{
			WormSpawnChance = value5.As<float>();
		}
		if (info.TryGetProperty(PropertyName.WormCooldown, out var value6))
		{
			WormCooldown = value6.As<float>();
		}
		if (info.TryGetProperty(PropertyName.WormAppearRange, out var value7))
		{
			WormAppearRange = value7.As<Vector2>();
		}
		if (info.TryGetProperty(PropertyName.WormAppearInterval, out var value8))
		{
			WormAppearInterval = value8.As<Vector2>();
		}
		if (info.TryGetProperty(PropertyName.WormSpawnAwayRadius, out var value9))
		{
			WormSpawnAwayRadius = value9.As<float>();
		}
		if (info.TryGetProperty(PropertyName.EarthquakeDuration, out var value10))
		{
			EarthquakeDuration = value10.As<Vector2>();
		}
		if (info.TryGetProperty(PropertyName.FakeShakeLowerIntensityChance, out var value11))
		{
			FakeShakeLowerIntensityChance = value11.As<float>();
		}
		if (info.TryGetProperty(PropertyName.LowerIntensityRange, out var value12))
		{
			LowerIntensityRange = value12.As<Vector2>();
		}
		if (info.TryGetProperty(PropertyName.ParticleSystem, out var value13))
		{
			ParticleSystem = value13.As<DynamicParticleSystem>();
		}
		if (info.TryGetProperty(PropertyName.ParticleSpawnDistance, out var value14))
		{
			ParticleSpawnDistance = value14.As<float>();
		}
		if (info.TryGetProperty(PropertyName.ParticleSpawnRadius, out var value15))
		{
			ParticleSpawnRadius = value15.As<float>();
		}
		if (info.TryGetProperty(PropertyName.ParticleSpawnInterval, out var value16))
		{
			ParticleSpawnInterval = value16.As<float>();
		}
		if (info.TryGetProperty(PropertyName.ParticleAmountBase, out var value17))
		{
			ParticleAmountBase = value17.As<float>();
		}
		if (info.TryGetProperty(PropertyName.ParticleAmountByDistance, out var value18))
		{
			ParticleAmountByDistance = value18.As<float>();
		}
		if (info.TryGetProperty(PropertyName.QuakeSoundPlayer, out var value19))
		{
			QuakeSoundPlayer = value19.As<AudioStreamPlayer3D>();
		}
		if (info.TryGetProperty(PropertyName._worm, out var value20))
		{
			_worm = value20.As<StaticBody3DEntity>();
		}
		if (info.TryGetProperty(PropertyName._timeUntilNextCheck, out var value21))
		{
			_timeUntilNextCheck = value21.As<float>();
		}
		if (info.TryGetProperty(PropertyName._wormAppearCount, out var value22))
		{
			_wormAppearCount = value22.As<int>();
		}
		if (info.TryGetProperty(PropertyName._wormAppearDelay, out var value23))
		{
			_wormAppearDelay = value23.As<float>();
		}
		if (info.TryGetProperty(PropertyName.particleSpawnTime, out var value24))
		{
			particleSpawnTime = value24.As<float>();
		}
		if (info.TryGetProperty(PropertyName._wormWasValid, out var value25))
		{
			_wormWasValid = value25.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._wormFrequency, out var value26))
		{
			_wormFrequency = value26.As<CustomGameSettingsOffLowDefaultHigh>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.WormSpawnComponent;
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
