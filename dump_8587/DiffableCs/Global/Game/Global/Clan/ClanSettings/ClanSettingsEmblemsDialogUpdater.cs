namespace Game.Global.Clan.ClanSettings;

public class ClanSettingsEmblemsDialogUpdater : IUpdater
{
	private readonly IUpdater _updaters; //Field offset: 0x10

	public ClanSettingsEmblemsDialogUpdater(ClanSettingsDialogModel dialogModel, ClanSettingsDialogView dialogView, ClickableItemsModel<Int32> emblemClickableItemsModel, GlobalScreenContent globalScreenContent, IRegisterDisposable registerDisposable, int emblemsPerPage) { }

	public override void Update() { }

}

