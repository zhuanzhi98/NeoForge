using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/PlayerAnimationComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class PlayerAnimationComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnStart = "OnStart";

		public new static readonly StringName _Process = "_Process";

		public static readonly StringName PlayJump = "PlayJump";

		public static readonly StringName PlayThrowItem = "PlayThrowItem";

		public static readonly StringName GetSpeedOfPlayer = "GetSpeedOfPlayer";

		public static readonly StringName SetHoldingItem = "SetHoldingItem";

		public static readonly StringName SetHoldingPickaxeOrHorn = "SetHoldingPickaxeOrHorn";

		public static readonly StringName SetSwingingPickaxe = "SetSwingingPickaxe";

		public static readonly StringName UpdateLeftArmState = "UpdateLeftArmState";

		public static readonly StringName SetCatching = "SetCatching";

		public static readonly StringName ClearEmote = "ClearEmote";

		public static readonly StringName PlayEmote = "PlayEmote";

		public static readonly StringName PlayInteractOneShot = "PlayInteractOneShot";

		public static readonly StringName PlayDigOneShot = "PlayDigOneShot";

		public static readonly StringName PlayMeleeLeftOneShot = "PlayMeleeLeftOneShot";

		public static readonly StringName PlayMeleeRightOneShot = "PlayMeleeRightOneShot";

		public static readonly StringName PlayPickupOneShot = "PlayPickupOneShot";

		public static readonly StringName SetSitting = "SetSitting";

		public static readonly StringName PlayEmoteAnimationOneShot = "PlayEmoteAnimationOneShot";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName LowerBodyState = "LowerBodyState";

		public static readonly StringName RightArmState = "RightArmState";

		public static readonly StringName AnimationTree = "AnimationTree";

		public static readonly StringName MaxSpeed = "MaxSpeed";

		public static readonly StringName MinWalkSpeed = "MinWalkSpeed";

		public static readonly StringName SittingDelay = "SittingDelay";

		public static readonly StringName _lowerBodyState = "_lowerBodyState";

		public static readonly StringName _rightArmState = "_rightArmState";

		public static readonly StringName _isHoldingPickaxeOrHorn = "_isHoldingPickaxeOrHorn";

		public static readonly StringName _isSwingingPickaxe = "_isSwingingPickaxe";

		public static readonly StringName _lastEmoteType = "_lastEmoteType";
	}

	public new class SignalName : Node.SignalName
	{
	}

	private static readonly StringName ParameterGlobalEmoteSit = new StringName("parameters/EmoteSit/request");

	private static readonly StringName ParameterGlobalEmoteSitLoop = new StringName("parameters/EmoteSitLoop/blend_amount");

	private static readonly StringName ParameterGlobalEmoteDance = new StringName("parameters/EmoteDance/request");

	private static readonly StringName ParameterGlobalEmoteCry = new StringName("parameters/EmoteCry/request");

	private static readonly StringName Condition_LowerBody_IsWalking = new StringName("parameters/StateMachine_LowerBody/conditions/is_walking");

	private static readonly StringName Condition_LowerBody_Idle = new StringName("parameters/StateMachine_LowerBody/conditions/idle");

	private static readonly StringName Condition_LowerBody_IsFalling = new StringName("parameters/StateMachine_LowerBody/conditions/is_falling");

	private static readonly StringName Condition_LowerBody_IsJumping = new StringName("parameters/StateMachine_LowerBody/conditions/is_jumping");

	private static readonly StringName Condition_LowerBody_IsEmoting = new StringName("parameters/StateMachine_LowerBody/conditions/is_emoting");

	private static readonly StringName Parameter_LowerBody_WalkDir = new StringName("parameters/StateMachine_LowerBody/Walking/walk_dir/blend_position");

	private static readonly StringName Parameter_LowerBody_WalkSpeed = new StringName("parameters/StateMachine_LowerBody/Walking/walk_speed/scale");

	private static readonly StringName Condition_RightArm_Idle = new StringName("parameters/StateMachine_Arms/Idle/StateMachine_RightArm/conditions/idle");

	private static readonly StringName Condition_RightArm_IsHolding = new StringName("parameters/StateMachine_Arms/Idle/StateMachine_RightArm/conditions/is_holding");

	private static readonly StringName Condition_RightArm_IsThrowing = new StringName("parameters/StateMachine_Arms/Idle/StateMachine_RightArm/conditions/is_throwing");

	private static readonly StringName Condition_RightArm_IsHoldingGun = new StringName("parameters/StateMachine_Arms/Idle/StateMachine_RightArm/conditions/is_holding_gun");

	private static readonly StringName Parameter_RightArm_LookUp = new StringName("parameters/StateMachine_Arms/Idle/StateMachine_RightArm/HoldItem/look_up/blend_position");

	private static readonly StringName Parameter_RightArm_Gun_LookUp = new StringName("parameters/StateMachine_Arms/Idle/StateMachine_RightArm/HoldGun/look_up/blend_position");

	private static readonly StringName Condition_LeftArm_Idle = new StringName("parameters/StateMachine_Arms/Idle/StateMachine_LeftArm/conditions/idle");

	private static readonly StringName Condition_LeftArm_IsHolding = new StringName("parameters/StateMachine_Arms/Idle/StateMachine_LeftArm/conditions/is_holding");

	private static readonly StringName Condition_LeftArm_IsSwinging = new StringName("parameters/StateMachine_Arms/Idle/StateMachine_LeftArm/conditions/is_swinging");

	private static readonly StringName Parameter_LeftArm_LookUp_Hold = new StringName("parameters/StateMachine_Arms/Idle/StateMachine_LeftArm/HoldPickaxe/look_up/blend_position");

	private static readonly StringName Parameter_LeftArm_LookUp_Swing = new StringName("parameters/StateMachine_Arms/Idle/StateMachine_LeftArm/SwingPickaxe/look_up/blend_position");

	private static readonly StringName Parameter_Arms_Idle = new StringName("parameters/StateMachine_Arms/conditions/idle");

	private static readonly StringName Parameter_Arms_IsCatching = new StringName("parameters/StateMachine_Arms/conditions/is_catching");

	private static readonly StringName Parameter_Arms_IsEmoting = new StringName("parameters/StateMachine_Arms/conditions/is_emoting");

	private static readonly StringName Parameter_Arms_LookUp = new StringName("parameters/StateMachine_Arms/Catching/look_up/blend_position");

	private static readonly StringName Parameter_Arms_SwingScale = new StringName("parameters/StateMachine_Arms/Idle/StateMachine_LeftArm/SwingPickaxe/SwingScale/scale");

	private static readonly StringName Parameter_Arms_Emote_Point = new StringName("parameters/StateMachine_Arms/Emote/EmotePoint/blend_amount");

	private static readonly StringName Parameter_Arms_Emote_Think = new StringName("parameters/StateMachine_Arms/Emote/EmoteThink/blend_amount");

	private static readonly StringName Parameter_Arms_Emote_Yes = new StringName("parameters/StateMachine_Arms/Emote/EmoteYes/blend_amount");

	private static readonly StringName Parameter_Arms_Emote_No = new StringName("parameters/StateMachine_Arms/Emote/EmoteNo/blend_amount");

	private static readonly StringName Parameter_Arms_Emote_Rude = new StringName("parameters/StateMachine_Arms/Emote/EmoteRude/request");

	[Export(PropertyHint.None, "")]
	public AnimationTree AnimationTree;

	[Export(PropertyHint.None, "")]
	public float MaxSpeed = 3f;

	[Export(PropertyHint.None, "")]
	public float MinWalkSpeed = 0.1f;

	[Export(PropertyHint.None, "")]
	public float SittingDelay = 1.3f;

	private AnimationState_LowerBody _lowerBodyState;

	private AnimationState_RightArm _rightArmState;

	private bool _isHoldingPickaxeOrHorn;

	private bool _isSwingingPickaxe;

	private JobHandle _throwJob;

	private AnimationStateEmoteType _lastEmoteType;

	private JobHandle _switchToSittingJob;

	private IEntity __internalEntity;

	private AnimationState_LowerBody LowerBodyState
	{
		get
		{
			return _lowerBodyState;
		}
		set
		{
			_lowerBodyState = value;
			AnimationTree.Set(Condition_LowerBody_IsWalking, value == AnimationState_LowerBody.Walk);
			AnimationTree.Set(Condition_LowerBody_Idle, value == AnimationState_LowerBody.Idle);
			AnimationTree.Set(Condition_LowerBody_IsFalling, value == AnimationState_LowerBody.Falling);
			AnimationTree.Set(Condition_LowerBody_IsJumping, value == AnimationState_LowerBody.Jumping);
			AnimationTree.Set(Condition_LowerBody_IsEmoting, value == AnimationState_LowerBody.Emoting);
		}
	}

	private AnimationState_RightArm RightArmState
	{
		get
		{
			return _rightArmState;
		}
		set
		{
			_rightArmState = value;
			AnimationTree.Set(Condition_RightArm_Idle, value == AnimationState_RightArm.Idle);
			AnimationTree.Set(Condition_RightArm_IsHolding, value == AnimationState_RightArm.IsHolding);
			AnimationTree.Set(Condition_RightArm_IsThrowing, value == AnimationState_RightArm.IsThrowing);
			AnimationTree.Set(Condition_RightArm_IsHoldingGun, value == AnimationState_RightArm.IsHoldingGun);
		}
	}

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		AnimationTree.SetActive(active: true);
		AnimationTree.Set(Parameter_Arms_Idle, true);
	}

	public override void _Process(double delta)
	{
		base._Process(delta);
		RigidBody3D entity = GetEntity<RigidBody3D>();
		Vector3 vector = entity.GlobalBasis.Inverse() * entity.LinearVelocity;
		Vector2 vector2 = new Vector2(vector.X, vector.Z) / MaxSpeed;
		if (vector2.Length() < MinWalkSpeed)
		{
			vector2 = Vector2.Zero;
		}
		if ((vector2.Length() > MinWalkSpeed || !Entity.FirstPersonMovementComponent.IsGrounded || Entity.PlayerUnconsciousComponent.IsUnconscious) && (_lastEmoteType == AnimationStateEmoteType.Dance || _lastEmoteType == AnimationStateEmoteType.Sit))
		{
			PlayEmote(AnimationStateEmoteType.None);
		}
		float num = vector.Length();
		AnimationTree.Set(Parameter_LowerBody_WalkSpeed, Mathf.Clamp(num / MaxSpeed, 0f, 1f));
		AnimationTree.Set(Parameter_LowerBody_WalkDir, vector2);
		if (!Entity.FirstPersonMovementComponent.IsGrounded)
		{
			LowerBodyState = AnimationState_LowerBody.Falling;
		}
		else
		{
			LowerBodyState = ((!(num > MinWalkSpeed)) ? AnimationState_LowerBody.Idle : AnimationState_LowerBody.Walk);
		}
		float currentHeadVerticalRotation = Entity.FirstPersonMovementComponent.CurrentHeadVerticalRotation;
		currentHeadVerticalRotation = Mathf.Remap(currentHeadVerticalRotation, -(float)Math.PI / 2f, (float)Math.PI / 2f, -1f, 1f);
		AnimationTree.Set(Parameter_LeftArm_LookUp_Hold, currentHeadVerticalRotation);
		AnimationTree.Set(Parameter_LeftArm_LookUp_Swing, currentHeadVerticalRotation);
		AnimationTree.Set(Parameter_RightArm_LookUp, currentHeadVerticalRotation);
		AnimationTree.Set(Parameter_RightArm_Gun_LookUp, currentHeadVerticalRotation);
		AnimationTree.Set(Parameter_Arms_LookUp, currentHeadVerticalRotation);
	}

	public void PlayJump()
	{
		LowerBodyState = AnimationState_LowerBody.Jumping;
	}

	public void PlayThrowItem()
	{
		AnimationTree.Set(Condition_RightArm_IsThrowing, true);
		Job.Cancel(ref _throwJob);
		_throwJob = WaitJob.Create(delegate
		{
			AnimationTree.Set(Condition_RightArm_IsThrowing, false);
		}, 0.10000000149011612);
	}

	private Vector2 GetSpeedOfPlayer()
	{
		Vector3 linearVelocity = (Entity as RigidBody3D).LinearVelocity;
		linearVelocity.Y = 0f;
		return new Vector2(linearVelocity.X, linearVelocity.Z);
	}

	public void SetHoldingItem(Node3D item)
	{
		InteractableComponent interactableComponent = (item.IsValid() ? (item as IEntity).InteractableComponent : null);
		SetHoldingItem(item.IsValid(), interactableComponent.IsValid() && interactableComponent.IsGun);
	}

	public void SetHoldingItem(bool isHolding, bool isGun)
	{
		if (!isHolding)
		{
			RightArmState = AnimationState_RightArm.Idle;
			return;
		}
		RightArmState = (isGun ? AnimationState_RightArm.IsHoldingGun : AnimationState_RightArm.IsHolding);
		ClearEmote();
	}

	public void SetHoldingPickaxeOrHorn(bool isHolding)
	{
		_isHoldingPickaxeOrHorn = isHolding;
		UpdateLeftArmState();
		if (isHolding)
		{
			ClearEmote();
		}
	}

	public void SetSwingingPickaxe(bool isSwinging)
	{
		_isSwingingPickaxe = isSwinging;
		UpdateLeftArmState();
	}

	private void UpdateLeftArmState()
	{
		AnimationTree.Set(Condition_LeftArm_IsSwinging, _isSwingingPickaxe);
		AnimationTree.Set(Condition_LeftArm_IsHolding, _isHoldingPickaxeOrHorn && !_isSwingingPickaxe);
		AnimationTree.Set(Condition_LeftArm_Idle, !_isHoldingPickaxeOrHorn && !_isSwingingPickaxe);
		float num = 1f;
		num = (CustomGameManager.GetGameSettings(CustomGameSettings.HighSpeedPickaxe, defaultValue: false) ? CustomGameManager.HighSpeedPickaxeAnimationSpeedScale : 1f);
		AnimationTree.Set(Parameter_Arms_SwingScale, num);
	}

	public void SetCatching(bool isCatching)
	{
		AnimationTree.Set(Parameter_Arms_IsCatching, isCatching);
		AnimationTree.Set(Parameter_Arms_Idle, !isCatching);
		AnimationTree.Set(Parameter_Arms_IsEmoting, false);
	}

	public void ClearEmote()
	{
		AnimationTree.Set(Parameter_Arms_IsCatching, false);
		AnimationTree.Set(Parameter_Arms_Idle, true);
		AnimationTree.Set(Parameter_Arms_IsEmoting, false);
	}

	public void PlayEmote(AnimationStateEmoteType emote)
	{
		AnimationStateEmoteType lastEmoteType = _lastEmoteType;
		_lastEmoteType = emote;
		if (emote != AnimationStateEmoteType.Dance)
		{
			AnimationTree.Set(ParameterGlobalEmoteDance, 3);
		}
		else
		{
			AnimationTree.Set(ParameterGlobalEmoteDance, 1);
		}
		if (emote != AnimationStateEmoteType.Cry)
		{
			AnimationTree.Set(ParameterGlobalEmoteCry, 3);
		}
		else
		{
			AnimationTree.Set(ParameterGlobalEmoteCry, 1);
		}
		if (emote != AnimationStateEmoteType.Sit)
		{
			AnimationTree.Set(ParameterGlobalEmoteSit, 3);
			Job.Cancel(ref _switchToSittingJob);
			if (lastEmoteType == AnimationStateEmoteType.Sit)
			{
				_switchToSittingJob = LerpJob.Create(delegate(LerpJob j, float p)
				{
					AnimationTree.Set(ParameterGlobalEmoteSitLoop, 1f - p);
				}, null, 0.20000000298023224);
			}
			else
			{
				AnimationTree.Set(ParameterGlobalEmoteSitLoop, 0);
			}
		}
		else
		{
			Job.Cancel(ref _switchToSittingJob);
			AnimationTree.Set(ParameterGlobalEmoteSitLoop, 0);
			_switchToSittingJob = WaitJob.Create(delegate
			{
				AnimationTree.Set(ParameterGlobalEmoteSit, 2);
				AnimationTree.Set(ParameterGlobalEmoteSitLoop, 1);
			}, SittingDelay);
			AnimationTree.Set(ParameterGlobalEmoteSit, 1);
		}
		bool flag = emote != AnimationStateEmoteType.None;
		AnimationTree.Set(Parameter_Arms_IsCatching, false);
		AnimationTree.Set(Parameter_Arms_Idle, !flag);
		AnimationTree.Set(Parameter_Arms_IsEmoting, flag);
		if (flag)
		{
			AnimationTree.Set(Parameter_Arms_Emote_Point, (emote == AnimationStateEmoteType.Point) ? 1 : 0);
			AnimationTree.Set(Parameter_Arms_Emote_Think, (emote == AnimationStateEmoteType.Think) ? 1 : 0);
			AnimationTree.Set(Parameter_Arms_Emote_Yes, (emote == AnimationStateEmoteType.Yes) ? 1 : 0);
			AnimationTree.Set(Parameter_Arms_Emote_No, (emote == AnimationStateEmoteType.No) ? 1 : 0);
			AnimationTree.Set(Parameter_Arms_Emote_Rude, (emote == AnimationStateEmoteType.Rude) ? 1 : 2);
		}
	}

	public void PlayInteractOneShot()
	{
	}

	public void PlayDigOneShot()
	{
	}

	public void PlayMeleeLeftOneShot()
	{
	}

	public void PlayMeleeRightOneShot()
	{
	}

	public void PlayPickupOneShot()
	{
	}

	public void SetSitting(bool sitting)
	{
	}

	public void PlayEmoteAnimationOneShot(string emoteAnimation)
	{
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(21)
		{
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Process, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.PlayJump, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.PlayThrowItem, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetSpeedOfPlayer, new PropertyInfo(Variant.Type.Vector2, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SetHoldingItem, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "item", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(MethodName.SetHoldingItem, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "isHolding", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "isGun", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SetHoldingPickaxeOrHorn, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "isHolding", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.SetSwingingPickaxe, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "isSwinging", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.UpdateLeftArmState, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SetCatching, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "isCatching", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.ClearEmote, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.PlayEmote, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "emote", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.PlayInteractOneShot, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.PlayDigOneShot, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.PlayMeleeLeftOneShot, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.PlayMeleeRightOneShot, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.PlayPickupOneShot, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SetSitting, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "sitting", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.PlayEmoteAnimationOneShot, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "emoteAnimation", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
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
		if (method == MethodName._Process && args.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.PlayJump && args.Count == 0)
		{
			PlayJump();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.PlayThrowItem && args.Count == 0)
		{
			PlayThrowItem();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GetSpeedOfPlayer && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<Vector2>(GetSpeedOfPlayer());
			return true;
		}
		if (method == MethodName.SetHoldingItem && args.Count == 1)
		{
			SetHoldingItem(VariantUtils.ConvertTo<Node3D>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetHoldingItem && args.Count == 2)
		{
			SetHoldingItem(VariantUtils.ConvertTo<bool>(in args[0]), VariantUtils.ConvertTo<bool>(in args[1]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetHoldingPickaxeOrHorn && args.Count == 1)
		{
			SetHoldingPickaxeOrHorn(VariantUtils.ConvertTo<bool>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetSwingingPickaxe && args.Count == 1)
		{
			SetSwingingPickaxe(VariantUtils.ConvertTo<bool>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UpdateLeftArmState && args.Count == 0)
		{
			UpdateLeftArmState();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetCatching && args.Count == 1)
		{
			SetCatching(VariantUtils.ConvertTo<bool>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ClearEmote && args.Count == 0)
		{
			ClearEmote();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.PlayEmote && args.Count == 1)
		{
			PlayEmote(VariantUtils.ConvertTo<AnimationStateEmoteType>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.PlayInteractOneShot && args.Count == 0)
		{
			PlayInteractOneShot();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.PlayDigOneShot && args.Count == 0)
		{
			PlayDigOneShot();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.PlayMeleeLeftOneShot && args.Count == 0)
		{
			PlayMeleeLeftOneShot();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.PlayMeleeRightOneShot && args.Count == 0)
		{
			PlayMeleeRightOneShot();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.PlayPickupOneShot && args.Count == 0)
		{
			PlayPickupOneShot();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetSitting && args.Count == 1)
		{
			SetSitting(VariantUtils.ConvertTo<bool>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.PlayEmoteAnimationOneShot && args.Count == 1)
		{
			PlayEmoteAnimationOneShot(VariantUtils.ConvertTo<string>(in args[0]));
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
		if (method == MethodName._Process)
		{
			return true;
		}
		if (method == MethodName.PlayJump)
		{
			return true;
		}
		if (method == MethodName.PlayThrowItem)
		{
			return true;
		}
		if (method == MethodName.GetSpeedOfPlayer)
		{
			return true;
		}
		if (method == MethodName.SetHoldingItem)
		{
			return true;
		}
		if (method == MethodName.SetHoldingPickaxeOrHorn)
		{
			return true;
		}
		if (method == MethodName.SetSwingingPickaxe)
		{
			return true;
		}
		if (method == MethodName.UpdateLeftArmState)
		{
			return true;
		}
		if (method == MethodName.SetCatching)
		{
			return true;
		}
		if (method == MethodName.ClearEmote)
		{
			return true;
		}
		if (method == MethodName.PlayEmote)
		{
			return true;
		}
		if (method == MethodName.PlayInteractOneShot)
		{
			return true;
		}
		if (method == MethodName.PlayDigOneShot)
		{
			return true;
		}
		if (method == MethodName.PlayMeleeLeftOneShot)
		{
			return true;
		}
		if (method == MethodName.PlayMeleeRightOneShot)
		{
			return true;
		}
		if (method == MethodName.PlayPickupOneShot)
		{
			return true;
		}
		if (method == MethodName.SetSitting)
		{
			return true;
		}
		if (method == MethodName.PlayEmoteAnimationOneShot)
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
		if (name == PropertyName.LowerBodyState)
		{
			LowerBodyState = VariantUtils.ConvertTo<AnimationState_LowerBody>(in value);
			return true;
		}
		if (name == PropertyName.RightArmState)
		{
			RightArmState = VariantUtils.ConvertTo<AnimationState_RightArm>(in value);
			return true;
		}
		if (name == PropertyName.AnimationTree)
		{
			AnimationTree = VariantUtils.ConvertTo<AnimationTree>(in value);
			return true;
		}
		if (name == PropertyName.MaxSpeed)
		{
			MaxSpeed = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.MinWalkSpeed)
		{
			MinWalkSpeed = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.SittingDelay)
		{
			SittingDelay = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._lowerBodyState)
		{
			_lowerBodyState = VariantUtils.ConvertTo<AnimationState_LowerBody>(in value);
			return true;
		}
		if (name == PropertyName._rightArmState)
		{
			_rightArmState = VariantUtils.ConvertTo<AnimationState_RightArm>(in value);
			return true;
		}
		if (name == PropertyName._isHoldingPickaxeOrHorn)
		{
			_isHoldingPickaxeOrHorn = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._isSwingingPickaxe)
		{
			_isSwingingPickaxe = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._lastEmoteType)
		{
			_lastEmoteType = VariantUtils.ConvertTo<AnimationStateEmoteType>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.LowerBodyState)
		{
			value = VariantUtils.CreateFrom<AnimationState_LowerBody>(LowerBodyState);
			return true;
		}
		if (name == PropertyName.RightArmState)
		{
			value = VariantUtils.CreateFrom<AnimationState_RightArm>(RightArmState);
			return true;
		}
		if (name == PropertyName.AnimationTree)
		{
			value = VariantUtils.CreateFrom(in AnimationTree);
			return true;
		}
		if (name == PropertyName.MaxSpeed)
		{
			value = VariantUtils.CreateFrom(in MaxSpeed);
			return true;
		}
		if (name == PropertyName.MinWalkSpeed)
		{
			value = VariantUtils.CreateFrom(in MinWalkSpeed);
			return true;
		}
		if (name == PropertyName.SittingDelay)
		{
			value = VariantUtils.CreateFrom(in SittingDelay);
			return true;
		}
		if (name == PropertyName._lowerBodyState)
		{
			value = VariantUtils.CreateFrom(in _lowerBodyState);
			return true;
		}
		if (name == PropertyName._rightArmState)
		{
			value = VariantUtils.CreateFrom(in _rightArmState);
			return true;
		}
		if (name == PropertyName._isHoldingPickaxeOrHorn)
		{
			value = VariantUtils.CreateFrom(in _isHoldingPickaxeOrHorn);
			return true;
		}
		if (name == PropertyName._isSwingingPickaxe)
		{
			value = VariantUtils.CreateFrom(in _isSwingingPickaxe);
			return true;
		}
		if (name == PropertyName._lastEmoteType)
		{
			value = VariantUtils.CreateFrom(in _lastEmoteType);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.AnimationTree, PropertyHint.NodeType, "AnimationTree", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.MaxSpeed, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.MinWalkSpeed, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.SittingDelay, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName._lowerBodyState, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName._rightArmState, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName._isHoldingPickaxeOrHorn, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName._isSwingingPickaxe, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName._lastEmoteType, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName.LowerBodyState, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName.RightArmState, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.LowerBodyState, Variant.From<AnimationState_LowerBody>(LowerBodyState));
		info.AddProperty(PropertyName.RightArmState, Variant.From<AnimationState_RightArm>(RightArmState));
		info.AddProperty(PropertyName.AnimationTree, Variant.From(in AnimationTree));
		info.AddProperty(PropertyName.MaxSpeed, Variant.From(in MaxSpeed));
		info.AddProperty(PropertyName.MinWalkSpeed, Variant.From(in MinWalkSpeed));
		info.AddProperty(PropertyName.SittingDelay, Variant.From(in SittingDelay));
		info.AddProperty(PropertyName._lowerBodyState, Variant.From(in _lowerBodyState));
		info.AddProperty(PropertyName._rightArmState, Variant.From(in _rightArmState));
		info.AddProperty(PropertyName._isHoldingPickaxeOrHorn, Variant.From(in _isHoldingPickaxeOrHorn));
		info.AddProperty(PropertyName._isSwingingPickaxe, Variant.From(in _isSwingingPickaxe));
		info.AddProperty(PropertyName._lastEmoteType, Variant.From(in _lastEmoteType));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.LowerBodyState, out var value))
		{
			LowerBodyState = value.As<AnimationState_LowerBody>();
		}
		if (info.TryGetProperty(PropertyName.RightArmState, out var value2))
		{
			RightArmState = value2.As<AnimationState_RightArm>();
		}
		if (info.TryGetProperty(PropertyName.AnimationTree, out var value3))
		{
			AnimationTree = value3.As<AnimationTree>();
		}
		if (info.TryGetProperty(PropertyName.MaxSpeed, out var value4))
		{
			MaxSpeed = value4.As<float>();
		}
		if (info.TryGetProperty(PropertyName.MinWalkSpeed, out var value5))
		{
			MinWalkSpeed = value5.As<float>();
		}
		if (info.TryGetProperty(PropertyName.SittingDelay, out var value6))
		{
			SittingDelay = value6.As<float>();
		}
		if (info.TryGetProperty(PropertyName._lowerBodyState, out var value7))
		{
			_lowerBodyState = value7.As<AnimationState_LowerBody>();
		}
		if (info.TryGetProperty(PropertyName._rightArmState, out var value8))
		{
			_rightArmState = value8.As<AnimationState_RightArm>();
		}
		if (info.TryGetProperty(PropertyName._isHoldingPickaxeOrHorn, out var value9))
		{
			_isHoldingPickaxeOrHorn = value9.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._isSwingingPickaxe, out var value10))
		{
			_isSwingingPickaxe = value10.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._lastEmoteType, out var value11))
		{
			_lastEmoteType = value11.As<AnimationStateEmoteType>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.PlayerAnimationComponent;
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
