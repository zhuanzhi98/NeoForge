#define DEBUG
using System;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using Godot;

public static class NetworkHelper
{
	private static readonly char[] RoomAlphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789".ToCharArray();

	private const int RoomCodeLength = 6;

	public static string ConvertSenderIdToString(byte senderId)
	{
		if (senderId == byte.MaxValue)
		{
			return "All";
		}
		return senderId.ToString();
	}

	public static uint StableHash(string str)
	{
		uint num = 2166136261u;
		foreach (char c in str)
		{
			num ^= c;
			num *= 16777619;
		}
		return num;
	}

	public static string GetDeterministicSceneKey(Node node)
	{
		string obj = node.SceneFilePath ?? string.Empty;
		string text = node.GetPath().ToString();
		return obj + ":" + text;
	}

	public static uint GetDeterministicSceneStableValue(Node node)
	{
		uint num = StableHash(GetDeterministicSceneKey(node)) & 0x7FFFFFFF;
		if (num == 0)
		{
			num = 1u;
		}
		return num;
	}

	public static string GetRoomCode()
	{
		char[] roomAlphabet = RoomAlphabet;
		int num = 6;
		int num2 = roomAlphabet.Length;
		Span<char> span = ((num > 128) ? ((Span<char>)new char[num]) : stackalloc char[num]);
		Span<char> span2 = span;
		int num3 = 255 / num2 * num2;
		Span<byte> data = stackalloc byte[16];
		int num4 = 0;
		while (num4 < num)
		{
			System.Security.Cryptography.RandomNumberGenerator.Fill(data);
			for (int i = 0; i < data.Length; i++)
			{
				if (num4 >= num)
				{
					break;
				}
				byte b = data[i];
				if (b < num3)
				{
					span2[num4++] = roomAlphabet[b % num2];
				}
			}
		}
		return new string(span2);
	}

	public static void TriggerFirewallPrompt()
	{
		try
		{
			TcpListener tcpListener = new TcpListener(IPAddress.Any, 0);
			tcpListener.Start();
			using TcpClient tcpClient = new TcpClient();
			tcpClient.Connect(IPAddress.Loopback, ((IPEndPoint)tcpListener.LocalEndpoint).Port);
			tcpListener.Stop();
		}
		catch (Exception ex)
		{
			Log.Error("Firewall warmup failed:\n" + ex.Message, null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\helper\\NetworkHelper.cs", 121);
		}
	}

	public static string ConvertMemberIndexToDebugString(byte index)
	{
		if (index == Network.LobbyManager?.LocalLobbyMember?.Index)
		{
			return "Local";
		}
		if (index == 0)
		{
			return "All";
		}
		return index.ToString();
	}
}
