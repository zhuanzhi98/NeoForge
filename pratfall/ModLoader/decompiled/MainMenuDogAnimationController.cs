using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/ui/main_menu/MainMenuDogAnimationController.cs")]
public class MainMenuDogAnimationController : Node
{
	public new class MethodName : Node.MethodName
	{
		public new static readonly StringName _EnterTree = "_EnterTree";

		public new static readonly StringName _ExitTree = "_ExitTree";

		public static readonly StringName OnGuiFocusChanged = "OnGuiFocusChanged";

		public new static readonly StringName _Process = "_Process";

		public static readonly StringName PlayDogAnimation = "PlayDogAnimation";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName HostButton = "HostButton";

		public static readonly StringName LocalButton = "LocalButton";

		public static readonly StringName QuitButton = "QuitButton";

		public static readonly StringName PetControl = "PetControl";

		public static readonly StringName PetIcon = "PetIcon";

		public static readonly StringName PetDistance = "PetDistance";

		public static readonly StringName _lastDogAnimationState = "_lastDogAnimationState";

		public static readonly StringName _lastControllerPetPosition = "_lastControllerPetPosition";

		public static readonly StringName _petAmount = "_petAmount";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public Button HostButton;

	[Export(PropertyHint.None, "")]
	public Button LocalButton;

	[Export(PropertyHint.None, "")]
	public Button QuitButton;

	[Export(PropertyHint.None, "")]
	public Control PetControl;

	[Export(PropertyHint.None, "")]
	public Control PetIcon;

	[Export(PropertyHint.None, "")]
	public float PetDistance = 300f;

	private DogAnimationState _lastDogAnimationState;

	private Vector2 _lastControllerPetPosition;

	private float _petAmount;

	public override void _EnterTree()
	{
		base._EnterTree();
		GetViewport().GuiFocusChanged += OnGuiFocusChanged;
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		GetViewport().GuiFocusChanged -= OnGuiFocusChanged;
	}

	private void OnGuiFocusChanged(Control node)
	{
		if (InputManager.LastInputType == InputType.Gamepad)
		{
			if (node == HostButton || node == LocalButton)
			{
				PlayDogAnimation(DogAnimationState.Happy);
			}
			else if (node == QuitButton)
			{
				PlayDogAnimation(DogAnimationState.Sad);
			}
			else
			{
				PlayDogAnimation(DogAnimationState.Idle);
			}
		}
	}

	public override void _Process(double delta)
	{
		base._Process(delta);
		if (InputManager.LastInputType == InputType.Gamepad)
		{
			Vector2 vector = Input.GetVector(InputActions.LookLeft, InputActions.LookRight, InputActions.LookUp, InputActions.LookDown);
			if (!vector.IsEqualApprox(_lastControllerPetPosition))
			{
				_lastControllerPetPosition = vector;
				PetIcon.Visible = true;
				Control parentControl = PetIcon.GetParentControl();
				PetIcon.Position = vector * PetDistance + parentControl.Size * 0.5f - PetIcon.PivotOffsetRatio * PetIcon.Size;
				_petAmount = 1000f;
			}
		}
		if (_petAmount > 0.01f)
		{
			_petAmount *= 0.9f;
			PetIcon.Visible = _petAmount > 0.01f;
		}
		else
		{
			PetIcon.Visible = false;
		}
		if (InputManager.LastInputType != InputType.Gamepad)
		{
			Vector2 mousePosition = GetViewport().GetMousePosition();
			if (HostButton.GetGlobalRect().HasPoint(mousePosition) || LocalButton.GetGlobalRect().HasPoint(mousePosition))
			{
				PlayDogAnimation(DogAnimationState.Happy);
			}
			else if (QuitButton.GetGlobalRect().HasPoint(mousePosition))
			{
				PlayDogAnimation(DogAnimationState.Sad);
			}
			else if (PetControl.GetGlobalRect().HasPoint(mousePosition))
			{
				PlayDogAnimation(DogAnimationState.Pet);
			}
			else
			{
				PlayDogAnimation(DogAnimationState.Idle);
			}
		}
	}

	private void PlayDogAnimation(DogAnimationState state)
	{
		if (MenuDogAnimationsComponent.Instance.IsValid() && _lastDogAnimationState != state)
		{
			_lastDogAnimationState = state;
			MenuDogAnimationsComponent.Instance.PlayAnimation(state);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(5)
		{
			new MethodInfo(MethodName._EnterTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._ExitTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnGuiFocusChanged, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "node", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false)
			}, null),
			new MethodInfo(MethodName._Process, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.PlayDogAnimation, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "state", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName._EnterTree && args.Count == 0)
		{
			_EnterTree();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._ExitTree && args.Count == 0)
		{
			_ExitTree();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnGuiFocusChanged && args.Count == 1)
		{
			OnGuiFocusChanged(VariantUtils.ConvertTo<Control>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._Process && args.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.PlayDogAnimation && args.Count == 1)
		{
			PlayDogAnimation(VariantUtils.ConvertTo<DogAnimationState>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName._EnterTree)
		{
			return true;
		}
		if (method == MethodName._ExitTree)
		{
			return true;
		}
		if (method == MethodName.OnGuiFocusChanged)
		{
			return true;
		}
		if (method == MethodName._Process)
		{
			return true;
		}
		if (method == MethodName.PlayDogAnimation)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.HostButton)
		{
			HostButton = VariantUtils.ConvertTo<Button>(in value);
			return true;
		}
		if (name == PropertyName.LocalButton)
		{
			LocalButton = VariantUtils.ConvertTo<Button>(in value);
			return true;
		}
		if (name == PropertyName.QuitButton)
		{
			QuitButton = VariantUtils.ConvertTo<Button>(in value);
			return true;
		}
		if (name == PropertyName.PetControl)
		{
			PetControl = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.PetIcon)
		{
			PetIcon = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.PetDistance)
		{
			PetDistance = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._lastDogAnimationState)
		{
			_lastDogAnimationState = VariantUtils.ConvertTo<DogAnimationState>(in value);
			return true;
		}
		if (name == PropertyName._lastControllerPetPosition)
		{
			_lastControllerPetPosition = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == PropertyName._petAmount)
		{
			_petAmount = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.HostButton)
		{
			value = VariantUtils.CreateFrom(in HostButton);
			return true;
		}
		if (name == PropertyName.LocalButton)
		{
			value = VariantUtils.CreateFrom(in LocalButton);
			return true;
		}
		if (name == PropertyName.QuitButton)
		{
			value = VariantUtils.CreateFrom(in QuitButton);
			return true;
		}
		if (name == PropertyName.PetControl)
		{
			value = VariantUtils.CreateFrom(in PetControl);
			return true;
		}
		if (name == PropertyName.PetIcon)
		{
			value = VariantUtils.CreateFrom(in PetIcon);
			return true;
		}
		if (name == PropertyName.PetDistance)
		{
			value = VariantUtils.CreateFrom(in PetDistance);
			return true;
		}
		if (name == PropertyName._lastDogAnimationState)
		{
			value = VariantUtils.CreateFrom(in _lastDogAnimationState);
			return true;
		}
		if (name == PropertyName._lastControllerPetPosition)
		{
			value = VariantUtils.CreateFrom(in _lastControllerPetPosition);
			return true;
		}
		if (name == PropertyName._petAmount)
		{
			value = VariantUtils.CreateFrom(in _petAmount);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.HostButton, PropertyHint.NodeType, "Button", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.LocalButton, PropertyHint.NodeType, "Button", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.QuitButton, PropertyHint.NodeType, "Button", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.PetControl, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.PetIcon, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.PetDistance, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName._lastDogAnimationState, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, PropertyName._lastControllerPetPosition, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._petAmount, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.HostButton, Variant.From(in HostButton));
		info.AddProperty(PropertyName.LocalButton, Variant.From(in LocalButton));
		info.AddProperty(PropertyName.QuitButton, Variant.From(in QuitButton));
		info.AddProperty(PropertyName.PetControl, Variant.From(in PetControl));
		info.AddProperty(PropertyName.PetIcon, Variant.From(in PetIcon));
		info.AddProperty(PropertyName.PetDistance, Variant.From(in PetDistance));
		info.AddProperty(PropertyName._lastDogAnimationState, Variant.From(in _lastDogAnimationState));
		info.AddProperty(PropertyName._lastControllerPetPosition, Variant.From(in _lastControllerPetPosition));
		info.AddProperty(PropertyName._petAmount, Variant.From(in _petAmount));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.HostButton, out var value))
		{
			HostButton = value.As<Button>();
		}
		if (info.TryGetProperty(PropertyName.LocalButton, out var value2))
		{
			LocalButton = value2.As<Button>();
		}
		if (info.TryGetProperty(PropertyName.QuitButton, out var value3))
		{
			QuitButton = value3.As<Button>();
		}
		if (info.TryGetProperty(PropertyName.PetControl, out var value4))
		{
			PetControl = value4.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.PetIcon, out var value5))
		{
			PetIcon = value5.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.PetDistance, out var value6))
		{
			PetDistance = value6.As<float>();
		}
		if (info.TryGetProperty(PropertyName._lastDogAnimationState, out var value7))
		{
			_lastDogAnimationState = value7.As<DogAnimationState>();
		}
		if (info.TryGetProperty(PropertyName._lastControllerPetPosition, out var value8))
		{
			_lastControllerPetPosition = value8.As<Vector2>();
		}
		if (info.TryGetProperty(PropertyName._petAmount, out var value9))
		{
			_petAmount = value9.As<float>();
		}
	}
}
