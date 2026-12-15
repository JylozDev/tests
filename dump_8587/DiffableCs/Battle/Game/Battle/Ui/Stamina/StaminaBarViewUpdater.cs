namespace Game.Battle.Ui.Stamina;

public class StaminaBarViewUpdater : IUpdater
{
	private readonly BattleCharacterStaminaModel _model; //Field offset: 0x10
	private readonly INow _now; //Field offset: 0x18
	private readonly StaminaBarView _view; //Field offset: 0x20
	private int _lastStaminaAmount; //Field offset: 0x28

	public StaminaBarViewUpdater(BattleCharacterStaminaModel model, INow now, StaminaBarView view, BattleStaminaViewDescription battleStaminaViewDescription) { }

	public override void Update() { }

}

