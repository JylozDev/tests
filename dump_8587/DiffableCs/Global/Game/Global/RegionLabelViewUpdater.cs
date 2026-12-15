namespace Game.Global;

public class RegionLabelViewUpdater : IUpdater
{
	private readonly SwitchRealmDialogView _view; //Field offset: 0x10
	private readonly PingViewDescriptions _pingViewDescriptions; //Field offset: 0x18
	private readonly IRoomConnection _regionUser; //Field offset: 0x20
	private readonly IUpdater _pointerButtonDelayInputUpdater; //Field offset: 0x28
	private readonly IUpdater _openTooltipMiniOnTriggerUpdater; //Field offset: 0x30
	private int _lastPing; //Field offset: 0x38

	public RegionLabelViewUpdater(SwitchRealmDialogView view, UserRegionModel userRegionModel, RegionNamesViewDescription regionNamesViewDescription, PingViewDescriptions pingViewDescriptions, SwitchRealmLocalization localization, GlobalModel globalModel, UpdaterPool updaterPool, IRoomConnection regionUser, IRegisterDisposable disposable) { }

	public override void Update() { }

	private void UpdatePing() { }

}

