namespace Game.Global.ScheduleTooltip;

public class RealmScheduleTooltipUpdater : IUpdater
{
	private readonly RealmScheduleTooltipView _tooltipView; //Field offset: 0x10
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x18
	private readonly IComponentInstantiateContent<RealmScheduleTimeView> _timeTemplate; //Field offset: 0x20
	private readonly InputModel _inputModel; //Field offset: 0x28
	private readonly SwitchRealmDialogModel _switchRealmDialog; //Field offset: 0x30
	private readonly string _region; //Field offset: 0x38
	private readonly INow _now; //Field offset: 0x40
	private readonly List<IDisposableContent`1<RealmScheduleTimeView>> _times; //Field offset: 0x48
	private bool _isOpen; //Field offset: 0x50
	private RealmTypeDescription _realmType; //Field offset: 0x58

	public RealmScheduleTooltipUpdater(UserRegionModel userRegionModel, SwitchRealmDialogModel switchRealmDialog, RealmScheduleTooltipView tooltipView, GlobalUISoundModel uiSoundModel, IComponentInstantiateContent<RealmScheduleTimeView> timeTemplate, InputModel inputModel, INow now, IRegisterDisposable disposable) { }

	private void ClearTimes() { }

	private static int GetRowIndex(DayOfWeek day) { }

	private void InitDayLabels() { }

	private void PopulateContent(RealmTypeDescription realmType) { }

	public override void Update() { }

}

