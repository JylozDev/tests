namespace Models.Data;

public class ClanBattleData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<ClanBattlePhaseDescription> <Phase>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <PhaseEndTs>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<ClanConquestObjectTypeDescription> <ConquestObjectType>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IPrimitiveData<SectorDescription> <ConquestSector>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly ClanBattleTeamData <Defenders>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly ClanBattleTeamData <Attackers>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <FlagCaptureProgress>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsFlagCapturePause>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly IPrimitiveData<ClanBattleTeamDescription> <Winner>k__BackingField; //Field offset: 0x60

	public ClanBattleTeamData Attackers
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<ClanConquestObjectTypeDescription> ConquestObjectType
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<SectorDescription> ConquestSector
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ClanBattleTeamData Defenders
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int32> FlagCaptureProgress
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> IsFlagCapturePause
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<ClanBattlePhaseDescription> Phase
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> PhaseEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<ClanBattleTeamDescription> Winner
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ClanBattleData() { }

	[CompilerGenerated]
	public ClanBattleTeamData get_Attackers() { }

	[CompilerGenerated]
	public IPrimitiveData<ClanConquestObjectTypeDescription> get_ConquestObjectType() { }

	[CompilerGenerated]
	public IPrimitiveData<SectorDescription> get_ConquestSector() { }

	[CompilerGenerated]
	public ClanBattleTeamData get_Defenders() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_FlagCaptureProgress() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsFlagCapturePause() { }

	[CompilerGenerated]
	public IPrimitiveData<ClanBattlePhaseDescription> get_Phase() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_PhaseEndTs() { }

	[CompilerGenerated]
	public IPrimitiveData<ClanBattleTeamDescription> get_Winner() { }

}

