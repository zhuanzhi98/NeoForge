using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/GamemodeSignComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class GamemodeSignComponent : Node3D, IComponent, ILifecycleHandler
{
	public new class MethodName : Node3D.MethodName
	{
		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName OnGameModeChanged = "OnGameModeChanged";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node3D.PropertyName
	{
		public static readonly StringName ModeText = "ModeText";

		public static readonly StringName ModeIcon = "ModeIcon";

		public static readonly StringName StandardIcon = "StandardIcon";

		public static readonly StringName CustomIcon = "CustomIcon";

		public static readonly StringName ChallengeIcon = "ChallengeIcon";

		public static readonly StringName Nodes = "Nodes";

		public static readonly StringName Colliders = "Colliders";
	}

	public new class SignalName : Node3D.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public Label3D ModeText;

	[Export(PropertyHint.None, "")]
	public Sprite3D ModeIcon;

	[Export(PropertyHint.None, "")]
	public Texture2D StandardIcon;

	[Export(PropertyHint.None, "")]
	public Texture2D CustomIcon;

	[Export(PropertyHint.None, "")]
	public Texture2D ChallengeIcon;

	[Export(PropertyHint.None, "")]
	public Node3D[] Nodes;

	[Export(PropertyHint.None, "")]
	public CollisionShape3D[] Colliders;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		GameModeManager.OnGameModeChanged = (Action<byte>)Delegate.Combine(GameModeManager.OnGameModeChanged, new Action<byte>(OnGameModeChanged));
		if (GameModeManager.Instance.IsValid())
		{
			OnGameModeChanged((byte)GameModeManager.Instance.GetCurrentModeIndex());
		}
	}

	public void OnDestroy()
	{
		GameModeManager.OnGameModeChanged = (Action<byte>)Delegate.Remove(GameModeManager.OnGameModeChanged, new Action<byte>(OnGameModeChanged));
	}

	private void OnGameModeChanged(byte index)
	{
		GameModeBaseConfig mode = GameModeManager.Instance.GetMode(index);
		if (mode.IsValid())
		{
			ModeText.Text = mode.GetLocalizedName();
			if (mode.ModeType == GameModeType.Speedrun)
			{
				ModeIcon.Texture = ChallengeIcon;
			}
			else if (mode.ModeType == GameModeType.Custom)
			{
				ModeIcon.Texture = CustomIcon;
			}
			else
			{
				ModeIcon.Texture = StandardIcon;
			}
		}
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(4)
		{
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnGameModeChanged, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "index", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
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
		if (method == MethodName.OnGameModeChanged && args.Count == 1)
		{
			OnGameModeChanged(VariantUtils.ConvertTo<byte>(in args[0]));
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
		if (method == MethodName.OnGameModeChanged)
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
		if (name == PropertyName.ModeText)
		{
			ModeText = VariantUtils.ConvertTo<Label3D>(in value);
			return true;
		}
		if (name == PropertyName.ModeIcon)
		{
			ModeIcon = VariantUtils.ConvertTo<Sprite3D>(in value);
			return true;
		}
		if (name == PropertyName.StandardIcon)
		{
			StandardIcon = VariantUtils.ConvertTo<Texture2D>(in value);
			return true;
		}
		if (name == PropertyName.CustomIcon)
		{
			CustomIcon = VariantUtils.ConvertTo<Texture2D>(in value);
			return true;
		}
		if (name == PropertyName.ChallengeIcon)
		{
			ChallengeIcon = VariantUtils.ConvertTo<Texture2D>(in value);
			return true;
		}
		if (name == PropertyName.Nodes)
		{
			Nodes = VariantUtils.ConvertToSystemArrayOfGodotObject<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.Colliders)
		{
			Colliders = VariantUtils.ConvertToSystemArrayOfGodotObject<CollisionShape3D>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.ModeText)
		{
			value = VariantUtils.CreateFrom(in ModeText);
			return true;
		}
		if (name == PropertyName.ModeIcon)
		{
			value = VariantUtils.CreateFrom(in ModeIcon);
			return true;
		}
		if (name == PropertyName.StandardIcon)
		{
			value = VariantUtils.CreateFrom(in StandardIcon);
			return true;
		}
		if (name == PropertyName.CustomIcon)
		{
			value = VariantUtils.CreateFrom(in CustomIcon);
			return true;
		}
		if (name == PropertyName.ChallengeIcon)
		{
			value = VariantUtils.CreateFrom(in ChallengeIcon);
			return true;
		}
		if (name == PropertyName.Nodes)
		{
			GodotObject[] nodes = Nodes;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(nodes);
			return true;
		}
		if (name == PropertyName.Colliders)
		{
			GodotObject[] nodes = Colliders;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(nodes);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.ModeText, PropertyHint.NodeType, "Label3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ModeIcon, PropertyHint.NodeType, "Sprite3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.StandardIcon, PropertyHint.ResourceType, "Texture2D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.CustomIcon, PropertyHint.ResourceType, "Texture2D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ChallengeIcon, PropertyHint.ResourceType, "Texture2D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Array, PropertyName.Nodes, PropertyHint.TypeString, "24/34:Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Array, PropertyName.Colliders, PropertyHint.TypeString, "24/34:CollisionShape3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.ModeText, Variant.From(in ModeText));
		info.AddProperty(PropertyName.ModeIcon, Variant.From(in ModeIcon));
		info.AddProperty(PropertyName.StandardIcon, Variant.From(in StandardIcon));
		info.AddProperty(PropertyName.CustomIcon, Variant.From(in CustomIcon));
		info.AddProperty(PropertyName.ChallengeIcon, Variant.From(in ChallengeIcon));
		StringName nodes = PropertyName.Nodes;
		GodotObject[] nodes2 = Nodes;
		info.AddProperty(nodes, Variant.CreateFrom(nodes2));
		StringName colliders = PropertyName.Colliders;
		nodes2 = Colliders;
		info.AddProperty(colliders, Variant.CreateFrom(nodes2));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.ModeText, out var value))
		{
			ModeText = value.As<Label3D>();
		}
		if (info.TryGetProperty(PropertyName.ModeIcon, out var value2))
		{
			ModeIcon = value2.As<Sprite3D>();
		}
		if (info.TryGetProperty(PropertyName.StandardIcon, out var value3))
		{
			StandardIcon = value3.As<Texture2D>();
		}
		if (info.TryGetProperty(PropertyName.CustomIcon, out var value4))
		{
			CustomIcon = value4.As<Texture2D>();
		}
		if (info.TryGetProperty(PropertyName.ChallengeIcon, out var value5))
		{
			ChallengeIcon = value5.As<Texture2D>();
		}
		if (info.TryGetProperty(PropertyName.Nodes, out var value6))
		{
			Nodes = value6.AsGodotObjectArray<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.Colliders, out var value7))
		{
			Colliders = value7.AsGodotObjectArray<CollisionShape3D>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.GamemodeSignComponent;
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
