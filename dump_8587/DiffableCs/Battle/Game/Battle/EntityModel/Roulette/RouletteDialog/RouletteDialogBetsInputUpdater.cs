namespace Game.Battle.EntityModel.Roulette.RouletteDialog;

public class RouletteDialogBetsInputUpdater : IUpdater
{
	private readonly RouletteDialogModel _dialogModel; //Field offset: 0x10
	private readonly Action<RouletteBetDescription, Boolean> _onBetClicked; //Field offset: 0x18

	public RouletteDialogBetsInputUpdater(RouletteDialogModel dialogModel, Action<RouletteBetDescription, Boolean> onBetClicked) { }

	public override void Update() { }

}

