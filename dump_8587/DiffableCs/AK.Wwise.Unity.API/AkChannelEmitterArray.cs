//Type is in global namespace

public class AkChannelEmitterArray : IDisposable
{
	private struct NativeAkChannelEmitter
	{
		public Vector3 orientationFront; //Field offset: 0x0
		public Vector3 orientationTop; //Field offset: 0xC
		public double position_x; //Field offset: 0x18
		public double position_y; //Field offset: 0x20
		public double position_z; //Field offset: 0x28
		public uint uInputChannels; //Field offset: 0x30

	}

	private static readonly int NativeStructSize; //Field offset: 0x0
	private static readonly int OffFront; //Field offset: 0x4
	private static readonly int OffTop; //Field offset: 0x8
	private static readonly int OffPosX; //Field offset: 0xC
	private static readonly int OffPosY; //Field offset: 0x10
	private static readonly int OffPosZ; //Field offset: 0x14
	private static readonly int OffMask; //Field offset: 0x18
	public IntPtr m_Buffer; //Field offset: 0x10
	private uint m_MaxCount; //Field offset: 0x18
	[CompilerGenerated]
	private uint <Count>k__BackingField; //Field offset: 0x1C

	public private uint Count
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	private static AkChannelEmitterArray() { }

	public AkChannelEmitterArray(uint in_Count) { }

	public void Add(AkVector64 in_Pos, Vector3 in_Forward, Vector3 in_Top, uint in_ChannelMask) { }

	public override void Dispose() { }

	protected virtual void Finalize() { }

	[CompilerGenerated]
	public uint get_Count() { }

	public void Reset() { }

	[CompilerGenerated]
	private void set_Count(uint value) { }

}

