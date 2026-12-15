namespace Game.Global.Clan.ClanDialog.Updater;

internal class ClanCloseDialogOnInvalidBattleEnteringUpdater : IUpdater
{
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly ScreenModel _dialogModel; //Field offset: 0x18
	private readonly ProtectionContext _protectionContext; //Field offset: 0x20
	private readonly ClanLocalization _clanLocalization; //Field offset: 0x28
	private bool _isTriggered; //Field offset: 0x30
	private readonly PartyLocalization _partyLocalization; //Field offset: 0x38

	public ClanCloseDialogOnInvalidBattleEnteringUpdater(GlobalModel globalModel, ScreenModel dialogModel, GlobalScreenContent globalScreenContent, ProtectionContext protectionContext) { }

	public override void Update() { }

}

