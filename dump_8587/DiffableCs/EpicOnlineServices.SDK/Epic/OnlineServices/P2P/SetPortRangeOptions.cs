namespace Epic.OnlineServices.P2P;

public struct SetPortRangeOptions
{
	[CompilerGenerated]
	private ushort <Port>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private ushort <MaxAdditionalPortsToTry>k__BackingField; //Field offset: 0x2

	public ushort MaxAdditionalPortsToTry
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public ushort Port
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[CompilerGenerated]
	[IsReadOnly]
	public ushort get_MaxAdditionalPortsToTry() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ushort get_Port() { }

	[CompilerGenerated]
	public void set_MaxAdditionalPortsToTry(ushort value) { }

	[CompilerGenerated]
	public void set_Port(ushort value) { }

}

