using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.Collections;
using Godot.NativeInterop;

[ScriptPath("res://addons/crowdcontrol/ChaosTricksConnection.cs")]
public class ChaosTricksConnection : GenericTwitchConnection
{
	public new class MethodName : GenericTwitchConnection.MethodName
	{
		public new static readonly StringName IsConnected = "IsConnected";

		public new static readonly StringName ConnectSocket = "ConnectSocket";
	}

	public new class PropertyName : GenericTwitchConnection.PropertyName
	{
	}

	public new class SignalName : GenericTwitchConnection.SignalName
	{
	}

	public bool IsConnected()
	{
		if (webSocket != null)
		{
			return webSocket.IsConnected;
		}
		return false;
	}

	public ChaosTricksConnection()
	{
	}

	public ChaosTricksConnection(string id, CrowdControlEffectMapping mapping)
		: base(id, mapping)
	{
	}

	protected override void ConnectSocket()
	{
		webSocket.Start("ws://127.0.0.1:13715/chaostricks_" + gameId);
	}

	protected override void OnReceived(WebSocketClientThreaded socket, string msg)
	{
		Dictionary dictionary = Json.ParseString(msg).AsGodotDictionary();
		if (!dictionary.TryGetValue("type", out var value) || !(value.AsString() == "event"))
		{
			return;
		}
		string data = dictionary["data"].AsString();
		System.Collections.Generic.Dictionary<string, string> dictionary2 = ParseData(data);
		if (dictionary2.ContainsKey("EventID") && dictionary2.ContainsKey("UserName"))
		{
			string text = dictionary2["EventID"];
			if (text == "spawn_random_animal")
			{
				text = "bonk";
			}
			CCEffect effectForId = GetEffectForId(text);
			string username = dictionary2["UserName"];
			if (effectForId != null && effectForId.CanRun())
			{
				_effectInstances.Add(new CCEffectInstance(effectForId, new Dictionary(), username));
			}
		}
	}

	private System.Collections.Generic.Dictionary<string, string> ParseData(string data)
	{
		string[] array = data.Split('&');
		System.Collections.Generic.Dictionary<string, string> dictionary = new System.Collections.Generic.Dictionary<string, string>();
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (text.Contains("="))
			{
				string[] array3 = text.Split('=');
				dictionary[array3[0]] = array3[1];
			}
			else
			{
				dictionary[text] = "";
			}
		}
		return dictionary;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(2)
		{
			new MethodInfo(MethodName.IsConnected, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ConnectSocket, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.IsConnected && args.Count == 0)
		{
			ret = VariantUtils.CreateFrom<bool>(IsConnected());
			return true;
		}
		if (method == MethodName.ConnectSocket && args.Count == 0)
		{
			ConnectSocket();
			ret = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName.IsConnected)
		{
			return true;
		}
		if (method == MethodName.ConnectSocket)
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
