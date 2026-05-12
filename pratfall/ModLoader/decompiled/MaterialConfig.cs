using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/procedural/Generators/MaterialConfig.cs")]
public class MaterialConfig : Resource
{
	public new class MethodName : Resource.MethodName
	{
	}

	public new class PropertyName : Resource.PropertyName
	{
		public static readonly StringName MaterialId = "MaterialId";

		public static readonly StringName Name = "Name";

		public static readonly StringName Icon = "Icon";

		public static readonly StringName Friction = "Friction";

		public static readonly StringName MovementMultiplier = "MovementMultiplier";

		public static readonly StringName Bounce = "Bounce";

		public static readonly StringName Damage = "Damage";

		public static readonly StringName DestructibleByPickaxe = "DestructibleByPickaxe";

		public static readonly StringName HitsNeededToBreak = "HitsNeededToBreak";

		public static readonly StringName DiggableRadiusMultiplier = "DiggableRadiusMultiplier";

		public static readonly StringName CanBeReplacedWithOtherMaterial = "CanBeReplacedWithOtherMaterial";

		public static readonly StringName HitClip = "HitClip";

		public static readonly StringName DebugColor = "DebugColor";

		public static readonly StringName FallDamage = "FallDamage";

		public static readonly StringName SpawnChunkOnBreaking = "SpawnChunkOnBreaking";

		public static readonly StringName SpawnChunkChance = "SpawnChunkChance";

		public static readonly StringName MaterialChunkScene = "MaterialChunkScene";

		public static readonly StringName ExtractorChunkScene = "ExtractorChunkScene";

		public static readonly StringName LandingSound = "LandingSound";

		public static readonly StringName PlayerGroundHitClip = "PlayerGroundHitClip";

		public static readonly StringName PlayerFootStepSoundClip = "PlayerFootStepSoundClip";

		public static readonly StringName FootStepDecalScene = "FootStepDecalScene";

		public static readonly StringName SlidingEffectScene = "SlidingEffectScene";

		public static readonly StringName ParticleColor = "ParticleColor";

		public static readonly StringName AlbedoTexture = "AlbedoTexture";

		public static readonly StringName AlbedoWallTexture = "AlbedoWallTexture";

		public static readonly StringName AlbedoColor = "AlbedoColor";

		public static readonly StringName AlbedoScale = "AlbedoScale";

		public static readonly StringName EmissionColor = "EmissionColor";

		public static readonly StringName EmissionTexture = "EmissionTexture";

		public static readonly StringName EmissionScale = "EmissionScale";

		public static readonly StringName NormalTexture = "NormalTexture";

		public static readonly StringName NormalDepth = "NormalDepth";

		public static readonly StringName NormalScale = "NormalScale";

		public static readonly StringName RoughnessTexture = "RoughnessTexture";

		public static readonly StringName RoughnessScale = "RoughnessScale";

		public static readonly StringName BacklightColor = "BacklightColor";

		public static readonly StringName NoiseScale = "NoiseScale";

		public static readonly StringName NoiseColor = "NoiseColor";
	}

	public new class SignalName : Resource.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public byte MaterialId;

	[Export(PropertyHint.None, "")]
	public LocalizedString Name;

	[Export(PropertyHint.None, "")]
	public Texture2D Icon;

	[Export(PropertyHint.None, "")]
	public float Friction = 1f;

	[Export(PropertyHint.None, "")]
	public float MovementMultiplier = 1f;

	[Export(PropertyHint.None, "")]
	public float Bounce;

	[Export(PropertyHint.None, "")]
	public ushort Damage;

	[Export(PropertyHint.None, "")]
	public bool DestructibleByPickaxe = true;

	[Export(PropertyHint.None, "")]
	public int HitsNeededToBreak = 1;

	[Export(PropertyHint.None, "")]
	public float DiggableRadiusMultiplier = 1f;

	[Export(PropertyHint.None, "")]
	public bool CanBeReplacedWithOtherMaterial = true;

	[Export(PropertyHint.None, "")]
	public AudioClip HitClip;

	[Export(PropertyHint.None, "")]
	public Color DebugColor = Colors.White;

	[Export(PropertyHint.None, "")]
	public bool FallDamage = true;

	[Export(PropertyHint.None, "")]
	public bool SpawnChunkOnBreaking;

	[Export(PropertyHint.None, "")]
	public int SpawnChunkChance = 100;

	[Export(PropertyHint.None, "")]
	public PackedScene MaterialChunkScene;

	[Export(PropertyHint.None, "")]
	public PackedScene ExtractorChunkScene;

	[Export(PropertyHint.None, "")]
	public AudioClip LandingSound;

	[Export(PropertyHint.None, "")]
	public AudioClip PlayerGroundHitClip;

	[Export(PropertyHint.None, "")]
	public AudioClip PlayerFootStepSoundClip;

	[Export(PropertyHint.None, "")]
	public PackedScene FootStepDecalScene;

	[Export(PropertyHint.None, "")]
	public PackedScene SlidingEffectScene;

	[Export(PropertyHint.None, "")]
	public Color ParticleColor = Colors.White;

	[Export(PropertyHint.None, "")]
	public Texture2D AlbedoTexture;

	[Export(PropertyHint.None, "")]
	public Texture2D AlbedoWallTexture;

	[Export(PropertyHint.None, "")]
	public Color AlbedoColor = Colors.White;

	[Export(PropertyHint.None, "")]
	public float AlbedoScale = 1f;

	[Export(PropertyHint.None, "")]
	public Color EmissionColor = Colors.Black;

	[Export(PropertyHint.None, "")]
	public Texture2D EmissionTexture;

	[Export(PropertyHint.None, "")]
	public float EmissionScale = 1f;

	[Export(PropertyHint.None, "")]
	public Texture2D NormalTexture;

	[Export(PropertyHint.None, "")]
	public float NormalDepth = 1f;

	[Export(PropertyHint.None, "")]
	public float NormalScale = 1f;

	[Export(PropertyHint.None, "")]
	public Texture2D RoughnessTexture;

	[Export(PropertyHint.None, "")]
	public float RoughnessScale = 1f;

	[Export(PropertyHint.None, "")]
	public Color BacklightColor = Colors.White;

	[Export(PropertyHint.None, "")]
	public Vector4 NoiseScale = new Vector4(1f, 1f, 1f, 0f);

	[Export(PropertyHint.None, "")]
	public Color NoiseColor = Colors.White;

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.MaterialId)
		{
			MaterialId = VariantUtils.ConvertTo<byte>(in value);
			return true;
		}
		if (name == PropertyName.Name)
		{
			Name = VariantUtils.ConvertTo<LocalizedString>(in value);
			return true;
		}
		if (name == PropertyName.Icon)
		{
			Icon = VariantUtils.ConvertTo<Texture2D>(in value);
			return true;
		}
		if (name == PropertyName.Friction)
		{
			Friction = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.MovementMultiplier)
		{
			MovementMultiplier = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.Bounce)
		{
			Bounce = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.Damage)
		{
			Damage = VariantUtils.ConvertTo<ushort>(in value);
			return true;
		}
		if (name == PropertyName.DestructibleByPickaxe)
		{
			DestructibleByPickaxe = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.HitsNeededToBreak)
		{
			HitsNeededToBreak = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.DiggableRadiusMultiplier)
		{
			DiggableRadiusMultiplier = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.CanBeReplacedWithOtherMaterial)
		{
			CanBeReplacedWithOtherMaterial = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.HitClip)
		{
			HitClip = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.DebugColor)
		{
			DebugColor = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == PropertyName.FallDamage)
		{
			FallDamage = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.SpawnChunkOnBreaking)
		{
			SpawnChunkOnBreaking = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.SpawnChunkChance)
		{
			SpawnChunkChance = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.MaterialChunkScene)
		{
			MaterialChunkScene = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.ExtractorChunkScene)
		{
			ExtractorChunkScene = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.LandingSound)
		{
			LandingSound = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.PlayerGroundHitClip)
		{
			PlayerGroundHitClip = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.PlayerFootStepSoundClip)
		{
			PlayerFootStepSoundClip = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.FootStepDecalScene)
		{
			FootStepDecalScene = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.SlidingEffectScene)
		{
			SlidingEffectScene = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.ParticleColor)
		{
			ParticleColor = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == PropertyName.AlbedoTexture)
		{
			AlbedoTexture = VariantUtils.ConvertTo<Texture2D>(in value);
			return true;
		}
		if (name == PropertyName.AlbedoWallTexture)
		{
			AlbedoWallTexture = VariantUtils.ConvertTo<Texture2D>(in value);
			return true;
		}
		if (name == PropertyName.AlbedoColor)
		{
			AlbedoColor = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == PropertyName.AlbedoScale)
		{
			AlbedoScale = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.EmissionColor)
		{
			EmissionColor = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == PropertyName.EmissionTexture)
		{
			EmissionTexture = VariantUtils.ConvertTo<Texture2D>(in value);
			return true;
		}
		if (name == PropertyName.EmissionScale)
		{
			EmissionScale = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.NormalTexture)
		{
			NormalTexture = VariantUtils.ConvertTo<Texture2D>(in value);
			return true;
		}
		if (name == PropertyName.NormalDepth)
		{
			NormalDepth = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.NormalScale)
		{
			NormalScale = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.RoughnessTexture)
		{
			RoughnessTexture = VariantUtils.ConvertTo<Texture2D>(in value);
			return true;
		}
		if (name == PropertyName.RoughnessScale)
		{
			RoughnessScale = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.BacklightColor)
		{
			BacklightColor = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == PropertyName.NoiseScale)
		{
			NoiseScale = VariantUtils.ConvertTo<Vector4>(in value);
			return true;
		}
		if (name == PropertyName.NoiseColor)
		{
			NoiseColor = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.MaterialId)
		{
			value = VariantUtils.CreateFrom(in MaterialId);
			return true;
		}
		if (name == PropertyName.Name)
		{
			value = VariantUtils.CreateFrom(in Name);
			return true;
		}
		if (name == PropertyName.Icon)
		{
			value = VariantUtils.CreateFrom(in Icon);
			return true;
		}
		if (name == PropertyName.Friction)
		{
			value = VariantUtils.CreateFrom(in Friction);
			return true;
		}
		if (name == PropertyName.MovementMultiplier)
		{
			value = VariantUtils.CreateFrom(in MovementMultiplier);
			return true;
		}
		if (name == PropertyName.Bounce)
		{
			value = VariantUtils.CreateFrom(in Bounce);
			return true;
		}
		if (name == PropertyName.Damage)
		{
			value = VariantUtils.CreateFrom(in Damage);
			return true;
		}
		if (name == PropertyName.DestructibleByPickaxe)
		{
			value = VariantUtils.CreateFrom(in DestructibleByPickaxe);
			return true;
		}
		if (name == PropertyName.HitsNeededToBreak)
		{
			value = VariantUtils.CreateFrom(in HitsNeededToBreak);
			return true;
		}
		if (name == PropertyName.DiggableRadiusMultiplier)
		{
			value = VariantUtils.CreateFrom(in DiggableRadiusMultiplier);
			return true;
		}
		if (name == PropertyName.CanBeReplacedWithOtherMaterial)
		{
			value = VariantUtils.CreateFrom(in CanBeReplacedWithOtherMaterial);
			return true;
		}
		if (name == PropertyName.HitClip)
		{
			value = VariantUtils.CreateFrom(in HitClip);
			return true;
		}
		if (name == PropertyName.DebugColor)
		{
			value = VariantUtils.CreateFrom(in DebugColor);
			return true;
		}
		if (name == PropertyName.FallDamage)
		{
			value = VariantUtils.CreateFrom(in FallDamage);
			return true;
		}
		if (name == PropertyName.SpawnChunkOnBreaking)
		{
			value = VariantUtils.CreateFrom(in SpawnChunkOnBreaking);
			return true;
		}
		if (name == PropertyName.SpawnChunkChance)
		{
			value = VariantUtils.CreateFrom(in SpawnChunkChance);
			return true;
		}
		if (name == PropertyName.MaterialChunkScene)
		{
			value = VariantUtils.CreateFrom(in MaterialChunkScene);
			return true;
		}
		if (name == PropertyName.ExtractorChunkScene)
		{
			value = VariantUtils.CreateFrom(in ExtractorChunkScene);
			return true;
		}
		if (name == PropertyName.LandingSound)
		{
			value = VariantUtils.CreateFrom(in LandingSound);
			return true;
		}
		if (name == PropertyName.PlayerGroundHitClip)
		{
			value = VariantUtils.CreateFrom(in PlayerGroundHitClip);
			return true;
		}
		if (name == PropertyName.PlayerFootStepSoundClip)
		{
			value = VariantUtils.CreateFrom(in PlayerFootStepSoundClip);
			return true;
		}
		if (name == PropertyName.FootStepDecalScene)
		{
			value = VariantUtils.CreateFrom(in FootStepDecalScene);
			return true;
		}
		if (name == PropertyName.SlidingEffectScene)
		{
			value = VariantUtils.CreateFrom(in SlidingEffectScene);
			return true;
		}
		if (name == PropertyName.ParticleColor)
		{
			value = VariantUtils.CreateFrom(in ParticleColor);
			return true;
		}
		if (name == PropertyName.AlbedoTexture)
		{
			value = VariantUtils.CreateFrom(in AlbedoTexture);
			return true;
		}
		if (name == PropertyName.AlbedoWallTexture)
		{
			value = VariantUtils.CreateFrom(in AlbedoWallTexture);
			return true;
		}
		if (name == PropertyName.AlbedoColor)
		{
			value = VariantUtils.CreateFrom(in AlbedoColor);
			return true;
		}
		if (name == PropertyName.AlbedoScale)
		{
			value = VariantUtils.CreateFrom(in AlbedoScale);
			return true;
		}
		if (name == PropertyName.EmissionColor)
		{
			value = VariantUtils.CreateFrom(in EmissionColor);
			return true;
		}
		if (name == PropertyName.EmissionTexture)
		{
			value = VariantUtils.CreateFrom(in EmissionTexture);
			return true;
		}
		if (name == PropertyName.EmissionScale)
		{
			value = VariantUtils.CreateFrom(in EmissionScale);
			return true;
		}
		if (name == PropertyName.NormalTexture)
		{
			value = VariantUtils.CreateFrom(in NormalTexture);
			return true;
		}
		if (name == PropertyName.NormalDepth)
		{
			value = VariantUtils.CreateFrom(in NormalDepth);
			return true;
		}
		if (name == PropertyName.NormalScale)
		{
			value = VariantUtils.CreateFrom(in NormalScale);
			return true;
		}
		if (name == PropertyName.RoughnessTexture)
		{
			value = VariantUtils.CreateFrom(in RoughnessTexture);
			return true;
		}
		if (name == PropertyName.RoughnessScale)
		{
			value = VariantUtils.CreateFrom(in RoughnessScale);
			return true;
		}
		if (name == PropertyName.BacklightColor)
		{
			value = VariantUtils.CreateFrom(in BacklightColor);
			return true;
		}
		if (name == PropertyName.NoiseScale)
		{
			value = VariantUtils.CreateFrom(in NoiseScale);
			return true;
		}
		if (name == PropertyName.NoiseColor)
		{
			value = VariantUtils.CreateFrom(in NoiseColor);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, PropertyName.MaterialId, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Name, PropertyHint.ResourceType, "LocalizedString", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Icon, PropertyHint.ResourceType, "Texture2D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.Friction, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.MovementMultiplier, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.Bounce, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.Damage, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.DestructibleByPickaxe, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.HitsNeededToBreak, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.DiggableRadiusMultiplier, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.CanBeReplacedWithOtherMaterial, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.HitClip, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Color, PropertyName.DebugColor, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.FallDamage, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.SpawnChunkOnBreaking, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.SpawnChunkChance, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.MaterialChunkScene, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ExtractorChunkScene, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.LandingSound, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.PlayerGroundHitClip, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.PlayerFootStepSoundClip, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.FootStepDecalScene, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.SlidingEffectScene, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Color, PropertyName.ParticleColor, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.AlbedoTexture, PropertyHint.ResourceType, "Texture2D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.AlbedoWallTexture, PropertyHint.ResourceType, "Texture2D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Color, PropertyName.AlbedoColor, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.AlbedoScale, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Color, PropertyName.EmissionColor, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.EmissionTexture, PropertyHint.ResourceType, "Texture2D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.EmissionScale, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.NormalTexture, PropertyHint.ResourceType, "Texture2D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.NormalDepth, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.NormalScale, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.RoughnessTexture, PropertyHint.ResourceType, "Texture2D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.RoughnessScale, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Color, PropertyName.BacklightColor, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector4, PropertyName.NoiseScale, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Color, PropertyName.NoiseColor, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.MaterialId, Variant.From(in MaterialId));
		info.AddProperty(PropertyName.Name, Variant.From(in Name));
		info.AddProperty(PropertyName.Icon, Variant.From(in Icon));
		info.AddProperty(PropertyName.Friction, Variant.From(in Friction));
		info.AddProperty(PropertyName.MovementMultiplier, Variant.From(in MovementMultiplier));
		info.AddProperty(PropertyName.Bounce, Variant.From(in Bounce));
		info.AddProperty(PropertyName.Damage, Variant.From(in Damage));
		info.AddProperty(PropertyName.DestructibleByPickaxe, Variant.From(in DestructibleByPickaxe));
		info.AddProperty(PropertyName.HitsNeededToBreak, Variant.From(in HitsNeededToBreak));
		info.AddProperty(PropertyName.DiggableRadiusMultiplier, Variant.From(in DiggableRadiusMultiplier));
		info.AddProperty(PropertyName.CanBeReplacedWithOtherMaterial, Variant.From(in CanBeReplacedWithOtherMaterial));
		info.AddProperty(PropertyName.HitClip, Variant.From(in HitClip));
		info.AddProperty(PropertyName.DebugColor, Variant.From(in DebugColor));
		info.AddProperty(PropertyName.FallDamage, Variant.From(in FallDamage));
		info.AddProperty(PropertyName.SpawnChunkOnBreaking, Variant.From(in SpawnChunkOnBreaking));
		info.AddProperty(PropertyName.SpawnChunkChance, Variant.From(in SpawnChunkChance));
		info.AddProperty(PropertyName.MaterialChunkScene, Variant.From(in MaterialChunkScene));
		info.AddProperty(PropertyName.ExtractorChunkScene, Variant.From(in ExtractorChunkScene));
		info.AddProperty(PropertyName.LandingSound, Variant.From(in LandingSound));
		info.AddProperty(PropertyName.PlayerGroundHitClip, Variant.From(in PlayerGroundHitClip));
		info.AddProperty(PropertyName.PlayerFootStepSoundClip, Variant.From(in PlayerFootStepSoundClip));
		info.AddProperty(PropertyName.FootStepDecalScene, Variant.From(in FootStepDecalScene));
		info.AddProperty(PropertyName.SlidingEffectScene, Variant.From(in SlidingEffectScene));
		info.AddProperty(PropertyName.ParticleColor, Variant.From(in ParticleColor));
		info.AddProperty(PropertyName.AlbedoTexture, Variant.From(in AlbedoTexture));
		info.AddProperty(PropertyName.AlbedoWallTexture, Variant.From(in AlbedoWallTexture));
		info.AddProperty(PropertyName.AlbedoColor, Variant.From(in AlbedoColor));
		info.AddProperty(PropertyName.AlbedoScale, Variant.From(in AlbedoScale));
		info.AddProperty(PropertyName.EmissionColor, Variant.From(in EmissionColor));
		info.AddProperty(PropertyName.EmissionTexture, Variant.From(in EmissionTexture));
		info.AddProperty(PropertyName.EmissionScale, Variant.From(in EmissionScale));
		info.AddProperty(PropertyName.NormalTexture, Variant.From(in NormalTexture));
		info.AddProperty(PropertyName.NormalDepth, Variant.From(in NormalDepth));
		info.AddProperty(PropertyName.NormalScale, Variant.From(in NormalScale));
		info.AddProperty(PropertyName.RoughnessTexture, Variant.From(in RoughnessTexture));
		info.AddProperty(PropertyName.RoughnessScale, Variant.From(in RoughnessScale));
		info.AddProperty(PropertyName.BacklightColor, Variant.From(in BacklightColor));
		info.AddProperty(PropertyName.NoiseScale, Variant.From(in NoiseScale));
		info.AddProperty(PropertyName.NoiseColor, Variant.From(in NoiseColor));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.MaterialId, out var value))
		{
			MaterialId = value.As<byte>();
		}
		if (info.TryGetProperty(PropertyName.Name, out var value2))
		{
			Name = value2.As<LocalizedString>();
		}
		if (info.TryGetProperty(PropertyName.Icon, out var value3))
		{
			Icon = value3.As<Texture2D>();
		}
		if (info.TryGetProperty(PropertyName.Friction, out var value4))
		{
			Friction = value4.As<float>();
		}
		if (info.TryGetProperty(PropertyName.MovementMultiplier, out var value5))
		{
			MovementMultiplier = value5.As<float>();
		}
		if (info.TryGetProperty(PropertyName.Bounce, out var value6))
		{
			Bounce = value6.As<float>();
		}
		if (info.TryGetProperty(PropertyName.Damage, out var value7))
		{
			Damage = value7.As<ushort>();
		}
		if (info.TryGetProperty(PropertyName.DestructibleByPickaxe, out var value8))
		{
			DestructibleByPickaxe = value8.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.HitsNeededToBreak, out var value9))
		{
			HitsNeededToBreak = value9.As<int>();
		}
		if (info.TryGetProperty(PropertyName.DiggableRadiusMultiplier, out var value10))
		{
			DiggableRadiusMultiplier = value10.As<float>();
		}
		if (info.TryGetProperty(PropertyName.CanBeReplacedWithOtherMaterial, out var value11))
		{
			CanBeReplacedWithOtherMaterial = value11.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.HitClip, out var value12))
		{
			HitClip = value12.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.DebugColor, out var value13))
		{
			DebugColor = value13.As<Color>();
		}
		if (info.TryGetProperty(PropertyName.FallDamage, out var value14))
		{
			FallDamage = value14.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.SpawnChunkOnBreaking, out var value15))
		{
			SpawnChunkOnBreaking = value15.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.SpawnChunkChance, out var value16))
		{
			SpawnChunkChance = value16.As<int>();
		}
		if (info.TryGetProperty(PropertyName.MaterialChunkScene, out var value17))
		{
			MaterialChunkScene = value17.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.ExtractorChunkScene, out var value18))
		{
			ExtractorChunkScene = value18.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.LandingSound, out var value19))
		{
			LandingSound = value19.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.PlayerGroundHitClip, out var value20))
		{
			PlayerGroundHitClip = value20.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.PlayerFootStepSoundClip, out var value21))
		{
			PlayerFootStepSoundClip = value21.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.FootStepDecalScene, out var value22))
		{
			FootStepDecalScene = value22.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.SlidingEffectScene, out var value23))
		{
			SlidingEffectScene = value23.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.ParticleColor, out var value24))
		{
			ParticleColor = value24.As<Color>();
		}
		if (info.TryGetProperty(PropertyName.AlbedoTexture, out var value25))
		{
			AlbedoTexture = value25.As<Texture2D>();
		}
		if (info.TryGetProperty(PropertyName.AlbedoWallTexture, out var value26))
		{
			AlbedoWallTexture = value26.As<Texture2D>();
		}
		if (info.TryGetProperty(PropertyName.AlbedoColor, out var value27))
		{
			AlbedoColor = value27.As<Color>();
		}
		if (info.TryGetProperty(PropertyName.AlbedoScale, out var value28))
		{
			AlbedoScale = value28.As<float>();
		}
		if (info.TryGetProperty(PropertyName.EmissionColor, out var value29))
		{
			EmissionColor = value29.As<Color>();
		}
		if (info.TryGetProperty(PropertyName.EmissionTexture, out var value30))
		{
			EmissionTexture = value30.As<Texture2D>();
		}
		if (info.TryGetProperty(PropertyName.EmissionScale, out var value31))
		{
			EmissionScale = value31.As<float>();
		}
		if (info.TryGetProperty(PropertyName.NormalTexture, out var value32))
		{
			NormalTexture = value32.As<Texture2D>();
		}
		if (info.TryGetProperty(PropertyName.NormalDepth, out var value33))
		{
			NormalDepth = value33.As<float>();
		}
		if (info.TryGetProperty(PropertyName.NormalScale, out var value34))
		{
			NormalScale = value34.As<float>();
		}
		if (info.TryGetProperty(PropertyName.RoughnessTexture, out var value35))
		{
			RoughnessTexture = value35.As<Texture2D>();
		}
		if (info.TryGetProperty(PropertyName.RoughnessScale, out var value36))
		{
			RoughnessScale = value36.As<float>();
		}
		if (info.TryGetProperty(PropertyName.BacklightColor, out var value37))
		{
			BacklightColor = value37.As<Color>();
		}
		if (info.TryGetProperty(PropertyName.NoiseScale, out var value38))
		{
			NoiseScale = value38.As<Vector4>();
		}
		if (info.TryGetProperty(PropertyName.NoiseColor, out var value39))
		{
			NoiseColor = value39.As<Color>();
		}
	}
}
