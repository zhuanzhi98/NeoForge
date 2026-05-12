using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[ScriptPath("res://scripts/gameplay/interaction/interactables/InteractableCameraComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class InteractableCameraComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName AnimateFlash = "AnimateFlash";

		public static readonly StringName TakePicture = "TakePicture";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName Interactable = "Interactable";

		public static readonly StringName Delay = "Delay";

		public static readonly StringName FlashDuration = "FlashDuration";

		public static readonly StringName FlashFadeDuration = "FlashFadeDuration";

		public static readonly StringName TimerSound = "TimerSound";

		public static readonly StringName TakePictureSound = "TakePictureSound";

		public static readonly StringName CameraPosition = "CameraPosition";

		public static readonly StringName Camera = "Camera";

		public static readonly StringName WhiteFlash = "WhiteFlash";

		public static readonly StringName WhiteFlashCanvas = "WhiteFlashCanvas";

		public static readonly StringName CountdownLabel = "CountdownLabel";

		public static readonly StringName TargetFadeColor = "TargetFadeColor";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public InteractableComponent Interactable;

	[Export(PropertyHint.None, "")]
	public float Delay = 5f;

	[Export(PropertyHint.None, "")]
	public float FlashDuration = 0.2f;

	[Export(PropertyHint.None, "")]
	public float FlashFadeDuration = 0.1f;

	[Export(PropertyHint.None, "")]
	public AudioClip TimerSound;

	[Export(PropertyHint.None, "")]
	public AudioClip TakePictureSound;

	[Export(PropertyHint.None, "")]
	public Node3D CameraPosition;

	[Export(PropertyHint.None, "")]
	public Node3D Camera;

	[Export(PropertyHint.None, "")]
	public ColorRect WhiteFlash;

	[Export(PropertyHint.None, "")]
	public CanvasLayer WhiteFlashCanvas;

	[Export(PropertyHint.None, "")]
	public Label3D CountdownLabel;

	[Export(PropertyHint.None, "")]
	public Color TargetFadeColor = Colors.White;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		CountdownLabel.Text = "";
		Camera.GlobalPosition = CameraPosition.GlobalPosition;
		InteractableComponent interactable = Interactable;
		interactable.OnInteraction = (Action<InteractionComponent, InteractableComponent>)Delegate.Combine(interactable.OnInteraction, (Action<InteractionComponent, InteractableComponent>)delegate
		{
			Interactable.IsInteractable = false;
			CountdownLabel.Text = $"{Delay}";
			for (int i = 0; (float)i < Delay; i++)
			{
				int second = (int)(Delay - (float)i);
				WaitJob.Create(delegate
				{
					if (this.IsValid())
					{
						CountdownLabel.Text = $"{second}";
						TimerSound.Play(CameraPosition.GlobalPosition);
					}
				}, i);
			}
			WaitJob.Create(delegate
			{
				if (this.IsValid())
				{
					TakePicture();
				}
			}, Delay);
			WaitJob.Create(delegate
			{
				if (this.IsValid())
				{
					AnimateFlash();
				}
			}, Delay - FlashFadeDuration * 2f);
		});
	}

	private void AnimateFlash()
	{
		WhiteFlashCanvas.Visible = true;
		LerpJob.Create(delegate(LerpJob j, float p)
		{
			if (this.IsValid())
			{
				WhiteFlash.Color = Colors.Transparent.Lerp(TargetFadeColor, p);
			}
		}, null, FlashFadeDuration);
		WaitJob.Create(delegate
		{
			if (this.IsValid())
			{
				Player.LocalPlayer.SetNodesHiddenLocally(hidden: false);
				bool wasInteractionEnabled = Player.LocalPlayer.InteractionComponent.IsEnabled;
				Player.LocalPlayer.InteractionComponent.IsEnabled = false;
				UpdatePlayerNameSize(NameTagSize.None);
				WaitJob.Create(delegate
				{
					if (this.IsValid())
					{
						if (!Player.LocalPlayer.DeathComponent.IsDead())
						{
							Player.LocalPlayer.SetNodesHiddenLocally(hidden: true);
							UpdatePlayerNameSize(null);
						}
						Player.LocalPlayer.InteractionComponent.IsEnabled = wasInteractionEnabled;
					}
					LerpJob.Create(delegate(LerpJob lerpJob, float p)
					{
						if (this.IsValid())
						{
							WhiteFlash.Color = TargetFadeColor.Lerp(Colors.Transparent, p);
						}
					}, delegate
					{
						WhiteFlashCanvas.Visible = false;
					}, FlashFadeDuration);
				}, FlashDuration);
			}
		}, FlashFadeDuration);
	}

	private void UpdatePlayerNameSize(NameTagSize? size)
	{
		foreach (Player item in PlayerManager.Instance.GetAllPlayer())
		{
			item.UpdateNameplateVisibility(size);
		}
	}

	private void TakePicture()
	{
		CountdownLabel.Text = "";
		Interactable.IsInteractable = true;
		TakePictureSound.Play(CameraPosition.GlobalPosition);
		Entity.ScreenshotComponent.TakePhotoAsync();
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
			new MethodInfo(MethodName.AnimateFlash, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.TakePicture, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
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
		if (method == MethodName.AnimateFlash && args.Count == 0)
		{
			AnimateFlash();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.TakePicture && args.Count == 0)
		{
			TakePicture();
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
		if (method == MethodName.AnimateFlash)
		{
			return true;
		}
		if (method == MethodName.TakePicture)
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
		if (name == PropertyName.Interactable)
		{
			Interactable = VariantUtils.ConvertTo<InteractableComponent>(in value);
			return true;
		}
		if (name == PropertyName.Delay)
		{
			Delay = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.FlashDuration)
		{
			FlashDuration = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.FlashFadeDuration)
		{
			FlashFadeDuration = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.TimerSound)
		{
			TimerSound = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.TakePictureSound)
		{
			TakePictureSound = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.CameraPosition)
		{
			CameraPosition = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.Camera)
		{
			Camera = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		if (name == PropertyName.WhiteFlash)
		{
			WhiteFlash = VariantUtils.ConvertTo<ColorRect>(in value);
			return true;
		}
		if (name == PropertyName.WhiteFlashCanvas)
		{
			WhiteFlashCanvas = VariantUtils.ConvertTo<CanvasLayer>(in value);
			return true;
		}
		if (name == PropertyName.CountdownLabel)
		{
			CountdownLabel = VariantUtils.ConvertTo<Label3D>(in value);
			return true;
		}
		if (name == PropertyName.TargetFadeColor)
		{
			TargetFadeColor = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Interactable)
		{
			value = VariantUtils.CreateFrom(in Interactable);
			return true;
		}
		if (name == PropertyName.Delay)
		{
			value = VariantUtils.CreateFrom(in Delay);
			return true;
		}
		if (name == PropertyName.FlashDuration)
		{
			value = VariantUtils.CreateFrom(in FlashDuration);
			return true;
		}
		if (name == PropertyName.FlashFadeDuration)
		{
			value = VariantUtils.CreateFrom(in FlashFadeDuration);
			return true;
		}
		if (name == PropertyName.TimerSound)
		{
			value = VariantUtils.CreateFrom(in TimerSound);
			return true;
		}
		if (name == PropertyName.TakePictureSound)
		{
			value = VariantUtils.CreateFrom(in TakePictureSound);
			return true;
		}
		if (name == PropertyName.CameraPosition)
		{
			value = VariantUtils.CreateFrom(in CameraPosition);
			return true;
		}
		if (name == PropertyName.Camera)
		{
			value = VariantUtils.CreateFrom(in Camera);
			return true;
		}
		if (name == PropertyName.WhiteFlash)
		{
			value = VariantUtils.CreateFrom(in WhiteFlash);
			return true;
		}
		if (name == PropertyName.WhiteFlashCanvas)
		{
			value = VariantUtils.CreateFrom(in WhiteFlashCanvas);
			return true;
		}
		if (name == PropertyName.CountdownLabel)
		{
			value = VariantUtils.CreateFrom(in CountdownLabel);
			return true;
		}
		if (name == PropertyName.TargetFadeColor)
		{
			value = VariantUtils.CreateFrom(in TargetFadeColor);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.Interactable, PropertyHint.NodeType, "InteractableComponent", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.Delay, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.FlashDuration, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.FlashFadeDuration, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.TimerSound, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.TakePictureSound, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.CameraPosition, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Camera, PropertyHint.NodeType, "Node3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.WhiteFlash, PropertyHint.NodeType, "ColorRect", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.WhiteFlashCanvas, PropertyHint.NodeType, "CanvasLayer", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.CountdownLabel, PropertyHint.NodeType, "Label3D", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Color, PropertyName.TargetFadeColor, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Interactable, Variant.From(in Interactable));
		info.AddProperty(PropertyName.Delay, Variant.From(in Delay));
		info.AddProperty(PropertyName.FlashDuration, Variant.From(in FlashDuration));
		info.AddProperty(PropertyName.FlashFadeDuration, Variant.From(in FlashFadeDuration));
		info.AddProperty(PropertyName.TimerSound, Variant.From(in TimerSound));
		info.AddProperty(PropertyName.TakePictureSound, Variant.From(in TakePictureSound));
		info.AddProperty(PropertyName.CameraPosition, Variant.From(in CameraPosition));
		info.AddProperty(PropertyName.Camera, Variant.From(in Camera));
		info.AddProperty(PropertyName.WhiteFlash, Variant.From(in WhiteFlash));
		info.AddProperty(PropertyName.WhiteFlashCanvas, Variant.From(in WhiteFlashCanvas));
		info.AddProperty(PropertyName.CountdownLabel, Variant.From(in CountdownLabel));
		info.AddProperty(PropertyName.TargetFadeColor, Variant.From(in TargetFadeColor));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Interactable, out var value))
		{
			Interactable = value.As<InteractableComponent>();
		}
		if (info.TryGetProperty(PropertyName.Delay, out var value2))
		{
			Delay = value2.As<float>();
		}
		if (info.TryGetProperty(PropertyName.FlashDuration, out var value3))
		{
			FlashDuration = value3.As<float>();
		}
		if (info.TryGetProperty(PropertyName.FlashFadeDuration, out var value4))
		{
			FlashFadeDuration = value4.As<float>();
		}
		if (info.TryGetProperty(PropertyName.TimerSound, out var value5))
		{
			TimerSound = value5.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.TakePictureSound, out var value6))
		{
			TakePictureSound = value6.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.CameraPosition, out var value7))
		{
			CameraPosition = value7.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.Camera, out var value8))
		{
			Camera = value8.As<Node3D>();
		}
		if (info.TryGetProperty(PropertyName.WhiteFlash, out var value9))
		{
			WhiteFlash = value9.As<ColorRect>();
		}
		if (info.TryGetProperty(PropertyName.WhiteFlashCanvas, out var value10))
		{
			WhiteFlashCanvas = value10.As<CanvasLayer>();
		}
		if (info.TryGetProperty(PropertyName.CountdownLabel, out var value11))
		{
			CountdownLabel = value11.As<Label3D>();
		}
		if (info.TryGetProperty(PropertyName.TargetFadeColor, out var value12))
		{
			TargetFadeColor = value12.As<Color>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.InteractableCameraComponent;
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
