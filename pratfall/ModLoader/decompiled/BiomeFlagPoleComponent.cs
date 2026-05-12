using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/BiomeFlagPoleComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class BiomeFlagPoleComponent : Node3D, IComponent, ILifecycleHandler
{
	public new class MethodName : Node3D.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName OnPlayerEnteredArea = "OnPlayerEnteredArea";

		public static readonly StringName ActivateFlagPole = "ActivateFlagPole";

		public static readonly StringName ShowThroughWallFor = "ShowThroughWallFor";

		public static readonly StringName SetVisibleThroughWall = "SetVisibleThroughWall";

		public static readonly StringName OnUpdate = "OnUpdate";

		public static readonly StringName SetFlagPoleVisible = "SetFlagPoleVisible";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node3D.PropertyName
	{
		public static readonly StringName BiomeDepthMapping = "BiomeDepthMapping";

		public static readonly StringName IsActivated = "IsActivated";

		public static readonly StringName FlagPoleIcon = "FlagPoleIcon";

		public static readonly StringName PlayerEnterArea = "PlayerEnterArea";

		public static readonly StringName DogVisuals = "DogVisuals";

		public static readonly StringName DogDisappearClip = "DogDisappearClip";

		public static readonly StringName FlagPoleMarker = "FlagPoleMarker";

		public static readonly StringName DogMarker = "DogMarker";

		public static readonly StringName StuckParticles = "StuckParticles";

		public static readonly StringName DisappearParticles = "DisappearParticles";

		public static readonly StringName DogAnimationPlayer = "DogAnimationPlayer";

		public static readonly StringName StruggleAudioPlayer = "StruggleAudioPlayer";

		public static readonly StringName HideDogDelay = "HideDogDelay";

		public static readonly StringName _biomeMapping = "_biomeMapping";

		public static readonly StringName _currentCheckDelay = "_currentCheckDelay";
	}

	public new class SignalName : Node3D.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public Texture2D FlagPoleIcon;

	[Export(PropertyHint.None, "")]
	public Area3D PlayerEnterArea;

	[Export(PropertyHint.None, "")]
	public Node3D DogVisuals;

	[Export(PropertyHint.None, "")]
	public AudioClip DogDisappearClip;

	[Export(PropertyHint.None, "")]
	public HudMarkerComponent FlagPoleMarker;

	[Export(PropertyHint.None, "")]
	public HudMarkerComponent DogMarker;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D StuckParticles;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D DisappearParticles;

	[Export(PropertyHint.None, "")]
	public AnimationPlayer DogAnimationPlayer;

	[Export(PropertyHint.None, "")]
	public AudioStreamPlayer3D StruggleAudioPlayer;

	[Export(PropertyHint.None, "")]
	public float HideDogDelay = 1f;

	private static StringName StuckAnimationName = new StringName("stuck_in_hole");

	private static StringName DisappearAnimationName = new StringName("disappear_into_hole");

	private BiomeDepthMapping _biomeMapping;

	private float _currentCheckDelay;

	private JobHandle _wallCooldownJob;

	private NetworkVarBool _isActivated = new NetworkVarBool();

	private IEntity __internalEntity;

	public BiomeDepthMapping BiomeDepthMapping => _biomeMapping;

	public bool IsActivated => _isActivated.Value;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_isActivated);
		_isActivated.OnValueChanged += delegate(bool b)
		{
			if (b)
			{
				ActivateFlagPole();
			}
		};
	}

	public void OnStart()
	{
		_biomeMapping = ProceduralCaveComponent.Instance.GetBiomeMappingForDepthIndex(ProceduralCaveComponent.Instance.GetIndexForDepthPosition(base.GlobalPosition.RoundToVector3I() + Vector3I.Up * 5));
		NodeInstanceRegistry.Instance.RegisterNode(this);
		if (PlayerEnterArea.IsValid())
		{
			PlayerEnterArea.BodyEntered += OnPlayerEnteredArea;
		}
		if (DogAnimationPlayer.IsValid())
		{
			DogAnimationPlayer.Play(StuckAnimationName);
		}
	}

	public void OnDestroy()
	{
		NodeInstanceRegistry.Instance.UnregisterNode(this);
	}

	private void OnPlayerEnteredArea(Node3D body)
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			_isActivated.Value = true;
		}
	}

	private void ActivateFlagPole()
	{
		SetVisibleThroughWall(visible: true);
		Job.Cancel(ref _wallCooldownJob);
		if (StruggleAudioPlayer.IsValid())
		{
			StruggleAudioPlayer.Stop();
		}
		DogDisappearClip.Play(DogVisuals.GlobalPosition);
		DogMarker.Enabled = false;
		FlagPoleMarker.Enabled = true;
		if (StuckParticles.IsValid())
		{
			StuckParticles.Emitting = false;
		}
		if (DisappearParticles.IsValid())
		{
			DisappearParticles.Emitting = true;
		}
		if (DogAnimationPlayer.IsValid())
		{
			DogAnimationPlayer.Play(DisappearAnimationName);
		}
		WaitJob.Create(delegate
		{
			if (this.IsValid() && DogVisuals.IsValid())
			{
				DogVisuals.Visible = false;
			}
		}, HideDogDelay);
	}

	public void ShowThroughWallFor(float seconds)
	{
		if ((bool)_isActivated)
		{
			return;
		}
		SetVisibleThroughWall(visible: true);
		Job.Cancel(ref _wallCooldownJob);
		_wallCooldownJob = WaitJob.Create(delegate
		{
			if (this.IsValid())
			{
				SetVisibleThroughWall(visible: false);
			}
		}, seconds);
	}

	private void SetVisibleThroughWall(bool visible)
	{
		DogMarker.Enabled = visible;
	}

	public void OnUpdate(double delta)
	{
		_currentCheckDelay += (float)delta;
		if (_currentCheckDelay > 5f && ProceduralCaveComponent.Instance.IsValid() && Player.LocalPlayer.IsValid())
		{
			_currentCheckDelay = 0f;
			BiomeDepthMapping biomeMappingForDepthIndex = ProceduralCaveComponent.Instance.GetBiomeMappingForDepthIndex(ProceduralCaveComponent.Instance.GetIndexForDepthPosition(Player.LocalPlayer.GlobalPosition.RoundToVector3I() + Vector3I.Up * 5));
			SetFlagPoleVisible(biomeMappingForDepthIndex == _biomeMapping);
		}
	}

	private void SetFlagPoleVisible(bool visible)
	{
		if (!visible)
		{
			FlagPoleMarker.Enabled = false;
		}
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
			new MethodInfo(MethodName.OnPlayerEnteredArea, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "body", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(MethodName.ActivateFlagPole, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ShowThroughWallFor, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "seconds", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SetVisibleThroughWall, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "visible", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.OnUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SetFlagPoleVisible, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "visible", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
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
		if (method == MethodName.OnPlayerEnteredArea && args.Count == 1)
		{
			OnPlayerEnteredArea(VariantUtils.ConvertTo<Node3D>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ActivateFlagPole && args.Count == 0)
		{
			ActivateFlagPole();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ShowThroughWallFor && args.Count == 1)
		{
			ShowThroughWallFor(VariantUtils.ConvertTo<float>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetVisibleThroughWall && args.Count == 1)
		{
			SetVisibleThroughWall(VariantUtils.ConvertTo<bool>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnUpdate && args.Count == 1)
		{
			OnUpdate(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetFlagPoleVisible && args.Count == 1)
		{
			SetFlagPoleVisible(VariantUtils.ConvertTo<bool>(in args[0]));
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
		if (method == MethodName.OnPlayerEnteredArea)
		{
			return true;
		}
		if (method == MethodName.ActivateFlagPole)
		{
			return true;
		}
		if (method == MethodName.ShowThroughWallFor)
		{
			return true;
		}
		if (method == MethodName.SetVisibleThroughWall)
		{
			return true;
		}
		if (method == MethodName.OnUpdate)
		{
			return true;
		}
		if (method == MethodName.SetFlagPoleVisible)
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
		if (name == PropertyName.FlagPoleIcon)
		{
			FlagPoleIcon = VariantUtils.ConvertTo<Texture2D>(in value);
			return true;
		}
		if (name == PropertyName.PlayerEnterArea)
		{
			PlayerEnterArea = VariantUtils.ConvertTo<Area3D>(in value);
			return true;
		}
		if (name == PropertyName.DogVisuals)
		{
			DogVisuals = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.DogDisappearClip)
		{
			DogDisappearClip = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.FlagPoleMarker)
		{
			FlagPoleMarker = VariantUtils.ConvertTo<HudMarkerComponent>(in value);
			return true;
		}
		if (name == PropertyName.DogMarker)
		{
			DogMarker = VariantUtils.ConvertTo<HudMarkerComponent>(in value);
			return true;
		}
		if (name == PropertyName.StuckParticles)
		{
			StuckParticles = VariantUtils.ConvertTo<GpuParticles3D>(in value);
			return true;
		}
		if (name == PropertyName.DisappearParticles)
		{
			DisappearParticles = VariantUtils.ConvertTo<GpuParticles3D>(in value);
			return true;
		}
		if (name == PropertyName.DogAnimationPlayer)
		{
			DogAnimationPlayer = VariantUtils.ConvertTo<AnimationPlayer>(in value);
			return true;
		}
		if (name == PropertyName.StruggleAudioPlayer)
		{
			StruggleAudioPlayer = VariantUtils.ConvertTo<AudioStreamPlayer3D>(in value);
			return true;
		}
		if (name == PropertyName.HideDogDelay)
		{
			HideDogDelay = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._biomeMapping)
		{
			_biomeMapping = VariantUtils.ConvertTo<BiomeDepthMapping>(in value);
			return true;
		}
		if (name == PropertyName._currentCheckDelay)
		{
			_currentCheckDelay = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.BiomeDepthMapping)
		{
			value = VariantUtils.CreateFrom<BiomeDepthMapping>(BiomeDepthMapping);
			return true;
		}
		if (name == PropertyName.IsActivated)
		{
			value = VariantUtils.CreateFrom<bool>(IsActivated);
			return true;
		}
		if (name == PropertyName.FlagPoleIcon)
		{
			value = VariantUtils.CreateFrom(in FlagPoleIcon);
			return true;
		}
		if (name == PropertyName.PlayerEnterArea)
		{
			value = VariantUtils.CreateFrom(in PlayerEnterArea);
			return true;
		}
		if (name == PropertyName.DogVisuals)
		{
			value = VariantUtils.CreateFrom(in DogVisuals);
			return true;
		}
		if (name == PropertyName.DogDisappearClip)
		{
			value = VariantUtils.CreateFrom(in DogDisappearClip);
			return true;
		}
		if (name == PropertyName.FlagPoleMarker)
		{
			value = VariantUtils.CreateFrom(in FlagPoleMarker);
			return true;
		}
		if (name == PropertyName.DogMarker)
		{
			value = VariantUtils.CreateFrom(in DogMarker);
			return true;
		}
		if (name == PropertyName.StuckParticles)
		{
			value = VariantUtils.CreateFrom(in StuckParticles);
			return true;
		}
		if (name == PropertyName.DisappearParticles)
		{
			value = VariantUtils.CreateFrom(in DisappearParticles);
			return true;
		}
		if (name == PropertyName.DogAnimationPlayer)
		{
			value = VariantUtils.CreateFrom(in DogAnimationPlayer);
			return true;
		}
		if (name == PropertyName.StruggleAudioPlayer)
		{
			value = VariantUtils.CreateFrom(in StruggleAudioPlayer);
			return true;
		}
		if (name == PropertyName.HideDogDelay)
		{
			value = VariantUtils.CreateFrom(in HideDogDelay);
			return true;
		}
		if (name == PropertyName._biomeMapping)
		{
			value = VariantUtils.CreateFrom(in _biomeMapping);
			return true;
		}
		if (name == PropertyName._currentCheckDelay)
		{
			value = VariantUtils.CreateFrom(in _currentCheckDelay);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.FlagPoleIcon, PropertyHint.ResourceType, "Texture2D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.PlayerEnterArea, PropertyHint.NodeType, "Area3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.DogVisuals, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.DogDisappearClip, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.FlagPoleMarker, PropertyHint.NodeType, "HudMarkerComponent", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.DogMarker, PropertyHint.NodeType, "HudMarkerComponent", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.StuckParticles, PropertyHint.NodeType, "GPUParticles3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.DisappearParticles, PropertyHint.NodeType, "GPUParticles3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.DogAnimationPlayer, PropertyHint.NodeType, "AnimationPlayer", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.StruggleAudioPlayer, PropertyHint.NodeType, "AudioStreamPlayer3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.HideDogDelay, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.BiomeDepthMapping, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName.IsActivated, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._biomeMapping, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._currentCheckDelay, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.FlagPoleIcon, Variant.From(in FlagPoleIcon));
		info.AddProperty(PropertyName.PlayerEnterArea, Variant.From(in PlayerEnterArea));
		info.AddProperty(PropertyName.DogVisuals, Variant.From(in DogVisuals));
		info.AddProperty(PropertyName.DogDisappearClip, Variant.From(in DogDisappearClip));
		info.AddProperty(PropertyName.FlagPoleMarker, Variant.From(in FlagPoleMarker));
		info.AddProperty(PropertyName.DogMarker, Variant.From(in DogMarker));
		info.AddProperty(PropertyName.StuckParticles, Variant.From(in StuckParticles));
		info.AddProperty(PropertyName.DisappearParticles, Variant.From(in DisappearParticles));
		info.AddProperty(PropertyName.DogAnimationPlayer, Variant.From(in DogAnimationPlayer));
		info.AddProperty(PropertyName.StruggleAudioPlayer, Variant.From(in StruggleAudioPlayer));
		info.AddProperty(PropertyName.HideDogDelay, Variant.From(in HideDogDelay));
		info.AddProperty(PropertyName._biomeMapping, Variant.From(in _biomeMapping));
		info.AddProperty(PropertyName._currentCheckDelay, Variant.From(in _currentCheckDelay));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.FlagPoleIcon, out var value))
		{
			FlagPoleIcon = value.As<Texture2D>();
		}
		if (info.TryGetProperty(PropertyName.PlayerEnterArea, out var value2))
		{
			PlayerEnterArea = value2.As<Area3D>();
		}
		if (info.TryGetProperty(PropertyName.DogVisuals, out var value3))
		{
			DogVisuals = value3.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.DogDisappearClip, out var value4))
		{
			DogDisappearClip = value4.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.FlagPoleMarker, out var value5))
		{
			FlagPoleMarker = value5.As<HudMarkerComponent>();
		}
		if (info.TryGetProperty(PropertyName.DogMarker, out var value6))
		{
			DogMarker = value6.As<HudMarkerComponent>();
		}
		if (info.TryGetProperty(PropertyName.StuckParticles, out var value7))
		{
			StuckParticles = value7.As<GpuParticles3D>();
		}
		if (info.TryGetProperty(PropertyName.DisappearParticles, out var value8))
		{
			DisappearParticles = value8.As<GpuParticles3D>();
		}
		if (info.TryGetProperty(PropertyName.DogAnimationPlayer, out var value9))
		{
			DogAnimationPlayer = value9.As<AnimationPlayer>();
		}
		if (info.TryGetProperty(PropertyName.StruggleAudioPlayer, out var value10))
		{
			StruggleAudioPlayer = value10.As<AudioStreamPlayer3D>();
		}
		if (info.TryGetProperty(PropertyName.HideDogDelay, out var value11))
		{
			HideDogDelay = value11.As<float>();
		}
		if (info.TryGetProperty(PropertyName._biomeMapping, out var value12))
		{
			_biomeMapping = value12.As<BiomeDepthMapping>();
		}
		if (info.TryGetProperty(PropertyName._currentCheckDelay, out var value13))
		{
			_currentCheckDelay = value13.As<float>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.BiomeFlagPoleComponent;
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
