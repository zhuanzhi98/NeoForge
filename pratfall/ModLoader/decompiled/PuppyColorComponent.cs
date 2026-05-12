using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/PuppyColorComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class PuppyColorComponent : Node3D, IComponent, ILifecycleHandler
{
	public new class MethodName : Node3D.MethodName
	{
		public static readonly StringName SetupColorsIfNeeded = "SetupColorsIfNeeded";

		public new static readonly StringName _Ready = "_Ready";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node3D.PropertyName
	{
		public static readonly StringName MeshInstance = "MeshInstance";

		public static readonly StringName GradientTexture1D = "GradientTexture1D";
	}

	public new class SignalName : Node3D.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public MeshInstance3D MeshInstance;

	[Export(PropertyHint.None, "")]
	public GradientTexture1D GradientTexture1D;

	private static StandardMaterial3D[] _randomMaterials;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	private void SetupColorsIfNeeded()
	{
		if (_randomMaterials == null)
		{
			_randomMaterials = (_randomMaterials = new StandardMaterial3D[10]);
			for (int i = 0; i < _randomMaterials.Length; i++)
			{
				StandardMaterial3D standardMaterial3D = (StandardMaterial3D)MeshInstance.GetSurfaceOverrideMaterial(0).Duplicate();
				standardMaterial3D.AlbedoColor = GradientTexture1D.Gradient.Sample((float)i / (float)_randomMaterials.Length);
				_randomMaterials[i] = standardMaterial3D;
			}
		}
	}

	public override void _Ready()
	{
		base._Ready();
		SetupColorsIfNeeded();
		MeshInstance.SetSurfaceOverrideMaterial(0, _randomMaterials[GD.Randi() % _randomMaterials.Length]);
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(3)
		{
			new MethodInfo(MethodName.SetupColorsIfNeeded, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Ready, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Notification, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "what", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.SetupColorsIfNeeded && args.Count == 0)
		{
			SetupColorsIfNeeded();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._Ready && args.Count == 0)
		{
			_Ready();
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
		if (method == MethodName.SetupColorsIfNeeded)
		{
			return true;
		}
		if (method == MethodName._Ready)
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
		if (name == PropertyName.MeshInstance)
		{
			MeshInstance = VariantUtils.ConvertTo<MeshInstance3D>(in value);
			return true;
		}
		if (name == PropertyName.GradientTexture1D)
		{
			GradientTexture1D = VariantUtils.ConvertTo<GradientTexture1D>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.MeshInstance)
		{
			value = VariantUtils.CreateFrom(in MeshInstance);
			return true;
		}
		if (name == PropertyName.GradientTexture1D)
		{
			value = VariantUtils.CreateFrom(in GradientTexture1D);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.MeshInstance, PropertyHint.NodeType, "MeshInstance3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.GradientTexture1D, PropertyHint.ResourceType, "GradientTexture1D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.MeshInstance, Variant.From(in MeshInstance));
		info.AddProperty(PropertyName.GradientTexture1D, Variant.From(in GradientTexture1D));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.MeshInstance, out var value))
		{
			MeshInstance = value.As<MeshInstance3D>();
		}
		if (info.TryGetProperty(PropertyName.GradientTexture1D, out var value2))
		{
			GradientTexture1D = value2.As<GradientTexture1D>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.PuppyColorComponent;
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
