using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/interaction/interactables/RandomWeightedDropPool.cs")]
public class RandomWeightedDropPool : Resource
{
	public new class MethodName : Resource.MethodName
	{
		public static readonly StringName GetRandomScene = "GetRandomScene";
	}

	public new class PropertyName : Resource.PropertyName
	{
		public static readonly StringName Pool = "Pool";
	}

	public new class SignalName : Resource.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public RandomWeightedScene[] Pool;

	public PackedScene GetRandomScene(ulong seed, DropType type = DropType.Normal)
	{
		int num = 0;
		RandomWeightedScene[] pool = Pool;
		foreach (RandomWeightedScene randomWeightedScene in pool)
		{
			num += randomWeightedScene.GetWeight(type);
		}
		int num2 = new Pcg32(seed).Next(0, num);
		int num3 = 0;
		pool = Pool;
		foreach (RandomWeightedScene randomWeightedScene2 in pool)
		{
			num3 += randomWeightedScene2.GetWeight(type);
			if (num2 < num3)
			{
				return randomWeightedScene2.Scene;
			}
		}
		return null;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(1)
		{
			new MethodInfo(MethodName.GetRandomScene, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("PackedScene"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "seed", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "type", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.GetRandomScene && args.Count == 2)
		{
			ret = VariantUtils.CreateFrom<PackedScene>(GetRandomScene(VariantUtils.ConvertTo<ulong>(in args[0]), VariantUtils.ConvertTo<DropType>(in args[1])));
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName.GetRandomScene)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.Pool)
		{
			Pool = VariantUtils.ConvertToSystemArrayOfGodotObject<RandomWeightedScene>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Pool)
		{
			GodotObject[] pool = Pool;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(pool);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Array, PropertyName.Pool, PropertyHint.TypeString, "24/17:RandomWeightedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		StringName pool = PropertyName.Pool;
		GodotObject[] pool2 = Pool;
		info.AddProperty(pool, Variant.CreateFrom(pool2));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Pool, out var value))
		{
			Pool = value.AsGodotObjectArray<RandomWeightedScene>();
		}
	}
}
