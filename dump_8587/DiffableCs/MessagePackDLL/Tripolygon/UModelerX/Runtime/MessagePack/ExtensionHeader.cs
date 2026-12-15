namespace Tripolygon.UModelerX.Runtime.MessagePack;

public struct ExtensionHeader
{
	[CompilerGenerated]
	private sbyte <TypeCode>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private uint <Length>k__BackingField; //Field offset: 0x4

	public private uint Length
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private sbyte TypeCode
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 3
	}

	public ExtensionHeader(sbyte typeCode, uint length) { }

	[CompilerGenerated]
	public uint get_Length() { }

	[CompilerGenerated]
	public sbyte get_TypeCode() { }

	[CompilerGenerated]
	private void set_Length(uint value) { }

	[CompilerGenerated]
	private void set_TypeCode(sbyte value) { }

}

