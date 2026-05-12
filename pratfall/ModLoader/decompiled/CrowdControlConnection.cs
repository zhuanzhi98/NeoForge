#define DEBUG
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using Godot;
using Godot.Bridge;
using Godot.Collections;
using Godot.NativeInterop;

[ScriptPath("res://addons/crowdcontrol/CrowdControlConnection.cs")]
public class CrowdControlConnection : GenericTwitchConnection
{
	public new class MethodName : GenericTwitchConnection.MethodName
	{
		public new static readonly StringName _EnterTree = "_EnterTree";

		public new static readonly StringName ConnectSocket = "ConnectSocket";

		public static readonly StringName LoginWith = "LoginWith";

		public static readonly StringName Subscribe = "Subscribe";

		public static readonly StringName StartSession = "StartSession";

		public static readonly StringName StopSession = "StopSession";

		public static readonly StringName DecodeJWT = "DecodeJWT";

		public new static readonly StringName FinishEffect = "FinishEffect";
	}

	public new class PropertyName : GenericTwitchConnection.PropertyName
	{
		public static readonly StringName IsLoggedIn = "IsLoggedIn";

		public static readonly StringName connectionId = "connectionId";

		public static readonly StringName token = "token";

		public static readonly StringName jwtObject = "jwtObject";

		public static readonly StringName gameSessionId = "gameSessionId";
	}

	public new class SignalName : GenericTwitchConnection.SignalName
	{
	}

	public Action OnReadyToLogin;

	public Action OnLoggedIn;

	private string connectionId;

	private string token;

	private Dictionary jwtObject;

	private string gameSessionId;

	public bool IsLoggedIn => token.IsNotNullOrEmpty();

	public CrowdControlConnection()
	{
	}

	public CrowdControlConnection(string id, CrowdControlEffectMapping mapping)
		: base(id, mapping)
	{
	}

	public override void _EnterTree()
	{
		base._EnterTree();
		if (webSocket != null)
		{
			WebSocketClientThreaded webSocketClientThreaded = webSocket;
			webSocketClientThreaded.OnConnected = (Action<WebSocketClientThreaded>)Delegate.Combine(webSocketClientThreaded.OnConnected, (Action<WebSocketClientThreaded>)delegate
			{
				webSocket?.Send("{ \"action\": \"whoami\" }");
			});
		}
	}

	protected override void ConnectSocket()
	{
		try
		{
			webSocket?.Start("wss://pubsub.crowdcontrol.live/");
		}
		catch
		{
		}
	}

	protected override void OnReceived(WebSocketClientThreaded socket, string msg)
	{
		try
		{
			if (string.IsNullOrEmpty(msg) || msg == "pong")
			{
				return;
			}
			Dictionary dictionary = Json.ParseString(msg).AsGodotDictionary();
			if (!dictionary.TryGetValue("type", out var value))
			{
				return;
			}
			if (value.AsString() == "whoami")
			{
				connectionId = dictionary["payload"].AsGodotDictionary()["connectionID"].AsString();
				OnReadyToLogin?.Invoke();
			}
			if (value.AsString() == "login-success")
			{
				Dictionary dictionary2 = dictionary["payload"].AsGodotDictionary();
				if (!dictionary2.ContainsKey("token"))
				{
					Log.Error("No token in login success response. Login failed.", null, "C:\\Dev\\pratfall\\Project\\addons\\crowdcontrol\\CrowdControlConnection.cs", 81);
					return;
				}
				token = dictionary2["token"].AsString();
				string jsonString = DecodeJWT(token);
				jwtObject = Json.ParseString(jsonString).AsGodotDictionary();
				Subscribe();
			}
			if (value.AsString() == "subscription-result")
			{
				OnLoggedIn?.Invoke();
				StartSession();
			}
			if (value.AsString() == "effect-request")
			{
				Dictionary dictionary3 = dictionary["payload"].AsGodotDictionary();
				Dictionary dictionary4 = dictionary3["effect"].AsGodotDictionary();
				CCEffect effectForId = GetEffectForId(dictionary4["effectID"].AsString());
				if (effectForId == null || !effectForId.CanRun())
				{
					FinishEffect(effectForId, dictionary3, "failTemporary");
					return;
				}
				string username = dictionary3["requester"].AsGodotDictionary()["name"].AsString();
				_effectInstances.Add(new CCEffectInstance(effectForId, dictionary3, username));
			}
		}
		catch
		{
		}
	}

	public bool LoginWith(string platform)
	{
		try
		{
			if (!connectionId.IsNotNullOrEmpty())
			{
				return false;
			}
			OS.ShellOpen("https://auth.crowdcontrol.live/?platform=" + platform + "&connectionID=" + connectionId);
		}
		catch
		{
		}
		return true;
	}

	private void Subscribe()
	{
		try
		{
			string value = jwtObject["ccUID"].AsString();
			string message = $"{{\n  \"action\": \"subscribe\",\n  \"data\": {{\n    \"token\": \"{token}\",\n    \"topics\": [\n      \"pub/{value}\"\n    ]\n  }}\n}}";
			webSocket?.Send(message);
		}
		catch
		{
		}
	}

	public void StartSession()
	{
		try
		{
			string json = "{\n  \"gamePackID\": \"" + gameId + "\",\n  \"effectReportArgs\": []\n}";
			string url = "https://openapi.crowdcontrol.live/game-session/start";
			DoHttpRequest(url, json, delegate(Dictionary dict)
			{
				gameSessionId = dict["gameSessionID"].AsString();
			});
		}
		catch
		{
		}
	}

	public void StopSession()
	{
		try
		{
			ClearQueuedEffects();
			string json = "{\n  \"gameSessionID\": \"" + gameSessionId + "\"\n}";
			string url = "https://openapi.crowdcontrol.live/game-session/stop";
			DoHttpRequest(url, json, delegate
			{
			});
		}
		catch
		{
		}
	}

	private void DoHttpRequest(string url, string json, Action<Dictionary> callback)
	{
		try
		{
			if (this.IsValid())
			{
				HttpRequest httpRequest = new HttpRequest();
				AddChild(httpRequest, forceReadableName: false, InternalMode.Disabled);
				httpRequest.RequestCompleted += delegate(long result, long responseCode, string[] strings, byte[] body)
				{
					string text = Encoding.UTF8.GetString(body);
					GD.Print("Response Code: ", responseCode);
					GD.Print("Response Body: ", text);
					Dictionary obj2 = Json.ParseString(text).AsGodotDictionary();
					callback(obj2);
				};
				string[] customHeaders = new string[3]
				{
					"Authorization: cc-auth-token " + token,
					"User-Agent: CrowdControlNet/1.0",
					"Content-Type: application/json"
				};
				Error error = httpRequest.Request(url, customHeaders, HttpClient.Method.Post, json);
				if (error != Error.Ok)
				{
					GD.PrintErr("Failed to send request: ", error);
					RemoveChild(httpRequest);
				}
			}
		}
		catch
		{
		}
	}

	private string DecodeJWT(string input)
	{
		string text = input.Split(".")[1];
		text = text.Replace('_', '/').Replace('-', '+');
		switch (text.Length % 4)
		{
		case 2:
			text += "==";
			break;
		case 3:
			text += "=";
			break;
		}
		byte[] bytes = Convert.FromBase64String(text);
		return Encoding.UTF8.GetString(bytes);
	}

	protected override void FinishEffect(CCEffect effect, Dictionary payload, string status)
	{
		try
		{
			string value = payload["requestID"].AsString();
			string message = $"{{\"action\":\"rpc\",\"data\":{{\n  \"token\": \"{token}\",\n  \"call\": {{\n    \"type\": \"call\",\n    \"id\": \"{Guid.NewGuid().ToString()}\",\n    \"method\": \"effectResponse\",\n    \"args\": [{{\n  \"id\": \"{Guid.NewGuid().ToString()}\",\n  \"request\": \"{value}\",\n  \"status\": \"{status}\",\n  \"message\": \"\",\n  \"stamp\": {(long)Time.GetUnixTimeFromSystem()}\n}}]\n  }}\n}}}}";
			webSocket.Send(message);
		}
		catch
		{
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(8)
		{
			new MethodInfo(MethodName._EnterTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ConnectSocket, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.LoginWith, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "platform", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.Subscribe, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.StartSession, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.StopSession, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.DecodeJWT, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "input", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.FinishEffect, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "effect", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Resource"), exported: false),
				new PropertyInfo(Variant.Type.Dictionary, "payload", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "status", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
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
		if (method == MethodName.ConnectSocket && args.Count == 0)
		{
			ConnectSocket();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.LoginWith && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<bool>(LoginWith(VariantUtils.ConvertTo<string>(in args[0])));
			return true;
		}
		if (method == MethodName.Subscribe && args.Count == 0)
		{
			Subscribe();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.StartSession && args.Count == 0)
		{
			StartSession();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.StopSession && args.Count == 0)
		{
			StopSession();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.DecodeJWT && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<string>(DecodeJWT(VariantUtils.ConvertTo<string>(in args[0])));
			return true;
		}
		if (method == MethodName.FinishEffect && args.Count == 3)
		{
			FinishEffect(VariantUtils.ConvertTo<CCEffect>(in args[0]), VariantUtils.ConvertTo<Dictionary>(in args[1]), VariantUtils.ConvertTo<string>(in args[2]));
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
		if (method == MethodName.ConnectSocket)
		{
			return true;
		}
		if (method == MethodName.LoginWith)
		{
			return true;
		}
		if (method == MethodName.Subscribe)
		{
			return true;
		}
		if (method == MethodName.StartSession)
		{
			return true;
		}
		if (method == MethodName.StopSession)
		{
			return true;
		}
		if (method == MethodName.DecodeJWT)
		{
			return true;
		}
		if (method == MethodName.FinishEffect)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.connectionId)
		{
			connectionId = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == PropertyName.token)
		{
			token = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == PropertyName.jwtObject)
		{
			jwtObject = VariantUtils.ConvertTo<Dictionary>(in value);
			return true;
		}
		if (name == PropertyName.gameSessionId)
		{
			gameSessionId = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.IsLoggedIn)
		{
			value = VariantUtils.CreateFrom<bool>(IsLoggedIn);
			return true;
		}
		if (name == PropertyName.connectionId)
		{
			value = VariantUtils.CreateFrom(in connectionId);
			return true;
		}
		if (name == PropertyName.token)
		{
			value = VariantUtils.CreateFrom(in token);
			return true;
		}
		if (name == PropertyName.jwtObject)
		{
			value = VariantUtils.CreateFrom(in jwtObject);
			return true;
		}
		if (name == PropertyName.gameSessionId)
		{
			value = VariantUtils.CreateFrom(in gameSessionId);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.String, PropertyName.connectionId, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, PropertyName.token, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Dictionary, PropertyName.jwtObject, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, PropertyName.gameSessionId, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, PropertyName.IsLoggedIn, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.connectionId, Variant.From(in connectionId));
		info.AddProperty(PropertyName.token, Variant.From(in token));
		info.AddProperty(PropertyName.jwtObject, Variant.From(in jwtObject));
		info.AddProperty(PropertyName.gameSessionId, Variant.From(in gameSessionId));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.connectionId, out var value))
		{
			connectionId = value.As<string>();
		}
		if (info.TryGetProperty(PropertyName.token, out var value2))
		{
			token = value2.As<string>();
		}
		if (info.TryGetProperty(PropertyName.jwtObject, out var value3))
		{
			jwtObject = value3.As<Dictionary>();
		}
		if (info.TryGetProperty(PropertyName.gameSessionId, out var value4))
		{
			gameSessionId = value4.As<string>();
		}
	}
}
