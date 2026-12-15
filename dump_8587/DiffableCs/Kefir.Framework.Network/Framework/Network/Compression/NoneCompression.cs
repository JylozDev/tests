namespace Framework.Network.Compression;

internal class NoneCompression : Compression
{

	public NoneCompression() { }

	[NullableContext(1)]
	public virtual void ApplyTo(Host host) { }

}

