using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/procedural/ChunkEntityComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class ChunkEntityComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName Register = "Register";

		public static readonly StringName UnRegister = "UnRegister";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName MarkDead = "MarkDead";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName SkipChunkCheck = "SkipChunkCheck";

		public static readonly StringName ForceNoNetwork = "ForceNoNetwork";

		public static readonly StringName IsPooled = "IsPooled";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public bool SkipChunkCheck;

	[Export(PropertyHint.None, "")]
	public bool ForceNoNetwork;

	public bool IsPooled;

	public NetworkVarVector3I ChunkId = new NetworkVarVector3I();

	public NetworkVarULong EntityId = new NetworkVarULong(0uL);

	public NetworkVarBool SkipChunkCheckOnStart = new NetworkVarBool();

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		if (ForceNoNetwork || !Entity.NetworkComponent.IsValid())
		{
			return;
		}
		Entity.NetworkComponent.RegisterVar(ChunkId);
		Entity.NetworkComponent.RegisterVar(EntityId);
		Entity.NetworkComponent.RegisterVar(SkipChunkCheckOnStart);
		SkipChunkCheckOnStart.OnValueChanged += delegate(bool b)
		{
			if (b)
			{
				SkipChunkCheck = true;
			}
		};
	}

	public void OnStart()
	{
		if (!SkipChunkCheck && ProceduralCaveComponent.Instance.IsValid() && (ForceNoNetwork || !Entity.NetworkComponent.IsValid() || Entity.NetworkComponent.HasAuthority()))
		{
			Register();
		}
		if (Entity.HitPointsComponent.IsValid())
		{
			DeathComponent deathComponent = Entity.DeathComponent;
			deathComponent.OnDeath = (Action)Delegate.Combine(deathComponent.OnDeath, new Action(MarkDead));
		}
	}

	public void Register()
	{
		if (ProceduralCaveComponent.Instance.IsValid() && ProceduralCaveComponent.Instance.VoxelField.IsChunkLoadedAndShouldRender(ChunkId) && ProceduralCaveComponent.Instance.VoxelField != null)
		{
			ProceduralCaveComponent.Instance.VoxelField.RegisterEntityOnChunk(ChunkId, Entity);
		}
		else
		{
			GetEntity<Node3D>().QueueFree();
		}
	}

	public void UnRegister()
	{
		if (ProceduralCaveComponent.Instance.IsValid() && ProceduralCaveComponent.Instance.VoxelField != null)
		{
			ProceduralCaveComponent.Instance.VoxelField.UnregisterEntityOnChunk(ChunkId, Entity);
		}
	}

	public void OnDestroy()
	{
		if (ProceduralCaveComponent.Instance.IsValid())
		{
			ProceduralCaveComponent.Instance.MarkObjectAsDespawned(EntityId);
			if (ProceduralCaveComponent.Instance.VoxelField != null)
			{
				ProceduralCaveComponent.Instance.VoxelField.UnregisterEntityOnChunk(ChunkId, Entity);
			}
		}
	}

	public void MarkDead()
	{
		if (ProceduralCaveComponent.Instance.IsValid())
		{
			ProceduralCaveComponent.Instance.MarkObjectAsDead(EntityId);
		}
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
			new MethodInfo(MethodName.OnReady, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.Register, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.UnRegister, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.MarkDead, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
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
		if (method == MethodName.OnStart && args.Count == 0)
		{
			OnStart();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.Register && args.Count == 0)
		{
			Register();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UnRegister && args.Count == 0)
		{
			UnRegister();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnDestroy && args.Count == 0)
		{
			OnDestroy();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.MarkDead && args.Count == 0)
		{
			MarkDead();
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
		if (method == MethodName.OnStart)
		{
			return true;
		}
		if (method == MethodName.Register)
		{
			return true;
		}
		if (method == MethodName.UnRegister)
		{
			return true;
		}
		if (method == MethodName.OnDestroy)
		{
			return true;
		}
		if (method == MethodName.MarkDead)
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
		if (name == PropertyName.SkipChunkCheck)
		{
			SkipChunkCheck = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.ForceNoNetwork)
		{
			ForceNoNetwork = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.IsPooled)
		{
			IsPooled = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.SkipChunkCheck)
		{
			value = VariantUtils.CreateFrom(in SkipChunkCheck);
			return true;
		}
		if (name == PropertyName.ForceNoNetwork)
		{
			value = VariantUtils.CreateFrom(in ForceNoNetwork);
			return true;
		}
		if (name == PropertyName.IsPooled)
		{
			value = VariantUtils.CreateFrom(in IsPooled);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Bool, PropertyName.SkipChunkCheck, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.ForceNoNetwork, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.IsPooled, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.SkipChunkCheck, Variant.From(in SkipChunkCheck));
		info.AddProperty(PropertyName.ForceNoNetwork, Variant.From(in ForceNoNetwork));
		info.AddProperty(PropertyName.IsPooled, Variant.From(in IsPooled));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.SkipChunkCheck, out var value))
		{
			SkipChunkCheck = value.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.ForceNoNetwork, out var value2))
		{
			ForceNoNetwork = value2.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.IsPooled, out var value3))
		{
			IsPooled = value3.As<bool>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.ChunkEntityComponent;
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
