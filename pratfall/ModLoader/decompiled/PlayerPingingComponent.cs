using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/PlayerPingingComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class PlayerPingingComponent : Node3D, IComponent, ILifecycleHandler
{
	public new class MethodName : Node3D.MethodName
	{
		public static readonly StringName OnUpdate = "OnUpdate";

		public static readonly StringName Ping = "Ping";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node3D.PropertyName
	{
		public static readonly StringName Range = "Range";

		public static readonly StringName PingDuration = "PingDuration";

		public static readonly StringName PingScene = "PingScene";
	}

	public new class SignalName : Node3D.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public float Range = 40f;

	[Export(PropertyHint.None, "")]
	public float PingDuration = 3f;

	[Export(PropertyHint.None, "")]
	public PackedScene PingScene;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnUpdate(double delta)
	{
		if (Entity.NetworkComponent.HasAuthority() && Input.IsActionJustPressed(InputActions.Ping))
		{
			Ping();
		}
	}

	private void Ping()
	{
		Vector3 globalPosition = Entity.FirstPersonMovementComponent.Camera.GlobalPosition;
		Vector3 vector = -Entity.FirstPersonMovementComponent.Camera.GlobalBasis.Z;
		if (PhysicsHelper.RaycastGround(GetWorld3D().DirectSpaceState, globalPosition, globalPosition + vector * Range, out var pos, out var normal, out var _) && pos.IsFinite())
		{
			Node3D node3D = Network.ComponentManager.SpawnNetworkPrefab(PingScene).RootNode as Node3D;
			node3D.GlobalPosition = pos;
			node3D.LookAtSafe(pos + normal, vector);
			DeferredManager.Instance.ScheduleDestroy(PingDuration, node3D);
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
			new MethodInfo(MethodName.OnUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.Ping, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Notification, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "what", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.OnUpdate && args.Count == 1)
		{
			OnUpdate(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.Ping && args.Count == 0)
		{
			Ping();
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
		if (method == MethodName.OnUpdate)
		{
			return true;
		}
		if (method == MethodName.Ping)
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
		if (name == PropertyName.Range)
		{
			Range = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.PingDuration)
		{
			PingDuration = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.PingScene)
		{
			PingScene = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Range)
		{
			value = VariantUtils.CreateFrom(in Range);
			return true;
		}
		if (name == PropertyName.PingDuration)
		{
			value = VariantUtils.CreateFrom(in PingDuration);
			return true;
		}
		if (name == PropertyName.PingScene)
		{
			value = VariantUtils.CreateFrom(in PingScene);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, PropertyName.Range, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.PingDuration, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.PingScene, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Range, Variant.From(in Range));
		info.AddProperty(PropertyName.PingDuration, Variant.From(in PingDuration));
		info.AddProperty(PropertyName.PingScene, Variant.From(in PingScene));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Range, out var value))
		{
			Range = value.As<float>();
		}
		if (info.TryGetProperty(PropertyName.PingDuration, out var value2))
		{
			PingDuration = value2.As<float>();
		}
		if (info.TryGetProperty(PropertyName.PingScene, out var value3))
		{
			PingScene = value3.As<PackedScene>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.PlayerPingingComponent;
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
