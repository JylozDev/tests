namespace Game.Global.Clan.ClanDialog.AppointmentsContainer;

public class ClanShowdownsUpdater : IUpdater
{
	private const string _buttonTextDateFormat = "mm:ss"; //Field offset: 0x0
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x18
	private readonly ClickableItemsModel<ProtectionContext> _clickableModel; //Field offset: 0x20
	private readonly NetworkStatusModel _networkStatusModel; //Field offset: 0x28
	private readonly ClanDialogModel _dialogModel; //Field offset: 0x30
	private readonly ClanAppointmentsContainer _view; //Field offset: 0x38
	private readonly PooledLoadedComponentContent<ClanShowdownLineView> _clanShowdownLineView; //Field offset: 0x40
	private readonly Dictionary<ProtectionContext, IDisposableContent`1<ClanShowdownLineView>> _views; //Field offset: 0x48

	public ClanShowdownsUpdater(GlobalModel globalModel, GlobalScreenContent globalScreenContent, ClickableItemsModel<ProtectionContext> clickableModel, NetworkStatusModel networkStatusModel, ClanDialogModel dialogModel, ClanAppointmentsContainer view, PooledLoadedComponentContent<ClanShowdownLineView> clanShowdownLineView, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__9_0() { }

	private IDisposableContent<ClanShowdownLineView> AddView(ProtectionContext protectionContext) { }

	private static VisibleState GetVisibleState(long startTs, long now, long preparePhaseEndTs) { }

	private void RemoveView(ProtectionContext protectionContext) { }

	public override void Update() { }

	private void UpdateView(ClanBattleAppointmentModel appointmentModel, ProtectionContext protectionContext, ClanShowdownLineView view) { }

}

