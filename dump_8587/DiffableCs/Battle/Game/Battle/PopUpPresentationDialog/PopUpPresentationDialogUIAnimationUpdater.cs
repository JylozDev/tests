namespace Game.Battle.PopUpPresentationDialog;

public class PopUpPresentationDialogUIAnimationUpdater : IUpdater
{
	private readonly ScopesLoadingModel _vehiclesLoadingModel; //Field offset: 0x10
	private readonly PopUpPresentationDialogModel _dialogModel; //Field offset: 0x18
	private readonly PopUpPresentationDialogView _dialogView; //Field offset: 0x20
	private readonly BattleScreenContent _battleScreenContent; //Field offset: 0x28
	private bool _isFadeToBlackPlaying; //Field offset: 0x30

	public PopUpPresentationDialogUIAnimationUpdater(ScopesLoadingModel vehiclesLoadingModel, PopUpPresentationDialogModel dialogModel, PopUpPresentationDialogView dialogView, BattleScreenContent battleScreenContent) { }

	public override void Update() { }

}

