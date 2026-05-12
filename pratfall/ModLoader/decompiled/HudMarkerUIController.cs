using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/ui/hud/HudMarkerUIController.cs")]
public class HudMarkerUIController : Control, ILifecycleHandler
{
	public new class MethodName : Control.MethodName
	{
		public new static readonly StringName _EnterTree = "_EnterTree";

		public static readonly StringName OnUpdate = "OnUpdate";

		public static readonly StringName OnGetInstances = "OnGetInstances";

		public static readonly StringName ShouldShowMarker = "ShouldShowMarker";

		public static readonly StringName SnapScreenPositionToBorders = "SnapScreenPositionToBorders";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Control.PropertyName
	{
	}

	public new class SignalName : Control.SignalName
	{
	}

	public static HudMarkerUIController Instance;

	private readonly List<HudMarkerComponent> _markers = new List<HudMarkerComponent>();

	private Action<HudMarkerComponent> _getInstancesCallback;

	public override void _EnterTree()
	{
		base._EnterTree();
		Instance = this;
		if (_getInstancesCallback == null)
		{
			_getInstancesCallback = OnGetInstances;
		}
	}

	public void OnUpdate(double delta)
	{
		if (!Player.LocalPlayer.IsValid() || !GetViewport().GetCamera3D().IsValid())
		{
			return;
		}
		for (int i = 0; i < _markers.Count; i++)
		{
			if (!_markers[i].IsValid())
			{
				_markers[i].Control.QueueFree();
				_markers.RemoveAt(i--);
			}
		}
		NodeInstanceRegistry.Instance.GetInstances(_getInstancesCallback);
	}

	private void OnGetInstances(HudMarkerComponent marker)
	{
		if (!_markers.Contains(marker))
		{
			marker.Control.Reparent(this);
			_markers.Add(marker);
		}
		if (ShouldShowMarker(marker))
		{
			marker.Control.Visible = true;
			if (ConvertWorldPositionToScreenPosition(marker.GlobalPosition, out var screenPos))
			{
				marker.Control.GlobalPosition = screenPos - marker.Control.PivotOffset;
			}
			else if (marker.ShowOffScreenAtBorder)
			{
				Vector2 globalPosition = SnapScreenPositionToBorders(marker.GlobalPosition) - marker.Control.PivotOffset;
				globalPosition.X = Mathf.Clamp(globalPosition.X, 0f, base.Size.X - marker.Control.Size.X);
				globalPosition.Y = Mathf.Clamp(globalPosition.Y, 0f, base.Size.Y - marker.Control.Size.Y);
				marker.Control.GlobalPosition = globalPosition;
			}
			else
			{
				marker.Control.Visible = false;
			}
		}
		else
		{
			marker.Control.Visible = false;
		}
	}

	private bool ShouldShowMarker(HudMarkerComponent marker)
	{
		if (!marker.Enabled)
		{
			return false;
		}
		if (marker.MaxDistance > 0f && Player.LocalPlayer.GlobalPosition.DistanceSquaredTo(marker.GlobalPosition) > marker.MaxDistance * marker.MaxDistance)
		{
			return false;
		}
		if (marker.MinDistance > 0f && Player.LocalPlayer.GlobalPosition.DistanceSquaredTo(marker.GlobalPosition) < marker.MinDistance * marker.MinDistance)
		{
			return false;
		}
		return true;
	}

	private bool ConvertWorldPositionToScreenPosition(Vector3 worldPos, out Vector2 screenPos)
	{
		Camera3D camera3D = GetViewport().GetCamera3D();
		screenPos = camera3D.UnprojectPosition(worldPos);
		if (worldPos.DistanceSquaredTo(camera3D.GlobalPosition) > 1600f)
		{
			worldPos = (worldPos - camera3D.GlobalPosition).Normalized() * 40f + camera3D.GlobalPosition;
		}
		return camera3D.IsPositionInFrustum(worldPos);
	}

	private Vector2 SnapScreenPositionToBorders(Vector3 worldPos)
	{
		Camera3D camera3D = GetViewport().GetCamera3D();
		Vector2 vector = base.Size / 2f;
		Vector3 vector2 = (worldPos - camera3D.GlobalPosition).Normalized();
		Vector3 vector3 = camera3D.GlobalTransform.Basis.Inverse() * vector2;
		Vector2 vector4 = new Vector2(vector3.X, 0f - vector3.Y).Normalized();
		if (vector4.IsEqualApprox(Vector2.Zero))
		{
			vector4 = Vector2.Down;
		}
		Vector2 vector5 = vector;
		Vector2 vector6 = vector + vector4 * vector5.Length();
		return new Vector2(Mathf.Clamp(vector6.X, 0f, base.Size.X), Mathf.Clamp(vector6.Y, 0f, base.Size.Y));
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(6)
		{
			new MethodInfo(MethodName._EnterTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnUpdate, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.OnGetInstances, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "marker", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(MethodName.ShouldShowMarker, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "marker", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(MethodName.SnapScreenPositionToBorders, new PropertyInfo(Variant.Type.Vector2, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "worldPos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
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
		if (method == MethodName._EnterTree && args.Count == 0)
		{
			_EnterTree();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnUpdate && args.Count == 1)
		{
			OnUpdate(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnGetInstances && args.Count == 1)
		{
			OnGetInstances(VariantUtils.ConvertTo<HudMarkerComponent>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ShouldShowMarker && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<bool>(ShouldShowMarker(VariantUtils.ConvertTo<HudMarkerComponent>(in args[0])));
			return true;
		}
		if (method == MethodName.SnapScreenPositionToBorders && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<Vector2>(SnapScreenPositionToBorders(VariantUtils.ConvertTo<Vector3>(in args[0])));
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
		if (method == MethodName._EnterTree)
		{
			return true;
		}
		if (method == MethodName.OnUpdate)
		{
			return true;
		}
		if (method == MethodName.OnGetInstances)
		{
			return true;
		}
		if (method == MethodName.ShouldShowMarker)
		{
			return true;
		}
		if (method == MethodName.SnapScreenPositionToBorders)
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
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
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
