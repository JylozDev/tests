namespace Game.Battle.ClanBattle.ClanProtectingInfo;

public class ClanProtectingInfoDialogViewUpdater : IUpdater
{
	private static readonly float _profitPeriodsPerHour; //Field offset: 0x0
	private readonly ClanProtectingInfoDialogModel _model; //Field offset: 0x10
	private readonly ClanProtectingInfoDialogView _view; //Field offset: 0x18
	private readonly ClanLocalization _clanLocalization; //Field offset: 0x20
	private readonly string _notEnoughMoneyColor; //Field offset: 0x28
	private readonly string _enoughMoneyColor; //Field offset: 0x30
	private LocalizedString _conquestButtonLocalize; //Field offset: 0x38

	private static ClanProtectingInfoDialogViewUpdater() { }

	public ClanProtectingInfoDialogViewUpdater(ClanProtectingInfoDialogModel model, ClanProtectingInfoDialogView view, BattleScreenContent battleScreenContent, GlobalLocalizationKeys localizationKeys) { }

	private void SetConquestButtonLocalize(LocalizedString localize) { }

	public override void Update() { }

}

