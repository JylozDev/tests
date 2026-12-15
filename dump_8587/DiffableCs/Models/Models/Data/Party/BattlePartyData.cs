namespace Models.Data.Party;

public class BattlePartyData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <BecomeRobberReadyCheckEndTs>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <BecomeRobberEntityId>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly PartyVehiclesData <Vehicles>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <CopRecruitingReadyCheckEndTs>k__BackingField; //Field offset: 0x38

	public IPrimitiveData<Int32> BecomeRobberEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> BecomeRobberReadyCheckEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> CopRecruitingReadyCheckEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PartyVehiclesData Vehicles
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BattlePartyData(LocationBoundsModel locationBoundsModel) { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_BecomeRobberEntityId() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_BecomeRobberReadyCheckEndTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_CopRecruitingReadyCheckEndTs() { }

	[CompilerGenerated]
	public PartyVehiclesData get_Vehicles() { }

}

