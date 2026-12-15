namespace Models.Models.BattleCharacterHoldingCell;

public class BattleCharacterHoldingCellModel
{
	private readonly IPrimitiveData<Int64> _holdingCellReleaseTs; //Field offset: 0x10

	public long HoldingCellReleaseTs
	{
		 get { } //Length: 70
		 set { } //Length: 73
	}

	public BattleCharacterHoldingCellModel(IPrimitiveData<Int64> holdingCellReleaseTs) { }

	public long get_HoldingCellReleaseTs() { }

	public void set_HoldingCellReleaseTs(long value) { }

}

