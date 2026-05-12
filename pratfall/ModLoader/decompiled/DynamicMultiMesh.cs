using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/procedural/Generators/DynamicMultiMesh.cs")]
public class DynamicMultiMesh : MultiMesh
{
	public new class MethodName : MultiMesh.MethodName
	{
		public static readonly StringName AddInstance = "AddInstance";

		public static readonly StringName FreeInstance = "FreeInstance";
	}

	public new class PropertyName : MultiMesh.PropertyName
	{
		public static readonly StringName _offScreenTransform = "_offScreenTransform";
	}

	public new class SignalName : MultiMesh.SignalName
	{
	}

	private List<int> _freeIndices = new List<int>();

	private Transform3D _offScreenTransform = new Transform3D(Basis.Identity, new Vector3(0f, 100000f, 0f));

	public int AddInstance(Transform3D transform)
	{
		int num = base.InstanceCount;
		if (_freeIndices.Count > 0)
		{
			num = _freeIndices[_freeIndices.Count - 1];
			_freeIndices.RemoveAt(_freeIndices.Count - 1);
		}
		else
		{
			base.InstanceCount++;
		}
		SetInstanceTransform(num, transform);
		ResetInstancePhysicsInterpolation(num);
		return num;
	}

	public void FreeInstance(int index)
	{
		if (!_freeIndices.Contains(index))
		{
			_freeIndices.Add(index);
			SetInstanceTransform(index, _offScreenTransform);
			ResetInstancePhysicsInterpolation(index);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(2)
		{
			new MethodInfo(MethodName.AddInstance, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Transform3D, "transform", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.FreeInstance, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "index", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.AddInstance && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<int>(AddInstance(VariantUtils.ConvertTo<Transform3D>(in args[0])));
			return true;
		}
		if (method == MethodName.FreeInstance && args.Count == 1)
		{
			FreeInstance(VariantUtils.ConvertTo<int>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName.AddInstance)
		{
			return true;
		}
		if (method == MethodName.FreeInstance)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName._offScreenTransform)
		{
			_offScreenTransform = VariantUtils.ConvertTo<Transform3D>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName._offScreenTransform)
		{
			value = VariantUtils.CreateFrom(in _offScreenTransform);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Transform3D, PropertyName._offScreenTransform, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName._offScreenTransform, Variant.From(in _offScreenTransform));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName._offScreenTransform, out var value))
		{
			_offScreenTransform = value.As<Transform3D>();
		}
	}
}
