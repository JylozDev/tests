namespace Models.References;

public class PlayerLeaveBattleReasonDescription : Identified
{
	public static readonly PlayerLeaveBattleReasonDescription BorderExit; //Field offset: 0x0
	public static readonly PlayerLeaveBattleReasonDescription PersonalTimerDisconnect; //Field offset: 0x8
	public static readonly PlayerLeaveBattleReasonDescription GlobalTimerDisconnect; //Field offset: 0x10
	public static readonly PlayerLeaveBattleReasonDescription TimeoutDisconnect; //Field offset: 0x18
	public static readonly PlayerLeaveBattleReasonDescription RealmLifeTimeEnd; //Field offset: 0x20
	public static readonly PlayerLeaveBattleReasonDescription ForceExitToJoinClanBattle; //Field offset: 0x28
	public static readonly PlayerLeaveBattleReasonDescription ForceExitToJoinShooter; //Field offset: 0x30
	public static readonly PlayerLeaveBattleReasonDescription ForceExitToJoinHub; //Field offset: 0x38
	public static readonly PlayerLeaveBattleReasonDescription ForceExitToLeaveRealm; //Field offset: 0x40
	public static readonly PlayerLeaveBattleReasonDescription LeaveOnRespawn; //Field offset: 0x48
	public static readonly PlayerLeaveBattleReasonDescription Arrest; //Field offset: 0x50
	public static readonly PlayerLeaveBattleReasonDescription Bribe; //Field offset: 0x58
	public static readonly PlayerLeaveBattleReasonDescription Death; //Field offset: 0x60
	public static readonly PlayerLeaveBattleReasonDescription ClanRankChanged; //Field offset: 0x68
	public static readonly PlayerLeaveBattleReasonDescription WrongClanInClanBattle; //Field offset: 0x70
	public static readonly PlayerLeaveBattleReasonDescription KickFromClanBattle; //Field offset: 0x78
	public static readonly PlayerLeaveBattleReasonDescription ClanBattleFinish; //Field offset: 0x80
	public static readonly PlayerLeaveBattleReasonDescription ExitClanBattlePreparation; //Field offset: 0x88
	public static readonly PlayerLeaveBattleReasonDescription MainMenuExitByUser; //Field offset: 0x90
	public static readonly PlayerLeaveBattleReasonDescription MainMenuExitByAfk; //Field offset: 0x98
	public static readonly PlayerLeaveBattleReasonDescription CheatExit; //Field offset: 0xA0
	public static readonly PlayerLeaveBattleReasonDescription RemoveBot; //Field offset: 0xA8
	public static readonly PlayerLeaveBattleReasonDescription Ban; //Field offset: 0xB0
	public static readonly PlayerLeaveBattleReasonDescription SecurityViolation; //Field offset: 0xB8

	private static PlayerLeaveBattleReasonDescription() { }

	private PlayerLeaveBattleReasonDescription(string id) { }

}

