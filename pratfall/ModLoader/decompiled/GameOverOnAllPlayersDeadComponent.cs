using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[ScriptPath("res://scripts/gameplay/components/GameOverOnAllPlayersDeadComponent.cs")]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public class GameOverOnAllPlayersDeadComponent : Node, IComponent, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnReady = "OnReady";

		public static readonly StringName OnStart = "OnStart";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName Reset = "Reset";

		public static readonly StringName ShowGameOver = "ShowGameOver";

		public static readonly StringName AreAllPlayersDead = "AreAllPlayersDead";

		public static readonly StringName AreAllPlayersStill = "AreAllPlayersStill";

		public static readonly StringName ReviveAllPlayers = "ReviveAllPlayers";

		public new static readonly StringName _Process = "_Process";

		public static readonly StringName FinishGameOver = "FinishGameOver";

		public static readonly StringName TriggerGameOverFromOutside = "TriggerGameOverFromOutside";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName GameOverDelay = "GameOverDelay";

		public static readonly StringName MinVelocity = "MinVelocity";

		public static readonly StringName Timeout = "Timeout";

		public static readonly StringName _gameOver = "_gameOver";

		public static readonly StringName _isFinished = "_isFinished";

		public static readonly StringName _fullRevivesLeft = "_fullRevivesLeft";
	}

	public new class SignalName : Node.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public float GameOverDelay = 2f;

	[Export(PropertyHint.None, "")]
	public float MinVelocity = 0.5f;

	[Export(PropertyHint.None, "")]
	public float Timeout = 20f;

	private bool _gameOver;

	private bool _isFinished;

	private JobHandle _timeoutJob;

	private JobHandle _gameOverJob;

	private int _fullRevivesLeft;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	public void OnStart()
	{
		switch (CustomGameManager.GetGameSettings(CustomGameSettings.CheckpointAtHydrant, CustomGameSettingsCheckPointAtHydrant.Off))
		{
		case CustomGameSettingsCheckPointAtHydrant.Off:
			_fullRevivesLeft = 0;
			break;
		case CustomGameSettingsCheckPointAtHydrant.One:
			_fullRevivesLeft = 1;
			break;
		case CustomGameSettingsCheckPointAtHydrant.Two:
			_fullRevivesLeft = 2;
			break;
		case CustomGameSettingsCheckPointAtHydrant.Three:
			_fullRevivesLeft = 3;
			break;
		case CustomGameSettingsCheckPointAtHydrant.Four:
			_fullRevivesLeft = 4;
			break;
		case CustomGameSettingsCheckPointAtHydrant.Five:
			_fullRevivesLeft = 5;
			break;
		case CustomGameSettingsCheckPointAtHydrant.Infinite:
			_fullRevivesLeft = -1;
			break;
		}
	}

	public void OnDestroy()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 115)
		{
			ShowGameOver(eventData.GetEvent<NetworkEvent<bool>>().Value);
		}
	}

	public void Reset()
	{
		_gameOver = false;
		_isFinished = false;
		Job.Cancel(ref _timeoutJob);
		Job.Cancel(ref _gameOverJob);
	}

	private void ShowGameOver(bool success)
	{
		GameOverUIController.Instance.Show(success);
	}

	private bool AreAllPlayersDead()
	{
		if (!PlayerManager.Instance.IsValid())
		{
			return false;
		}
		foreach (Player item in PlayerManager.Instance.GetAllPlayer())
		{
			if (item.IsValid() && (!item.DeathComponent.IsDead() || item.PlayerCheckpointComponent.HasCheckpoint))
			{
				return false;
			}
		}
		return PlayerManager.Instance.GetAllPlayer().Count > 0;
	}

	private bool AreAllPlayersStill()
	{
		foreach (Player item in PlayerManager.Instance.GetAllPlayer())
		{
			if (item.LinearVelocity.LengthSquared() > MinVelocity * MinVelocity)
			{
				return false;
			}
		}
		return true;
	}

	private void ReviveAllPlayers()
	{
		if (!PlayerManager.Instance.IsValid())
		{
			return;
		}
		Vector3 pos = new Vector3(0f, 0f, 0f);
		if (PlayerSpawnManager.Instance.IsValid())
		{
			pos = PlayerSpawnManager.Instance.GlobalPosition;
		}
		foreach (Node instance in NodeInstanceRegistry.Instance.GetInstances(typeof(BiomeFlagPoleComponent)))
		{
			BiomeFlagPoleComponent biomeFlagPoleComponent = instance as BiomeFlagPoleComponent;
			if (biomeFlagPoleComponent.IsValid() && biomeFlagPoleComponent.IsActivated && biomeFlagPoleComponent.GlobalPosition.Y < pos.Y && biomeFlagPoleComponent.Entity.InteractableReviveAllComponent.IsValid())
			{
				pos = biomeFlagPoleComponent.Entity.InteractableReviveAllComponent.RevivePoint.GlobalPosition;
			}
		}
		foreach (Player item in PlayerManager.Instance.GetAllPlayer())
		{
			if (item.IsValid() && item.PlayerReviveComponent.IsValid() && item.DeathComponent.IsDead())
			{
				item.PlayerReviveComponent.RequestRevive(pos, 150, freeze: true, directRevive: false, playEffects: true);
			}
		}
	}

	public override void _Process(double delta)
	{
		base._Process(delta);
		if (WinGameOnDeathComponent.IsWinning || !Entity.NetworkComponent.HasAuthority())
		{
			return;
		}
		if (!_gameOver && AreAllPlayersDead())
		{
			if (_fullRevivesLeft == -1 || _fullRevivesLeft > 0)
			{
				if (AreAllPlayersStill())
				{
					if (_fullRevivesLeft != -1)
					{
						_fullRevivesLeft--;
					}
					ReviveAllPlayers();
				}
				return;
			}
			_gameOver = true;
			_isFinished = false;
			_timeoutJob = WaitJob.Create(delegate
			{
				FinishGameOver();
			}, Timeout);
		}
		if (_isFinished || !_gameOver)
		{
			return;
		}
		if (AreAllPlayersStill())
		{
			_isFinished = true;
			_gameOverJob = WaitJob.Create(delegate
			{
				FinishGameOver();
			}, GameOverDelay);
		}
		if (Input.IsActionJustPressed(InputActions.TogglePauseMenu))
		{
			_isFinished = true;
			FinishGameOver();
		}
	}

	private void FinishGameOver()
	{
		Job.Cancel(ref _timeoutJob);
		Job.Cancel(ref _gameOverJob);
		if (AreAllPlayersDead())
		{
			ShowGameOver(success: false);
			Entity.NetworkComponent.SendEvent(115, new NetworkEvent<bool>(value: false), NetworkMessageSendOption.Reliable, "Constants.EventIdGameOver");
		}
		else
		{
			Reset();
		}
	}

	public void TriggerGameOverFromOutside(bool success)
	{
		ShowGameOver(success);
		Entity.NetworkComponent.SendEvent(115, new NetworkEvent<bool>(success), NetworkMessageSendOption.Reliable, "Constants.EventIdGameOver");
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(12)
		{
			new MethodInfo(MethodName.OnReady, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnStart, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.Reset, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ShowGameOver, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "success", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.AreAllPlayersDead, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.AreAllPlayersStill, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ReviveAllPlayers, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName._Process, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.FinishGameOver, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.TriggerGameOverFromOutside, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "success", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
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
		if (method == MethodName.OnDestroy && args.Count == 0)
		{
			OnDestroy();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.Reset && args.Count == 0)
		{
			Reset();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ShowGameOver && args.Count == 1)
		{
			ShowGameOver(VariantUtils.ConvertTo<bool>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.AreAllPlayersDead && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<bool>(AreAllPlayersDead());
			return true;
		}
		if (method == MethodName.AreAllPlayersStill && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<bool>(AreAllPlayersStill());
			return true;
		}
		if (method == MethodName.ReviveAllPlayers && args.Count == 0)
		{
			ReviveAllPlayers();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._Process && args.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.FinishGameOver && args.Count == 0)
		{
			FinishGameOver();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.TriggerGameOverFromOutside && args.Count == 1)
		{
			TriggerGameOverFromOutside(VariantUtils.ConvertTo<bool>(in args[0]));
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
		if (method == MethodName.OnDestroy)
		{
			return true;
		}
		if (method == MethodName.Reset)
		{
			return true;
		}
		if (method == MethodName.ShowGameOver)
		{
			return true;
		}
		if (method == MethodName.AreAllPlayersDead)
		{
			return true;
		}
		if (method == MethodName.AreAllPlayersStill)
		{
			return true;
		}
		if (method == MethodName.ReviveAllPlayers)
		{
			return true;
		}
		if (method == MethodName._Process)
		{
			return true;
		}
		if (method == MethodName.FinishGameOver)
		{
			return true;
		}
		if (method == MethodName.TriggerGameOverFromOutside)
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
		if (name == PropertyName.GameOverDelay)
		{
			GameOverDelay = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.MinVelocity)
		{
			MinVelocity = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.Timeout)
		{
			Timeout = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._gameOver)
		{
			_gameOver = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._isFinished)
		{
			_isFinished = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._fullRevivesLeft)
		{
			_fullRevivesLeft = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.GameOverDelay)
		{
			value = VariantUtils.CreateFrom(in GameOverDelay);
			return true;
		}
		if (name == PropertyName.MinVelocity)
		{
			value = VariantUtils.CreateFrom(in MinVelocity);
			return true;
		}
		if (name == PropertyName.Timeout)
		{
			value = VariantUtils.CreateFrom(in Timeout);
			return true;
		}
		if (name == PropertyName._gameOver)
		{
			value = VariantUtils.CreateFrom(in _gameOver);
			return true;
		}
		if (name == PropertyName._isFinished)
		{
			value = VariantUtils.CreateFrom(in _isFinished);
			return true;
		}
		if (name == PropertyName._fullRevivesLeft)
		{
			value = VariantUtils.CreateFrom(in _fullRevivesLeft);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, PropertyName.GameOverDelay, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.MinVelocity, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.Timeout, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName._gameOver, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName._isFinished, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName._fullRevivesLeft, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.GameOverDelay, Variant.From(in GameOverDelay));
		info.AddProperty(PropertyName.MinVelocity, Variant.From(in MinVelocity));
		info.AddProperty(PropertyName.Timeout, Variant.From(in Timeout));
		info.AddProperty(PropertyName._gameOver, Variant.From(in _gameOver));
		info.AddProperty(PropertyName._isFinished, Variant.From(in _isFinished));
		info.AddProperty(PropertyName._fullRevivesLeft, Variant.From(in _fullRevivesLeft));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.GameOverDelay, out var value))
		{
			GameOverDelay = value.As<float>();
		}
		if (info.TryGetProperty(PropertyName.MinVelocity, out var value2))
		{
			MinVelocity = value2.As<float>();
		}
		if (info.TryGetProperty(PropertyName.Timeout, out var value3))
		{
			Timeout = value3.As<float>();
		}
		if (info.TryGetProperty(PropertyName._gameOver, out var value4))
		{
			_gameOver = value4.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._isFinished, out var value5))
		{
			_isFinished = value5.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._fullRevivesLeft, out var value6))
		{
			_fullRevivesLeft = value6.As<int>();
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.GameOverOnAllPlayersDeadComponent;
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
