using Godot;
using ImGuiNET;

namespace ImGuiGodot.Internal;

internal sealed class InputLocal : Input
{
	protected override void UpdateMousePos(ImGuiIOPtr io)
	{
	}

	public override bool ProcessInput(InputEvent evt)
	{
		if (evt is InputEventMouseMotion inputEventMouseMotion)
		{
			ImGuiIOPtr iO = ImGui.GetIO();
			Vector2 position = inputEventMouseMotion.Position;
			iO.AddMousePosEvent(position.X, position.Y);
			inputEventMouseMotion.Dispose();
			return iO.WantCaptureMouse;
		}
		return HandleEvent(evt);
	}
}
