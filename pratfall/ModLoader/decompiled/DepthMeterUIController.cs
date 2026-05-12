using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/ui/hud/DepthMeterUIController.cs")]
public class DepthMeterUIController : Node, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName MarkDirty = "MarkDirty";

		public static readonly StringName OnSettingsSaved = "OnSettingsSaved";

		public static readonly StringName UpdateBiomes = "UpdateBiomes";

		public static readonly StringName GetDepthInPixels = "GetDepthInPixels";

		public static readonly StringName GetCurrentIndicatedDepth = "GetCurrentIndicatedDepth";

		public static readonly StringName OnUpdate = "OnUpdate";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName Parent = "Parent";

		public static readonly StringName Bar = "Bar";

		public static readonly StringName HeightReference = "HeightReference";

		public static readonly StringName BiomeMarker = "BiomeMarker";

		public static readonly StringName BiomeSpacer = "BiomeSpacer";

		public static readonly StringName Indicator = "Indicator";

		public static readonly StringName IndicatorSizeY = "IndicatorSizeY";

		public static readonly StringName DepthLabel = "DepthLabel";

		public static readonly StringName IndicatorOffset = "IndicatorOffset";

		public static readonly StringName _lastDepth = "_lastDepth";

		public static readonly StringName _framesUntilDirty = "_framesUntilDirty";
	}

	public new class SignalName : Node.SignalName
	{
	}

	public static DepthMeterUIController Instance;

	[Export(PropertyHint.None, "")]
	public Control Parent;

	[Export(PropertyHint.None, "")]
	public Control Bar;

	[Export(PropertyHint.None, "")]
	public Control HeightReference;

	[Export(PropertyHint.None, "")]
	public Control BiomeMarker;

	[Export(PropertyHint.None, "")]
	public Control BiomeSpacer;

	[Export(PropertyHint.None, "")]
	public Control Indicator;

	[Export(PropertyHint.None, "")]
	public int IndicatorSizeY = 50;

	[Export(PropertyHint.None, "")]
	public Label DepthLabel;

	[Export(PropertyHint.None, "")]
	public int IndicatorOffset = 7;

	private readonly List<Control> _spawnedControls = new List<Control>();

	private int _lastDepth = int.MaxValue;

	private int _framesUntilDirty = -1;

	public void OnReady()
	{
		Instance = this;
		MarkDirty();
		LevelManager instance = LevelManager.Instance;
		instance.OnPostLevelLoad = (Action)Delegate.Combine(instance.OnPostLevelLoad, new Action(MarkDirty));
		SettingsManager.OnSettingsSaved = (Action)Delegate.Combine(SettingsManager.OnSettingsSaved, new Action(OnSettingsSaved));
	}

	public void OnDestroy()
	{
		LevelManager instance = LevelManager.Instance;
		instance.OnPostLevelLoad = (Action)Delegate.Remove(instance.OnPostLevelLoad, new Action(MarkDirty));
		SettingsManager.OnSettingsSaved = (Action)Delegate.Remove(SettingsManager.OnSettingsSaved, new Action(OnSettingsSaved));
	}

	private void MarkDirty()
	{
		_framesUntilDirty = 3;
	}

	private void OnSettingsSaved()
	{
		_lastDepth = int.MaxValue;
	}

	private void UpdateBiomes()
	{
		_framesUntilDirty = -1;
		if (WorldEntity.Instance.IsValid() && WorldEntity.Instance.IsHub)
		{
			Parent.Visible = false;
		}
		else
		{
			Parent.Visible = true;
		}
		foreach (Control spawnedControl in _spawnedControls)
		{
			spawnedControl.QueueFree();
		}
		_spawnedControls.Clear();
		BiomeMarker.Visible = false;
		BiomeDepthMapping[] biomeConfigDepths = ProceduralCaveComponent.Instance.GetBiomeConfigDepths();
		float num = 0f;
		int num2 = 1;
		for (int i = 0; i < biomeConfigDepths.Length - 1; i++)
		{
			BiomeDepthMapping biomeDepthMapping = biomeConfigDepths[i];
			if (i == 0)
			{
				BiomeSpacer.CustomMinimumSize = new Vector2(BiomeSpacer.CustomMinimumSize.X, GetDepthInPixels((float)biomeDepthMapping.MaxWorldDepth - num + 4f));
				num = biomeDepthMapping.MaxWorldDepth;
				if (GameModeManager.Instance.GetCurrentMode().IsValid() && !GameModeManager.Instance.GetCurrentMode().GetIsSingleBiomeRun())
				{
					BiomeMarker.Visible = true;
				}
			}
			else if (biomeDepthMapping.IsMarkedAsBiome)
			{
				Control control = (Control)BiomeSpacer.Duplicate();
				BiomeSpacer.GetParent().AddChild(control, forceReadableName: false, InternalMode.Disabled);
				control.CustomMinimumSize = new Vector2(control.CustomMinimumSize.X, GetDepthInPixels((float)biomeDepthMapping.MaxWorldDepth - num + (float)num2));
				_spawnedControls.Add(control);
				num2++;
				Control control2 = (Control)BiomeMarker.Duplicate();
				BiomeMarker.GetParent().AddChild(control2, forceReadableName: false, InternalMode.Disabled);
				_spawnedControls.Add(control2);
				num = biomeDepthMapping.MaxWorldDepth;
			}
		}
	}

	private float GetDepthInPixels(float depth)
	{
		if (!ProceduralCaveComponent.Instance.IsValid())
		{
			return 0f;
		}
		float bottomDepth = ProceduralCaveComponent.Instance.GetBottomDepth();
		return Mathf.Clamp(HeightReference.Size.Y / bottomDepth * depth, 0f, HeightReference.Size.Y);
	}

	private float GetCurrentIndicatedDepth()
	{
		if (Player.LocalPlayer.IsValid())
		{
			PlayerSpectateOnDeathComponent playerSpectateOnDeathComponent = Player.LocalPlayer.PlayerSpectateOnDeathComponent;
			if (playerSpectateOnDeathComponent.SpectatorCamera.IsValid())
			{
				return 0f - playerSpectateOnDeathComponent.SpectatorCamera.GlobalPosition.Y;
			}
			return 0f - Player.LocalPlayer.GlobalPosition.Y;
		}
		return 0f;
	}

	public void OnUpdate(double delta)
	{
		if (_framesUntilDirty > 0 && ProceduralCaveComponent.Instance.IsValid() && HeightReference.Size.Y > 20f)
		{
			_framesUntilDirty--;
			if (_framesUntilDirty == 0)
			{
				UpdateBiomes();
			}
		}
		float depth = 0f;
		if (Player.LocalPlayer.IsValid())
		{
			depth = Player.LocalPlayer.DepthScoreComponent.MaxDepth;
		}
		Bar.CustomMinimumSize = new Vector2(Bar.CustomMinimumSize.X, GetDepthInPixels(depth));
		float currentIndicatedDepth = GetCurrentIndicatedDepth();
		int num = Helper.ConvertMetersToUserUnits(currentIndicatedDepth);
		if (num != _lastDepth)
		{
			_lastDepth = num;
			Indicator.Position = new Vector2(0f, GetDepthInPixels(currentIndicatedDepth) - Indicator.PivotOffset.Y + (float)IndicatorOffset);
			Indicator.Size = new Vector2(Indicator.Size.X, IndicatorSizeY);
			if (SettingsManager.Current.General.UseMetricUnits)
			{
				DepthLabel.Text = $"{num}m";
			}
			else
			{
				DepthLabel.Text = $"{num}ft";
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
		return new List<MethodInfo>(9)
		{
			new MethodInfo(MethodName.OnReady, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.MarkDirty, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnSettingsSaved, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.UpdateBiomes, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetDepthInPixels, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "depth", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.GetCurrentIndicatedDepth, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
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
		if (method == MethodName.OnDestroy && args.Count == 0)
		{
			OnDestroy();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.MarkDirty && args.Count == 0)
		{
			MarkDirty();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnSettingsSaved && args.Count == 0)
		{
			OnSettingsSaved();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.UpdateBiomes && args.Count == 0)
		{
			UpdateBiomes();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GetDepthInPixels && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<float>(GetDepthInPixels(VariantUtils.ConvertTo<float>(in args[0])));
			return true;
		}
		if (method == MethodName.GetCurrentIndicatedDepth && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<float>(GetCurrentIndicatedDepth());
			return true;
		}
		if (method == MethodName.OnUpdate && args.Count == 1)
		{
			OnUpdate(VariantUtils.ConvertTo<double>(in args[0]));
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
		if (method == MethodName.OnDestroy)
		{
			return true;
		}
		if (method == MethodName.MarkDirty)
		{
			return true;
		}
		if (method == MethodName.OnSettingsSaved)
		{
			return true;
		}
		if (method == MethodName.UpdateBiomes)
		{
			return true;
		}
		if (method == MethodName.GetDepthInPixels)
		{
			return true;
		}
		if (method == MethodName.GetCurrentIndicatedDepth)
		{
			return true;
		}
		if (method == MethodName.OnUpdate)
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
		if (name == PropertyName.Parent)
		{
			Parent = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.Bar)
		{
			Bar = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.HeightReference)
		{
			HeightReference = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.BiomeMarker)
		{
			BiomeMarker = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.BiomeSpacer)
		{
			BiomeSpacer = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.Indicator)
		{
			Indicator = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.IndicatorSizeY)
		{
			IndicatorSizeY = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName.DepthLabel)
		{
			DepthLabel = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == PropertyName.IndicatorOffset)
		{
			IndicatorOffset = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName._lastDepth)
		{
			_lastDepth = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName._framesUntilDirty)
		{
			_framesUntilDirty = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.Parent)
		{
			value = VariantUtils.CreateFrom(in Parent);
			return true;
		}
		if (name == PropertyName.Bar)
		{
			value = VariantUtils.CreateFrom(in Bar);
			return true;
		}
		if (name == PropertyName.HeightReference)
		{
			value = VariantUtils.CreateFrom(in HeightReference);
			return true;
		}
		if (name == PropertyName.BiomeMarker)
		{
			value = VariantUtils.CreateFrom(in BiomeMarker);
			return true;
		}
		if (name == PropertyName.BiomeSpacer)
		{
			value = VariantUtils.CreateFrom(in BiomeSpacer);
			return true;
		}
		if (name == PropertyName.Indicator)
		{
			value = VariantUtils.CreateFrom(in Indicator);
			return true;
		}
		if (name == PropertyName.IndicatorSizeY)
		{
			value = VariantUtils.CreateFrom(in IndicatorSizeY);
			return true;
		}
		if (name == PropertyName.DepthLabel)
		{
			value = VariantUtils.CreateFrom(in DepthLabel);
			return true;
		}
		if (name == PropertyName.IndicatorOffset)
		{
			value = VariantUtils.CreateFrom(in IndicatorOffset);
			return true;
		}
		if (name == PropertyName._lastDepth)
		{
			value = VariantUtils.CreateFrom(in _lastDepth);
			return true;
		}
		if (name == PropertyName._framesUntilDirty)
		{
			value = VariantUtils.CreateFrom(in _framesUntilDirty);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, PropertyName.Parent, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Bar, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.HeightReference, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.BiomeMarker, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.BiomeSpacer, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.Indicator, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.IndicatorSizeY, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.DepthLabel, PropertyHint.NodeType, "Label", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName.IndicatorOffset, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Int, PropertyName._lastDepth, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName._framesUntilDirty, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.Parent, Variant.From(in Parent));
		info.AddProperty(PropertyName.Bar, Variant.From(in Bar));
		info.AddProperty(PropertyName.HeightReference, Variant.From(in HeightReference));
		info.AddProperty(PropertyName.BiomeMarker, Variant.From(in BiomeMarker));
		info.AddProperty(PropertyName.BiomeSpacer, Variant.From(in BiomeSpacer));
		info.AddProperty(PropertyName.Indicator, Variant.From(in Indicator));
		info.AddProperty(PropertyName.IndicatorSizeY, Variant.From(in IndicatorSizeY));
		info.AddProperty(PropertyName.DepthLabel, Variant.From(in DepthLabel));
		info.AddProperty(PropertyName.IndicatorOffset, Variant.From(in IndicatorOffset));
		info.AddProperty(PropertyName._lastDepth, Variant.From(in _lastDepth));
		info.AddProperty(PropertyName._framesUntilDirty, Variant.From(in _framesUntilDirty));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.Parent, out var value))
		{
			Parent = value.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.Bar, out var value2))
		{
			Bar = value2.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.HeightReference, out var value3))
		{
			HeightReference = value3.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.BiomeMarker, out var value4))
		{
			BiomeMarker = value4.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.BiomeSpacer, out var value5))
		{
			BiomeSpacer = value5.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.Indicator, out var value6))
		{
			Indicator = value6.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.IndicatorSizeY, out var value7))
		{
			IndicatorSizeY = value7.As<int>();
		}
		if (info.TryGetProperty(PropertyName.DepthLabel, out var value8))
		{
			DepthLabel = value8.As<Label>();
		}
		if (info.TryGetProperty(PropertyName.IndicatorOffset, out var value9))
		{
			IndicatorOffset = value9.As<int>();
		}
		if (info.TryGetProperty(PropertyName._lastDepth, out var value10))
		{
			_lastDepth = value10.As<int>();
		}
		if (info.TryGetProperty(PropertyName._framesUntilDirty, out var value11))
		{
			_framesUntilDirty = value11.As<int>();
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
