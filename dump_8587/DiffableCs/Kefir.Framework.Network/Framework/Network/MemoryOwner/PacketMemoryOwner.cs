namespace Framework.Network.MemoryOwner;

public class PacketMemoryOwner : MemoryManager<Byte>
{
	private Packet _packet; //Field offset: 0x10
	private int _disposed; //Field offset: 0x18

	public PacketMemoryOwner(Packet packet) { }

	protected virtual void Dispose(bool disposing) { }

	public virtual Span<Byte> GetSpan() { }

	public virtual MemoryHandle Pin(int elementIndex = 0) { }

	private void ThrowIfDisposed() { }

	public virtual void Unpin() { }

}

