namespace Game.Battle.EntityModel.Roulette.RouletteDialog;

public class RouletteDialogTotalBetViewUpdater : IUpdater
{
	private readonly RouletteClientModel _model; //Field offset: 0x10
	private readonly TextMeshProUGUI _view; //Field offset: 0x18
	private int _wasTotalBet; //Field offset: 0x20

	public RouletteDialogTotalBetViewUpdater(RouletteClientModel model, TextMeshProUGUI view) { }

	public override void Update() { }

	private void UpdateText() { }

}

