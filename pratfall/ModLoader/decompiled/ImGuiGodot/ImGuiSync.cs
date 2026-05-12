using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using ImGuiNET;

namespace ImGuiGodot;

[ScriptPath("res://addons/imgui-godot/ImGuiGodot/ImGuiSync.cs")]
public class ImGuiSync : GodotObject
{
	public new class MethodName : GodotObject.MethodName
	{
		public static readonly StringName SyncPtrs = "SyncPtrs";
	}

	public new class PropertyName : GodotObject.PropertyName
	{
	}

	public new class SignalName : GodotObject.SignalName
	{
	}

	public static readonly StringName GetImGuiPtrs = "GetImGuiPtrs";

	public static void SyncPtrs()
	{
		long[] array = (long[])Engine.GetSingleton("ImGuiGD").Call(GetImGuiPtrs, ImGui.GetVersion(), Marshal.SizeOf<ImGuiIO>(), Marshal.SizeOf<ImDrawVert>(), 2, 2);
		if (array.Length != 3)
		{
			throw new NotSupportedException("ImGui version mismatch");
		}
		checked
		{
			ImGui.SetCurrentContext((nint)array[0]);
			ImGui.SetAllocatorFunctions((nint)array[1], (nint)array[2]);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(1)
		{
			new MethodInfo(MethodName.SyncPtrs, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.SyncPtrs && args.Count == 0)
		{
			SyncPtrs();
			ret = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool InvokeGodotClassStaticMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.SyncPtrs && args.Count == 0)
		{
			SyncPtrs();
			ret = default(godot_variant);
			return true;
		}
		ret = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName.SyncPtrs)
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
}
