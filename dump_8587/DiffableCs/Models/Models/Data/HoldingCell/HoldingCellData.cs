namespace Models.Data.HoldingCell;

public class HoldingCellData : CompositeData
{
	[CompilerGenerated]
	private readonly HoldingCellDescription <Description>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <LastReleaseTs>k__BackingField; //Field offset: 0x28

	public HoldingCellDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> LastReleaseTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HoldingCellData(HoldingCellDescription description) { }

	[CompilerGenerated]
	public HoldingCellDescription get_Description() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_LastReleaseTs() { }

}

