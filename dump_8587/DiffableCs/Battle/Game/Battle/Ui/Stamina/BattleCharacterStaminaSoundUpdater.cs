namespace Game.Battle.Ui.Stamina;

public class BattleCharacterStaminaSoundUpdater : IUpdater
{
	private readonly BattleCharacterStaminaModel _model; //Field offset: 0x10
	private readonly IBattleCharacterStateModel _stateModel; //Field offset: 0x18
	private readonly ISetNow _now; //Field offset: 0x20
	private readonly BattleStaminaViewDescription _battleStaminaViewDescription; //Field offset: 0x28
	private readonly GameObject _emitter; //Field offset: 0x30
	private readonly BattleCharacterViewDescription _battleCharacterViewDescription; //Field offset: 0x38
	private bool _isLow; //Field offset: 0x40
	private bool _isZero; //Field offset: 0x41

	public BattleCharacterStaminaSoundUpdater(BattleCharacterModel serverModel, ISetNow now, BattleStaminaViewDescription battleStaminaViewDescription, GameObject emitter, BattleCharacterViewDescription battleCharacterViewDescription, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__8_0() { }

	public override void Update() { }

}

