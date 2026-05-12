using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/BuriedMineComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class BuriedMineComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnDestroy = "OnDestroy";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName DetectionRadius = "DetectionRadius";

		public static readonly StringName _isRegisteredToVoxelChanged = "_isRegisteredToVoxelChanged";

		public static readonly StringName _currentDensity = "_currentDensity";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public int DetectionRadius = 3;

	private bool _isRegisteredToVoxelChanged;

	private float _currentDensity;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		Vector3I vector3I = GetEntity<Node3D>().GlobalPosition.RoundToVector3I();
		if (ProceduralCaveComponent.Instance.IsValid() && ProceduralCaveComponent.Instance.VoxelField != null)
		{
			_isRegisteredToVoxelChanged = true;
			ProceduralCaveComponent.Instance.VoxelField.AddVoxelChangedNotification(vector3I, DetectionRadius, OnVoxelChanged);
			_currentDensity = ProceduralCaveComponent.Instance.VoxelField.GetVoxelAtWorldPosition(vector3I).density;
		}
	}

	public void OnDestroy()
	{
		if (ProceduralCaveComponent.Instance.IsValid() && ProceduralCaveComponent.Instance.VoxelField != null && _isRegisteredToVoxelChanged)
		{
			_isRegisteredToVoxelChanged = false;
			ProceduralCaveComponent.Instance.VoxelField.RemoveVoxelChangedNotification(OnVoxelChanged);
		}
	}

	private void OnVoxelChanged(Vector3 pos, VoxelData value)
	{
		if (value.density > 0f && value.density > _currentDensity)
		{
			Entity.ExplosionComponent.StartDetonation();
		}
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
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Notification, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "what", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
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
		if (method == MethodName.OnStart)
		{
			return true;
		}
		if (method == MethodName.OnDestroy)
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
		if (name == PropertyName.DetectionRadius)
		{
			DetectionRadius = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName._isRegisteredToVoxelChanged)
		{
			_isRegisteredToVoxelChanged = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._currentDensity)
		{
			_currentDensity = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.DetectionRadius)
		{
			value = VariantUtils.CreateFrom(in DetectionRadius);
			return true;
		}
		if (name == PropertyName._isRegisteredToVoxelChanged)
		{
			value = VariantUtils.CreateFrom(in _isRegisteredToVoxelChanged);
			return true;
		}
		if (name == PropertyName._currentDensity)
		{
			value = VariantUtils.CreateFrom(in _currentDensity);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, PropertyName.DetectionRadius, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName._isRegisteredToVoxelChanged, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._currentDensity, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.DetectionRadius, Variant.From(in DetectionRadius));
		info.AddProperty(PropertyName._isRegisteredToVoxelChanged, Variant.From(in _isRegisteredToVoxelChanged));
		info.AddProperty(PropertyName._currentDensity, Variant.From(in _currentDensity));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.DetectionRadius, out var value))
		{
			DetectionRadius = value.As<int>();
		}
		if (info.TryGetProperty(PropertyName._isRegisteredToVoxelChanged, out var value2))
		{
			_isRegisteredToVoxelChanged = value2.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._currentDensity, out var value3))
		{
			_currentDensity = value3.As<float>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.BuriedMineComponent;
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
