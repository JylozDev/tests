namespace Framework.ENetCS.Managed;

public struct Packet : IDisposable
{
	private ENetPacket* _packet; //Field offset: 0x0

	public ENetPacket* NativeData
	{
		 get { } //Length: 100
	}

	public Packet(ENetPacket* packet) { }

	private void CheckCreated() { }

	public void Create(Void* data, int length, PacketFlags flags) { }

	public override void Dispose() { }

	public ENetPacket* get_NativeData() { }

}

