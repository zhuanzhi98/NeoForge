using System.ComponentModel;
using Godot;
using Godot.Bridge;

[Tool]
[GlobalClass]
[ScriptPath("res://scripts/stats/StatsRuntimeBehavior_StuckToPlayer.cs")]
public class StatsRuntimeBehavior_StuckToPlayer : StatsRuntimeBehavior_Bool
{
	public new class MethodName : StatsRuntimeBehavior_Bool.MethodName
	{
	}

	public new class PropertyName : StatsRuntimeBehavior_Bool.PropertyName
	{
	}

	public new class SignalName : StatsRuntimeBehavior_Bool.SignalName
	{
	}

	protected override bool IsValidEvent(IGameEvent eventData)
	{
		if (eventData is GameEvent<IEntity, Node3D> gameEvent && gameEvent.Value2 is Player && gameEvent.Value2 != Player.LocalPlayer && gameEvent.Value1.IsEntityValid() && gameEvent.Value1.NetworkComponent.IsValid() && gameEvent.Value1.NetworkComponent.HasAuthority())
		{
			return true;
		}
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
	}
}
