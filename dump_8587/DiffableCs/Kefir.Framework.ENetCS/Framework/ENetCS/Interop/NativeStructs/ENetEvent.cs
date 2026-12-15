namespace Framework.ENetCS.Interop.NativeStructs;

public struct ENetEvent
{
	public EventType type; //Field offset: 0x0
	public ENetPeer* peer; //Field offset: 0x8
	public byte channelId; //Field offset: 0x10
	public uint data; //Field offset: 0x14
	public ENetPacket* packet; //Field offset: 0x18

}

