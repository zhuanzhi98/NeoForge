using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/cosmetics/PlayerCosmeticsComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class PlayerCosmeticsComponent : Node3D, IComponent, ILifecycleHandler
{
	public new class MethodName : Node3D.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName SetOutlineEnabled = "SetOutlineEnabled";

		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName CheckCosmeticsForUnlocked = "CheckCosmeticsForUnlocked";

		public static readonly StringName GetDefaultCosmeticConfig = "GetDefaultCosmeticConfig";

		public static readonly StringName UpdateOtherClientsWithOwnSavegame = "UpdateOtherClientsWithOwnSavegame";

		public static readonly StringName ApplyLocalColorsToNetwork = "ApplyLocalColorsToNetwork";

		public static readonly StringName SetupMeshMaterials = "SetupMeshMaterials";

		public static readonly StringName SetupDefaultMeshes = "SetupDefaultMeshes";

		public static readonly StringName SetHat = "SetHat";

		public static readonly StringName ApplyCosmeticConfig = "ApplyCosmeticConfig";

		public static readonly StringName UpdateColors = "UpdateColors";

		public static readonly StringName ApplyColorToMeshes = "ApplyColorToMeshes";

		public static readonly StringName ApplyColorToMeshesEmission = "ApplyColorToMeshesEmission";

		public static readonly StringName ClearSaveGameOfEquippedCosmeticType = "ClearSaveGameOfEquippedCosmeticType";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node3D.PropertyName
	{
		public static readonly StringName HatSlot = "HatSlot";

		public static readonly StringName MeshSlotEars = "MeshSlotEars";

		public static readonly StringName MeshSlotEyebrows = "MeshSlotEyebrows";

		public static readonly StringName MeshSlotEyes = "MeshSlotEyes";

		public static readonly StringName MeshSlotEyelids = "MeshSlotEyelids";

		public static readonly StringName MeshSlotTeeth = "MeshSlotTeeth";

		public static readonly StringName MeshSlotNose = "MeshSlotNose";

		public static readonly StringName MeshSlotShirt = "MeshSlotShirt";

		public static readonly StringName MeshesToInstantiate = "MeshesToInstantiate";

		public static readonly StringName SkinColoredMeshes = "SkinColoredMeshes";

		public static readonly StringName SkinColoredMeshesEmission = "SkinColoredMeshesEmission";

		public static readonly StringName SkinColoredParticles = "SkinColoredParticles";

		public static readonly StringName NoseColoredMeshes = "NoseColoredMeshes";

		public static readonly StringName SiluetteMaterial = "SiluetteMaterial";

		public static readonly StringName SiluetteOutlineMaterial = "SiluetteOutlineMaterial";

		public static readonly StringName _hatInstance = "_hatInstance";
	}

	public new class SignalName : Node3D.SignalName
	{
	}

	public static Action OnPlayerCosmeticsRegistered;

	[Export(PropertyHint.None, "")]
	public Node3D HatSlot;

	[Export(PropertyHint.None, "")]
	public MeshInstance3D MeshSlotEars;

	[Export(PropertyHint.None, "")]
	public MeshInstance3D MeshSlotEyebrows;

	[Export(PropertyHint.None, "")]
	public MeshInstance3D MeshSlotEyes;

	[Export(PropertyHint.None, "")]
	public MeshInstance3D MeshSlotEyelids;

	[Export(PropertyHint.None, "")]
	public MeshInstance3D MeshSlotTeeth;

	[Export(PropertyHint.None, "")]
	public MeshInstance3D MeshSlotNose;

	[Export(PropertyHint.None, "")]
	public MeshInstance3D MeshSlotShirt;

	[Export(PropertyHint.None, "")]
	public MeshInstance3D[] MeshesToInstantiate;

	[Export(PropertyHint.None, "")]
	public MeshInstance3D[] SkinColoredMeshes;

	[Export(PropertyHint.None, "")]
	public MeshInstance3D[] SkinColoredMeshesEmission;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D SkinColoredParticles;

	[Export(PropertyHint.None, "")]
	public MeshInstance3D[] NoseColoredMeshes;

	[Export(PropertyHint.None, "")]
	public Material SiluetteMaterial;

	[Export(PropertyHint.None, "")]
	public Material SiluetteOutlineMaterial;

	private static readonly StringName TexPictureName = new StringName("tex_picture");

	private static readonly StringName TexAlbedoName = new StringName("tex_albedo");

	private static readonly StringName TexMaskName = new StringName("tex_mask");

	private Dictionary<CosmeticSlotType, MeshInstance3D> _meshInstances = new Dictionary<CosmeticSlotType, MeshInstance3D>();

	private Dictionary<CosmeticSlotType, Mesh> _defaultMeshInstances = new Dictionary<CosmeticSlotType, Mesh>();

	private Dictionary<CosmeticSlotType, Material> _defaultMaterials = new Dictionary<CosmeticSlotType, Material>();

	private NetworkVarByte _noseColor = new NetworkVarByte(0);

	private NetworkVarByte _shirtColor = new NetworkVarByte(0);

	private Node3D _hatInstance;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_noseColor);
		Entity.NetworkComponent.RegisterVar(_shirtColor);
		_noseColor.OnValueChanged += delegate
		{
			UpdateColors();
		};
		_shirtColor.OnValueChanged += delegate
		{
			UpdateColors();
		};
	}

	public void SetOutlineEnabled(bool enabled)
	{
		MeshInstance3D[] meshesToInstantiate = MeshesToInstantiate;
		for (int i = 0; i < meshesToInstantiate.Length; i++)
		{
			if (meshesToInstantiate[i].MaterialOverlay is StandardMaterial3D standardMaterial3D)
			{
				Material material = standardMaterial3D.NextPass as StandardMaterial3D;
				if (enabled)
				{
					material.NextPass = SiluetteOutlineMaterial;
				}
				else
				{
					material.NextPass = null;
				}
			}
		}
	}

	public void OnStart()
	{
		_meshInstances.Add(CosmeticSlotType.Shirt, MeshSlotShirt);
		_meshInstances.Add(CosmeticSlotType.Ears, MeshSlotEars);
		_meshInstances.Add(CosmeticSlotType.Eyes, MeshSlotEyes);
		_meshInstances.Add(CosmeticSlotType.Eyebrows, MeshSlotEyebrows);
		_meshInstances.Add(CosmeticSlotType.Eyelids, MeshSlotEyelids);
		_meshInstances.Add(CosmeticSlotType.Teeth, MeshSlotTeeth);
		_meshInstances.Add(CosmeticSlotType.Nose, MeshSlotNose);
		SetupMeshMaterials(MeshesToInstantiate);
		SetupDefaultMeshes();
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
		OnPlayerCosmeticsRegistered?.Invoke();
		if (Entity.NetworkComponent.HasAuthority())
		{
			CheckCosmeticsForUnlocked();
			foreach (string equippedCosmeticConfig in SavegameManager.CurrentSavegame.EquippedCosmeticConfigs)
			{
				ApplyCosmeticConfig(PersistentIds.GetPersistentId<CosmeticConfig>(equippedCosmeticConfig));
			}
			WaitJob.Create(delegate
			{
				UpdateOtherClientsWithOwnSavegame();
			}, 1.0);
			OnPlayerCosmeticsRegistered = (Action)Delegate.Combine(OnPlayerCosmeticsRegistered, new Action(UpdateOtherClientsWithOwnSavegame));
		}
		ApplyLocalColorsToNetwork();
		UpdateColors();
	}

	public void OnDestroy()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
		OnPlayerCosmeticsRegistered = (Action)Delegate.Remove(OnPlayerCosmeticsRegistered, new Action(UpdateOtherClientsWithOwnSavegame));
	}

	public void CheckCosmeticsForUnlocked(CosmeticSlotType exceptType = CosmeticSlotType.None)
	{
		foreach (string item in new List<string>(SavegameManager.CurrentSavegame.EquippedCosmeticConfigs))
		{
			CosmeticConfig persistentId = PersistentIds.GetPersistentId<CosmeticConfig>(item);
			if (persistentId.IsValid() && !persistentId.IsLocallyUnlocked() && (exceptType == CosmeticSlotType.None || persistentId.SlotType != exceptType))
			{
				ClearSaveGameOfEquippedCosmeticType(persistentId.SlotType);
				CosmeticConfig defaultCosmeticConfig = GetDefaultCosmeticConfig(persistentId.SlotType);
				if (defaultCosmeticConfig != null)
				{
					ApplyCosmeticConfig(defaultCosmeticConfig);
				}
			}
		}
	}

	private CosmeticConfig GetDefaultCosmeticConfig(CosmeticSlotType slotType)
	{
		IPersistentId[] allPersistendIds = PersistentIds.GetAllPersistendIds();
		for (int i = 0; i < allPersistendIds.Length; i++)
		{
			if (allPersistendIds[i] is CosmeticConfig { IsDefault: not false } cosmeticConfig && cosmeticConfig.SlotType == slotType)
			{
				return cosmeticConfig;
			}
		}
		return null;
	}

	private void UpdateOtherClientsWithOwnSavegame()
	{
		if (!Entity.NetworkComponent.HasAuthority())
		{
			return;
		}
		foreach (string equippedCosmeticConfig in SavegameManager.CurrentSavegame.EquippedCosmeticConfigs)
		{
			Entity.NetworkComponent.SendEvent(122, new NetworkEvent<string>(equippedCosmeticConfig), NetworkMessageSendOption.Reliable, "Constants.EventIdEquipCosmetic");
		}
	}

	public void ApplyLocalColorsToNetwork()
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			_noseColor.Value = (byte)SavegameManager.CurrentSavegame.NoseColorIndex;
			_shirtColor.Value = (byte)SavegameManager.CurrentSavegame.ShirtColorIndex;
		}
	}

	private void SetupMeshMaterials(MeshInstance3D[] meshes)
	{
		foreach (MeshInstance3D meshInstance3D in meshes)
		{
			if (meshInstance3D.IsValid())
			{
				Material activeMaterial = meshInstance3D.GetActiveMaterial(0);
				meshInstance3D.SetSurfaceOverrideMaterial(0, (StandardMaterial3D)activeMaterial.Duplicate());
				if (meshInstance3D.MaterialOverlay is StandardMaterial3D standardMaterial3D)
				{
					meshInstance3D.MaterialOverlay = (StandardMaterial3D)standardMaterial3D.Duplicate();
					meshInstance3D.MaterialOverlay.NextPass = (StandardMaterial3D)standardMaterial3D.NextPass.Duplicate();
				}
			}
		}
	}

	private void SetupDefaultMeshes()
	{
		IPersistentId[] allPersistendIds = PersistentIds.GetAllPersistendIds();
		for (int i = 0; i < allPersistendIds.Length; i++)
		{
			if (allPersistendIds[i] is CosmeticConfig { IsDefault: not false, HasMesh: not false } cosmeticConfig)
			{
				if (_meshInstances.TryGetValue(cosmeticConfig.SlotType, out var value))
				{
					_defaultMeshInstances.Add(cosmeticConfig.SlotType, value.Mesh);
					_defaultMaterials.Add(cosmeticConfig.SlotType, (Material)value.GetActiveMaterial(0).Duplicate());
				}
				if (cosmeticConfig.SlotType == CosmeticSlotType.Hat)
				{
					SetHat(cosmeticConfig);
				}
			}
		}
		Material activeMaterial = MeshSlotShirt.GetActiveMaterial(0);
		MeshSlotShirt.SetSurfaceOverrideMaterial(0, (ShaderMaterial)activeMaterial.Duplicate());
		SkinColoredParticles.DrawPass1 = (Mesh)SkinColoredParticles.DrawPass1.Duplicate();
		SkinColoredParticles.DrawPass1.SurfaceSetMaterial(0, (StandardMaterial3D)SkinColoredParticles.DrawPass1.SurfaceGetMaterial(0).Duplicate());
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 122)
		{
			ApplyCosmeticConfig(PersistentIds.GetPersistentId<CosmeticConfig>(eventData.GetEvent<NetworkEvent<string>>().Value));
		}
	}

	private void SetHat(CosmeticConfig config)
	{
		if (_hatInstance.IsValid())
		{
			_hatInstance.QueueFree();
		}
		if (config.MeshScene.IsValid())
		{
			_hatInstance = (Node3D)config.MeshScene.Instantiate(PackedScene.GenEditState.Disabled);
			HatSlot.AddChild(_hatInstance, forceReadableName: false, InternalMode.Disabled);
			Helper.IterateChildrenRecursively(_hatInstance, (Node n) => true, delegate(MeshInstance3D node)
			{
				node.MaterialOverlay = SiluetteMaterial;
			});
		}
		GetEntity<Player>().UpdateHatVisibility();
	}

	public void ApplyCosmeticConfig(CosmeticConfig config)
	{
		if (!config.IsValid())
		{
			return;
		}
		if (Entity.NetworkComponent.HasAuthority())
		{
			Entity.NetworkComponent.SendEvent(122, new NetworkEvent<string>(config.PersistentId), NetworkMessageSendOption.Reliable, "Constants.EventIdEquipCosmetic");
			if (!SavegameManager.CurrentSavegame.EquippedCosmeticConfigs.Contains(config.PersistentId))
			{
				ClearSaveGameOfEquippedCosmeticType(config.SlotType);
				SavegameManager.CurrentSavegame.EquippedCosmeticConfigs.Add(config.PersistentId);
				SavegameManager.Save();
			}
		}
		if (config.SlotType == CosmeticSlotType.Hat)
		{
			SetHat(config);
			return;
		}
		_meshInstances.TryGetValue(config.SlotType, out var mesh);
		if (mesh.IsValid())
		{
			if (config.HasMesh)
			{
				if (config.MeshScene.IsValid())
				{
					MeshInstance3D childOfTypeRecursive = Helper.GetChildOfTypeRecursive<MeshInstance3D>(config.MeshScene.Instantiate(PackedScene.GenEditState.Disabled));
					mesh.Mesh = childOfTypeRecursive.Mesh;
					Material activeMaterial = childOfTypeRecursive.GetActiveMaterial(0);
					mesh.SetSurfaceOverrideMaterial(0, (StandardMaterial3D)activeMaterial.Duplicate());
				}
				else if (config.IsDefault)
				{
					mesh.Mesh = _defaultMeshInstances[config.SlotType];
					mesh.SetSurfaceOverrideMaterial(0, _defaultMaterials[config.SlotType]);
				}
				else
				{
					mesh.Mesh = null;
				}
			}
			if (config.SlotType == CosmeticSlotType.Shirt)
			{
				Material activeMaterial2 = mesh.GetActiveMaterial(0);
				ShaderMaterial shaderMaterial = activeMaterial2 as ShaderMaterial;
				if (shaderMaterial != null)
				{
					config.GetTextures(Entity, delegate(Texture2D texture, Texture2D mask)
					{
						shaderMaterial.SetShaderParameter(TexPictureName, texture);
						shaderMaterial.SetShaderParameter(TexMaskName, mask);
					});
				}
			}
			else
			{
				config.GetTextures(Entity, delegate(Texture2D texture, Texture2D _)
				{
					if (texture.IsValid())
					{
						if (mesh.GetActiveMaterial(0) is StandardMaterial3D standardMaterial3D)
						{
							standardMaterial3D.AlbedoTexture = texture;
						}
						else if (mesh.GetActiveMaterial(0) is ShaderMaterial shaderMaterial2)
						{
							shaderMaterial2.SetShaderParameter(TexAlbedoName, texture);
						}
					}
				});
			}
		}
		UpdateColors();
	}

	public void UpdateColors()
	{
		Color color = GetEntity<Player>().GetColor();
		Color color2 = GameController.Instance.NoseColorsConfig.GetColor(_noseColor.Value);
		Color color3 = GameController.Instance.ShirtColorsConfig.GetColor(_shirtColor.Value);
		ApplyColorToMeshes(color, SkinColoredMeshes);
		ApplyColorToMeshes(color2, NoseColoredMeshes);
		ApplyColorToMeshesEmission(color, SkinColoredMeshesEmission);
		if (SkinColoredParticles.IsValid())
		{
			StandardMaterial3D standardMaterial3D = (StandardMaterial3D)SkinColoredParticles.DrawPass1.SurfaceGetMaterial(0);
			if (standardMaterial3D != null)
			{
				standardMaterial3D.AlbedoColor = color;
			}
		}
		if (MeshSlotShirt.GetActiveMaterial(0) is ShaderMaterial shaderMaterial)
		{
			shaderMaterial.SetShaderParameter(Constants.ColorKey, color3);
		}
	}

	private void ApplyColorToMeshes(Color color, MeshInstance3D[] meshes)
	{
		foreach (MeshInstance3D meshInstance3D in meshes)
		{
			if (meshInstance3D.IsValid() && meshInstance3D.GetActiveMaterial(0) is StandardMaterial3D standardMaterial3D)
			{
				standardMaterial3D.AlbedoColor = color;
			}
		}
	}

	private void ApplyColorToMeshesEmission(Color color, MeshInstance3D[] meshes)
	{
		foreach (MeshInstance3D meshInstance3D in meshes)
		{
			if (meshInstance3D.IsValid() && meshInstance3D.GetActiveMaterial(0) is StandardMaterial3D standardMaterial3D)
			{
				standardMaterial3D.EmissionEnabled = true;
				standardMaterial3D.Emission = color;
			}
		}
	}

	private void ClearSaveGameOfEquippedCosmeticType(CosmeticSlotType slotType)
	{
		for (int i = 0; i < SavegameManager.CurrentSavegame.EquippedCosmeticConfigs.Count; i++)
		{
			CosmeticConfig persistentId = PersistentIds.GetPersistentId<CosmeticConfig>(SavegameManager.CurrentSavegame.EquippedCosmeticConfigs[i]);
			if (persistentId != null && persistentId.SlotType == slotType)
			{
				SavegameManager.CurrentSavegame.EquippedCosmeticConfigs.RemoveAt(i--);
			}
		}
		SavegameManager.Save();
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(17)
		{
			new MethodInfo(MethodName.OnReady, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SetOutlineEnabled, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "enabled", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.CheckCosmeticsForUnlocked, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "exceptType", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.GetDefaultCosmeticConfig, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "slotType", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.UpdateOtherClientsWithOwnSavegame, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ApplyLocalColorsToNetwork, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SetupMeshMaterials, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Array, "meshes", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SetupDefaultMeshes, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SetHat, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "config", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false)
			}, null),
			new MethodInfo(MethodName.ApplyCosmeticConfig, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "config", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false)
			}, null),
			new MethodInfo(MethodName.UpdateColors, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ApplyColorToMeshes, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Color, "color", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Array, "meshes", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.ApplyColorToMeshesEmission, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Color, "color", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Array, "meshes", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.ClearSaveGameOfEquippedCosmeticType, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "slotType", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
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
		if (method == MethodName.SetOutlineEnabled && args.Count == 1)
		{
			SetOutlineEnabled(VariantUtils.ConvertTo<bool>(in args[0]));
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
		if (method == MethodName.CheckCosmeticsForUnlocked && args.Count == 1)
		{
			CheckCosmeticsForUnlocked(VariantUtils.ConvertTo<CosmeticSlotType>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GetDefaultCosmeticConfig && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<CosmeticConfig>(GetDefaultCosmeticConfig(VariantUtils.ConvertTo<CosmeticSlotType>(in args[0])));
			return true;
		}
		if (method == MethodName.UpdateOtherClientsWithOwnSavegame && args.Count == 0)
		{
			UpdateOtherClientsWithOwnSavegame();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ApplyLocalColorsToNetwork && args.Count == 0)
		{
			ApplyLocalColorsToNetwork();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetupMeshMaterials && args.Count == 1)
		{
			SetupMeshMaterials(VariantUtils.ConvertToSystemArrayOfGodotObject<MeshInstance3D>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetupDefaultMeshes && args.Count == 0)
		{
			SetupDefaultMeshes();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetHat && args.Count == 1)
		{
			SetHat(VariantUtils.ConvertTo<CosmeticConfig>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ApplyCosmeticConfig && args.Count == 1)
		{
			ApplyCosmeticConfig(VariantUtils.ConvertTo<CosmeticConfig>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UpdateColors && args.Count == 0)
		{
			UpdateColors();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ApplyColorToMeshes && args.Count == 2)
		{
			ApplyColorToMeshes(VariantUtils.ConvertTo<Color>(in args[0]), VariantUtils.ConvertToSystemArrayOfGodotObject<MeshInstance3D>(in args[1]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ApplyColorToMeshesEmission && args.Count == 2)
		{
			ApplyColorToMeshesEmission(VariantUtils.ConvertTo<Color>(in args[0]), VariantUtils.ConvertToSystemArrayOfGodotObject<MeshInstance3D>(in args[1]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ClearSaveGameOfEquippedCosmeticType && args.Count == 1)
		{
			ClearSaveGameOfEquippedCosmeticType(VariantUtils.ConvertTo<CosmeticSlotType>(in args[0]));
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
		if (method == MethodName.SetOutlineEnabled)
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
		if (method == MethodName.CheckCosmeticsForUnlocked)
		{
			return true;
		}
		if (method == MethodName.GetDefaultCosmeticConfig)
		{
			return true;
		}
		if (method == MethodName.UpdateOtherClientsWithOwnSavegame)
		{
			return true;
		}
		if (method == MethodName.ApplyLocalColorsToNetwork)
		{
			return true;
		}
		if (method == MethodName.SetupMeshMaterials)
		{
			return true;
		}
		if (method == MethodName.SetupDefaultMeshes)
		{
			return true;
		}
		if (method == MethodName.SetHat)
		{
			return true;
		}
		if (method == MethodName.ApplyCosmeticConfig)
		{
			return true;
		}
		if (method == MethodName.UpdateColors)
		{
			return true;
		}
		if (method == MethodName.ApplyColorToMeshes)
		{
			return true;
		}
		if (method == MethodName.ApplyColorToMeshesEmission)
		{
			return true;
		}
		if (method == MethodName.ClearSaveGameOfEquippedCosmeticType)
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
		if (name == PropertyName.HatSlot)
		{
			HatSlot = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.MeshSlotEars)
		{
			MeshSlotEars = VariantUtils.ConvertTo<MeshInstance3D>(in value);
			return true;
		}
		if (name == PropertyName.MeshSlotEyebrows)
		{
			MeshSlotEyebrows = VariantUtils.ConvertTo<MeshInstance3D>(in value);
			return true;
		}
		if (name == PropertyName.MeshSlotEyes)
		{
			MeshSlotEyes = VariantUtils.ConvertTo<MeshInstance3D>(in value);
			return true;
		}
		if (name == PropertyName.MeshSlotEyelids)
		{
			MeshSlotEyelids = VariantUtils.ConvertTo<MeshInstance3D>(in value);
			return true;
		}
		if (name == PropertyName.MeshSlotTeeth)
		{
			MeshSlotTeeth = VariantUtils.ConvertTo<MeshInstance3D>(in value);
			return true;
		}
		if (name == PropertyName.MeshSlotNose)
		{
			MeshSlotNose = VariantUtils.ConvertTo<MeshInstance3D>(in value);
			return true;
		}
		if (name == PropertyName.MeshSlotShirt)
		{
			MeshSlotShirt = VariantUtils.ConvertTo<MeshInstance3D>(in value);
			return true;
		}
		if (name == PropertyName.MeshesToInstantiate)
		{
			MeshesToInstantiate = VariantUtils.ConvertToSystemArrayOfGodotObject<MeshInstance3D>(in value);
			return true;
		}
		if (name == PropertyName.SkinColoredMeshes)
		{
			SkinColoredMeshes = VariantUtils.ConvertToSystemArrayOfGodotObject<MeshInstance3D>(in value);
			return true;
		}
		if (name == PropertyName.SkinColoredMeshesEmission)
		{
			SkinColoredMeshesEmission = VariantUtils.ConvertToSystemArrayOfGodotObject<MeshInstance3D>(in value);
			return true;
		}
		if (name == PropertyName.SkinColoredParticles)
		{
			SkinColoredParticles = VariantUtils.ConvertTo<GpuParticles3D>(in value);
			return true;
		}
		if (name == PropertyName.NoseColoredMeshes)
		{
			NoseColoredMeshes = VariantUtils.ConvertToSystemArrayOfGodotObject<MeshInstance3D>(in value);
			return true;
		}
		if (name == PropertyName.SiluetteMaterial)
		{
			SiluetteMaterial = VariantUtils.ConvertTo<Material>(in value);
			return true;
		}
		if (name == PropertyName.SiluetteOutlineMaterial)
		{
			SiluetteOutlineMaterial = VariantUtils.ConvertTo<Material>(in value);
			return true;
		}
		if (name == PropertyName._hatInstance)
		{
			_hatInstance = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.HatSlot)
		{
			value = VariantUtils.CreateFrom(in HatSlot);
			return true;
		}
		if (name == PropertyName.MeshSlotEars)
		{
			value = VariantUtils.CreateFrom(in MeshSlotEars);
			return true;
		}
		if (name == PropertyName.MeshSlotEyebrows)
		{
			value = VariantUtils.CreateFrom(in MeshSlotEyebrows);
			return true;
		}
		if (name == PropertyName.MeshSlotEyes)
		{
			value = VariantUtils.CreateFrom(in MeshSlotEyes);
			return true;
		}
		if (name == PropertyName.MeshSlotEyelids)
		{
			value = VariantUtils.CreateFrom(in MeshSlotEyelids);
			return true;
		}
		if (name == PropertyName.MeshSlotTeeth)
		{
			value = VariantUtils.CreateFrom(in MeshSlotTeeth);
			return true;
		}
		if (name == PropertyName.MeshSlotNose)
		{
			value = VariantUtils.CreateFrom(in MeshSlotNose);
			return true;
		}
		if (name == PropertyName.MeshSlotShirt)
		{
			value = VariantUtils.CreateFrom(in MeshSlotShirt);
			return true;
		}
		if (name == PropertyName.MeshesToInstantiate)
		{
			GodotObject[] meshesToInstantiate = MeshesToInstantiate;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(meshesToInstantiate);
			return true;
		}
		if (name == PropertyName.SkinColoredMeshes)
		{
			GodotObject[] meshesToInstantiate = SkinColoredMeshes;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(meshesToInstantiate);
			return true;
		}
		if (name == PropertyName.SkinColoredMeshesEmission)
		{
			GodotObject[] meshesToInstantiate = SkinColoredMeshesEmission;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(meshesToInstantiate);
			return true;
		}
		if (name == PropertyName.SkinColoredParticles)
		{
			value = VariantUtils.CreateFrom(in SkinColoredParticles);
			return true;
		}
		if (name == PropertyName.NoseColoredMeshes)
		{
			GodotObject[] meshesToInstantiate = NoseColoredMeshes;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(meshesToInstantiate);
			return true;
		}
		if (name == PropertyName.SiluetteMaterial)
		{
			value = VariantUtils.CreateFrom(in SiluetteMaterial);
			return true;
		}
		if (name == PropertyName.SiluetteOutlineMaterial)
		{
			value = VariantUtils.CreateFrom(in SiluetteOutlineMaterial);
			return true;
		}
		if (name == PropertyName._hatInstance)
		{
			value = VariantUtils.CreateFrom(in _hatInstance);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.HatSlot, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.MeshSlotEars, PropertyHint.NodeType, "MeshInstance3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.MeshSlotEyebrows, PropertyHint.NodeType, "MeshInstance3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.MeshSlotEyes, PropertyHint.NodeType, "MeshInstance3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.MeshSlotEyelids, PropertyHint.NodeType, "MeshInstance3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.MeshSlotTeeth, PropertyHint.NodeType, "MeshInstance3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.MeshSlotNose, PropertyHint.NodeType, "MeshInstance3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.MeshSlotShirt, PropertyHint.NodeType, "MeshInstance3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Array, PropertyName.MeshesToInstantiate, PropertyHint.TypeString, "24/34:MeshInstance3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Array, PropertyName.SkinColoredMeshes, PropertyHint.TypeString, "24/34:MeshInstance3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Array, PropertyName.SkinColoredMeshesEmission, PropertyHint.TypeString, "24/34:MeshInstance3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.SkinColoredParticles, PropertyHint.NodeType, "GPUParticles3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Array, PropertyName.NoseColoredMeshes, PropertyHint.TypeString, "24/34:MeshInstance3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.SiluetteMaterial, PropertyHint.ResourceType, "Material", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.SiluetteOutlineMaterial, PropertyHint.ResourceType, "Material", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName._hatInstance, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.HatSlot, Variant.From(in HatSlot));
		info.AddProperty(PropertyName.MeshSlotEars, Variant.From(in MeshSlotEars));
		info.AddProperty(PropertyName.MeshSlotEyebrows, Variant.From(in MeshSlotEyebrows));
		info.AddProperty(PropertyName.MeshSlotEyes, Variant.From(in MeshSlotEyes));
		info.AddProperty(PropertyName.MeshSlotEyelids, Variant.From(in MeshSlotEyelids));
		info.AddProperty(PropertyName.MeshSlotTeeth, Variant.From(in MeshSlotTeeth));
		info.AddProperty(PropertyName.MeshSlotNose, Variant.From(in MeshSlotNose));
		info.AddProperty(PropertyName.MeshSlotShirt, Variant.From(in MeshSlotShirt));
		StringName meshesToInstantiate = PropertyName.MeshesToInstantiate;
		GodotObject[] meshesToInstantiate2 = MeshesToInstantiate;
		info.AddProperty(meshesToInstantiate, Variant.CreateFrom(meshesToInstantiate2));
		StringName skinColoredMeshes = PropertyName.SkinColoredMeshes;
		meshesToInstantiate2 = SkinColoredMeshes;
		info.AddProperty(skinColoredMeshes, Variant.CreateFrom(meshesToInstantiate2));
		StringName skinColoredMeshesEmission = PropertyName.SkinColoredMeshesEmission;
		meshesToInstantiate2 = SkinColoredMeshesEmission;
		info.AddProperty(skinColoredMeshesEmission, Variant.CreateFrom(meshesToInstantiate2));
		info.AddProperty(PropertyName.SkinColoredParticles, Variant.From(in SkinColoredParticles));
		StringName noseColoredMeshes = PropertyName.NoseColoredMeshes;
		meshesToInstantiate2 = NoseColoredMeshes;
		info.AddProperty(noseColoredMeshes, Variant.CreateFrom(meshesToInstantiate2));
		info.AddProperty(PropertyName.SiluetteMaterial, Variant.From(in SiluetteMaterial));
		info.AddProperty(PropertyName.SiluetteOutlineMaterial, Variant.From(in SiluetteOutlineMaterial));
		info.AddProperty(PropertyName._hatInstance, Variant.From(in _hatInstance));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.HatSlot, out var value))
		{
			HatSlot = value.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.MeshSlotEars, out var value2))
		{
			MeshSlotEars = value2.As<MeshInstance3D>();
		}
		if (info.TryGetProperty(PropertyName.MeshSlotEyebrows, out var value3))
		{
			MeshSlotEyebrows = value3.As<MeshInstance3D>();
		}
		if (info.TryGetProperty(PropertyName.MeshSlotEyes, out var value4))
		{
			MeshSlotEyes = value4.As<MeshInstance3D>();
		}
		if (info.TryGetProperty(PropertyName.MeshSlotEyelids, out var value5))
		{
			MeshSlotEyelids = value5.As<MeshInstance3D>();
		}
		if (info.TryGetProperty(PropertyName.MeshSlotTeeth, out var value6))
		{
			MeshSlotTeeth = value6.As<MeshInstance3D>();
		}
		if (info.TryGetProperty(PropertyName.MeshSlotNose, out var value7))
		{
			MeshSlotNose = value7.As<MeshInstance3D>();
		}
		if (info.TryGetProperty(PropertyName.MeshSlotShirt, out var value8))
		{
			MeshSlotShirt = value8.As<MeshInstance3D>();
		}
		if (info.TryGetProperty(PropertyName.MeshesToInstantiate, out var value9))
		{
			MeshesToInstantiate = value9.AsGodotObjectArray<MeshInstance3D>();
		}
		if (info.TryGetProperty(PropertyName.SkinColoredMeshes, out var value10))
		{
			SkinColoredMeshes = value10.AsGodotObjectArray<MeshInstance3D>();
		}
		if (info.TryGetProperty(PropertyName.SkinColoredMeshesEmission, out var value11))
		{
			SkinColoredMeshesEmission = value11.AsGodotObjectArray<MeshInstance3D>();
		}
		if (info.TryGetProperty(PropertyName.SkinColoredParticles, out var value12))
		{
			SkinColoredParticles = value12.As<GpuParticles3D>();
		}
		if (info.TryGetProperty(PropertyName.NoseColoredMeshes, out var value13))
		{
			NoseColoredMeshes = value13.AsGodotObjectArray<MeshInstance3D>();
		}
		if (info.TryGetProperty(PropertyName.SiluetteMaterial, out var value14))
		{
			SiluetteMaterial = value14.As<Material>();
		}
		if (info.TryGetProperty(PropertyName.SiluetteOutlineMaterial, out var value15))
		{
			SiluetteOutlineMaterial = value15.As<Material>();
		}
		if (info.TryGetProperty(PropertyName._hatInstance, out var value16))
		{
			_hatInstance = value16.As<Node3D>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.PlayerCosmeticsComponent;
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
