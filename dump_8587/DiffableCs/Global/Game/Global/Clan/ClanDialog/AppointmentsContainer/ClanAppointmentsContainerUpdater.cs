namespace Game.Global.Clan.ClanDialog.AppointmentsContainer;

public class ClanAppointmentsContainerUpdater : IUpdater
{
	private readonly ClanDialogModel _dialogModel; //Field offset: 0x10
	private readonly IUpdater _showdownsUpdater; //Field offset: 0x18
	private readonly IUpdater _betsUpdater; //Field offset: 0x20

	public ClanAppointmentsContainerUpdater(GlobalModel globalModel, ClanDialogModel dialogModel, ClanAppointmentsContainer view, ClickableItemsModel<ProtectionContext> showdownsClickableModel, ClickableItemsModel<ProtectionContext> betsClickableModel, GlobalScreenContent globalScreenContent, NetworkStatusModel networkStatusModel, PooledLoadedComponentContent<ClanShowdownLineView> clanShowdownLineView, PooledLoadedComponentContent<ClanBetLineView> clanBetLineView, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

