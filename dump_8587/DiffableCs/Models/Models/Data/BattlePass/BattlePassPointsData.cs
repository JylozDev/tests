namespace Models.Data.BattlePass;

public class BattlePassPointsData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <Points>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<BattlePassDescription> <BattlePass>k__BackingField; //Field offset: 0x28

	public IPrimitiveData<BattlePassDescription> BattlePass
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int32> Points
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BattlePassPointsData() { }

	[CompilerGenerated]
	public IPrimitiveData<BattlePassDescription> get_BattlePass() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_Points() { }

}

