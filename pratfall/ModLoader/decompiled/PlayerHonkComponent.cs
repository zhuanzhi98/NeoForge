using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/PlayerHonkComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class PlayerHonkComponent : Node3D, IComponent, ILifecycleHandler
{
	public new class MethodName : Node3D.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName OnUpdate = "OnUpdate";

		public static readonly StringName DoHonk = "DoHonk";

		public static readonly StringName Honk = "Honk";

		public static readonly StringName HandleLocalPlayerMarker = "HandleLocalPlayerMarker";

		public static readonly StringName GetNextInactiveBiomeFlag = "GetNextInactiveBiomeFlag";

		public static readonly StringName GetTargetBiomeFlagPole = "GetTargetBiomeFlagPole";

		public static readonly StringName GetBiomeFlagForBiomeMapping = "GetBiomeFlagForBiomeMapping";

		public static readonly StringName GetCurrentPlayerBiomeMapping = "GetCurrentPlayerBiomeMapping";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node3D.PropertyName
	{
		public static readonly StringName SoundPlayer = "SoundPlayer";

		public static readonly StringName VisibleThroughWallDuration = "VisibleThroughWallDuration";

		public static readonly StringName VisibleThroughWallAfterBiomeReachDuration = "VisibleThroughWallAfterBiomeReachDuration";

		public static readonly StringName BarkDelay = "BarkDelay";

		public static readonly StringName PlayerMarkerDuration = "PlayerMarkerDuration";

		public static readonly StringName PlayerMarkerMinDistance = "PlayerMarkerMinDistance";

		public static readonly StringName PlayerHonkMarker = "PlayerHonkMarker";

		public static readonly StringName _lastDepth = "_lastDepth";
	}

	public new class SignalName : Node3D.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public AudioStreamPlayer3D SoundPlayer;

	[Export(PropertyHint.None, "")]
	public float VisibleThroughWallDuration = 5f;

	[Export(PropertyHint.None, "")]
	public float VisibleThroughWallAfterBiomeReachDuration = 10f;

	[Export(PropertyHint.None, "")]
	public float BarkDelay = 2f;

	[Export(PropertyHint.None, "")]
	public float PlayerMarkerDuration = 5f;

	[Export(PropertyHint.None, "")]
	public float PlayerMarkerMinDistance = 10f;

	[Export(PropertyHint.None, "")]
	public HudMarkerComponent PlayerHonkMarker;

	private JobHandle _barkJob;

	private int _lastDepth;

	private JobHandle _showMarkerJob;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	public void OnDestroy()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
		Job.Cancel(ref _barkJob);
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 123)
		{
			Honk(eventData.GetEvent<NetworkEvent<float>>().Value);
		}
	}

	public void OnUpdate(double delta)
	{
		if (!Entity.NetworkComponent.HasAuthority())
		{
			return;
		}
		if (Input.IsActionJustPressed(InputActions.Honk) && !Entity.DeathComponent.IsDead() && !InputManager.IsCursorVisible)
		{
			DoHonk(VisibleThroughWallDuration);
		}
		int num = Mathf.RoundToInt(0f - GetEntity<Node3D>().GlobalPosition.Y);
		if (_lastDepth < num)
		{
			int indexForDepthPosition = ProceduralCaveComponent.Instance.GetIndexForDepthPosition(new Vector3I(0, -_lastDepth - 3, 0));
			int indexForDepthPosition2 = ProceduralCaveComponent.Instance.GetIndexForDepthPosition(new Vector3I(0, -num - 3, 0));
			if (indexForDepthPosition != indexForDepthPosition2 && CustomGameManager.GetGameSettings(CustomGameSettings.BiomeLength, CustomGameSettingsBiomeLength.Default) != CustomGameSettingsBiomeLength.Infinite)
			{
				DoHonk(VisibleThroughWallAfterBiomeReachDuration);
			}
			_lastDepth = num;
		}
	}

	public void DoHonk(float duration)
	{
		Entity.PlayerCatchComponent.ClearCatchToggle();
		Entity.PlayerHandSlotComponent.SetCurrentSlot(Entity.PlayerHandSlotComponent.HornSlot);
		Honk(duration);
		Entity.NetworkComponent.SendEvent(123, new NetworkEvent<float>(duration), NetworkMessageSendOption.Reliable, "Constants.EventIdHonk");
	}

	private void Honk(float duration)
	{
		SoundPlayer.Play();
		HandleLocalPlayerMarker();
		BiomeFlagPoleComponent nextInactiveFlag = GetNextInactiveBiomeFlag(GetCurrentPlayerBiomeMapping());
		if (!nextInactiveFlag.IsValid())
		{
			return;
		}
		nextInactiveFlag.ShowThroughWallFor(duration);
		Job.Cancel(ref _barkJob);
		_barkJob = WaitJob.Create(delegate
		{
			if (this.IsValid() && nextInactiveFlag.IsValid() && WorldEntity.Instance.IsValid())
			{
				WorldEntity.Instance.DogBarkComponent.PlayBarkAt(nextInactiveFlag.GlobalPosition);
			}
		}, BarkDelay);
	}

	private void HandleLocalPlayerMarker()
	{
		Node3D entity = GetEntity<Node3D>();
		if (Player.LocalPlayer.IsValid() && Player.LocalPlayer.GlobalPosition.DistanceSquaredTo(entity.GlobalPosition) > PlayerMarkerMinDistance * PlayerMarkerMinDistance)
		{
			Job.Cancel(ref _showMarkerJob);
			PlayerHonkMarker.Enabled = true;
			_showMarkerJob = WaitJob.Create(delegate
			{
				PlayerHonkMarker.Enabled = false;
			}, PlayerMarkerDuration);
		}
	}

	private BiomeFlagPoleComponent GetNextInactiveBiomeFlag(BiomeDepthMapping biome)
	{
		BiomeFlagPoleComponent biomeFlagForBiomeMapping = GetBiomeFlagForBiomeMapping(biome);
		if (biomeFlagForBiomeMapping != null && !biomeFlagForBiomeMapping.IsActivated)
		{
			return biomeFlagForBiomeMapping;
		}
		int indexForBiomeMapping = ProceduralCaveComponent.Instance.GetIndexForBiomeMapping(biome);
		BiomeDepthMapping biomeMappingForDepthIndex = ProceduralCaveComponent.Instance.GetBiomeMappingForDepthIndex(indexForBiomeMapping + 1);
		int indexForBiomeMapping2 = ProceduralCaveComponent.Instance.GetIndexForBiomeMapping(biomeMappingForDepthIndex);
		if (indexForBiomeMapping2 != -1 && indexForBiomeMapping != indexForBiomeMapping2)
		{
			return GetNextInactiveBiomeFlag(biomeMappingForDepthIndex);
		}
		return null;
	}

	private BiomeFlagPoleComponent GetTargetBiomeFlagPole()
	{
		BiomeDepthMapping currentPlayerBiomeMapping = GetCurrentPlayerBiomeMapping();
		return GetBiomeFlagForBiomeMapping(currentPlayerBiomeMapping);
	}

	private BiomeFlagPoleComponent GetBiomeFlagForBiomeMapping(BiomeDepthMapping mapping)
	{
		if (!mapping.IsValid())
		{
			return null;
		}
		foreach (Node instance in NodeInstanceRegistry.Instance.GetInstances(typeof(BiomeFlagPoleComponent)))
		{
			BiomeFlagPoleComponent biomeFlagPoleComponent = instance as BiomeFlagPoleComponent;
			if (biomeFlagPoleComponent.IsValid() && biomeFlagPoleComponent.BiomeDepthMapping == mapping)
			{
				return biomeFlagPoleComponent;
			}
		}
		return null;
	}

	private BiomeDepthMapping GetCurrentPlayerBiomeMapping()
	{
		if (!Player.LocalPlayer.IsValid())
		{
			return null;
		}
		int num = 5;
		Vector3 globalPosition = Player.LocalPlayer.GlobalPosition;
		globalPosition.Y = 0f;
		if (globalPosition.LengthSquared() < 4f)
		{
			num = -20;
		}
		return ProceduralCaveComponent.Instance.GetBiomeMappingForDepthIndex(ProceduralCaveComponent.Instance.GetIndexForDepthPosition(Player.LocalPlayer.GlobalPosition.RoundToVector3I() + Vector3I.Up * num));
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(11)
		{
			new MethodInfo(MethodName.OnReady, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.DoHonk, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "duration", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.Honk, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "duration", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.HandleLocalPlayerMarker, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetNextInactiveBiomeFlag, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "biome", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false)
			}, null),
			new MethodInfo(MethodName.GetTargetBiomeFlagPole, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetBiomeFlagForBiomeMapping, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "mapping", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false)
			}, null),
			new MethodInfo(MethodName.GetCurrentPlayerBiomeMapping, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false), MethodFlags.Normal, null, null),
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
		if (method == MethodName.DoHonk && args.Count == 1)
		{
			DoHonk(VariantUtils.ConvertTo<float>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.Honk && args.Count == 1)
		{
			Honk(VariantUtils.ConvertTo<float>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.HandleLocalPlayerMarker && args.Count == 0)
		{
			HandleLocalPlayerMarker();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GetNextInactiveBiomeFlag && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<BiomeFlagPoleComponent>(GetNextInactiveBiomeFlag(VariantUtils.ConvertTo<BiomeDepthMapping>(in args[0])));
			return true;
		}
		if (method == MethodName.GetTargetBiomeFlagPole && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<BiomeFlagPoleComponent>(GetTargetBiomeFlagPole());
			return true;
		}
		if (method == MethodName.GetBiomeFlagForBiomeMapping && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<BiomeFlagPoleComponent>(GetBiomeFlagForBiomeMapping(VariantUtils.ConvertTo<BiomeDepthMapping>(in args[0])));
			return true;
		}
		if (method == MethodName.GetCurrentPlayerBiomeMapping && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<BiomeDepthMapping>(GetCurrentPlayerBiomeMapping());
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
		if (method == MethodName.OnDestroy)
		{
			return true;
		}
		if (method == MethodName.OnUpdate)
		{
			return true;
		}
		if (method == MethodName.DoHonk)
		{
			return true;
		}
		if (method == MethodName.Honk)
		{
			return true;
		}
		if (method == MethodName.HandleLocalPlayerMarker)
		{
			return true;
		}
		if (method == MethodName.GetNextInactiveBiomeFlag)
		{
			return true;
		}
		if (method == MethodName.GetTargetBiomeFlagPole)
		{
			return true;
		}
		if (method == MethodName.GetBiomeFlagForBiomeMapping)
		{
			return true;
		}
		if (method == MethodName.GetCurrentPlayerBiomeMapping)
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
		if (name == PropertyName.SoundPlayer)
		{
			SoundPlayer = VariantUtils.ConvertTo<AudioStreamPlayer3D>(in value);
			return true;
		}
		if (name == PropertyName.VisibleThroughWallDuration)
		{
			VisibleThroughWallDuration = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.VisibleThroughWallAfterBiomeReachDuration)
		{
			VisibleThroughWallAfterBiomeReachDuration = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.BarkDelay)
		{
			BarkDelay = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.PlayerMarkerDuration)
		{
			PlayerMarkerDuration = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.PlayerMarkerMinDistance)
		{
			PlayerMarkerMinDistance = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.PlayerHonkMarker)
		{
			PlayerHonkMarker = VariantUtils.ConvertTo<HudMarkerComponent>(in value);
			return true;
		}
		if (name == PropertyName._lastDepth)
		{
			_lastDepth = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.SoundPlayer)
		{
			value = VariantUtils.CreateFrom(in SoundPlayer);
			return true;
		}
		if (name == PropertyName.VisibleThroughWallDuration)
		{
			value = VariantUtils.CreateFrom(in VisibleThroughWallDuration);
			return true;
		}
		if (name == PropertyName.VisibleThroughWallAfterBiomeReachDuration)
		{
			value = VariantUtils.CreateFrom(in VisibleThroughWallAfterBiomeReachDuration);
			return true;
		}
		if (name == PropertyName.BarkDelay)
		{
			value = VariantUtils.CreateFrom(in BarkDelay);
			return true;
		}
		if (name == PropertyName.PlayerMarkerDuration)
		{
			value = VariantUtils.CreateFrom(in PlayerMarkerDuration);
			return true;
		}
		if (name == PropertyName.PlayerMarkerMinDistance)
		{
			value = VariantUtils.CreateFrom(in PlayerMarkerMinDistance);
			return true;
		}
		if (name == PropertyName.PlayerHonkMarker)
		{
			value = VariantUtils.CreateFrom(in PlayerHonkMarker);
			return true;
		}
		if (name == PropertyName._lastDepth)
		{
			value = VariantUtils.CreateFrom(in _lastDepth);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.SoundPlayer, PropertyHint.NodeType, "AudioStreamPlayer3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.VisibleThroughWallDuration, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.VisibleThroughWallAfterBiomeReachDuration, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.BarkDelay, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.PlayerMarkerDuration, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.PlayerMarkerMinDistance, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.PlayerHonkMarker, PropertyHint.NodeType, "HudMarkerComponent", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName._lastDepth, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.SoundPlayer, Variant.From(in SoundPlayer));
		info.AddProperty(PropertyName.VisibleThroughWallDuration, Variant.From(in VisibleThroughWallDuration));
		info.AddProperty(PropertyName.VisibleThroughWallAfterBiomeReachDuration, Variant.From(in VisibleThroughWallAfterBiomeReachDuration));
		info.AddProperty(PropertyName.BarkDelay, Variant.From(in BarkDelay));
		info.AddProperty(PropertyName.PlayerMarkerDuration, Variant.From(in PlayerMarkerDuration));
		info.AddProperty(PropertyName.PlayerMarkerMinDistance, Variant.From(in PlayerMarkerMinDistance));
		info.AddProperty(PropertyName.PlayerHonkMarker, Variant.From(in PlayerHonkMarker));
		info.AddProperty(PropertyName._lastDepth, Variant.From(in _lastDepth));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.SoundPlayer, out var value))
		{
			SoundPlayer = value.As<AudioStreamPlayer3D>();
		}
		if (info.TryGetProperty(PropertyName.VisibleThroughWallDuration, out var value2))
		{
			VisibleThroughWallDuration = value2.As<float>();
		}
		if (info.TryGetProperty(PropertyName.VisibleThroughWallAfterBiomeReachDuration, out var value3))
		{
			VisibleThroughWallAfterBiomeReachDuration = value3.As<float>();
		}
		if (info.TryGetProperty(PropertyName.BarkDelay, out var value4))
		{
			BarkDelay = value4.As<float>();
		}
		if (info.TryGetProperty(PropertyName.PlayerMarkerDuration, out var value5))
		{
			PlayerMarkerDuration = value5.As<float>();
		}
		if (info.TryGetProperty(PropertyName.PlayerMarkerMinDistance, out var value6))
		{
			PlayerMarkerMinDistance = value6.As<float>();
		}
		if (info.TryGetProperty(PropertyName.PlayerHonkMarker, out var value7))
		{
			PlayerHonkMarker = value7.As<HudMarkerComponent>();
		}
		if (info.TryGetProperty(PropertyName._lastDepth, out var value8))
		{
			_lastDepth = value8.As<int>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.PlayerHonkComponent;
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
