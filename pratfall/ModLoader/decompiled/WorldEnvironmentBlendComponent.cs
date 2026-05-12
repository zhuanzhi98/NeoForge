using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/WorldEnvironmentBlendComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class WorldEnvironmentBlendComponent : Node3D, IComponent, ILifecycleHandler
{
	public new class MethodName : Node3D.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName SetAlwaysUpdate = "SetAlwaysUpdate";

		public static readonly StringName OnUpdate = "OnUpdate";

		public static readonly StringName IsAnyPlayerAlive = "IsAnyPlayerAlive";

		public static readonly StringName GetFlareColor = "GetFlareColor";

		public static readonly StringName GetValidEnvironmentInDirection = "GetValidEnvironmentInDirection";

		public static readonly StringName BlendEnvironments = "BlendEnvironments";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node3D.PropertyName
	{
		public static readonly StringName WorldEnvironment = "WorldEnvironment";

		public static readonly StringName BlendDepth = "BlendDepth";

		public static readonly StringName BlendSpeed = "BlendSpeed";

		public static readonly StringName DefaultFlareColor = "DefaultFlareColor";

		public static readonly StringName Enabled = "Enabled";

		public static readonly StringName SpectatorFogLightColor = "SpectatorFogLightColor";

		public static readonly StringName SpectatorFogLightEnergy = "SpectatorFogLightEnergy";

		public static readonly StringName SpectatorFogSunScatter = "SpectatorFogSunScatter";

		public static readonly StringName SpectatorFogDensity = "SpectatorFogDensity";

		public static readonly StringName SpectatorFogSkyAffect = "SpectatorFogSkyAffect";

		public static readonly StringName SpectatorFogHeight = "SpectatorFogHeight";

		public static readonly StringName SpectatorFogHeightDensity = "SpectatorFogHeightDensity";

		public static readonly StringName SpectatorFogDepthCurve = "SpectatorFogDepthCurve";

		public static readonly StringName SpectatorFogDepthBegin = "SpectatorFogDepthBegin";

		public static readonly StringName SpectatorFogDepthEnd = "SpectatorFogDepthEnd";

		public static readonly StringName targetEnvironment = "targetEnvironment";

		public static readonly StringName _blendAmount = "_blendAmount";

		public static readonly StringName _targetBlendAmount = "_targetBlendAmount";

		public static readonly StringName _lastBlendAmount = "_lastBlendAmount";

		public static readonly StringName _alwaysUpdateEnvironment = "_alwaysUpdateEnvironment";

		public static readonly StringName _fromEnvironment = "_fromEnvironment";

		public static readonly StringName _toEnvironment = "_toEnvironment";

		public static readonly StringName _lastBlend = "_lastBlend";

		public static readonly StringName _lastDistance = "_lastDistance";

		public static readonly StringName _wasSpectating = "_wasSpectating";
	}

	public new class SignalName : Node3D.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public WorldEnvironment WorldEnvironment;

	[Export(PropertyHint.None, "")]
	public int BlendDepth = 5;

	[Export(PropertyHint.None, "")]
	public float BlendSpeed = 1f;

	[Export(PropertyHint.None, "")]
	public Color DefaultFlareColor = Colors.White;

	[Export(PropertyHint.None, "")]
	public bool Enabled = true;

	[ExportGroup("Spectator Fog", "")]
	[Export(PropertyHint.None, "")]
	public Color SpectatorFogLightColor = Colors.Black;

	[Export(PropertyHint.None, "")]
	public float SpectatorFogLightEnergy = 1f;

	[Export(PropertyHint.None, "")]
	public float SpectatorFogSunScatter;

	[Export(PropertyHint.None, "")]
	public float SpectatorFogDensity = 1f;

	[Export(PropertyHint.None, "")]
	public float SpectatorFogSkyAffect = 1f;

	[Export(PropertyHint.None, "")]
	public float SpectatorFogHeight;

	[Export(PropertyHint.None, "")]
	public float SpectatorFogHeightDensity;

	[Export(PropertyHint.None, "")]
	public float SpectatorFogDepthCurve = 2.73f;

	[Export(PropertyHint.None, "")]
	public float SpectatorFogDepthBegin = 10f;

	[Export(PropertyHint.None, "")]
	public float SpectatorFogDepthEnd = 30f;

	private Environment targetEnvironment;

	private float _blendAmount;

	private float _targetBlendAmount;

	private float _lastBlendAmount;

	private bool _alwaysUpdateEnvironment;

	private Environment _fromEnvironment;

	private Environment _toEnvironment;

	private float _lastBlend;

	private float _lastDistance;

	private bool _wasSpectating;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		targetEnvironment = (Environment)WorldEnvironment.Environment.Duplicate();
		WorldEnvironment.Environment = targetEnvironment;
	}

	[DebugAction("Environment")]
	private void SetAlwaysUpdate()
	{
		_alwaysUpdateEnvironment = true;
	}

	public void OnUpdate(double delta)
	{
		if (Enabled && Player.LocalPlayer.IsValid())
		{
			Vector3I vector3I = Player.LocalPlayer.GlobalPosition.RoundToVector3I();
			if (FreeFlyCamera.Instance.IsValid() && FreeFlyCamera.Instance.Camera.IsValid())
			{
				vector3I = FreeFlyCamera.Instance.Camera.GlobalPosition.RoundToVector3I();
			}
			int indexForDepthPosition = ProceduralCaveComponent.Instance.GetIndexForDepthPosition(vector3I + Vector3I.Up * BlendDepth);
			BiomeDepthMapping validEnvironmentInDirection = GetValidEnvironmentInDirection(indexForDepthPosition, -1);
			int indexForDepthPosition2 = ProceduralCaveComponent.Instance.GetIndexForDepthPosition(vector3I + Vector3I.Down * BlendDepth);
			BiomeDepthMapping validEnvironmentInDirection2 = GetValidEnvironmentInDirection(indexForDepthPosition2, 1);
			float num = Mathf.Abs((float)vector3I.Y) - (float)ProceduralCaveComponent.Instance.GetTotalDepth(validEnvironmentInDirection2);
			num = 1f + num / (float)BlendDepth;
			_targetBlendAmount = Mathf.Clamp(num, 0f, 1f);
			if (Mathf.Abs(_lastDistance - num) > (float)BlendDepth)
			{
				_blendAmount = _targetBlendAmount;
			}
			_lastDistance = num;
			_blendAmount = Mathf.Lerp(_blendAmount, _targetBlendAmount, BlendSpeed * (float)delta);
			BlendEnvironments(validEnvironmentInDirection.Biome.Environment, validEnvironmentInDirection2.Biome.Environment, _blendAmount, PlayerHudController.Instance.IsSpectating);
			if ((Mathf.IsEqualApprox(_targetBlendAmount, 1f) || Mathf.IsEqualApprox(_targetBlendAmount, 0f)) && !GameOverUIController.Instance.IsVisible() && WorldEntity.Instance.IsValid() && !WorldEntity.Instance.GameHasEnded && IsAnyPlayerAlive() && (!YarnBallEntity.Instance.IsValid() || !YarnBallEntity.Instance.DeathComponent.IsDead()) && validEnvironmentInDirection.Biome.MusicType != MusicType.None)
			{
				MusicManager.Instance.FadeToMusic(validEnvironmentInDirection.Biome.MusicType);
			}
			if (Player.LocalPlayer.IsValid())
			{
				Player.LocalPlayer.AmbientLight.LightColor = validEnvironmentInDirection.Biome.AmbientLight.Lerp(validEnvironmentInDirection2.Biome.AmbientLight, _blendAmount);
			}
		}
	}

	private bool IsAnyPlayerAlive()
	{
		foreach (Player item in PlayerManager.Instance.GetAllPlayer())
		{
			if (item.IsValid() && !item.DeathComponent.IsDead())
			{
				return true;
			}
		}
		return false;
	}

	public Color GetFlareColor()
	{
		if (!Enabled)
		{
			return DefaultFlareColor;
		}
		Vector3I vector3I = Player.LocalPlayer.GlobalPosition.RoundToVector3I();
		int indexForDepthPosition = ProceduralCaveComponent.Instance.GetIndexForDepthPosition(vector3I + Vector3I.Up * BlendDepth);
		BiomeDepthMapping validEnvironmentInDirection = GetValidEnvironmentInDirection(indexForDepthPosition, -1);
		int indexForDepthPosition2 = ProceduralCaveComponent.Instance.GetIndexForDepthPosition(vector3I + Vector3I.Down * BlendDepth);
		BiomeDepthMapping validEnvironmentInDirection2 = GetValidEnvironmentInDirection(indexForDepthPosition2, 1);
		return validEnvironmentInDirection.Biome.FlareLightColor.Lerp(validEnvironmentInDirection2.Biome.FlareLightColor, _blendAmount);
	}

	private BiomeDepthMapping GetValidEnvironmentInDirection(int index, int dir)
	{
		BiomeDepthMapping biomeMappingForDepthIndex = ProceduralCaveComponent.Instance.GetBiomeMappingForDepthIndex(index);
		if (biomeMappingForDepthIndex.Biome.Environment.IsValid())
		{
			return biomeMappingForDepthIndex;
		}
		return GetValidEnvironmentInDirection(index + dir, dir);
	}

	private void BlendEnvironments(Environment from, Environment to, float blend, bool isSpectating)
	{
		if (!_alwaysUpdateEnvironment && from == _fromEnvironment && to == _toEnvironment && blend.ApproximatelyEqual(_lastBlend) && isSpectating == _wasSpectating)
		{
			return;
		}
		_wasSpectating = isSpectating;
		_fromEnvironment = from;
		_toEnvironment = to;
		_lastBlend = blend;
		if (blend.ApproximatelyEqual(0f))
		{
			if (targetEnvironment.BackgroundMode != from.BackgroundMode)
			{
				targetEnvironment.BackgroundMode = from.BackgroundMode;
			}
			if (targetEnvironment.AmbientLightSource != from.AmbientLightSource)
			{
				targetEnvironment.AmbientLightSource = from.AmbientLightSource;
			}
			if (targetEnvironment.FogMode != from.FogMode)
			{
				targetEnvironment.FogMode = from.FogMode;
			}
			if (targetEnvironment.GlowBlendMode != from.GlowBlendMode)
			{
				targetEnvironment.GlowBlendMode = from.GlowBlendMode;
			}
			if (targetEnvironment.GlowMap != from.GlowMap)
			{
				targetEnvironment.GlowMap = from.GlowMap;
			}
		}
		if (blend.ApproximatelyEqual(1f))
		{
			if (targetEnvironment.BackgroundMode != to.BackgroundMode)
			{
				targetEnvironment.BackgroundMode = to.BackgroundMode;
			}
			if (targetEnvironment.AmbientLightSource != to.AmbientLightSource)
			{
				targetEnvironment.AmbientLightSource = to.AmbientLightSource;
			}
			if (targetEnvironment.FogMode != to.FogMode)
			{
				targetEnvironment.FogMode = to.FogMode;
			}
			if (targetEnvironment.GlowBlendMode != to.GlowBlendMode)
			{
				targetEnvironment.GlowBlendMode = to.GlowBlendMode;
			}
			if (targetEnvironment.GlowMap != to.GlowMap)
			{
				targetEnvironment.GlowMap = to.GlowMap;
			}
		}
		targetEnvironment.BackgroundColor = from.BackgroundColor.Lerp(to.BackgroundColor, blend);
		targetEnvironment.BackgroundEnergyMultiplier = Mathf.Lerp(from.BackgroundEnergyMultiplier, to.BackgroundEnergyMultiplier, blend);
		targetEnvironment.AmbientLightColor = from.AmbientLightColor.Lerp(to.AmbientLightColor, blend);
		targetEnvironment.AmbientLightEnergy = Mathf.Lerp(from.AmbientLightEnergy, to.AmbientLightEnergy, blend);
		targetEnvironment.TonemapExposure = Mathf.Lerp(from.TonemapExposure, to.TonemapExposure, blend);
		targetEnvironment.SsaoRadius = Mathf.Lerp(from.SsaoRadius, to.SsaoRadius, blend);
		targetEnvironment.SsaoIntensity = Mathf.Lerp(from.SsaoIntensity, to.SsaoIntensity, blend);
		targetEnvironment.SsaoDetail = Mathf.Lerp(from.SsaoDetail, to.SsaoDetail, blend);
		targetEnvironment.SsaoSharpness = Mathf.Lerp(from.SsaoSharpness, to.SsaoSharpness, blend);
		targetEnvironment.SsaoHorizon = Mathf.Lerp(from.SsaoHorizon, to.SsaoHorizon, blend);
		targetEnvironment.SsaoLightAffect = Mathf.Lerp(from.SsaoLightAffect, to.SsaoLightAffect, blend);
		targetEnvironment.SsaoAOChannelAffect = Mathf.Lerp(from.SsaoAOChannelAffect, to.SsaoAOChannelAffect, blend);
		for (int i = 0; i < 7; i++)
		{
			targetEnvironment.SetGlowLevel(i, Mathf.Lerp(from.GetGlowLevel(i), to.GetGlowLevel(i), blend));
		}
		targetEnvironment.GlowIntensity = Mathf.Lerp(from.GlowIntensity, to.GlowIntensity, blend);
		targetEnvironment.GlowStrength = Mathf.Lerp(from.GlowStrength, to.GlowStrength, blend);
		targetEnvironment.GlowBloom = Mathf.Lerp(from.GlowBloom, to.GlowBloom, blend);
		targetEnvironment.GlowHdrThreshold = Mathf.Lerp(from.GlowHdrThreshold, to.GlowHdrThreshold, blend);
		targetEnvironment.GlowHdrScale = Mathf.Lerp(from.GlowHdrScale, to.GlowHdrScale, blend);
		targetEnvironment.GlowHdrLuminanceCap = Mathf.Lerp(from.GlowHdrLuminanceCap, to.GlowHdrLuminanceCap, blend);
		targetEnvironment.GlowMapStrength = Mathf.Lerp(from.GlowMapStrength, to.GlowMapStrength, blend);
		if (isSpectating)
		{
			targetEnvironment.FogEnabled = true;
			targetEnvironment.FogLightColor = SpectatorFogLightColor;
			targetEnvironment.FogLightEnergy = SpectatorFogLightEnergy;
			targetEnvironment.FogSunScatter = SpectatorFogSunScatter;
			targetEnvironment.FogDensity = SpectatorFogDensity;
			targetEnvironment.FogSkyAffect = SpectatorFogSkyAffect;
			targetEnvironment.FogHeight = SpectatorFogHeight;
			targetEnvironment.FogHeightDensity = SpectatorFogHeightDensity;
			targetEnvironment.FogDepthCurve = SpectatorFogDepthCurve;
			targetEnvironment.FogDepthBegin = SpectatorFogDepthBegin;
			targetEnvironment.FogDepthEnd = SpectatorFogDepthEnd;
		}
		else
		{
			targetEnvironment.FogEnabled = to.FogEnabled;
			targetEnvironment.FogLightColor = from.FogLightColor.Lerp(to.FogLightColor, blend);
			targetEnvironment.FogLightEnergy = Mathf.Lerp(from.FogLightEnergy, to.FogLightEnergy, blend);
			targetEnvironment.FogSunScatter = Mathf.Lerp(from.FogSunScatter, to.FogSunScatter, blend);
			targetEnvironment.FogDensity = Mathf.Lerp(from.FogDensity, to.FogDensity, blend);
			targetEnvironment.FogSkyAffect = Mathf.Lerp(from.FogSkyAffect, to.FogSkyAffect, blend);
			targetEnvironment.FogHeight = Mathf.Lerp(from.FogHeight, to.FogHeight, blend);
			targetEnvironment.FogHeightDensity = Mathf.Lerp(from.FogHeightDensity, to.FogHeightDensity, blend);
			targetEnvironment.FogDepthCurve = Mathf.Lerp(from.FogDepthCurve, to.FogDepthCurve, blend);
			targetEnvironment.FogDepthBegin = Mathf.Lerp(from.FogDepthBegin, to.FogDepthBegin, blend);
			targetEnvironment.FogDepthEnd = Mathf.Lerp(from.FogDepthEnd, to.FogDepthEnd, blend);
		}
		targetEnvironment.VolumetricFogEnabled = to.VolumetricFogEnabled;
		targetEnvironment.VolumetricFogDensity = Mathf.Lerp(from.VolumetricFogDensity, to.VolumetricFogDensity, blend);
		targetEnvironment.VolumetricFogAlbedo = from.VolumetricFogAlbedo.Lerp(to.VolumetricFogAlbedo, blend);
		targetEnvironment.VolumetricFogEmission = from.VolumetricFogEmission.Lerp(to.VolumetricFogEmission, blend);
		targetEnvironment.VolumetricFogEmissionEnergy = Mathf.Lerp(from.VolumetricFogEmissionEnergy, to.VolumetricFogEmissionEnergy, blend);
		targetEnvironment.VolumetricFogLength = Mathf.Lerp(from.VolumetricFogLength, to.VolumetricFogLength, blend);
		targetEnvironment.AdjustmentBrightness = Mathf.Lerp(from.AdjustmentBrightness, to.AdjustmentBrightness, blend) * SettingsManager.Current.Video.Brightness;
		targetEnvironment.AdjustmentContrast = Mathf.Lerp(from.AdjustmentContrast, to.AdjustmentContrast, blend);
		targetEnvironment.AdjustmentSaturation = Mathf.Lerp(from.AdjustmentSaturation, to.AdjustmentSaturation, blend);
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(8)
		{
			new MethodInfo(MethodName.OnReady, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SetAlwaysUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.IsAnyPlayerAlive, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetFlareColor, new PropertyInfo(Variant.Type.Color, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetValidEnvironmentInDirection, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "index", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "dir", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.BlendEnvironments, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "from", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Environment"), exported: false),
				new PropertyInfo(Variant.Type.Object, "to", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Environment"), exported: false),
				new PropertyInfo(Variant.Type.Float, "blend", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "isSpectating", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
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
		if (method == MethodName.SetAlwaysUpdate && args.Count == 0)
		{
			SetAlwaysUpdate();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnUpdate && args.Count == 1)
		{
			OnUpdate(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.IsAnyPlayerAlive && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<bool>(IsAnyPlayerAlive());
			return true;
		}
		if (method == MethodName.GetFlareColor && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<Color>(GetFlareColor());
			return true;
		}
		if (method == MethodName.GetValidEnvironmentInDirection && args.Count == 2)
		{
			ret = VariantUtils.CreateFrom<BiomeDepthMapping>(GetValidEnvironmentInDirection(VariantUtils.ConvertTo<int>(in args[0]), VariantUtils.ConvertTo<int>(in args[1])));
			return true;
		}
		if (method == MethodName.BlendEnvironments && args.Count == 4)
		{
			BlendEnvironments(VariantUtils.ConvertTo<Environment>(in args[0]), VariantUtils.ConvertTo<Environment>(in args[1]), VariantUtils.ConvertTo<float>(in args[2]), VariantUtils.ConvertTo<bool>(in args[3]));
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
		if (method == MethodName.SetAlwaysUpdate)
		{
			return true;
		}
		if (method == MethodName.OnUpdate)
		{
			return true;
		}
		if (method == MethodName.IsAnyPlayerAlive)
		{
			return true;
		}
		if (method == MethodName.GetFlareColor)
		{
			return true;
		}
		if (method == MethodName.GetValidEnvironmentInDirection)
		{
			return true;
		}
		if (method == MethodName.BlendEnvironments)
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
		if (name == PropertyName.WorldEnvironment)
		{
			WorldEnvironment = VariantUtils.ConvertTo<WorldEnvironment>(in value);
			return true;
		}
		if (name == PropertyName.BlendDepth)
		{
			BlendDepth = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.BlendSpeed)
		{
			BlendSpeed = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.DefaultFlareColor)
		{
			DefaultFlareColor = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == PropertyName.Enabled)
		{
			Enabled = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.SpectatorFogLightColor)
		{
			SpectatorFogLightColor = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == PropertyName.SpectatorFogLightEnergy)
		{
			SpectatorFogLightEnergy = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.SpectatorFogSunScatter)
		{
			SpectatorFogSunScatter = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.SpectatorFogDensity)
		{
			SpectatorFogDensity = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.SpectatorFogSkyAffect)
		{
			SpectatorFogSkyAffect = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.SpectatorFogHeight)
		{
			SpectatorFogHeight = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.SpectatorFogHeightDensity)
		{
			SpectatorFogHeightDensity = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.SpectatorFogDepthCurve)
		{
			SpectatorFogDepthCurve = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.SpectatorFogDepthBegin)
		{
			SpectatorFogDepthBegin = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.SpectatorFogDepthEnd)
		{
			SpectatorFogDepthEnd = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.targetEnvironment)
		{
			targetEnvironment = VariantUtils.ConvertTo<Environment>(in value);
			return true;
		}
		if (name == PropertyName._blendAmount)
		{
			_blendAmount = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._targetBlendAmount)
		{
			_targetBlendAmount = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._lastBlendAmount)
		{
			_lastBlendAmount = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._alwaysUpdateEnvironment)
		{
			_alwaysUpdateEnvironment = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._fromEnvironment)
		{
			_fromEnvironment = VariantUtils.ConvertTo<Environment>(in value);
			return true;
		}
		if (name == PropertyName._toEnvironment)
		{
			_toEnvironment = VariantUtils.ConvertTo<Environment>(in value);
			return true;
		}
		if (name == PropertyName._lastBlend)
		{
			_lastBlend = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._lastDistance)
		{
			_lastDistance = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._wasSpectating)
		{
			_wasSpectating = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.WorldEnvironment)
		{
			value = VariantUtils.CreateFrom(in WorldEnvironment);
			return true;
		}
		if (name == PropertyName.BlendDepth)
		{
			value = VariantUtils.CreateFrom(in BlendDepth);
			return true;
		}
		if (name == PropertyName.BlendSpeed)
		{
			value = VariantUtils.CreateFrom(in BlendSpeed);
			return true;
		}
		if (name == PropertyName.DefaultFlareColor)
		{
			value = VariantUtils.CreateFrom(in DefaultFlareColor);
			return true;
		}
		if (name == PropertyName.Enabled)
		{
			value = VariantUtils.CreateFrom(in Enabled);
			return true;
		}
		if (name == PropertyName.SpectatorFogLightColor)
		{
			value = VariantUtils.CreateFrom(in SpectatorFogLightColor);
			return true;
		}
		if (name == PropertyName.SpectatorFogLightEnergy)
		{
			value = VariantUtils.CreateFrom(in SpectatorFogLightEnergy);
			return true;
		}
		if (name == PropertyName.SpectatorFogSunScatter)
		{
			value = VariantUtils.CreateFrom(in SpectatorFogSunScatter);
			return true;
		}
		if (name == PropertyName.SpectatorFogDensity)
		{
			value = VariantUtils.CreateFrom(in SpectatorFogDensity);
			return true;
		}
		if (name == PropertyName.SpectatorFogSkyAffect)
		{
			value = VariantUtils.CreateFrom(in SpectatorFogSkyAffect);
			return true;
		}
		if (name == PropertyName.SpectatorFogHeight)
		{
			value = VariantUtils.CreateFrom(in SpectatorFogHeight);
			return true;
		}
		if (name == PropertyName.SpectatorFogHeightDensity)
		{
			value = VariantUtils.CreateFrom(in SpectatorFogHeightDensity);
			return true;
		}
		if (name == PropertyName.SpectatorFogDepthCurve)
		{
			value = VariantUtils.CreateFrom(in SpectatorFogDepthCurve);
			return true;
		}
		if (name == PropertyName.SpectatorFogDepthBegin)
		{
			value = VariantUtils.CreateFrom(in SpectatorFogDepthBegin);
			return true;
		}
		if (name == PropertyName.SpectatorFogDepthEnd)
		{
			value = VariantUtils.CreateFrom(in SpectatorFogDepthEnd);
			return true;
		}
		if (name == PropertyName.targetEnvironment)
		{
			value = VariantUtils.CreateFrom(in targetEnvironment);
			return true;
		}
		if (name == PropertyName._blendAmount)
		{
			value = VariantUtils.CreateFrom(in _blendAmount);
			return true;
		}
		if (name == PropertyName._targetBlendAmount)
		{
			value = VariantUtils.CreateFrom(in _targetBlendAmount);
			return true;
		}
		if (name == PropertyName._lastBlendAmount)
		{
			value = VariantUtils.CreateFrom(in _lastBlendAmount);
			return true;
		}
		if (name == PropertyName._alwaysUpdateEnvironment)
		{
			value = VariantUtils.CreateFrom(in _alwaysUpdateEnvironment);
			return true;
		}
		if (name == PropertyName._fromEnvironment)
		{
			value = VariantUtils.CreateFrom(in _fromEnvironment);
			return true;
		}
		if (name == PropertyName._toEnvironment)
		{
			value = VariantUtils.CreateFrom(in _toEnvironment);
			return true;
		}
		if (name == PropertyName._lastBlend)
		{
			value = VariantUtils.CreateFrom(in _lastBlend);
			return true;
		}
		if (name == PropertyName._lastDistance)
		{
			value = VariantUtils.CreateFrom(in _lastDistance);
			return true;
		}
		if (name == PropertyName._wasSpectating)
		{
			value = VariantUtils.CreateFrom(in _wasSpectating);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.WorldEnvironment, PropertyHint.NodeType, "WorldEnvironment", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.BlendDepth, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.BlendSpeed, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Color, PropertyName.DefaultFlareColor, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.Enabled, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Nil, "Spectator Fog", PropertyHint.None, "", PropertyUsageFlags.Group, exported: true),
			new PropertyInfo(Variant.Type.Color, PropertyName.SpectatorFogLightColor, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.SpectatorFogLightEnergy, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.SpectatorFogSunScatter, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.SpectatorFogDensity, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.SpectatorFogSkyAffect, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.SpectatorFogHeight, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.SpectatorFogHeightDensity, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.SpectatorFogDepthCurve, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.SpectatorFogDepthBegin, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.SpectatorFogDepthEnd, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.targetEnvironment, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._blendAmount, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._targetBlendAmount, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._lastBlendAmount, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName._alwaysUpdateEnvironment, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._fromEnvironment, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._toEnvironment, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._lastBlend, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._lastDistance, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName._wasSpectating, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.WorldEnvironment, Variant.From(in WorldEnvironment));
		info.AddProperty(PropertyName.BlendDepth, Variant.From(in BlendDepth));
		info.AddProperty(PropertyName.BlendSpeed, Variant.From(in BlendSpeed));
		info.AddProperty(PropertyName.DefaultFlareColor, Variant.From(in DefaultFlareColor));
		info.AddProperty(PropertyName.Enabled, Variant.From(in Enabled));
		info.AddProperty(PropertyName.SpectatorFogLightColor, Variant.From(in SpectatorFogLightColor));
		info.AddProperty(PropertyName.SpectatorFogLightEnergy, Variant.From(in SpectatorFogLightEnergy));
		info.AddProperty(PropertyName.SpectatorFogSunScatter, Variant.From(in SpectatorFogSunScatter));
		info.AddProperty(PropertyName.SpectatorFogDensity, Variant.From(in SpectatorFogDensity));
		info.AddProperty(PropertyName.SpectatorFogSkyAffect, Variant.From(in SpectatorFogSkyAffect));
		info.AddProperty(PropertyName.SpectatorFogHeight, Variant.From(in SpectatorFogHeight));
		info.AddProperty(PropertyName.SpectatorFogHeightDensity, Variant.From(in SpectatorFogHeightDensity));
		info.AddProperty(PropertyName.SpectatorFogDepthCurve, Variant.From(in SpectatorFogDepthCurve));
		info.AddProperty(PropertyName.SpectatorFogDepthBegin, Variant.From(in SpectatorFogDepthBegin));
		info.AddProperty(PropertyName.SpectatorFogDepthEnd, Variant.From(in SpectatorFogDepthEnd));
		info.AddProperty(PropertyName.targetEnvironment, Variant.From(in targetEnvironment));
		info.AddProperty(PropertyName._blendAmount, Variant.From(in _blendAmount));
		info.AddProperty(PropertyName._targetBlendAmount, Variant.From(in _targetBlendAmount));
		info.AddProperty(PropertyName._lastBlendAmount, Variant.From(in _lastBlendAmount));
		info.AddProperty(PropertyName._alwaysUpdateEnvironment, Variant.From(in _alwaysUpdateEnvironment));
		info.AddProperty(PropertyName._fromEnvironment, Variant.From(in _fromEnvironment));
		info.AddProperty(PropertyName._toEnvironment, Variant.From(in _toEnvironment));
		info.AddProperty(PropertyName._lastBlend, Variant.From(in _lastBlend));
		info.AddProperty(PropertyName._lastDistance, Variant.From(in _lastDistance));
		info.AddProperty(PropertyName._wasSpectating, Variant.From(in _wasSpectating));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.WorldEnvironment, out var value))
		{
			WorldEnvironment = value.As<WorldEnvironment>();
		}
		if (info.TryGetProperty(PropertyName.BlendDepth, out var value2))
		{
			BlendDepth = value2.As<int>();
		}
		if (info.TryGetProperty(PropertyName.BlendSpeed, out var value3))
		{
			BlendSpeed = value3.As<float>();
		}
		if (info.TryGetProperty(PropertyName.DefaultFlareColor, out var value4))
		{
			DefaultFlareColor = value4.As<Color>();
		}
		if (info.TryGetProperty(PropertyName.Enabled, out var value5))
		{
			Enabled = value5.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.SpectatorFogLightColor, out var value6))
		{
			SpectatorFogLightColor = value6.As<Color>();
		}
		if (info.TryGetProperty(PropertyName.SpectatorFogLightEnergy, out var value7))
		{
			SpectatorFogLightEnergy = value7.As<float>();
		}
		if (info.TryGetProperty(PropertyName.SpectatorFogSunScatter, out var value8))
		{
			SpectatorFogSunScatter = value8.As<float>();
		}
		if (info.TryGetProperty(PropertyName.SpectatorFogDensity, out var value9))
		{
			SpectatorFogDensity = value9.As<float>();
		}
		if (info.TryGetProperty(PropertyName.SpectatorFogSkyAffect, out var value10))
		{
			SpectatorFogSkyAffect = value10.As<float>();
		}
		if (info.TryGetProperty(PropertyName.SpectatorFogHeight, out var value11))
		{
			SpectatorFogHeight = value11.As<float>();
		}
		if (info.TryGetProperty(PropertyName.SpectatorFogHeightDensity, out var value12))
		{
			SpectatorFogHeightDensity = value12.As<float>();
		}
		if (info.TryGetProperty(PropertyName.SpectatorFogDepthCurve, out var value13))
		{
			SpectatorFogDepthCurve = value13.As<float>();
		}
		if (info.TryGetProperty(PropertyName.SpectatorFogDepthBegin, out var value14))
		{
			SpectatorFogDepthBegin = value14.As<float>();
		}
		if (info.TryGetProperty(PropertyName.SpectatorFogDepthEnd, out var value15))
		{
			SpectatorFogDepthEnd = value15.As<float>();
		}
		if (info.TryGetProperty(PropertyName.targetEnvironment, out var value16))
		{
			targetEnvironment = value16.As<Environment>();
		}
		if (info.TryGetProperty(PropertyName._blendAmount, out var value17))
		{
			_blendAmount = value17.As<float>();
		}
		if (info.TryGetProperty(PropertyName._targetBlendAmount, out var value18))
		{
			_targetBlendAmount = value18.As<float>();
		}
		if (info.TryGetProperty(PropertyName._lastBlendAmount, out var value19))
		{
			_lastBlendAmount = value19.As<float>();
		}
		if (info.TryGetProperty(PropertyName._alwaysUpdateEnvironment, out var value20))
		{
			_alwaysUpdateEnvironment = value20.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._fromEnvironment, out var value21))
		{
			_fromEnvironment = value21.As<Environment>();
		}
		if (info.TryGetProperty(PropertyName._toEnvironment, out var value22))
		{
			_toEnvironment = value22.As<Environment>();
		}
		if (info.TryGetProperty(PropertyName._lastBlend, out var value23))
		{
			_lastBlend = value23.As<float>();
		}
		if (info.TryGetProperty(PropertyName._lastDistance, out var value24))
		{
			_lastDistance = value24.As<float>();
		}
		if (info.TryGetProperty(PropertyName._wasSpectating, out var value25))
		{
			_wasSpectating = value25.As<bool>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.WorldEnvironmentBlendComponent;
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
