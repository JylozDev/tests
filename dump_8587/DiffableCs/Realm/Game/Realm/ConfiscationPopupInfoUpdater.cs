namespace Game.Realm;

public class ConfiscationPopupInfoUpdater : IUpdater
{
	private readonly ConfiscationPopupView _view; //Field offset: 0x10
	private readonly ConfiscationDescription _confiscationDescription; //Field offset: 0x18
	private readonly INow _now; //Field offset: 0x20
	private readonly long _realmLifetimeEndTs; //Field offset: 0x28

	public ConfiscationPopupInfoUpdater(GlobalModel globalModel, ConfiscationPopupView view, ConfiscationDescription confiscationDescription) { }

	public override void Update() { }

}

