using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/MenuDogAnimationsComponent.cs")]
public class MenuDogAnimationsComponent : Node3D, ILifecycleHandler
{
	public new class MethodName : Node3D.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnUpdate = "OnUpdate";

		public static readonly StringName PlayAnimation = "PlayAnimation";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node3D.PropertyName
	{
		public static readonly StringName DogAnimationTree = "DogAnimationTree";

		public static readonly StringName HeartParticles = "HeartParticles";

		public static readonly StringName LookAtMousePosition = "LookAtMousePosition";

		public static readonly StringName SwitchedToHappySound = "SwitchedToHappySound";

		public static readonly StringName HappySoundCooldown = "HappySoundCooldown";

		public static readonly StringName HappyAudioPlayer = "HappyAudioPlayer";

		public static readonly StringName SadAudioPlayer = "SadAudioPlayer";

		public static readonly StringName PetAudioPlayer = "PetAudioPlayer";

		public static readonly StringName _lastMousePosition = "_lastMousePosition";

		public static readonly StringName _lastControllerPetPosition = "_lastControllerPetPosition";

		public static readonly StringName _lastDogAnimationState = "_lastDogAnimationState";

		public static readonly StringName _lastNotPetAnimation = "_lastNotPetAnimation";

		public static readonly StringName _mouseVelocity = "_mouseVelocity";

		public static readonly StringName _lastHappySoundPlayTime = "_lastHappySoundPlayTime";
	}

	public new class SignalName : Node3D.SignalName
	{
	}

	public static MenuDogAnimationsComponent Instance;

	[Export(PropertyHint.None, "")]
	public AnimationTree DogAnimationTree;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D HeartParticles;

	[Export(PropertyHint.None, "")]
	public LookAtMousePositionComponent LookAtMousePosition;

	[Export(PropertyHint.None, "")]
	public AudioClip SwitchedToHappySound;

	[Export(PropertyHint.None, "")]
	public float HappySoundCooldown = 1f;

	[Export(PropertyHint.None, "")]
	public AudioStreamPlayer HappyAudioPlayer;

	[Export(PropertyHint.None, "")]
	public AudioStreamPlayer SadAudioPlayer;

	[Export(PropertyHint.None, "")]
	public AudioStreamPlayer PetAudioPlayer;

	private static readonly StringName Condition_Idle = new StringName("parameters/conditions/idle");

	private static readonly StringName Condition_Happy = new StringName("parameters/conditions/happy");

	private static readonly StringName Condition_Sad = new StringName("parameters/conditions/sad");

	private static readonly StringName Condition_Pet = new StringName("parameters/conditions/pet");

	private Vector2 _lastMousePosition = Vector2.Zero;

	private Vector2 _lastControllerPetPosition = Vector2.Zero;

	private DogAnimationState _lastDogAnimationState;

	private DogAnimationState _lastNotPetAnimation;

	private float _mouseVelocity;

	private double _lastHappySoundPlayTime;

	public void OnReady()
	{
		Instance = this;
	}

	public void OnStart()
	{
		PlayAnimation(DogAnimationState.Idle);
	}

	public void OnUpdate(double delta)
	{
		Vector2 vector = Input.GetVector(InputActions.LookLeft, InputActions.LookRight, InputActions.LookUp, InputActions.LookDown);
		bool flag = false;
		if (!vector.IsEqualApprox(_lastControllerPetPosition))
		{
			_lastControllerPetPosition = vector;
			_mouseVelocity = 10000f;
			PlayAnimation(DogAnimationState.Pet);
			flag = true;
		}
		Vector2 mousePosition = GetViewport().GetMousePosition();
		if (_lastDogAnimationState == DogAnimationState.Pet && !mousePosition.IsEqualApprox(_lastMousePosition) && delta > 0.0)
		{
			_mouseVelocity += (float)((double)(_lastMousePosition - mousePosition).Length() / delta);
			_lastMousePosition = mousePosition;
		}
		else if (!flag)
		{
			_mouseVelocity *= 0.9f;
		}
		if (_mouseVelocity > 0.01f)
		{
			HeartParticles.Emitting = true;
			LookAtMousePosition.LookForward = InputManager.LastInputType == InputType.Gamepad;
			return;
		}
		HeartParticles.Emitting = false;
		LookAtMousePosition.LookForward = false;
		if (_lastDogAnimationState == DogAnimationState.Pet && InputManager.LastInputType == InputType.Gamepad)
		{
			PlayAnimation(_lastNotPetAnimation);
		}
	}

	public void PlayAnimation(DogAnimationState state)
	{
		if (_lastDogAnimationState != state)
		{
			_lastDogAnimationState = state;
			if (state == DogAnimationState.Happy && (double)Time.GetTicksMsec() - _lastHappySoundPlayTime > (double)(HappySoundCooldown * 1000f))
			{
				_lastHappySoundPlayTime = Time.GetTicksMsec();
				SwitchedToHappySound.Play();
			}
		}
		if ((state == DogAnimationState.Happy) & !HappyAudioPlayer.IsPlaying())
		{
			HappyAudioPlayer.Play();
		}
		if ((state != DogAnimationState.Happy) & HappyAudioPlayer.IsPlaying())
		{
			HappyAudioPlayer.Stop();
		}
		if ((state == DogAnimationState.Sad) & !SadAudioPlayer.IsPlaying())
		{
			SadAudioPlayer.Play();
		}
		if ((state != DogAnimationState.Sad) & SadAudioPlayer.IsPlaying())
		{
			SadAudioPlayer.Stop();
		}
		if (state == DogAnimationState.Pet && !PetAudioPlayer.IsPlaying())
		{
			PetAudioPlayer.Play();
		}
		if (state != DogAnimationState.Pet && PetAudioPlayer.IsPlaying())
		{
			PetAudioPlayer.Stop();
		}
		if (state != DogAnimationState.Pet)
		{
			_lastNotPetAnimation = state;
		}
		if (DogAnimationTree.IsValid())
		{
			DogAnimationTree.Set(Condition_Idle, state == DogAnimationState.Idle);
			DogAnimationTree.Set(Condition_Happy, state == DogAnimationState.Happy);
			DogAnimationTree.Set(Condition_Sad, state == DogAnimationState.Sad);
			DogAnimationTree.Set(Condition_Pet, state == DogAnimationState.Pet);
		}
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(5)
		{
			new MethodInfo(MethodName.OnReady, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.PlayAnimation, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "state", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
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
		if (method == MethodName.OnStart && args.Count == 0)
		{
			OnStart();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnUpdate && args.Count == 1)
		{
			OnUpdate(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.PlayAnimation && args.Count == 1)
		{
			PlayAnimation(VariantUtils.ConvertTo<DogAnimationState>(in args[0]));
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
		if (method == MethodName.OnStart)
		{
			return true;
		}
		if (method == MethodName.OnUpdate)
		{
			return true;
		}
		if (method == MethodName.PlayAnimation)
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
		if (name == PropertyName.DogAnimationTree)
		{
			DogAnimationTree = VariantUtils.ConvertTo<AnimationTree>(in value);
			return true;
		}
		if (name == PropertyName.HeartParticles)
		{
			HeartParticles = VariantUtils.ConvertTo<GpuParticles3D>(in value);
			return true;
		}
		if (name == PropertyName.LookAtMousePosition)
		{
			LookAtMousePosition = VariantUtils.ConvertTo<LookAtMousePositionComponent>(in value);
			return true;
		}
		if (name == PropertyName.SwitchedToHappySound)
		{
			SwitchedToHappySound = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.HappySoundCooldown)
		{
			HappySoundCooldown = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.HappyAudioPlayer)
		{
			HappyAudioPlayer = VariantUtils.ConvertTo<AudioStreamPlayer>(in value);
			return true;
		}
		if (name == PropertyName.SadAudioPlayer)
		{
			SadAudioPlayer = VariantUtils.ConvertTo<AudioStreamPlayer>(in value);
			return true;
		}
		if (name == PropertyName.PetAudioPlayer)
		{
			PetAudioPlayer = VariantUtils.ConvertTo<AudioStreamPlayer>(in value);
			return true;
		}
		if (name == PropertyName._lastMousePosition)
		{
			_lastMousePosition = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == PropertyName._lastControllerPetPosition)
		{
			_lastControllerPetPosition = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == PropertyName._lastDogAnimationState)
		{
			_lastDogAnimationState = VariantUtils.ConvertTo<DogAnimationState>(in value);
			return true;
		}
		if (name == PropertyName._lastNotPetAnimation)
		{
			_lastNotPetAnimation = VariantUtils.ConvertTo<DogAnimationState>(in value);
			return true;
		}
		if (name == PropertyName._mouseVelocity)
		{
			_mouseVelocity = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._lastHappySoundPlayTime)
		{
			_lastHappySoundPlayTime = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.DogAnimationTree)
		{
			value = VariantUtils.CreateFrom(in DogAnimationTree);
			return true;
		}
		if (name == PropertyName.HeartParticles)
		{
			value = VariantUtils.CreateFrom(in HeartParticles);
			return true;
		}
		if (name == PropertyName.LookAtMousePosition)
		{
			value = VariantUtils.CreateFrom(in LookAtMousePosition);
			return true;
		}
		if (name == PropertyName.SwitchedToHappySound)
		{
			value = VariantUtils.CreateFrom(in SwitchedToHappySound);
			return true;
		}
		if (name == PropertyName.HappySoundCooldown)
		{
			value = VariantUtils.CreateFrom(in HappySoundCooldown);
			return true;
		}
		if (name == PropertyName.HappyAudioPlayer)
		{
			value = VariantUtils.CreateFrom(in HappyAudioPlayer);
			return true;
		}
		if (name == PropertyName.SadAudioPlayer)
		{
			value = VariantUtils.CreateFrom(in SadAudioPlayer);
			return true;
		}
		if (name == PropertyName.PetAudioPlayer)
		{
			value = VariantUtils.CreateFrom(in PetAudioPlayer);
			return true;
		}
		if (name == PropertyName._lastMousePosition)
		{
			value = VariantUtils.CreateFrom(in _lastMousePosition);
			return true;
		}
		if (name == PropertyName._lastControllerPetPosition)
		{
			value = VariantUtils.CreateFrom(in _lastControllerPetPosition);
			return true;
		}
		if (name == PropertyName._lastDogAnimationState)
		{
			value = VariantUtils.CreateFrom(in _lastDogAnimationState);
			return true;
		}
		if (name == PropertyName._lastNotPetAnimation)
		{
			value = VariantUtils.CreateFrom(in _lastNotPetAnimation);
			return true;
		}
		if (name == PropertyName._mouseVelocity)
		{
			value = VariantUtils.CreateFrom(in _mouseVelocity);
			return true;
		}
		if (name == PropertyName._lastHappySoundPlayTime)
		{
			value = VariantUtils.CreateFrom(in _lastHappySoundPlayTime);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.DogAnimationTree, PropertyHint.NodeType, "AnimationTree", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.HeartParticles, PropertyHint.NodeType, "GPUParticles3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.LookAtMousePosition, PropertyHint.NodeType, "LookAtMousePositionComponent", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.SwitchedToHappySound, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.HappySoundCooldown, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.HappyAudioPlayer, PropertyHint.NodeType, "AudioStreamPlayer", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.SadAudioPlayer, PropertyHint.NodeType, "AudioStreamPlayer", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.PetAudioPlayer, PropertyHint.NodeType, "AudioStreamPlayer", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Vector2, PropertyName._lastMousePosition, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, PropertyName._lastControllerPetPosition, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName._lastDogAnimationState, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName._lastNotPetAnimation, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._mouseVelocity, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._lastHappySoundPlayTime, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.DogAnimationTree, Variant.From(in DogAnimationTree));
		info.AddProperty(PropertyName.HeartParticles, Variant.From(in HeartParticles));
		info.AddProperty(PropertyName.LookAtMousePosition, Variant.From(in LookAtMousePosition));
		info.AddProperty(PropertyName.SwitchedToHappySound, Variant.From(in SwitchedToHappySound));
		info.AddProperty(PropertyName.HappySoundCooldown, Variant.From(in HappySoundCooldown));
		info.AddProperty(PropertyName.HappyAudioPlayer, Variant.From(in HappyAudioPlayer));
		info.AddProperty(PropertyName.SadAudioPlayer, Variant.From(in SadAudioPlayer));
		info.AddProperty(PropertyName.PetAudioPlayer, Variant.From(in PetAudioPlayer));
		info.AddProperty(PropertyName._lastMousePosition, Variant.From(in _lastMousePosition));
		info.AddProperty(PropertyName._lastControllerPetPosition, Variant.From(in _lastControllerPetPosition));
		info.AddProperty(PropertyName._lastDogAnimationState, Variant.From(in _lastDogAnimationState));
		info.AddProperty(PropertyName._lastNotPetAnimation, Variant.From(in _lastNotPetAnimation));
		info.AddProperty(PropertyName._mouseVelocity, Variant.From(in _mouseVelocity));
		info.AddProperty(PropertyName._lastHappySoundPlayTime, Variant.From(in _lastHappySoundPlayTime));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.DogAnimationTree, out var value))
		{
			DogAnimationTree = value.As<AnimationTree>();
		}
		if (info.TryGetProperty(PropertyName.HeartParticles, out var value2))
		{
			HeartParticles = value2.As<GpuParticles3D>();
		}
		if (info.TryGetProperty(PropertyName.LookAtMousePosition, out var value3))
		{
			LookAtMousePosition = value3.As<LookAtMousePositionComponent>();
		}
		if (info.TryGetProperty(PropertyName.SwitchedToHappySound, out var value4))
		{
			SwitchedToHappySound = value4.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.HappySoundCooldown, out var value5))
		{
			HappySoundCooldown = value5.As<float>();
		}
		if (info.TryGetProperty(PropertyName.HappyAudioPlayer, out var value6))
		{
			HappyAudioPlayer = value6.As<AudioStreamPlayer>();
		}
		if (info.TryGetProperty(PropertyName.SadAudioPlayer, out var value7))
		{
			SadAudioPlayer = value7.As<AudioStreamPlayer>();
		}
		if (info.TryGetProperty(PropertyName.PetAudioPlayer, out var value8))
		{
			PetAudioPlayer = value8.As<AudioStreamPlayer>();
		}
		if (info.TryGetProperty(PropertyName._lastMousePosition, out var value9))
		{
			_lastMousePosition = value9.As<Vector2>();
		}
		if (info.TryGetProperty(PropertyName._lastControllerPetPosition, out var value10))
		{
			_lastControllerPetPosition = value10.As<Vector2>();
		}
		if (info.TryGetProperty(PropertyName._lastDogAnimationState, out var value11))
		{
			_lastDogAnimationState = value11.As<DogAnimationState>();
		}
		if (info.TryGetProperty(PropertyName._lastNotPetAnimation, out var value12))
		{
			_lastNotPetAnimation = value12.As<DogAnimationState>();
		}
		if (info.TryGetProperty(PropertyName._mouseVelocity, out var value13))
		{
			_mouseVelocity = value13.As<float>();
		}
		if (info.TryGetProperty(PropertyName._lastHappySoundPlayTime, out var value14))
		{
			_lastHappySoundPlayTime = value14.As<double>();
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public LifecycleUpdateType GetUpdateType()
	{
		return LifecycleUpdateType.Update;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ProcessNotification(int what)
	{
		LifecycleHelper.ProcessNotification(this, this, what);
	}
}
