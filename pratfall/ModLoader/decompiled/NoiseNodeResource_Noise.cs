using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[Tool]
[GlobalClass]
[ScriptPath("res://addons/tdd_noise_graph/NoiseNodeResource_Noise.cs")]
public class NoiseNodeResource_Noise : NoiseNodeResource
{
	public new class MethodName : NoiseNodeResource.MethodName
	{
		public new static readonly StringName InternalCacheWithSeed = "InternalCacheWithSeed";

		public new static readonly StringName SetupGraphNode = "SetupGraphNode";
	}

	public new class PropertyName : NoiseNodeResource.PropertyName
	{
		public static readonly StringName SeedOffset = "SeedOffset";

		public static readonly StringName CoordMultiplier = "CoordMultiplier";

		public static readonly StringName EnableCoordCurve = "EnableCoordCurve";

		public static readonly StringName InitialSlope = "InitialSlope";

		public static readonly StringName FinalSlope = "FinalSlope";

		public static readonly StringName SlopeBegin = "SlopeBegin";

		public static readonly StringName SlopeEnd = "SlopeEnd";

		public static readonly StringName Noise = "Noise";
	}

	public new class SignalName : NoiseNodeResource.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public int SeedOffset;

	[Export(PropertyHint.None, "")]
	public Vector3 CoordMultiplier = new Vector3(1f, 1f, 1f);

	[Export(PropertyHint.None, "")]
	public bool EnableCoordCurve;

	[Export(PropertyHint.None, "")]
	public float InitialSlope = 4f;

	[Export(PropertyHint.None, "")]
	public float FinalSlope = 1f;

	[Export(PropertyHint.None, "")]
	public float SlopeBegin;

	[Export(PropertyHint.None, "")]
	public float SlopeEnd = 200f;

	[Export(PropertyHint.None, "")]
	public FastNoiseLite Noise;

	public NoiseNodeResource_Noise()
	{
		base.TypeName = "Noise";
		Noise = new FastNoiseLite();
	}

	protected override void InternalCacheWithSeed(NoiseGraphResource noiseGraph, int seed)
	{
		base.InternalCacheWithSeed(noiseGraph, seed);
		Noise.Seed = seed + SeedOffset;
	}

	public override (float, float) GetValue2D(NoiseGraphResource noiseGraph, float x, float y, float z)
	{
		Vector3 coordMultiplier = CoordMultiplier;
		return (Noise.GetNoise3D(x * coordMultiplier.X, y * coordMultiplier.Y, z * coordMultiplier.Z), 0f);
	}

	public override (float, float) GetValue3D(NoiseGraphResource noiseGraph, float x, float y, float z, float yBiomeOffset)
	{
		Vector3 coordMultiplier = CoordMultiplier;
		if (EnableCoordCurve)
		{
			float slopeBegin = SlopeBegin;
			float slopeEnd = SlopeEnd;
			float initialSlope = InitialSlope;
			float num = 0f - y - yBiomeOffset;
			float num2 = (num - slopeBegin) / (slopeEnd - slopeBegin);
			float num3 = 0f;
			if (num < SlopeBegin)
			{
				num3 = initialSlope * num;
			}
			else if (num < SlopeEnd)
			{
				num3 = initialSlope * slopeBegin + initialSlope * (num - slopeBegin) - (initialSlope - 1f) * (slopeEnd - slopeBegin) * (num2 * num2 * num2 - 0.5f * num2 * num2 * num2 * num2);
			}
			else
			{
				num2 = 1f;
				num3 = initialSlope * slopeBegin + initialSlope * (slopeEnd - slopeBegin) - (initialSlope - 1f) * (slopeEnd - slopeBegin) * (num2 * num2 * num2 - 0.5f * num2 * num2 * num2 * num2) + (num - slopeEnd);
			}
			y = 0f - num3 - yBiomeOffset;
			return (Noise.GetNoise3D(x * coordMultiplier.X, y, z * coordMultiplier.Z), 0f);
		}
		return (Noise.GetNoise3D(x * coordMultiplier.X, y * coordMultiplier.Y, z * coordMultiplier.Z), 0f);
	}

	public override void SetupGraphNode(GraphNode node, GraphEdit graph, NoiseGraphResource noiseGraph, int seed)
	{
		base.SetupGraphNode(node, graph, noiseGraph, seed);
		node.SetSlot(0, enableLeftPort: false, 0, Colors.White, enableRightPort: true, 0, Colors.White);
		AddTextureSampled(node, graph, noiseGraph, seed);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(2)
		{
			new MethodInfo(MethodName.InternalCacheWithSeed, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "noiseGraph", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false),
				new PropertyInfo(Variant.Type.Int, "seed", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SetupGraphNode, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "node", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("GraphNode"), exported: false),
				new PropertyInfo(Variant.Type.Object, "graph", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("GraphEdit"), exported: false),
				new PropertyInfo(Variant.Type.Object, "noiseGraph", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false),
				new PropertyInfo(Variant.Type.Int, "seed", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.InternalCacheWithSeed && args.Count == 2)
		{
			InternalCacheWithSeed(VariantUtils.ConvertTo<NoiseGraphResource>(in args[0]), VariantUtils.ConvertTo<int>(in args[1]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetupGraphNode && args.Count == 4)
		{
			SetupGraphNode(VariantUtils.ConvertTo<GraphNode>(in args[0]), VariantUtils.ConvertTo<GraphEdit>(in args[1]), VariantUtils.ConvertTo<NoiseGraphResource>(in args[2]), VariantUtils.ConvertTo<int>(in args[3]));
			ret = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName.InternalCacheWithSeed)
		{
			return true;
		}
		if (method == MethodName.SetupGraphNode)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.SeedOffset)
		{
			SeedOffset = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.CoordMultiplier)
		{
			CoordMultiplier = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		if (name == PropertyName.EnableCoordCurve)
		{
			EnableCoordCurve = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.InitialSlope)
		{
			InitialSlope = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.FinalSlope)
		{
			FinalSlope = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.SlopeBegin)
		{
			SlopeBegin = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.SlopeEnd)
		{
			SlopeEnd = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.Noise)
		{
			Noise = VariantUtils.ConvertTo<FastNoiseLite>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.SeedOffset)
		{
			value = VariantUtils.CreateFrom(in SeedOffset);
			return true;
		}
		if (name == PropertyName.CoordMultiplier)
		{
			value = VariantUtils.CreateFrom(in CoordMultiplier);
			return true;
		}
		if (name == PropertyName.EnableCoordCurve)
		{
			value = VariantUtils.CreateFrom(in EnableCoordCurve);
			return true;
		}
		if (name == PropertyName.InitialSlope)
		{
			value = VariantUtils.CreateFrom(in InitialSlope);
			return true;
		}
		if (name == PropertyName.FinalSlope)
		{
			value = VariantUtils.CreateFrom(in FinalSlope);
			return true;
		}
		if (name == PropertyName.SlopeBegin)
		{
			value = VariantUtils.CreateFrom(in SlopeBegin);
			return true;
		}
		if (name == PropertyName.SlopeEnd)
		{
			value = VariantUtils.CreateFrom(in SlopeEnd);
			return true;
		}
		if (name == PropertyName.Noise)
		{
			value = VariantUtils.CreateFrom(in Noise);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, PropertyName.SeedOffset, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector3, PropertyName.CoordMultiplier, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.EnableCoordCurve, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.InitialSlope, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.FinalSlope, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.SlopeBegin, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.SlopeEnd, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Noise, PropertyHint.ResourceType, "FastNoiseLite", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.SeedOffset, Variant.From(in SeedOffset));
		info.AddProperty(PropertyName.CoordMultiplier, Variant.From(in CoordMultiplier));
		info.AddProperty(PropertyName.EnableCoordCurve, Variant.From(in EnableCoordCurve));
		info.AddProperty(PropertyName.InitialSlope, Variant.From(in InitialSlope));
		info.AddProperty(PropertyName.FinalSlope, Variant.From(in FinalSlope));
		info.AddProperty(PropertyName.SlopeBegin, Variant.From(in SlopeBegin));
		info.AddProperty(PropertyName.SlopeEnd, Variant.From(in SlopeEnd));
		info.AddProperty(PropertyName.Noise, Variant.From(in Noise));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.SeedOffset, out var value))
		{
			SeedOffset = value.As<int>();
		}
		if (info.TryGetProperty(PropertyName.CoordMultiplier, out var value2))
		{
			CoordMultiplier = value2.As<Vector3>();
		}
		if (info.TryGetProperty(PropertyName.EnableCoordCurve, out var value3))
		{
			EnableCoordCurve = value3.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.InitialSlope, out var value4))
		{
			InitialSlope = value4.As<float>();
		}
		if (info.TryGetProperty(PropertyName.FinalSlope, out var value5))
		{
			FinalSlope = value5.As<float>();
		}
		if (info.TryGetProperty(PropertyName.SlopeBegin, out var value6))
		{
			SlopeBegin = value6.As<float>();
		}
		if (info.TryGetProperty(PropertyName.SlopeEnd, out var value7))
		{
			SlopeEnd = value7.As<float>();
		}
		if (info.TryGetProperty(PropertyName.Noise, out var value8))
		{
			Noise = value8.As<FastNoiseLite>();
		}
	}
}
