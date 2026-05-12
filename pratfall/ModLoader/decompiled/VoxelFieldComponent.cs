using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/VoxelFieldComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class VoxelFieldComponent : Node3D, IComponent, ILifecycleHandler
{
	public new class MethodName : Node3D.MethodName
	{
		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnDestroy = "OnDestroy";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node3D.PropertyName
	{
		public static readonly StringName Material = "Material";

		public static readonly StringName MaterialConfig = "MaterialConfig";

		public static readonly StringName ChunkSize = "ChunkSize";

		public static readonly StringName Mesh = "Mesh";
	}

	public new class SignalName : Node3D.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public Material Material;

	[Export(PropertyHint.None, "")]
	public MaterialConfig MaterialConfig;

	[Export(PropertyHint.None, "")]
	public int ChunkSize = 10;

	[Export(PropertyHint.None, "")]
	public MeshSDF Mesh;

	private VoxelChunk3DComponent _chunk;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		Node3D entity = GetEntity<Node3D>();
		_chunk = new VoxelChunk3DComponent(ChunkSize, this, null, Vector3.Zero);
		_chunk.Material = Material;
		VoxelField3D voxelField = ProceduralCaveComponent.Instance.VoxelField;
		_chunk = voxelField.AddCustomChunk(_chunk, entity.GlobalPosition - Vector3.One * ChunkSize * 0.5f, ChunkSize, (Vector3I pos) => new VoxelData
		{
			density = float.MaxValue,
			materialId = 1
		}, new VoxelData
		{
			density = float.MaxValue,
			materialId = 1
		});
		_chunk.SetDirty();
		Vector3 origin = Vector3.One * ChunkSize * 0.5f;
		voxelField.AddMesh(origin, Mesh, Transform3D.Identity, MaterialConfig, cut: false, _chunk);
	}

	public void OnDestroy()
	{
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
		if (name == PropertyName.Material)
		{
			Material = VariantUtils.ConvertTo<Material>(in value);
			return true;
		}
		if (name == PropertyName.MaterialConfig)
		{
			MaterialConfig = VariantUtils.ConvertTo<MaterialConfig>(in value);
			return true;
		}
		if (name == PropertyName.ChunkSize)
		{
			ChunkSize = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.Mesh)
		{
			Mesh = VariantUtils.ConvertTo<MeshSDF>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Material)
		{
			value = VariantUtils.CreateFrom(in Material);
			return true;
		}
		if (name == PropertyName.MaterialConfig)
		{
			value = VariantUtils.CreateFrom(in MaterialConfig);
			return true;
		}
		if (name == PropertyName.ChunkSize)
		{
			value = VariantUtils.CreateFrom(in ChunkSize);
			return true;
		}
		if (name == PropertyName.Mesh)
		{
			value = VariantUtils.CreateFrom(in Mesh);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.Material, PropertyHint.ResourceType, "Material", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.MaterialConfig, PropertyHint.ResourceType, "MaterialConfig", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.ChunkSize, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Mesh, PropertyHint.ResourceType, "MeshSDF", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Material, Variant.From(in Material));
		info.AddProperty(PropertyName.MaterialConfig, Variant.From(in MaterialConfig));
		info.AddProperty(PropertyName.ChunkSize, Variant.From(in ChunkSize));
		info.AddProperty(PropertyName.Mesh, Variant.From(in Mesh));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Material, out var value))
		{
			Material = value.As<Material>();
		}
		if (info.TryGetProperty(PropertyName.MaterialConfig, out var value2))
		{
			MaterialConfig = value2.As<MaterialConfig>();
		}
		if (info.TryGetProperty(PropertyName.ChunkSize, out var value3))
		{
			ChunkSize = value3.As<int>();
		}
		if (info.TryGetProperty(PropertyName.Mesh, out var value4))
		{
			Mesh = value4.As<MeshSDF>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.VoxelFieldComponent;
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
