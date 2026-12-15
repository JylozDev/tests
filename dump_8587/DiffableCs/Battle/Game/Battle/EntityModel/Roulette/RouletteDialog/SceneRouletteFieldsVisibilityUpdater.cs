namespace Game.Battle.EntityModel.Roulette.RouletteDialog;

public class SceneRouletteFieldsVisibilityUpdater : IUpdater
{
	private readonly RouletteDialogModel _dialogModel; //Field offset: 0x10
	private readonly RouletteView _rouletteView; //Field offset: 0x18
	private RouletteBetDescription _hoverBet; //Field offset: 0x20
	private readonly Dictionary<RouletteBetDescription, Boolean[]> _fieldsByBets; //Field offset: 0x28
	private GameObject _betViewHover; //Field offset: 0x30

	public SceneRouletteFieldsVisibilityUpdater(RouletteDialogModel dialogModel, RouletteView rouletteView, IRegisterDisposable registerDisposable) { }

	private void ClearHovers() { }

	public override void Update() { }

	private void UpdateFieldsVisibility() { }

}

