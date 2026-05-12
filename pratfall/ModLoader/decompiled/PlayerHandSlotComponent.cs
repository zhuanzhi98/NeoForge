using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/PlayerHandSlotComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class PlayerHandSlotComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName SetCurrentSlot = "SetCurrentSlot";

		public static readonly StringName InternalSetCurrentSlot = "InternalSetCurrentSlot";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName IsEmpty = "IsEmpty";

		public static readonly StringName Slots = "Slots";

		public static readonly StringName EmptySlot = "EmptySlot";

		public static readonly StringName PickaxeSlot = "PickaxeSlot";

		public static readonly StringName HornSlot = "HornSlot";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public Node3D[] Slots;

	[Export(PropertyHint.None, "")]
	public int EmptySlot = -1;

	[Export(PropertyHint.None, "")]
	public int PickaxeSlot;

	[Export(PropertyHint.None, "")]
	public int HornSlot = 1;

	private NetworkVarInt _currentSelectedSlot = new NetworkVarInt(-1);

	private IEntity __internalEntity;

	public bool IsEmpty => _currentSelectedSlot.Value == EmptySlot;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_currentSelectedSlot);
		_currentSelectedSlot.OnValueChanged += delegate(int i)
		{
			InternalSetCurrentSlot(i);
		};
	}

	public void SetCurrentSlot(int slot)
	{
		_currentSelectedSlot.Value = slot;
	}

	private void InternalSetCurrentSlot(int slot)
	{
		for (int i = 0; i < Slots.Length; i++)
		{
			if (Slots[i].IsValid())
			{
				Slots[i].Visible = i == slot;
			}
		}
		Entity.PlayerAnimationComponent.SetHoldingPickaxeOrHorn(slot != EmptySlot);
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
			new MethodInfo(MethodName.OnReady, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SetCurrentSlot, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "slot", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.InternalSetCurrentSlot, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "slot", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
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
		if (method == MethodName.OnReady && args.Count == 0)
		{
			OnReady();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetCurrentSlot && args.Count == 1)
		{
			SetCurrentSlot(VariantUtils.ConvertTo<int>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.InternalSetCurrentSlot && args.Count == 1)
		{
			InternalSetCurrentSlot(VariantUtils.ConvertTo<int>(in args[0]));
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
		if (method == MethodName.SetCurrentSlot)
		{
			return true;
		}
		if (method == MethodName.InternalSetCurrentSlot)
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
		if (name == PropertyName.Slots)
		{
			Slots = VariantUtils.ConvertToSystemArrayOfGodotObject<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.EmptySlot)
		{
			EmptySlot = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.PickaxeSlot)
		{
			PickaxeSlot = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.HornSlot)
		{
			HornSlot = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.IsEmpty)
		{
			value = VariantUtils.CreateFrom<bool>(IsEmpty);
			return true;
		}
		if (name == PropertyName.Slots)
		{
			GodotObject[] slots = Slots;
			value = VariantUtils.CreateFromSystemArrayOfGodotObject(slots);
			return true;
		}
		if (name == PropertyName.EmptySlot)
		{
			value = VariantUtils.CreateFrom(in EmptySlot);
			return true;
		}
		if (name == PropertyName.PickaxeSlot)
		{
			value = VariantUtils.CreateFrom(in PickaxeSlot);
			return true;
		}
		if (name == PropertyName.HornSlot)
		{
			value = VariantUtils.CreateFrom(in HornSlot);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Array, PropertyName.Slots, PropertyHint.TypeString, "24/34:Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.EmptySlot, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.PickaxeSlot, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.HornSlot, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.IsEmpty, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		StringName slots = PropertyName.Slots;
		GodotObject[] slots2 = Slots;
		info.AddProperty(slots, Variant.CreateFrom(slots2));
		info.AddProperty(PropertyName.EmptySlot, Variant.From(in EmptySlot));
		info.AddProperty(PropertyName.PickaxeSlot, Variant.From(in PickaxeSlot));
		info.AddProperty(PropertyName.HornSlot, Variant.From(in HornSlot));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Slots, out var value))
		{
			Slots = value.AsGodotObjectArray<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.EmptySlot, out var value2))
		{
			EmptySlot = value2.As<int>();
		}
		if (info.TryGetProperty(PropertyName.PickaxeSlot, out var value3))
		{
			PickaxeSlot = value3.As<int>();
		}
		if (info.TryGetProperty(PropertyName.HornSlot, out var value4))
		{
			HornSlot = value4.As<int>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.PlayerHandSlotComponent;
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
