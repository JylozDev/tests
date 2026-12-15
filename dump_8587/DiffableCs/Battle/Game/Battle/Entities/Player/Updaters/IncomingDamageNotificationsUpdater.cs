namespace Game.Battle.Entities.Player.Updaters;

public class IncomingDamageNotificationsUpdater : IUpdater
{
	private readonly IncomingDamageNotificationsView _incomingDamageNotificationsView; //Field offset: 0x10
	private readonly BattleCameraModel _cameraModel; //Field offset: 0x18
	private readonly HitsCacheModel _hitsCacheModel; //Field offset: 0x20
	private readonly PooledLoadedComponentContent<DamageDirectionView> _template; //Field offset: 0x28
	private readonly TimeModel _timeModel; //Field offset: 0x30
	private readonly INow _now; //Field offset: 0x38
	private readonly Dictionary<Int32, IDisposableContent`1<DamageDirectionView>> _sectorViews; //Field offset: 0x40
	private readonly Dictionary<Int32, Single> _sectorViewEndTimes; //Field offset: 0x48
	private readonly HashSet<Int32> _sectorsToHide; //Field offset: 0x50
	private readonly HashSet<Int32> _sectorsToRemove; //Field offset: 0x58

	public IncomingDamageNotificationsUpdater(IncomingDamageNotificationsView incomingDamageNotificationsView, BattleCameraModel cameraModel, HitsCacheModel hitsCacheModel, PooledLoadedComponentContent<DamageDirectionView> template, IRegisterDisposable registerDisposable, TimeModel timeModel) { }

	[CompilerGenerated]
	private void <.ctor>b__10_0() { }

	private void ClearNotifications() { }

	private void HideNotifications() { }

	private void RotateNotificationsRoot() { }

	private void ShowNotifications() { }

	public override void Update() { }

}

