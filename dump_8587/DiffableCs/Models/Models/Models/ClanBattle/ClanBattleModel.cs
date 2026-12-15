namespace Models.Models.ClanBattle;

[DefaultMember("Item")]
public class ClanBattleModel
{
	private readonly Dictionary<ClanBattleTeamDescription, ClanBattleTeamModel> _teams; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IPrimitiveModel<ClanConquestObjectTypeDescription> <ConquestObjectTypeModel>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IPrimitiveModel<SectorDescription> <ConquestSectorModel>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly ClanBattleTeamModel <Attacker>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly ClanBattleTeamModel <Defender>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly ClanBattlePhaseModel <Phase>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly ClanBattleFlagCaptureModel <FlagCapture>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly IPrimitiveModel<ClanBattleTeamDescription> <Winner>k__BackingField; //Field offset: 0x48

	public ClanBattleTeamModel Attacker
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ClanBattleTierDescription ClanBattleTier
	{
		 get { } //Length: 132
	}

	public IPrimitiveModel<ClanConquestObjectTypeDescription> ConquestObjectTypeModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<SectorDescription> ConquestSectorModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ClanBattleTeamModel Defender
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ClanBattleFlagCaptureModel FlagCapture
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ClanBattleTeamModel Item
	{
		 get { } //Length: 83
	}

	public ClanBattlePhaseModel Phase
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<ClanBattleTeamDescription> Winner
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ClanBattleModel(ClanBattleData clanBattleData, ClanBattleTeamPositionsData attackersTeamPositionsData, ClanBattleTeamPositionsData defendersTeamPositionsData) { }

	[CompilerGenerated]
	public ClanBattleTeamModel get_Attacker() { }

	public ClanBattleTierDescription get_ClanBattleTier() { }

	[CompilerGenerated]
	public IPrimitiveModel<ClanConquestObjectTypeDescription> get_ConquestObjectTypeModel() { }

	[CompilerGenerated]
	public IPrimitiveModel<SectorDescription> get_ConquestSectorModel() { }

	[CompilerGenerated]
	public ClanBattleTeamModel get_Defender() { }

	[CompilerGenerated]
	public ClanBattleFlagCaptureModel get_FlagCapture() { }

	public ClanBattleTeamModel get_Item(ClanBattleTeamDescription team) { }

	[CompilerGenerated]
	public ClanBattlePhaseModel get_Phase() { }

	[CompilerGenerated]
	public IPrimitiveModel<ClanBattleTeamDescription> get_Winner() { }

}

