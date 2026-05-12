using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Steamworks;

[Tool]
[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/cosmetics/AvatarCosmeticConfig.cs")]
public class AvatarCosmeticConfig : CosmeticConfig, IPersistentId
{
	public new class MethodName : CosmeticConfig.MethodName
	{
		public static readonly StringName CreateTexture = "CreateTexture";

		public static readonly StringName CreateTextureWithOffset = "CreateTextureWithOffset";

		public static readonly StringName CreateMaskWithOffset = "CreateMaskWithOffset";
	}

	public new class PropertyName : CosmeticConfig.PropertyName
	{
		public static readonly StringName TargetSize = "TargetSize";

		public static readonly StringName OffsetX = "OffsetX";

		public static readonly StringName OffsetY = "OffsetY";
	}

	public new class SignalName : CosmeticConfig.SignalName
	{
	}

	[ExportGroup("Avatar", "")]
	[Export(PropertyHint.None, "")]
	public int TargetSize = 1024;

	[Export(PropertyHint.None, "")]
	public int OffsetX = 180;

	[Export(PropertyHint.None, "")]
	public int OffsetY = 180;

	private static readonly Dictionary<ulong, Image> AvatarCache = new Dictionary<ulong, Image>(8);

	private static readonly Dictionary<ulong, (Texture2D, Texture2D)> TextureCache = new Dictionary<ulong, (Texture2D, Texture2D)>(8);

	public override void GetTextures(IEntity entity, Action<Texture2D, Texture2D> callback)
	{
		SteamId steamId = GetSteamId(entity);
		if (TextureCache.TryGetValue(steamId.Value, out var value))
		{
			callback(value.Item1, value.Item2);
			return;
		}
		LoadSteamAvatar(steamId, delegate(Image image)
		{
			if (image.IsValid())
			{
				Vector2I offset = new Vector2I(OffsetX, 1024 - image.GetWidth() - OffsetY);
				ImageTexture imageTexture = CreateTextureWithOffset(image, TargetSize, offset);
				ImageTexture imageTexture2 = CreateMaskWithOffset(image, TargetSize, offset);
				TextureCache[steamId.Value] = (imageTexture, imageTexture2);
				callback(imageTexture, imageTexture2);
			}
		});
	}

	private void LoadSteamAvatar(SteamId steamId, Action<Image> onComplete)
	{
		if (!AvatarCache.TryGetValue(steamId.Value, out var value))
		{
			Steam.GetUserAvatar(steamId, delegate(Image image)
			{
				if (image.IsValid())
				{
					AvatarCache[steamId.Value] = image;
				}
				onComplete?.Invoke(image);
			});
		}
		else
		{
			onComplete?.Invoke(value);
		}
	}

	private static ImageTexture CreateTexture(Image source)
	{
		return ImageTexture.CreateFromImage(source);
	}

	private static ImageTexture CreateTextureWithOffset(Image smallImage, int targetSize = 1024, Vector2I offset = default(Vector2I))
	{
		smallImage.Convert(Image.Format.Rgba8);
		int width = smallImage.GetWidth();
		int height = smallImage.GetHeight();
		Image image = Image.CreateEmpty(targetSize, targetSize, useMipmaps: false, Image.Format.Rgba8);
		image.Fill(Colors.Transparent);
		if (offset == default(Vector2I))
		{
			offset = new Vector2I(0, targetSize - height);
		}
		image.BlitRect(smallImage, new Rect2I(0, 0, width, height), offset);
		return ImageTexture.CreateFromImage(image);
	}

	private static ImageTexture CreateMaskWithOffset(Image smallImage, int targetSize = 1024, Vector2I offset = default(Vector2I))
	{
		smallImage.Convert(Image.Format.Rgba8);
		int width = smallImage.GetWidth();
		int height = smallImage.GetHeight();
		Image image = Image.CreateEmpty(targetSize, targetSize, useMipmaps: false, Image.Format.R8);
		image.Fill(Colors.Black);
		if (offset == default(Vector2I))
		{
			offset = new Vector2I(0, targetSize - height);
		}
		for (int i = 0; i < height; i++)
		{
			for (int j = 0; j < width; j++)
			{
				float a = smallImage.GetPixel(j, i).A;
				image.SetPixel(j + offset.X, i + offset.Y, new Color(a, 0f, 0f));
			}
		}
		return ImageTexture.CreateFromImage(image);
	}

	private SteamId GetSteamId(IEntity entity)
	{
		try
		{
			NetworkComponent networkComponent = entity.NetworkComponent;
			if (!networkComponent.IsValid())
			{
				return Steam.UserId;
			}
			if (Network.LobbyManager.GetMemberByIndex(networkComponent.OwnerIndex) is SteamNetworkLobbyMember { UserId: var userId })
			{
				return userId;
			}
		}
		catch
		{
		}
		return Steam.UserId;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(3)
		{
			new MethodInfo(MethodName.CreateTexture, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("ImageTexture"), exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "source", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Image"), exported: false)
			}, null),
			new MethodInfo(MethodName.CreateTextureWithOffset, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("ImageTexture"), exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "smallImage", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Image"), exported: false),
				new PropertyInfo(Variant.Type.Int, "targetSize", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector2I, "offset", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.CreateMaskWithOffset, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("ImageTexture"), exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "smallImage", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Image"), exported: false),
				new PropertyInfo(Variant.Type.Int, "targetSize", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector2I, "offset", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.CreateTexture && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<ImageTexture>(CreateTexture(VariantUtils.ConvertTo<Image>(in args[0])));
			return true;
		}
		if (method == MethodName.CreateTextureWithOffset && args.Count == 3)
		{
			ret = VariantUtils.CreateFrom<ImageTexture>(CreateTextureWithOffset(VariantUtils.ConvertTo<Image>(in args[0]), VariantUtils.ConvertTo<int>(in args[1]), VariantUtils.ConvertTo<Vector2I>(in args[2])));
			return true;
		}
		if (method == MethodName.CreateMaskWithOffset && args.Count == 3)
		{
			ret = VariantUtils.CreateFrom<ImageTexture>(CreateMaskWithOffset(VariantUtils.ConvertTo<Image>(in args[0]), VariantUtils.ConvertTo<int>(in args[1]), VariantUtils.ConvertTo<Vector2I>(in args[2])));
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool InvokeGodotClassStaticMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.CreateTexture && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<ImageTexture>(CreateTexture(VariantUtils.ConvertTo<Image>(in args[0])));
			return true;
		}
		if (method == MethodName.CreateTextureWithOffset && args.Count == 3)
		{
			ret = VariantUtils.CreateFrom<ImageTexture>(CreateTextureWithOffset(VariantUtils.ConvertTo<Image>(in args[0]), VariantUtils.ConvertTo<int>(in args[1]), VariantUtils.ConvertTo<Vector2I>(in args[2])));
			return true;
		}
		if (method == MethodName.CreateMaskWithOffset && args.Count == 3)
		{
			ret = VariantUtils.CreateFrom<ImageTexture>(CreateMaskWithOffset(VariantUtils.ConvertTo<Image>(in args[0]), VariantUtils.ConvertTo<int>(in args[1]), VariantUtils.ConvertTo<Vector2I>(in args[2])));
			return true;
		}
		ret = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName.CreateTexture)
		{
			return true;
		}
		if (method == MethodName.CreateTextureWithOffset)
		{
			return true;
		}
		if (method == MethodName.CreateMaskWithOffset)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.TargetSize)
		{
			TargetSize = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.OffsetX)
		{
			OffsetX = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.OffsetY)
		{
			OffsetY = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.TargetSize)
		{
			value = VariantUtils.CreateFrom(in TargetSize);
			return true;
		}
		if (name == PropertyName.OffsetX)
		{
			value = VariantUtils.CreateFrom(in OffsetX);
			return true;
		}
		if (name == PropertyName.OffsetY)
		{
			value = VariantUtils.CreateFrom(in OffsetY);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Nil, "Avatar", PropertyHint.None, "", PropertyUsageFlags.Group, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.TargetSize, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.OffsetX, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.OffsetY, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.TargetSize, Variant.From(in TargetSize));
		info.AddProperty(PropertyName.OffsetX, Variant.From(in OffsetX));
		info.AddProperty(PropertyName.OffsetY, Variant.From(in OffsetY));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.TargetSize, out var value))
		{
			TargetSize = value.As<int>();
		}
		if (info.TryGetProperty(PropertyName.OffsetX, out var value2))
		{
			OffsetX = value2.As<int>();
		}
		if (info.TryGetProperty(PropertyName.OffsetY, out var value3))
		{
			OffsetY = value3.As<int>();
		}
	}
}
