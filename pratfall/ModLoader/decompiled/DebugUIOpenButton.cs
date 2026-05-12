using System.ComponentModel;
using Godot;
using Godot.Bridge;

[GlobalClass]
[ScriptPath("res://addons/tdd_shared_code/debug/ui/DebugUIOpenButton.cs")]
public class DebugUIOpenButton : Button
{
	public new class MethodName : Button.MethodName
	{
	}

	public new class PropertyName : Button.PropertyName
	{
	}

	public new class SignalName : Button.SignalName
	{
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
