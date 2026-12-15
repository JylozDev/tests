namespace Models.References.ClanBattle;

public class ClanBattlePhaseDescription : EnumItem
{
	private static readonly Enum<ClanBattlePhaseDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly ClanBattlePhaseDescription <Preparation>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly ClanBattlePhaseDescription <Process>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private static readonly ClanBattlePhaseDescription <Completion>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly bool <IsTeamZonesBlocked>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly bool <IsFlagCaptureActive>k__BackingField; //Field offset: 0x21
	[CompilerGenerated]
	private readonly bool <IsEndWhenTeamKilled>k__BackingField; //Field offset: 0x22
	[CompilerGenerated]
	private readonly bool <UpdateCharacterLeaveStateOnRemove>k__BackingField; //Field offset: 0x23

	public bool CanCharacterEnter
	{
		 get { } //Length: 134
	}

	public bool CanCharacterLeave
	{
		 get { } //Length: 134
	}

	public bool CanKickCharacter
	{
		 get { } //Length: 134
	}

	public static ClanBattlePhaseDescription Completion
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static ReadOnlyEnum<ClanBattlePhaseDescription> Enum
	{
		 get { } //Length: 78
	}

	public bool HasNextPhase
	{
		 get { } //Length: 137
	}

	public bool IsEndWhenTeamKilled
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsFlagCaptureActive
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsPreparation
	{
		 get { } //Length: 134
	}

	public bool IsTeamZonesBlocked
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ClanBattlePhaseDescription NextPhase
	{
		 get { } //Length: 154
	}

	public static ClanBattlePhaseDescription Preparation
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static ClanBattlePhaseDescription Process
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public bool UpdateCharacterLeaveStateOnRemove
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	private static ClanBattlePhaseDescription() { }

	private ClanBattlePhaseDescription(string id, bool isTeamZonesBlocked, bool isFlagCaptureActive, bool isEndWhenTeamKilled, bool updateCharacterLeaveStateOnRemove) { }

	public bool get_CanCharacterEnter() { }

	public bool get_CanCharacterLeave() { }

	public bool get_CanKickCharacter() { }

	[CompilerGenerated]
	public static ClanBattlePhaseDescription get_Completion() { }

	public static ReadOnlyEnum<ClanBattlePhaseDescription> get_Enum() { }

	public bool get_HasNextPhase() { }

	[CompilerGenerated]
	public bool get_IsEndWhenTeamKilled() { }

	[CompilerGenerated]
	public bool get_IsFlagCaptureActive() { }

	public bool get_IsPreparation() { }

	[CompilerGenerated]
	public bool get_IsTeamZonesBlocked() { }

	public ClanBattlePhaseDescription get_NextPhase() { }

	[CompilerGenerated]
	public static ClanBattlePhaseDescription get_Preparation() { }

	[CompilerGenerated]
	public static ClanBattlePhaseDescription get_Process() { }

	[CompilerGenerated]
	public bool get_UpdateCharacterLeaveStateOnRemove() { }

}

