using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/CameraShakeComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class CameraShakeComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName GetCurrentCameraPosition = "GetCurrentCameraPosition";

		public new static readonly StringName _Process = "_Process";

		public static readonly StringName GetCameraShakePosition = "GetCameraShakePosition";

		public static readonly StringName Shake = "Shake";

		public static readonly StringName StopShake = "StopShake";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName IsShaking = "IsShaking";

		public static readonly StringName ShakeIntensity = "ShakeIntensity";

		public static readonly StringName ShakeOriginPosition = "ShakeOriginPosition";

		public static readonly StringName CameraNode = "CameraNode";

		public static readonly StringName ShakeStrength = "ShakeStrength";

		public static readonly StringName ShakeIntensityDecayByDistance = "ShakeIntensityDecayByDistance";

		public static readonly StringName _shakeOriginPosition = "_shakeOriginPosition";

		public static readonly StringName _shakeIntensity = "_shakeIntensity";

		public static readonly StringName _cameraOriginalPosition = "_cameraOriginalPosition";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public Node3D CameraNode;

	[Export(PropertyHint.None, "")]
	public float ShakeStrength = 10f;

	[Export(PropertyHint.None, "")]
	public float ShakeIntensityDecayByDistance = 0.01f;

	private Vector3 _shakeOriginPosition = Vector3.Zero;

	private float _shakeIntensity;

	private Vector3 _cameraOriginalPosition;

	private IEntity __internalEntity;

	public bool IsShaking => _shakeIntensity > 0.01f;

	public float ShakeIntensity => _shakeIntensity;

	public Vector3 ShakeOriginPosition => _shakeOriginPosition;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		if (CameraNode.IsValid())
		{
			_cameraOriginalPosition = CameraNode.Position;
		}
	}

	public Vector3 GetCurrentCameraPosition()
	{
		if (Entity.PlayerSpectateOnDeathComponent.SpectatorCamera.IsValid())
		{
			return Entity.PlayerSpectateOnDeathComponent.SpectatorCamera.GlobalPosition;
		}
		return CameraNode.GlobalPosition;
	}

	public override void _Process(double delta)
	{
		if (CameraNode.IsValid())
		{
			if (_shakeIntensity > 0.01f)
			{
				CameraNode.Position = GetCameraShakePosition(_cameraOriginalPosition);
				return;
			}
			CameraNode.Position = _cameraOriginalPosition;
			_shakeIntensity = 0f;
		}
	}

	public Vector3 GetCameraShakePosition(Vector3 originalCamPos)
	{
		float num = CameraNode.GlobalPosition.DistanceTo(_shakeOriginPosition);
		float a = _shakeIntensity * ShakeStrength - num * ShakeIntensityDecayByDistance;
		a = Mathf.Max(a, 0f);
		a *= SettingsManager.Current.General.ScreenshakeIntensity;
		Vector3 vector = (_shakeOriginPosition - CameraNode.GlobalPosition).Normalized() * a * (float)GD.RandRange(-1.0, 1.0);
		return originalCamPos + vector;
	}

	public void Shake(Vector3 position, float intensity)
	{
		_shakeOriginPosition = position;
		_shakeIntensity = intensity;
	}

	public void StopShake()
	{
		_shakeIntensity = 0f;
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(7)
		{
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetCurrentCameraPosition, new PropertyInfo(Variant.Type.Vector3, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Process, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.GetCameraShakePosition, new PropertyInfo(Variant.Type.Vector3, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "originalCamPos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.Shake, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "position", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "intensity", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.StopShake, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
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
		if (method == MethodName.GetCurrentCameraPosition && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<Vector3>(GetCurrentCameraPosition());
			return true;
		}
		if (method == MethodName._Process && args.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GetCameraShakePosition && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<Vector3>(GetCameraShakePosition(VariantUtils.ConvertTo<Vector3>(in args[0])));
			return true;
		}
		if (method == MethodName.Shake && args.Count == 2)
		{
			Shake(VariantUtils.ConvertTo<Vector3>(in args[0]), VariantUtils.ConvertTo<float>(in args[1]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.StopShake && args.Count == 0)
		{
			StopShake();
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
		if (method == MethodName.GetCurrentCameraPosition)
		{
			return true;
		}
		if (method == MethodName._Process)
		{
			return true;
		}
		if (method == MethodName.GetCameraShakePosition)
		{
			return true;
		}
		if (method == MethodName.Shake)
		{
			return true;
		}
		if (method == MethodName.StopShake)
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
		if (name == PropertyName.CameraNode)
		{
			CameraNode = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.ShakeStrength)
		{
			ShakeStrength = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.ShakeIntensityDecayByDistance)
		{
			ShakeIntensityDecayByDistance = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._shakeOriginPosition)
		{
			_shakeOriginPosition = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == PropertyName._shakeIntensity)
		{
			_shakeIntensity = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._cameraOriginalPosition)
		{
			_cameraOriginalPosition = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.IsShaking)
		{
			value = VariantUtils.CreateFrom<bool>(IsShaking);
			return true;
		}
		if (name == PropertyName.ShakeIntensity)
		{
			value = VariantUtils.CreateFrom<float>(ShakeIntensity);
			return true;
		}
		if (name == PropertyName.ShakeOriginPosition)
		{
			value = VariantUtils.CreateFrom<Vector3>(ShakeOriginPosition);
			return true;
		}
		if (name == PropertyName.CameraNode)
		{
			value = VariantUtils.CreateFrom(in CameraNode);
			return true;
		}
		if (name == PropertyName.ShakeStrength)
		{
			value = VariantUtils.CreateFrom(in ShakeStrength);
			return true;
		}
		if (name == PropertyName.ShakeIntensityDecayByDistance)
		{
			value = VariantUtils.CreateFrom(in ShakeIntensityDecayByDistance);
			return true;
		}
		if (name == PropertyName._shakeOriginPosition)
		{
			value = VariantUtils.CreateFrom(in _shakeOriginPosition);
			return true;
		}
		if (name == PropertyName._shakeIntensity)
		{
			value = VariantUtils.CreateFrom(in _shakeIntensity);
			return true;
		}
		if (name == PropertyName._cameraOriginalPosition)
		{
			value = VariantUtils.CreateFrom(in _cameraOriginalPosition);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.CameraNode, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.ShakeStrength, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.ShakeIntensityDecayByDistance, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.IsShaking, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName.ShakeIntensity, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, PropertyName.ShakeOriginPosition, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, PropertyName._shakeOriginPosition, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._shakeIntensity, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, PropertyName._cameraOriginalPosition, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.CameraNode, Variant.From(in CameraNode));
		info.AddProperty(PropertyName.ShakeStrength, Variant.From(in ShakeStrength));
		info.AddProperty(PropertyName.ShakeIntensityDecayByDistance, Variant.From(in ShakeIntensityDecayByDistance));
		info.AddProperty(PropertyName._shakeOriginPosition, Variant.From(in _shakeOriginPosition));
		info.AddProperty(PropertyName._shakeIntensity, Variant.From(in _shakeIntensity));
		info.AddProperty(PropertyName._cameraOriginalPosition, Variant.From(in _cameraOriginalPosition));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.CameraNode, out var value))
		{
			CameraNode = value.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.ShakeStrength, out var value2))
		{
			ShakeStrength = value2.As<float>();
		}
		if (info.TryGetProperty(PropertyName.ShakeIntensityDecayByDistance, out var value3))
		{
			ShakeIntensityDecayByDistance = value3.As<float>();
		}
		if (info.TryGetProperty(PropertyName._shakeOriginPosition, out var value4))
		{
			_shakeOriginPosition = value4.As<Vector3>();
		}
		if (info.TryGetProperty(PropertyName._shakeIntensity, out var value5))
		{
			_shakeIntensity = value5.As<float>();
		}
		if (info.TryGetProperty(PropertyName._cameraOriginalPosition, out var value6))
		{
			_cameraOriginalPosition = value6.As<Vector3>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.CameraShakeComponent;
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
