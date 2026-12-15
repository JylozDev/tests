namespace Framework.ENetCS.Interop.NativeStructs;

public struct Ipv6Address
{
	[CompilerGenerated]
	[UnsafeValueType]
	internal struct <host>e__FixedBuffer
	{
		public uint FixedElementField; //Field offset: 0x0

	}

	public uint flowInfo; //Field offset: 0x0
	[FixedBuffer(typeof(uint), 4)]
	public <host>e__FixedBuffer host; //Field offset: 0x4
	public uint scopeId; //Field offset: 0x14

}

