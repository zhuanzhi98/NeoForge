using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Godot;
using Godot.Bridge;
using Godot.Collections;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://addons/tdd_shared_code/gameplay_tags/GameplayTagContainer.cs")]
public class GameplayTagContainer : Resource
{
	public new class MethodName : Resource.MethodName
	{
		public static readonly StringName Init = "Init";

		public static readonly StringName InternalAddTag = "InternalAddTag";

		public static readonly StringName InternalRemoveTag = "InternalRemoveTag";

		public static readonly StringName InternalHasTag = "InternalHasTag";

		public static readonly StringName GetTagCount = "GetTagCount";

		public new static readonly StringName ToString = "ToString";
	}

	public new class PropertyName : Resource.PropertyName
	{
		public static readonly StringName CreateTagInstanceOnReady = "CreateTagInstanceOnReady";

		public static readonly StringName Tags = "Tags";

		public static readonly StringName _isInitialized = "_isInitialized";
	}

	public new class SignalName : Resource.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public bool CreateTagInstanceOnReady;

	[Export(PropertyHint.None, "")]
	public Array<GameplayTag> Tags = new Array<GameplayTag>();

	private bool _isInitialized;

	public void Init()
	{
		if (_isInitialized)
		{
			return;
		}
		_isInitialized = true;
		if (!CreateTagInstanceOnReady || Tags == null)
		{
			return;
		}
		for (int i = 0; i < Tags.Count; i++)
		{
			if (Tags[i].IsValid())
			{
				Tags[i] = Tags[i].Duplicate() as GameplayTag;
			}
		}
	}

	public void InternalAddTag(GameplayTag tag)
	{
		if (!InternalHasTag(tag))
		{
			Tags.Add(tag);
		}
	}

	public void InternalRemoveTag(GameplayTag tag)
	{
		Tags.Remove(tag);
	}

	public bool InternalHasTag(GameplayTag tag)
	{
		foreach (GameplayTag tag2 in Tags)
		{
			if (object.Equals(tag2, tag))
			{
				return true;
			}
		}
		return false;
	}

	public bool HasAnyTag(IEnumerable<GameplayTag> tags)
	{
		foreach (GameplayTag tag in tags)
		{
			if (InternalHasTag(tag))
			{
				return true;
			}
		}
		return false;
	}

	public bool HasAllTags(IEnumerable<GameplayTag> tags)
	{
		foreach (GameplayTag tag in tags)
		{
			if (!InternalHasTag(tag))
			{
				return false;
			}
		}
		return true;
	}

	public IEnumerable<GameplayTag> GetTags()
	{
		return Tags;
	}

	public int GetTagCount()
	{
		return Tags.Count;
	}

	public override string ToString()
	{
		return string.Join(", ", Tags.Select((GameplayTag t) => t.ToString()));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(6)
		{
			new MethodInfo(MethodName.Init, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.InternalAddTag, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "tag", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false)
			}, null),
			new MethodInfo(MethodName.InternalRemoveTag, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "tag", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false)
			}, null),
			new MethodInfo(MethodName.InternalHasTag, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "tag", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false)
			}, null),
			new MethodInfo(MethodName.GetTagCount, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ToString, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.Init && args.Count == 0)
		{
			Init();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.InternalAddTag && args.Count == 1)
		{
			InternalAddTag(VariantUtils.ConvertTo<GameplayTag>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.InternalRemoveTag && args.Count == 1)
		{
			InternalRemoveTag(VariantUtils.ConvertTo<GameplayTag>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.InternalHasTag && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<bool>(InternalHasTag(VariantUtils.ConvertTo<GameplayTag>(in args[0])));
			return true;
		}
		if (method == MethodName.GetTagCount && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<int>(GetTagCount());
			return true;
		}
		if (method == MethodName.ToString && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<string>(ToString());
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName.Init)
		{
			return true;
		}
		if (method == MethodName.InternalAddTag)
		{
			return true;
		}
		if (method == MethodName.InternalRemoveTag)
		{
			return true;
		}
		if (method == MethodName.InternalHasTag)
		{
			return true;
		}
		if (method == MethodName.GetTagCount)
		{
			return true;
		}
		if (method == MethodName.ToString)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.CreateTagInstanceOnReady)
		{
			CreateTagInstanceOnReady = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.Tags)
		{
			Tags = VariantUtils.ConvertToArray<GameplayTag>(in value);
			return true;
		}
		if (name == PropertyName._isInitialized)
		{
			_isInitialized = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.CreateTagInstanceOnReady)
		{
			value = VariantUtils.CreateFrom(in CreateTagInstanceOnReady);
			return true;
		}
		if (name == PropertyName.Tags)
		{
			value = VariantUtils.CreateFromArray(Tags);
			return true;
		}
		if (name == PropertyName._isInitialized)
		{
			value = VariantUtils.CreateFrom(in _isInitialized);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Bool, PropertyName.CreateTagInstanceOnReady, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Array, PropertyName.Tags, PropertyHint.TypeString, "24/17:GameplayTag", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName._isInitialized, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.CreateTagInstanceOnReady, Variant.From(in CreateTagInstanceOnReady));
		info.AddProperty(PropertyName.Tags, Variant.CreateFrom(Tags));
		info.AddProperty(PropertyName._isInitialized, Variant.From(in _isInitialized));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.CreateTagInstanceOnReady, out var value))
		{
			CreateTagInstanceOnReady = value.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.Tags, out var value2))
		{
			Tags = value2.AsGodotArray<GameplayTag>();
		}
		if (info.TryGetProperty(PropertyName._isInitialized, out var value3))
		{
			_isInitialized = value3.As<bool>();
		}
	}
}
