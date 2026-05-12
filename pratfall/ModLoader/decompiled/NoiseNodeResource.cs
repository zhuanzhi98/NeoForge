using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.Collections;
using Godot.NativeInterop;

[Tool]
[ScriptPath("res://scripts/gameplay/procedural/NoiseNodeResource.cs")]
public class NoiseNodeResource : Resource
{
	public new class MethodName : Resource.MethodName
	{
		public static readonly StringName GetInputCount = "GetInputCount";

		public static readonly StringName SetupGraphNode = "SetupGraphNode";

		public static readonly StringName AddPinSpacer = "AddPinSpacer";

		public static readonly StringName CacheNodesWithSeed = "CacheNodesWithSeed";

		public static readonly StringName InternalCacheWithSeed = "InternalCacheWithSeed";

		public static readonly StringName GetColorForPosition = "GetColorForPosition";

		public static readonly StringName Update = "Update";

		public static readonly StringName AddTextureSampled = "AddTextureSampled";

		public static readonly StringName GenerateNoiseImage = "GenerateNoiseImage";
	}

	public new class PropertyName : Resource.PropertyName
	{
		public static readonly StringName TypeName = "TypeName";

		public static readonly StringName Position = "Position";

		public static readonly StringName Properties = "Properties";

		public static readonly StringName Id = "Id";

		public static readonly StringName _cachedInputs = "_cachedInputs";

		public static readonly StringName Seed = "Seed";

		public static readonly StringName cachedNodes = "cachedNodes";

		public static readonly StringName _imageTexture = "_imageTexture";

		public static readonly StringName _textureRect = "_textureRect";

		public static readonly StringName _currentIndex = "_currentIndex";

		public static readonly StringName _samples = "_samples";

		public static readonly StringName _currentDelay = "_currentDelay";

		public static readonly StringName _changeSpeed = "_changeSpeed";
	}

	public new class SignalName : Resource.SignalName
	{
	}

	private Godot.Collections.Dictionary<int, NoiseNodeResource> _cachedInputs = new Godot.Collections.Dictionary<int, NoiseNodeResource>();

	protected int Seed;

	protected NoiseNodeResource[] cachedNodes;

	private ImageTexture _imageTexture;

	private TextureRect _textureRect;

	private List<Image> _images = new List<Image>();

	private int _currentIndex;

	private int _samples = 1;

	private float _currentDelay;

	private float _changeSpeed = 0.2f;

	private static Color[] ColorArray = new Color[7]
	{
		Colors.White,
		Colors.Red,
		Colors.Green,
		Colors.Blue,
		Colors.Yellow,
		Colors.Magenta,
		Colors.Cyan
	};

	[Export(PropertyHint.None, "")]
	public string TypeName { get; set; } = "Generator";

	[Export(PropertyHint.None, "")]
	public Vector2 Position { get; set; } = Vector2.Zero;

	[Export(PropertyHint.None, "")]
	public Godot.Collections.Dictionary<string, Variant> Properties { get; set; } = new Godot.Collections.Dictionary<string, Variant>();

	[Export(PropertyHint.None, "")]
	public string Id { get; set; } = Guid.NewGuid().ToString();

	protected virtual int GetInputCount()
	{
		return 0;
	}

	public virtual void SetupGraphNode(GraphNode node, GraphEdit graph, NoiseGraphResource noiseGraph, int seed)
	{
		node.CustomMinimumSize = new Vector2(256f, 256f);
	}

	public virtual (float, float) GetValue2D(NoiseGraphResource noiseGraph, float x, float y, float z)
	{
		return (0f, 0f);
	}

	public virtual (float, float) GetValue3D(NoiseGraphResource noiseGraph, float x, float y, float z, float yBiomeOffset)
	{
		return (0f, 0f);
	}

	protected void AddPinSpacer(GraphNode node)
	{
		Control control = new Control();
		control.CustomMinimumSize = new Vector2(40f, 40f);
		node.AddChild(control, forceReadableName: false, Node.InternalMode.Disabled);
	}

	private void GetInputNodes(NoiseGraphResource noiseGraph, List<NoiseNodeResource> nodes)
	{
		nodes.Add(this);
		for (int i = 0; i < GetInputCount(); i++)
		{
			NoiseNodeResource connectedNodeInput = noiseGraph.GetConnectedNodeInput(Id, i);
			if (connectedNodeInput != null && !nodes.Contains(connectedNodeInput))
			{
				nodes.Add(connectedNodeInput);
				connectedNodeInput.GetInputNodes(noiseGraph, nodes);
			}
		}
	}

	public void CacheNodesWithSeed(NoiseGraphResource noiseGraph, int seed)
	{
		List<NoiseNodeResource> list = new List<NoiseNodeResource>();
		GetInputNodes(noiseGraph, list);
		foreach (NoiseNodeResource item in list)
		{
			item.InternalCacheWithSeed(noiseGraph, seed);
		}
	}

	protected virtual void InternalCacheWithSeed(NoiseGraphResource noiseGraph, int seed)
	{
		cachedNodes = new NoiseNodeResource[GetInputCount()];
		for (int i = 0; i < GetInputCount(); i++)
		{
			cachedNodes[i] = noiseGraph.GetConnectedNodeInput(Id, i);
		}
		_cachedInputs.Clear();
		Seed = seed;
	}

	protected (float, float) GetValue3DOfInputIndex(NoiseGraphResource noiseGraph, int index, float x, float y, float z, float yBiomeOffset, float defaultValue = 0f)
	{
		return cachedNodes[index]?.GetValue3D(noiseGraph, x, y, z, yBiomeOffset) ?? (defaultValue, defaultValue);
	}

	protected virtual Color GetColorForPosition(NoiseGraphResource noiseGraph, float x, float y, float z)
	{
		(float, float) value2D = GetValue2D(noiseGraph, x, y, z);
		float item = value2D.Item1;
		float item2 = value2D.Item2;
		item = Mathf.Remap(item, 0f, 1f, 0f, 1f);
		return Colors.Black.Lerp(ColorArray[(int)Mathf.Abs(item2) % ColorArray.Length], item);
	}

	public void Update(double delta)
	{
	}

	public void AddTextureSampled(GraphNode node, GraphEdit graph, NoiseGraphResource noiseGraph, int seed)
	{
		_images.Clear();
		for (int i = 0; i < _samples; i++)
		{
			Image item = GenerateNoiseImage(noiseGraph, seed, i);
			_images.Add(item);
		}
		_imageTexture = ImageTexture.CreateFromImage(_images[0]);
		_imageTexture.SetSizeOverride(new Vector2I(256, 256));
		_textureRect = new TextureRect();
		_textureRect.Texture = _imageTexture;
		_textureRect.Size = new Vector2(256f, 256f);
		_textureRect.TextureFilter = CanvasItem.TextureFilterEnum.Nearest;
		node.AddChild(_textureRect, forceReadableName: false, Node.InternalMode.Disabled);
	}

	public Image GenerateNoiseImage(NoiseGraphResource noiseGraph, int seed, int z)
	{
		Image image = Image.CreateEmpty(64, 64, useMipmaps: false, Image.Format.Rgba8);
		int num = 64;
		CacheNodesWithSeed(noiseGraph, seed);
		for (int i = 0; i < image.GetWidth(); i++)
		{
			for (int j = 0; j < image.GetHeight(); j++)
			{
				float x = Mathf.Remap(i, 0f, image.GetWidth(), 0f, num);
				float y = Mathf.Remap(j, 0f, image.GetWidth(), 0f, num);
				Color colorForPosition = GetColorForPosition(noiseGraph, x, y, z);
				image.SetPixel(i, j, colorForPosition);
			}
		}
		return image;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(9)
		{
			new MethodInfo(MethodName.GetInputCount, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SetupGraphNode, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "node", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("GraphNode"), exported: false),
				new PropertyInfo(Variant.Type.Object, "graph", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("GraphEdit"), exported: false),
				new PropertyInfo(Variant.Type.Object, "noiseGraph", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false),
				new PropertyInfo(Variant.Type.Int, "seed", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.AddPinSpacer, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "node", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("GraphNode"), exported: false)
			}, null),
			new MethodInfo(MethodName.CacheNodesWithSeed, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "noiseGraph", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false),
				new PropertyInfo(Variant.Type.Int, "seed", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.InternalCacheWithSeed, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "noiseGraph", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false),
				new PropertyInfo(Variant.Type.Int, "seed", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.GetColorForPosition, new PropertyInfo(Variant.Type.Color, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "noiseGraph", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false),
				new PropertyInfo(Variant.Type.Float, "x", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "y", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "z", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.Update, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.AddTextureSampled, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "node", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("GraphNode"), exported: false),
				new PropertyInfo(Variant.Type.Object, "graph", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("GraphEdit"), exported: false),
				new PropertyInfo(Variant.Type.Object, "noiseGraph", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false),
				new PropertyInfo(Variant.Type.Int, "seed", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.GenerateNoiseImage, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Image"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "noiseGraph", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false),
				new PropertyInfo(Variant.Type.Int, "seed", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "z", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.GetInputCount && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<int>(GetInputCount());
			return true;
		}
		if (method == MethodName.SetupGraphNode && args.Count == 4)
		{
			SetupGraphNode(VariantUtils.ConvertTo<GraphNode>(in args[0]), VariantUtils.ConvertTo<GraphEdit>(in args[1]), VariantUtils.ConvertTo<NoiseGraphResource>(in args[2]), VariantUtils.ConvertTo<int>(in args[3]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.AddPinSpacer && args.Count == 1)
		{
			AddPinSpacer(VariantUtils.ConvertTo<GraphNode>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.CacheNodesWithSeed && args.Count == 2)
		{
			CacheNodesWithSeed(VariantUtils.ConvertTo<NoiseGraphResource>(in args[0]), VariantUtils.ConvertTo<int>(in args[1]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.InternalCacheWithSeed && args.Count == 2)
		{
			InternalCacheWithSeed(VariantUtils.ConvertTo<NoiseGraphResource>(in args[0]), VariantUtils.ConvertTo<int>(in args[1]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GetColorForPosition && args.Count == 4)
		{
			ret = VariantUtils.CreateFrom<Color>(GetColorForPosition(VariantUtils.ConvertTo<NoiseGraphResource>(in args[0]), VariantUtils.ConvertTo<float>(in args[1]), VariantUtils.ConvertTo<float>(in args[2]), VariantUtils.ConvertTo<float>(in args[3])));
			return true;
		}
		if (method == MethodName.Update && args.Count == 1)
		{
			Update(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.AddTextureSampled && args.Count == 4)
		{
			AddTextureSampled(VariantUtils.ConvertTo<GraphNode>(in args[0]), VariantUtils.ConvertTo<GraphEdit>(in args[1]), VariantUtils.ConvertTo<NoiseGraphResource>(in args[2]), VariantUtils.ConvertTo<int>(in args[3]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GenerateNoiseImage && args.Count == 3)
		{
			ret = VariantUtils.CreateFrom<Image>(GenerateNoiseImage(VariantUtils.ConvertTo<NoiseGraphResource>(in args[0]), VariantUtils.ConvertTo<int>(in args[1]), VariantUtils.ConvertTo<int>(in args[2])));
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName.GetInputCount)
		{
			return true;
		}
		if (method == MethodName.SetupGraphNode)
		{
			return true;
		}
		if (method == MethodName.AddPinSpacer)
		{
			return true;
		}
		if (method == MethodName.CacheNodesWithSeed)
		{
			return true;
		}
		if (method == MethodName.InternalCacheWithSeed)
		{
			return true;
		}
		if (method == MethodName.GetColorForPosition)
		{
			return true;
		}
		if (method == MethodName.Update)
		{
			return true;
		}
		if (method == MethodName.AddTextureSampled)
		{
			return true;
		}
		if (method == MethodName.GenerateNoiseImage)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.TypeName)
		{
			TypeName = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == PropertyName.Position)
		{
			Position = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == PropertyName.Properties)
		{
			Properties = VariantUtils.ConvertToDictionary<string, Variant>(in value);
			return true;
		}
		if (name == PropertyName.Id)
		{
			Id = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == PropertyName._cachedInputs)
		{
			_cachedInputs = VariantUtils.ConvertToDictionary<int, NoiseNodeResource>(in value);
			return true;
		}
		if (name == PropertyName.Seed)
		{
			Seed = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.cachedNodes)
		{
			cachedNodes = VariantUtils.ConvertToSystemArrayOfGodotObject<NoiseNodeResource>(in value);
			return true;
		}
		if (name == PropertyName._imageTexture)
		{
			_imageTexture = VariantUtils.ConvertTo<ImageTexture>(in value);
			return true;
		}
		if (name == PropertyName._textureRect)
		{
			_textureRect = VariantUtils.ConvertTo<TextureRect>(in value);
			return true;
		}
		if (name == PropertyName._currentIndex)
		{
			_currentIndex = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName._samples)
		{
			_samples = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName._currentDelay)
		{
			_currentDelay = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._changeSpeed)
		{
			_changeSpeed = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		string from;
		if (name == PropertyName.TypeName)
		{
			from = TypeName;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == PropertyName.Position)
		{
			value = VariantUtils.CreateFrom<Vector2>(Position);
			return true;
		}
		if (name == PropertyName.Properties)
		{
			value = VariantUtils.CreateFromDictionary(Properties);
			return true;
		}
		if (name == PropertyName.Id)
		{
			from = Id;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == PropertyName._cachedInputs)
		{
			value = VariantUtils.CreateFromDictionary(_cachedInputs);
			return true;
		}
		if (name == PropertyName.Seed)
		{
			value = VariantUtils.CreateFrom(in Seed);
			return true;
		}
		if (name == PropertyName.cachedNodes)
		{
			GodotObject[] array = cachedNodes;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(array);
			return true;
		}
		if (name == PropertyName._imageTexture)
		{
			value = VariantUtils.CreateFrom(in _imageTexture);
			return true;
		}
		if (name == PropertyName._textureRect)
		{
			value = VariantUtils.CreateFrom(in _textureRect);
			return true;
		}
		if (name == PropertyName._currentIndex)
		{
			value = VariantUtils.CreateFrom(in _currentIndex);
			return true;
		}
		if (name == PropertyName._samples)
		{
			value = VariantUtils.CreateFrom(in _samples);
			return true;
		}
		if (name == PropertyName._currentDelay)
		{
			value = VariantUtils.CreateFrom(in _currentDelay);
			return true;
		}
		if (name == PropertyName._changeSpeed)
		{
			value = VariantUtils.CreateFrom(in _changeSpeed);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.String, PropertyName.TypeName, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector2, PropertyName.Position, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Dictionary, PropertyName.Properties, PropertyHint.TypeString, "4/0:;0/0:", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.String, PropertyName.Id, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Dictionary, PropertyName._cachedInputs, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName.Seed, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Array, PropertyName.cachedNodes, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._imageTexture, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, PropertyName._textureRect, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName._currentIndex, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName._samples, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._currentDelay, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._changeSpeed, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.TypeName, Variant.From<string>(TypeName));
		info.AddProperty(PropertyName.Position, Variant.From<Vector2>(Position));
		info.AddProperty(PropertyName.Properties, Variant.CreateFrom(Properties));
		info.AddProperty(PropertyName.Id, Variant.From<string>(Id));
		info.AddProperty(PropertyName._cachedInputs, Variant.CreateFrom(_cachedInputs));
		info.AddProperty(PropertyName.Seed, Variant.From(in Seed));
		StringName name = PropertyName.cachedNodes;
		GodotObject[] array = cachedNodes;
		info.AddProperty(name, Variant.CreateFrom(array));
		info.AddProperty(PropertyName._imageTexture, Variant.From(in _imageTexture));
		info.AddProperty(PropertyName._textureRect, Variant.From(in _textureRect));
		info.AddProperty(PropertyName._currentIndex, Variant.From(in _currentIndex));
		info.AddProperty(PropertyName._samples, Variant.From(in _samples));
		info.AddProperty(PropertyName._currentDelay, Variant.From(in _currentDelay));
		info.AddProperty(PropertyName._changeSpeed, Variant.From(in _changeSpeed));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.TypeName, out var value))
		{
			TypeName = value.As<string>();
		}
		if (info.TryGetProperty(PropertyName.Position, out var value2))
		{
			Position = value2.As<Vector2>();
		}
		if (info.TryGetProperty(PropertyName.Properties, out var value3))
		{
			Properties = value3.AsGodotDictionary<string, Variant>();
		}
		if (info.TryGetProperty(PropertyName.Id, out var value4))
		{
			Id = value4.As<string>();
		}
		if (info.TryGetProperty(PropertyName._cachedInputs, out var value5))
		{
			_cachedInputs = value5.AsGodotDictionary<int, NoiseNodeResource>();
		}
		if (info.TryGetProperty(PropertyName.Seed, out var value6))
		{
			Seed = value6.As<int>();
		}
		if (info.TryGetProperty(PropertyName.cachedNodes, out var value7))
		{
			cachedNodes = value7.AsGodotObjectArray<NoiseNodeResource>();
		}
		if (info.TryGetProperty(PropertyName._imageTexture, out var value8))
		{
			_imageTexture = value8.As<ImageTexture>();
		}
		if (info.TryGetProperty(PropertyName._textureRect, out var value9))
		{
			_textureRect = value9.As<TextureRect>();
		}
		if (info.TryGetProperty(PropertyName._currentIndex, out var value10))
		{
			_currentIndex = value10.As<int>();
		}
		if (info.TryGetProperty(PropertyName._samples, out var value11))
		{
			_samples = value11.As<int>();
		}
		if (info.TryGetProperty(PropertyName._currentDelay, out var value12))
		{
			_currentDelay = value12.As<float>();
		}
		if (info.TryGetProperty(PropertyName._changeSpeed, out var value13))
		{
			_changeSpeed = value13.As<float>();
		}
	}
}
