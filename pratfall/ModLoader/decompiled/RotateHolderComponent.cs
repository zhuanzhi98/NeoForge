using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/interaction/RotateHolderComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class RotateHolderComponent : Node, IComponent
{
	public new class MethodName : Node.MethodName
	{
		public new static readonly StringName _Ready = "_Ready";

		public static readonly StringName OnRotateHolderNetwork = "OnRotateHolderNetwork";

		public static readonly StringName OnRotateHolder = "OnRotateHolder";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName Interactable = "Interactable";

		public static readonly StringName InteractableHolder = "InteractableHolder";

		public static readonly StringName Audio = "Audio";

		public static readonly StringName RotationAngle = "RotationAngle";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public InteractableComponent Interactable;

	[Export(PropertyHint.None, "")]
	public InteractableHolderComponent InteractableHolder;

	[Export(PropertyHint.None, "")]
	public AudioStreamPlayer3D Audio;

	[ExportGroup("Settings", "")]
	[Export(PropertyHint.None, "")]
	public float RotationAngle = 90f;

	private NetworkVarFloat _holderRotation;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public override void _Ready()
	{
		base._Ready();
		_holderRotation = new NetworkVarFloat(InteractableHolder.HoldTransform.Rotation.Y);
		Interactable.Entity.NetworkComponent.RegisterVar(_holderRotation);
		_holderRotation.OnValueChanged += OnRotateHolderNetwork;
		InteractableComponent interactable = Interactable;
		interactable.OnRotation = (Action<InteractionComponent, InteractableComponent>)Delegate.Combine(interactable.OnRotation, new Action<InteractionComponent, InteractableComponent>(OnRotateHolder));
	}

	private void OnRotateHolderNetwork(float newRotation)
	{
		InteractableHolder.HoldTransform.SetRotation(Vector3.Up * Mathf.DegToRad(newRotation));
		Audio.Play();
	}

	private void OnRotateHolder(InteractionComponent interactionComponent, InteractableComponent interactableComponent)
	{
		if (Interactable.Entity.NetworkComponent.HasAuthority())
		{
			_holderRotation.Value = (_holderRotation.Value - RotationAngle) % 360f;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(3)
		{
			new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnRotateHolderNetwork, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "newRotation", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.OnRotateHolder, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "interactionComponent", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false),
				new PropertyInfo(Variant.Type.Object, "interactableComponent", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName._Ready && args.Count == 0)
		{
			_Ready();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnRotateHolderNetwork && args.Count == 1)
		{
			OnRotateHolderNetwork(VariantUtils.ConvertTo<float>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnRotateHolder && args.Count == 2)
		{
			OnRotateHolder(VariantUtils.ConvertTo<InteractionComponent>(in args[0]), VariantUtils.ConvertTo<InteractableComponent>(in args[1]));
			ret = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName._Ready)
		{
			return true;
		}
		if (method == MethodName.OnRotateHolderNetwork)
		{
			return true;
		}
		if (method == MethodName.OnRotateHolder)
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
		if (name == PropertyName.InteractableHolder)
		{
			InteractableHolder = VariantUtils.ConvertTo<InteractableHolderComponent>(in value);
			return true;
		}
		if (name == PropertyName.Audio)
		{
			Audio = VariantUtils.ConvertTo<AudioStreamPlayer3D>(in value);
			return true;
		}
		if (name == PropertyName.RotationAngle)
		{
			RotationAngle = VariantUtils.ConvertTo<float>(in value);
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
		if (name == PropertyName.InteractableHolder)
		{
			value = VariantUtils.CreateFrom(in InteractableHolder);
			return true;
		}
		if (name == PropertyName.Audio)
		{
			value = VariantUtils.CreateFrom(in Audio);
			return true;
		}
		if (name == PropertyName.RotationAngle)
		{
			value = VariantUtils.CreateFrom(in RotationAngle);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Nil, "Mappings", PropertyHint.None, "", PropertyUsageFlags.Group, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Interactable, PropertyHint.NodeType, "InteractableComponent", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.InteractableHolder, PropertyHint.NodeType, "InteractableHolderComponent", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Audio, PropertyHint.NodeType, "AudioStreamPlayer3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Nil, "Settings", PropertyHint.None, "", PropertyUsageFlags.Group, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.RotationAngle, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Interactable, Variant.From(in Interactable));
		info.AddProperty(PropertyName.InteractableHolder, Variant.From(in InteractableHolder));
		info.AddProperty(PropertyName.Audio, Variant.From(in Audio));
		info.AddProperty(PropertyName.RotationAngle, Variant.From(in RotationAngle));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Interactable, out var value))
		{
			Interactable = value.As<InteractableComponent>();
		}
		if (info.TryGetProperty(PropertyName.InteractableHolder, out var value2))
		{
			InteractableHolder = value2.As<InteractableHolderComponent>();
		}
		if (info.TryGetProperty(PropertyName.Audio, out var value3))
		{
			Audio = value3.As<AudioStreamPlayer3D>();
		}
		if (info.TryGetProperty(PropertyName.RotationAngle, out var value4))
		{
			RotationAngle = value4.As<float>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.RotateHolderComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}
}
