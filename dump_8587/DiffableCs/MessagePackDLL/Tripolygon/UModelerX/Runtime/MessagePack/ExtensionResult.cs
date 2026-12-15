namespace Tripolygon.UModelerX.Runtime.MessagePack;

public struct ExtensionResult
{
	[CompilerGenerated]
	private sbyte <TypeCode>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Byte[] <Data>k__BackingField; //Field offset: 0x8

	public private Byte[] Data
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private sbyte TypeCode
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 3
	}

	public ExtensionResult(sbyte typeCode, Byte[] data) { }

	[CompilerGenerated]
	public Byte[] get_Data() { }

	[CompilerGenerated]
	public sbyte get_TypeCode() { }

	[CompilerGenerated]
	private void set_Data(Byte[] value) { }

	[CompilerGenerated]
	private void set_TypeCode(sbyte value) { }

}

