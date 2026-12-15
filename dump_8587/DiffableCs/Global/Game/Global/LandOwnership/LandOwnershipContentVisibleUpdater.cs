namespace Game.Global.LandOwnership;

public class LandOwnershipContentVisibleUpdater : IUpdater
{
	private readonly LandOwnershipDialogView _view; //Field offset: 0x10
	private readonly TabData<LandOwnershipTabs> _dialogModelCurrentTab; //Field offset: 0x18

	public LandOwnershipContentVisibleUpdater(LandOwnershipDialogView view, TabData<LandOwnershipTabs> dialogModelCurrentTab) { }

	public override void Update() { }

}

