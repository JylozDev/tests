namespace Game.Battle.UiUpdater;

public class ProlongedInteractionViewUpdater : IUpdater
{
	private readonly ProlongedInteractionDialogModel _prolongedInteractionDialogModel; //Field offset: 0x10
	private readonly ProlongedActionView _prolongedActionView; //Field offset: 0x18

	public ProlongedInteractionViewUpdater(ProlongedInteractionDialogModel prolongedInteractionDialogModel, ProlongedActionView prolongedActionView) { }

	public override void Update() { }

}

