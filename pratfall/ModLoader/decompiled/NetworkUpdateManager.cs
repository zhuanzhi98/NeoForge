using System;
using System.Collections.Generic;
using Godot;

public class NetworkUpdateManager
{
	public static Action<bool> OnNetworkFrameBegin;

	private readonly int _targetFrames;

	private int _passedFrames;

	private double _networkDelta;

	private readonly ByteBufferWriter _writer = new ByteBufferWriter(10240);

	private readonly ByteBufferReader _reader = new ByteBufferReader(0);

	private readonly List<NetworkVarBase> _tempVars = new List<NetworkVarBase>(128);

	private readonly Dictionary<byte, NetworkFrameJitterBuffer> _reliableJitterBuffers = new Dictionary<byte, NetworkFrameJitterBuffer>();

	private readonly Dictionary<byte, NetworkFrameJitterBuffer> _unreliableJitterBuffers = new Dictionary<byte, NetworkFrameJitterBuffer>();

	public static TrackedArrayPool<byte> ArrayPool { get; } = new TrackedArrayPool<byte>();

	public uint NetworkFrameCount { get; private set; }

	public double NetworkTime { get; private set; }

	public bool HasReceivedFullState { get; set; }

	public ushort SessionId { get; private set; }

	public bool IsCreatingFrame { get; private set; }

	public bool IsApplyingFrame { get; private set; }

	public NetworkUpdateManager(int updatesPerSecond = 30)
	{
		_targetFrames = Engine.GetPhysicsTicksPerSecond() / updatesPerSecond;
	}

	public void Cleanup()
	{
		NetworkFrameCount = 0u;
		NetworkTime = 0.0;
		HasReceivedFullState = false;
		SessionId = 0;
		_tempVars.Clear();
		_passedFrames = 0;
		_networkDelta = 0.0;
		IsCreatingFrame = false;
		IsApplyingFrame = false;
		_writer.SeekZero();
		_reader.SeekZero();
		foreach (KeyValuePair<byte, NetworkFrameJitterBuffer> reliableJitterBuffer in _reliableJitterBuffers)
		{
			reliableJitterBuffer.Value.Clear();
		}
		_reliableJitterBuffers.Clear();
		foreach (KeyValuePair<byte, NetworkFrameJitterBuffer> unreliableJitterBuffer in _unreliableJitterBuffers)
		{
			unreliableJitterBuffer.Value.Clear();
		}
		_unreliableJitterBuffers.Clear();
	}

	public void NetworkUpdate(double delta)
	{
		if (Network.ConnectionManager.IsReady)
		{
			Network.VoiceManager.ReadVoiceData();
			NetworkTime += delta;
			_passedFrames++;
			_networkDelta += delta;
			if (_passedFrames >= _targetFrames)
			{
				Network.ConnectionManager.PingAllPlayer(_networkDelta);
				UpdateNetworkFrames();
				Network.CacheManager.ApplyData();
			}
		}
	}

	private void UpdateNetworkFrames()
	{
		Network.ComponentManager.SortNetworkComponents();
		IsCreatingFrame = true;
		CreateAndSendNetworkFrame(NetworkFrameUpdateParams.DefaultReliable);
		CreateAndSendNetworkFrame(NetworkFrameUpdateParams.DefaultUnreliable);
		IsCreatingFrame = false;
		IsApplyingFrame = true;
		foreach (KeyValuePair<byte, NetworkFrameJitterBuffer> reliableJitterBuffer in _reliableJitterBuffers)
		{
			reliableJitterBuffer.Value.ApplyFrames();
		}
		foreach (KeyValuePair<byte, NetworkFrameJitterBuffer> unreliableJitterBuffer in _unreliableJitterBuffers)
		{
			unreliableJitterBuffer.Value.ApplyFrames();
		}
		Network.ComponentManager.UpdateReparentingQueue();
		IsApplyingFrame = false;
		_networkDelta = 0.0;
		_passedFrames = 0;
	}

	public void CreateAndSendNetworkFrame(NetworkFrameUpdateParams updateParams)
	{
		_writer.SeekZero();
		NetworkFrameData frameData = new NetworkFrameData
		{
			IsFullFrame = updateParams.SendFullState,
			SendOption = updateParams.SendOption,
			Receiver = updateParams.TargetPlayer
		};
		OnNetworkFrameBegin?.Invoke(frameData.IsFullFrame);
		WriteSpawnData(ref frameData);
		WriteNetworkVars(ref frameData);
		WriteNetworkEvents(ref frameData);
		if (frameData.HasData())
		{
			SendMessage(frameData);
		}
	}

	private void WriteSpawnData(ref NetworkFrameData frameData)
	{
		List<NetworkSpawnData> list = ((frameData.IsFullFrame && Network.LobbyManager.IsLobbyOwner) ? Network.ComponentManager.GetFullSpawnData() : Network.ComponentManager.GetSpawnData());
		int count = list.Count;
		ByteBufferSizeMarker byteBufferSizeMarker = ByteBufferSizeMarker.Create(_writer);
		_writer.WritePackedUInt32((uint)count);
		for (int i = 0; i < count; i++)
		{
			list[i].Serialize(_writer);
		}
		frameData.SpawnsCount = count;
		frameData.SpawnsDataSize = byteBufferSizeMarker.GetSize();
		if (!frameData.IsFullFrame)
		{
			Network.ComponentManager.ClearSpawnData();
		}
		if (count > 0)
		{
			frameData.SendOption = NetworkMessageSendOption.Reliable;
		}
	}

	private void WriteNetworkVars(ref NetworkFrameData frameData)
	{
		List<NetworkComponent> networkComponents = Network.ComponentManager.GetNetworkComponents();
		int count = networkComponents.Count;
		for (int i = 0; i < count; i++)
		{
			NetworkComponent networkComponent = networkComponents[i];
			if (!networkComponent.IsValid() || networkComponent.NetworkId == NetworkId.Invalid || !networkComponent.HasAuthority())
			{
				continue;
			}
			networkComponent.OnBeforeSerialize();
			int count2 = networkComponent.Vars.Count;
			for (int j = 0; j < count2; j++)
			{
				NetworkVarBase networkVarBase = networkComponent.Vars[j];
				if (!networkVarBase.HasDefaultValue && (frameData.IsFullFrame || (networkVarBase.IsDirty && networkVarBase.SendOption == frameData.SendOption)))
				{
					_tempVars.Add(networkVarBase);
				}
			}
		}
		int count3 = _tempVars.Count;
		ByteBufferSizeMarker byteBufferSizeMarker = ByteBufferSizeMarker.Create(_writer);
		_writer.WritePackedUInt32((uint)count3);
		for (int k = 0; k < count3; k++)
		{
			NetworkVarBase networkVarBase2 = _tempVars[k];
			_writer.Write(networkVarBase2.NetworkId);
			_writer.Write(networkVarBase2.Index);
			uint position = _writer.Position;
			_writer.Write((ushort)0);
			networkVarBase2.Serialize(_writer);
			ushort num = (ushort)(_writer.Position - position - 2);
			_writer.Buffer.Buffer[position] = (byte)(num & 0xFF);
			_writer.Buffer.Buffer[position + 1] = (byte)((num >> 8) & 0xFF);
			if (!frameData.IsFullFrame)
			{
				networkVarBase2.ClearDirty();
			}
		}
		frameData.VarsCount = count3;
		frameData.VarsDataSize = byteBufferSizeMarker.GetSize();
		_tempVars.Clear();
	}

	private void WriteNetworkEvents(ref NetworkFrameData frameData)
	{
		if (!frameData.IsFullFrame)
		{
			bool num = frameData.SendOption == NetworkMessageSendOption.Reliable;
			(ByteBufferWriter, uint) tuple = (num ? Network.EventManager.GetScheduledReliableEvents() : Network.EventManager.GetScheduledUnreliableEvents());
			uint item = tuple.Item2;
			ByteBufferSizeMarker byteBufferSizeMarker = ByteBufferSizeMarker.Create(_writer);
			_writer.WritePackedUInt32(item);
			_writer.Write(tuple.Item1.Buffer.ToSpan());
			frameData.EventsCount = (int)item;
			frameData.EventsDataSize = byteBufferSizeMarker.GetSize();
			if (num)
			{
				Network.EventManager.ClearScheduledReliableEvents();
			}
			else
			{
				Network.EventManager.ClearScheduledUnreliableEvents();
			}
		}
		else
		{
			ByteBufferSizeMarker byteBufferSizeMarker2 = ByteBufferSizeMarker.Create(_writer);
			_writer.WritePackedUInt32(0u);
			frameData.EventsDataSize = byteBufferSizeMarker2.GetSize();
		}
	}

	private void SendMessage(NetworkFrameData frameData)
	{
		if (Network.MessageManager != null)
		{
			if (!frameData.IsFullFrame)
			{
				NetworkFrameCount++;
			}
			frameData.FrameCount = NetworkFrameCount;
			if (NetworkDataCompressor.ShouldCompress((int)_writer.Position))
			{
				int compressedLength;
				byte[] array = NetworkDataCompressor.CompressLz4(_writer.Buffer.ToSpan(), out compressedLength);
				frameData.DataSize = (ushort)compressedLength;
				FrameCompressedNetworkMessage message = new FrameCompressedNetworkMessage
				{
					MessageId = frameData.GetCompressedMessageId(),
					FrameCount = frameData.FrameCount,
					SessionId = SessionId,
					OriginalDataSize = _writer.Position,
					Data = new ReadOnlyMemory<byte>(array, 0, compressedLength)
				};
				Network.MessageManager.SendMessageToMemberIndex(message, frameData.SendOption, frameData.Receiver);
				NetworkDataCompressor.ReturnBuffer(array);
			}
			else
			{
				frameData.DataSize = (int)_writer.Position;
				FrameNetworkMessage message2 = new FrameNetworkMessage
				{
					MessageId = frameData.GetMessageId(),
					FrameCount = frameData.FrameCount,
					SessionId = SessionId,
					Data = _writer.Buffer.ToMemory()
				};
				Network.MessageManager.SendMessageToMemberIndex(message2, frameData.SendOption, frameData.Receiver);
			}
		}
	}

	public void ProcessFullFrameRequestMessage(RequestFullFrameNetworkMessage message, INetworkLobbyMember sender)
	{
		NetworkFrameUpdateParams updateParams = new NetworkFrameUpdateParams
		{
			SendOption = NetworkMessageSendOption.Reliable,
			TargetPlayer = message.SenderIndex,
			SendFullState = true
		};
		CreateAndSendNetworkFrame(updateParams);
		if (Network.LobbyManager.IsLobbyOwner)
		{
			Network.SceneComponentManager.SendDestroyedComponentIdsEvents();
		}
	}

	public void ProcessNetworkFrameMessage(FrameCompressedNetworkMessage message, INetworkLobbyMember sender)
	{
		if (CanProcessMessage(message.MessageId, sender))
		{
			ReadOnlySpan<byte> span = message.Data.Span;
			int decompressedLength;
			byte[] data = NetworkDataCompressor.DecompressLz4(span, (int)message.OriginalDataSize, out decompressedLength);
			bool isFullFrame = message.MessageId == NetworkMessageId.FullFrameCompressed;
			bool isReliable = message.MessageId == NetworkMessageId.FullFrameCompressed || message.MessageId == NetworkMessageId.ReliableFrameCompressed;
			AddDataToJitterBuffers(isFullFrame, isReliable, message.FrameCount, message.SessionId, sender.Index, data, isCompressed: true, span.Length);
		}
	}

	public void ProcessNetworkFrameMessage(FrameNetworkMessage message, INetworkLobbyMember sender)
	{
		if (CanProcessMessage(message.MessageId, sender))
		{
			int length = message.Data.Length;
			byte[] array = ArrayPool.Rent(length);
			message.Data.CopyTo(array);
			bool isFullFrame = message.MessageId == NetworkMessageId.FullFrame;
			bool isReliable = message.MessageId == NetworkMessageId.FullFrame || message.MessageId == NetworkMessageId.ReliableFrame;
			AddDataToJitterBuffers(isFullFrame, isReliable, message.FrameCount, message.SessionId, sender.Index, array, isCompressed: false, length);
		}
	}

	private bool CanProcessMessage(NetworkMessageId messageId, INetworkLobbyMember sender)
	{
		if (sender == null)
		{
			return false;
		}
		if (!Network.ConnectionManager.IsReady)
		{
			return false;
		}
		if (!HasReceivedFullState)
		{
			if (messageId == NetworkMessageId.FullFrame || messageId == NetworkMessageId.FullFrameCompressed)
			{
				HasReceivedFullState = true;
				return true;
			}
			return false;
		}
		return true;
	}

	private void AddDataToJitterBuffers(bool isFullFrame, bool isReliable, uint frameCount, ushort sessionId, byte senderId, byte[] data, bool isCompressed, int compressedSize)
	{
		if (isReliable)
		{
			if (!_reliableJitterBuffers.TryGetValue(senderId, out var value))
			{
				value = new NetworkFrameJitterBuffer
				{
					DropOldFrames = false
				};
				_reliableJitterBuffers.Add(senderId, value);
			}
			value.AddFrame(new NetworkFrameJitterBufferItem
			{
				IsFullFrame = isFullFrame,
				Sender = senderId,
				FrameCount = frameCount,
				SessionId = sessionId,
				Data = data,
				DataSize = data.Length,
				IsCompressed = isCompressed,
				CompressedDataSize = compressedSize
			});
		}
		else
		{
			if (!_unreliableJitterBuffers.TryGetValue(senderId, out var value2))
			{
				value2 = new NetworkFrameJitterBuffer
				{
					DropOldFrames = true
				};
				_unreliableJitterBuffers.Add(senderId, value2);
			}
			value2.AddFrame(new NetworkFrameJitterBufferItem
			{
				IsFullFrame = isFullFrame,
				Sender = senderId,
				FrameCount = frameCount,
				SessionId = sessionId,
				Data = data,
				DataSize = data.Length,
				IsCompressed = isCompressed,
				CompressedDataSize = compressedSize
			});
		}
	}

	public void ApplyFrameData(NetworkFrameJitterBufferItem frameItem)
	{
		if (frameItem.SessionId >= SessionId)
		{
			_reader.SeekZero();
			_reader.Replace(frameItem.Data);
			if (frameItem.SessionId > SessionId)
			{
				SessionId = frameItem.SessionId;
			}
			ReadSpawnData();
			ReadNetworkVars();
			ReadNetworkEvents();
		}
		CleanupFrame(frameItem);
	}

	private void ReadSpawnData()
	{
		uint num = _reader.ReadPackedUInt32();
		for (int i = 0; i < num; i++)
		{
			NetworkSpawnData networkSpawnData = default(NetworkSpawnData);
			networkSpawnData.Deserialize(_reader);
			Network.ComponentManager.InternalSpawnNetworkPrefab(networkSpawnData.PrefabIndex, networkSpawnData.NetworkId, networkSpawnData.OwnerIndex);
		}
	}

	private void ReadNetworkVars()
	{
		uint num = _reader.ReadPackedUInt32();
		for (int i = 0; i < num; i++)
		{
			NetworkId networkId = _reader.ReadNetworkId();
			byte index = _reader.ReadByte();
			ushort count = _reader.ReadUInt16();
			NetworkVarBase networkVar = GetNetworkVar(networkId, index);
			if (networkVar != null)
			{
				networkVar.Deserialize(_reader);
				_tempVars.Add(networkVar);
			}
			else
			{
				Network.CacheManager.AddNetworkVarDataToCache(networkId, index, _reader.ReadBytes(count));
			}
		}
		int count2 = _tempVars.Count;
		for (int j = 0; j < count2; j++)
		{
			NetworkVarBase networkVarBase = _tempVars[j];
			Network.ComponentManager.UpdateNetworkVarUpdateId(networkVarBase);
			networkVarBase.ApplyData();
		}
		for (int k = 0; k < count2; k++)
		{
			NetworkComponent networkComponent = Network.ComponentManager.GetNetworkComponent(_tempVars[k].NetworkId);
			if (networkComponent.IsValid())
			{
				networkComponent.OnAfterApply();
			}
		}
		_tempVars.Clear();
	}

	private void ReadNetworkEvents()
	{
		uint num = _reader.ReadPackedUInt32();
		for (int i = 0; i < num; i++)
		{
			NetworkFrameEvent networkEvent = default(NetworkFrameEvent);
			networkEvent.Deserialize(_reader);
			Network.EventManager.InvokeEventLocallyFromNetwork(networkEvent);
		}
	}

	public void CleanupFrame(NetworkFrameJitterBufferItem frameItem)
	{
		if (frameItem.IsCompressed)
		{
			NetworkDataCompressor.ReturnBuffer(frameItem.Data);
		}
		else
		{
			ArrayPool.Return(frameItem.Data);
		}
	}

	private NetworkVarBase GetNetworkVar(NetworkId networkId, byte index)
	{
		NetworkVarBase result = null;
		NetworkComponent networkComponent = Network.ComponentManager.GetNetworkComponent(networkId);
		if (networkComponent.IsValid())
		{
			result = networkComponent.GetVar(index);
		}
		return result;
	}

	public Dictionary<byte, NetworkFrameJitterBuffer> GetReliableJitterBuffers()
	{
		return _reliableJitterBuffers;
	}

	public Dictionary<byte, NetworkFrameJitterBuffer> GetUnreliableJitterBuffers()
	{
		return _unreliableJitterBuffers;
	}

	public void ClearJitterBuffer(byte senderId)
	{
		if (_reliableJitterBuffers.TryGetValue(senderId, out var value))
		{
			value.Clear();
		}
		if (_unreliableJitterBuffers.TryGetValue(senderId, out var value2))
		{
			value2.Clear();
		}
	}

	public void SetNetworkTime(double time)
	{
		NetworkTime = time;
	}

	public void IncrementSessionId()
	{
		if (Network.Config.EnableFrameSessionId)
		{
			if (SessionId == ushort.MaxValue)
			{
				SessionId = 0;
			}
			else
			{
				SessionId++;
			}
		}
	}
}
