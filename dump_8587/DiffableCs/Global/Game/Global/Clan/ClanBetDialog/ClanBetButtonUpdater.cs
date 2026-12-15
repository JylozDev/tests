namespace Game.Global.Clan.ClanBetDialog;

public class ClanBetButtonUpdater : IUpdater
{
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly ButtonModel _buttonModel; //Field offset: 0x18
	private readonly ClanModel _clanModel; //Field offset: 0x20
	private readonly ClanBattleBetModel _clanBattleBetModel; //Field offset: 0x28
	private bool _wasAddingClanBattleBet; //Field offset: 0x30

	public ClanBetButtonUpdater(GlobalModel globalModel, ButtonModel buttonModel, ClanBattleBetModel clanBattleBetModel) { }

	public override void Update() { }

}

