namespace Game.Global.PlotAlarm;

public class PlotAlarmViewVisibleUpdater : IUpdater
{
	private readonly RegionUserModel _regionUserModel; //Field offset: 0x10
	private readonly INow _now; //Field offset: 0x18
	private readonly GameObject _view; //Field offset: 0x20
	private bool _isActive; //Field offset: 0x28

	public PlotAlarmViewVisibleUpdater(RegionUserModel regionUserModel, INow now, GameObject view) { }

	private bool IsActive() { }

	public override void Update() { }

}

