namespace Framework.ENetCS.Interop.NativeStructs;

public struct ENetPacket
{
	public UIntPtr referenceCount; //Field offset: 0x0
	public PacketFlags flags; //Field offset: 0x8
	public Void* data; //Field offset: 0x10
	public UIntPtr dataLength; //Field offset: 0x18
	public IntPtr freeCallback; //Field offset: 0x20
	public Void* userData; //Field offset: 0x28

}

