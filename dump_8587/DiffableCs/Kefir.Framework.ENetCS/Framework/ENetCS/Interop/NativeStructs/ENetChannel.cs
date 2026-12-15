namespace Framework.ENetCS.Interop.NativeStructs;

public struct ENetChannel
{
	[CompilerGenerated]
	[UnsafeValueType]
	internal struct <reliableWindows>e__FixedBuffer
	{
		public ushort FixedElementField; //Field offset: 0x0

	}

	public ushort outgoingReliableSequenceNumber; //Field offset: 0x0
	public ushort outgoingUnreliableSequenceNumber; //Field offset: 0x2
	public ushort usedReliableWindows; //Field offset: 0x4
	[FixedBuffer(typeof(ushort), 16)]
	public <reliableWindows>e__FixedBuffer reliableWindows; //Field offset: 0x6
	public ushort incomingReliableSequenceNumber; //Field offset: 0x26
	public ushort incomingUnreliableSequenceNumber; //Field offset: 0x28
	public ENetList incomingReliableCommands; //Field offset: 0x30
	public ENetList incomingUnreliableCommands; //Field offset: 0x40

}

