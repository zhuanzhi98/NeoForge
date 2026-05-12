using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.Collections;
using Godot.NativeInterop;

[Tool]
[GlobalClass]
[ScriptPath("res://scripts/localization/LocalizationInputActionsScripting.cs")]
public class LocalizationInputActionsScripting : LocalizationScripting
{
	public new class MethodName : LocalizationScripting.MethodName
	{
		public new static readonly StringName GetLocalizedValues = "GetLocalizedValues";
	}

	public new class PropertyName : LocalizationScripting.PropertyName
	{
	}

	public new class SignalName : LocalizationScripting.SignalName
	{
	}

	private const string InputPrefix = "input/";

	public override Array<string[]> GetLocalizedValues()
	{
		return new Array<string[]>();
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(1)
		{
			new MethodInfo(MethodName.GetLocalizedValues, new PropertyInfo(Variant.Type.Array, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.GetLocalizedValues && args.Count == 0)
		{
			Array<string[]> localizedValues = GetLocalizedValues();
			ret = VariantUtils.CreateFromArray(localizedValues);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName.GetLocalizedValues)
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
