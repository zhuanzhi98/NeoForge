using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/PlayerCameraComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class PlayerCameraComponent : Node, IComponent
{
	public new class MethodName : Node.MethodName
	{
		public new static readonly StringName _EnterTree = "_EnterTree";

		public new static readonly StringName _Ready = "_Ready";

		public new static readonly StringName _ExitTree = "_ExitTree";

		public static readonly StringName OnSettingsChanged = "OnSettingsChanged";

		public static readonly StringName UpdateCameraFar = "UpdateCameraFar";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName DefaultFar = "DefaultFar";

		public static readonly StringName Camera = "Camera";

		public static readonly StringName HubCameraFar = "HubCameraFar";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public Camera3D Camera;

	[Export(PropertyHint.None, "")]
	public float HubCameraFar = 400f;

	private IEntity __internalEntity;

	public float DefaultFar { get; private set; }

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public override void _EnterTree()
	{
		base._EnterTree();
		OnSettingsChanged();
		SettingsManager.OnSettingsSaved = (Action)Delegate.Combine(SettingsManager.OnSettingsSaved, new Action(OnSettingsChanged));
	}

	public override void _Ready()
	{
		base._Ready();
		if (Camera.IsValid())
		{
			DefaultFar = Camera.Far;
		}
		UpdateCameraFar();
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		SettingsManager.OnSettingsSaved = (Action)Delegate.Remove(SettingsManager.OnSettingsSaved, new Action(OnSettingsChanged));
	}

	private void OnSettingsChanged()
	{
		if (Camera.IsValid())
		{
			Camera.Fov = SettingsManager.Current.General.CameraFov;
		}
	}

	public void UpdateCameraFar()
	{
		if (Camera.IsValid() && WorldEntity.Instance.IsValid())
		{
			Camera.Far = (WorldEntity.Instance.IsHub ? HubCameraFar : DefaultFar);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(5)
		{
			new MethodInfo(MethodName._EnterTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._ExitTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnSettingsChanged, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.UpdateCameraFar, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName._EnterTree && args.Count == 0)
		{
			_EnterTree();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._Ready && args.Count == 0)
		{
			_Ready();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._ExitTree && args.Count == 0)
		{
			_ExitTree();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnSettingsChanged && args.Count == 0)
		{
			OnSettingsChanged();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UpdateCameraFar && args.Count == 0)
		{
			UpdateCameraFar();
			ret = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName._EnterTree)
		{
			return true;
		}
		if (method == MethodName._Ready)
		{
			return true;
		}
		if (method == MethodName._ExitTree)
		{
			return true;
		}
		if (method == MethodName.OnSettingsChanged)
		{
			return true;
		}
		if (method == MethodName.UpdateCameraFar)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.DefaultFar)
		{
			DefaultFar = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.Camera)
		{
			Camera = VariantUtils.ConvertTo<Camera3D>(in value);
			return true;
		}
		if (name == PropertyName.HubCameraFar)
		{
			HubCameraFar = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.DefaultFar)
		{
			value = VariantUtils.CreateFrom<float>(DefaultFar);
			return true;
		}
		if (name == PropertyName.Camera)
		{
			value = VariantUtils.CreateFrom(in Camera);
			return true;
		}
		if (name == PropertyName.HubCameraFar)
		{
			value = VariantUtils.CreateFrom(in HubCameraFar);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.Camera, PropertyHint.NodeType, "Camera3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.HubCameraFar, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.DefaultFar, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.DefaultFar, Variant.From<float>(DefaultFar));
		info.AddProperty(PropertyName.Camera, Variant.From(in Camera));
		info.AddProperty(PropertyName.HubCameraFar, Variant.From(in HubCameraFar));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.DefaultFar, out var value))
		{
			DefaultFar = value.As<float>();
		}
		if (info.TryGetProperty(PropertyName.Camera, out var value2))
		{
			Camera = value2.As<Camera3D>();
		}
		if (info.TryGetProperty(PropertyName.HubCameraFar, out var value3))
		{
			HubCameraFar = value3.As<float>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.PlayerCameraComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}
}
