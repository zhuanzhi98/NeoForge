using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/InteractableChameleonBranchComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class InteractableChameleonBranchComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnStart = "OnStart";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
	}

	public new class SignalName : Node.SignalName
	{
	}

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		InverseExplosionSnakeComponent inverseExplosionSnakeComponent = Entity.InverseExplosionSnakeComponent;
		inverseExplosionSnakeComponent.OnBeforeSpawnBranches = (Action)Delegate.Combine(inverseExplosionSnakeComponent.OnBeforeSpawnBranches, (Action)delegate
		{
			Vector3 globalPosition = GetEntity<Node3D>().GlobalPosition;
			Vector3 vector = ProceduralCaveComponent.Instance.VoxelField.VoxelNormalFunction(globalPosition.X, globalPosition.Y, globalPosition.Z);
			if (vector.IsZeroApprox())
			{
				vector = Vector3.Down;
			}
			if (ProceduralCaveComponent.Instance.VoxelField.RaycastMaterialId(globalPosition - vector * 0.1f, vector * 0.2f, out var materialId))
			{
				Entity.InverseExplosionSnakeComponent.Material = ProceduralCaveComponent.Instance.GetMaterialForId(materialId);
			}
			GameEventBus.Instance.SendEvent(GameplayTags.Stats_Gameplay_Stick_Chameleon_Grenade, new GameEvent<MaterialConfig>(Entity.InverseExplosionSnakeComponent.Material));
		});
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(2)
		{
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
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
		if (method == MethodName._Notification)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.InteractableChameleonBranchComponent;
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
