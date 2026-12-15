namespace Game.Battle.Ui.Stamina;

public class StaminaVisibilityViewUpdater : IUpdater
{
	private readonly BattleCharacterStaminaModel _model; //Field offset: 0x10
	private readonly IBattleCharacterStateModel _stateModel; //Field offset: 0x18
	private readonly INow _now; //Field offset: 0x20
	private readonly StaminaBarView _view; //Field offset: 0x28
	private readonly BattleStaminaViewDescription _battleStaminaViewDescription; //Field offset: 0x30
	private int _lastStaminaAmount; //Field offset: 0x38
	private long _tsToHide; //Field offset: 0x40
	private float _alpha; //Field offset: 0x48

	public StaminaVisibilityViewUpdater(BattleCharacterModel serverModel, BattleCharacterStaminaModel model, INow now, StaminaBarView view, BattleStaminaViewDescription battleStaminaViewDescription) { }

	private void SetAlpha(float alpha) { }

	public override void Update() { }

}

