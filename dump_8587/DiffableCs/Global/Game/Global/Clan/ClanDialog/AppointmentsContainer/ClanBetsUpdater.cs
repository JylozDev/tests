namespace Game.Global.Clan.ClanDialog.AppointmentsContainer;

public class ClanBetsUpdater : IUpdater
{
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x18
	private readonly ClickableItemsModel<ProtectionContext> _clickableModel; //Field offset: 0x20
	private readonly ClanAppointmentsContainer _view; //Field offset: 0x28
	private readonly PooledLoadedComponentContent<ClanBetLineView> _clanBetLineView; //Field offset: 0x30
	private readonly Dictionary<ProtectionContext, IDisposableContent`1<ClanBetLineView>> _views; //Field offset: 0x38
	private readonly ClanConquestObjectTypeViewDescriptions _conquestObjectTypeViewDescriptions; //Field offset: 0x40
	private readonly ClanBattleCompetitorsTeamsSizeViewDescriptions _clanBattleCompetitorsTeamsSizeViewDescriptions; //Field offset: 0x48

	public ClanBetsUpdater(GlobalModel globalModel, GlobalScreenContent globalScreenContent, ClickableItemsModel<ProtectionContext> clickableModel, ClanAppointmentsContainer view, PooledLoadedComponentContent<ClanBetLineView> clanBetLineView, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__8_0() { }

	private IDisposableContent<ClanBetLineView> AddView(ProtectionContext protectionContext) { }

	private void RemoveView(ProtectionContext protectionContext) { }

	public override void Update() { }

	private void UpdateView(ClanBattleBetModel betModel, ProtectionContext protectionContext, ClanBetLineView view) { }

}

