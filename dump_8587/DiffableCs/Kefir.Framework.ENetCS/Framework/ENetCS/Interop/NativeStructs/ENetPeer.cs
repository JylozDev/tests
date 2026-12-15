namespace Framework.ENetCS.Interop.NativeStructs;

public struct ENetPeer
{
	[CompilerGenerated]
	[UnsafeValueType]
	internal struct <unsequencedWindow>e__FixedBuffer
	{
		public uint FixedElementField; //Field offset: 0x0

	}

	public ENetListNode dispatchList; //Field offset: 0x0
	public ENetHost* host; //Field offset: 0x10
	public ushort outgoingPeerId; //Field offset: 0x18
	public ushort incomingPeerId; //Field offset: 0x1A
	public uint connectId; //Field offset: 0x1C
	public byte outgoingSessionId; //Field offset: 0x20
	public byte incomingSessionId; //Field offset: 0x21
	public ENetAddress address; //Field offset: 0x24
	public IntPtr data; //Field offset: 0x40
	public PeerState state; //Field offset: 0x48
	public ENetChannel* channels; //Field offset: 0x50
	public byte channelCount; //Field offset: 0x58
	public uint incomingBandwidth; //Field offset: 0x5C
	public uint outgoingBandwidth; //Field offset: 0x60
	public uint incomingBandwidthThrottleEpoch; //Field offset: 0x64
	public uint outgoingBandwidthThrottleEpoch; //Field offset: 0x68
	public uint incomingDataTotal; //Field offset: 0x6C
	public uint outgoingDataTotal; //Field offset: 0x70
	public uint lastSendTime; //Field offset: 0x74
	public uint lastReceiveTime; //Field offset: 0x78
	public uint nextTimeout; //Field offset: 0x7C
	public uint earliestTimeout; //Field offset: 0x80
	public uint packetLossEpoch; //Field offset: 0x84
	public uint packetsSent; //Field offset: 0x88
	public uint packetsLost; //Field offset: 0x8C
	public uint packetLoss; //Field offset: 0x90
	public uint packetLossVariance; //Field offset: 0x94
	public uint packetThrottle; //Field offset: 0x98
	public uint packetThrottleLimit; //Field offset: 0x9C
	public uint packetThrottleCounter; //Field offset: 0xA0
	public uint packetThrottleEpoch; //Field offset: 0xA4
	public uint packetThrottleAcceleration; //Field offset: 0xA8
	public uint packetThrottleDeceleration; //Field offset: 0xAC
	public uint packetThrottleInterval; //Field offset: 0xB0
	public uint pingInterval; //Field offset: 0xB4
	public uint timeoutLimit; //Field offset: 0xB8
	public uint timeoutMinimum; //Field offset: 0xBC
	public uint timeoutMaximum; //Field offset: 0xC0
	public uint lastRoundTripTime; //Field offset: 0xC4
	public uint lowestRoundTripTime; //Field offset: 0xC8
	public uint lastRoundTripTimeVariance; //Field offset: 0xCC
	public uint highestRoundTripTimeVariance; //Field offset: 0xD0
	public uint roundTripTime; //Field offset: 0xD4
	public uint roundTripTimeVariance; //Field offset: 0xD8
	public uint mtu; //Field offset: 0xDC
	public uint windowSize; //Field offset: 0xE0
	public uint reliableDataInTransit; //Field offset: 0xE4
	public ushort outgoingReliableSequenceNumber; //Field offset: 0xE8
	public ENetList acknowledgements; //Field offset: 0xF0
	public ENetList sentReliableCommands; //Field offset: 0x100
	public ENetList outgoingSendReliableCommands; //Field offset: 0x110
	public ENetList outgoingCommands; //Field offset: 0x120
	public ENetList dispatchedCommands; //Field offset: 0x130
	public ushort flags; //Field offset: 0x140
	public ushort reserved; //Field offset: 0x142
	public ushort incomingUnsequencedGroup; //Field offset: 0x144
	public ushort outgoingUnsequencedGroup; //Field offset: 0x146
	[FixedBuffer(typeof(uint), 32)]
	public <unsequencedWindow>e__FixedBuffer unsequencedWindow; //Field offset: 0x148
	public uint eventData; //Field offset: 0x1C8
	public UIntPtr totalWaitingData; //Field offset: 0x1D0
	public uint lastSentIncomingBandwidth; //Field offset: 0x1D8
	public uint lastSentOutgoingBandwidth; //Field offset: 0x1DC

}

