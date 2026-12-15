namespace Models.Data;

public class CrimesData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <KillsCount>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <ExchangedCargoCount>k__BackingField; //Field offset: 0x28

	public IPrimitiveData<Int32> ExchangedCargoCount
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int32> KillsCount
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CrimesData() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_ExchangedCargoCount() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_KillsCount() { }

}

