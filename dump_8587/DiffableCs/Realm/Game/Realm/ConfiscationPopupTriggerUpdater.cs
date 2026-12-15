namespace Game.Realm;

public class ConfiscationPopupTriggerUpdater : IUpdater
{
	private readonly RegionUserRealmModel _realmModel; //Field offset: 0x10
	private readonly ConfiscationPopupModel _confiscationPopupModel; //Field offset: 0x18
	private readonly ConfiscationDescription _confiscationDescription; //Field offset: 0x20
	private readonly ConfiscationModel _confiscationModel; //Field offset: 0x28
	private readonly long _realmLifetimeEndTs; //Field offset: 0x30
	private readonly INow _now; //Field offset: 0x38

	public ConfiscationPopupTriggerUpdater(ConfiscationPopupModel confiscationPopupModel, ConfiscationDescription confiscationDescription, GlobalModel globalModel) { }

	public override void Update() { }

}

