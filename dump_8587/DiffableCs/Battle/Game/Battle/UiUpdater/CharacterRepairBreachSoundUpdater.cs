namespace Game.Battle.UiUpdater;

public class CharacterRepairBreachSoundUpdater : LODUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly BattleScreenContent _battleScreenContent; //Field offset: 0x20
	private readonly ProlongedInteractionModel _repairBreachModel; //Field offset: 0x28
	private readonly IPrimitiveModel<Boolean> _isDeadModel; //Field offset: 0x30
	private readonly GameObject _soundEmitter; //Field offset: 0x38
	private readonly Event _soundEvent; //Field offset: 0x40
	private readonly IPositionModel _positionModel; //Field offset: 0x48
	private bool _isSoundPlaying; //Field offset: 0x50

	public CharacterRepairBreachSoundUpdater(IBattleEntitiesModel battleEntitiesModel, BattleScreenContent battleScreenContent, ProlongedInteractionModel repairBreachModel, IPrimitiveModel<Boolean> isDeadModel, GameObject soundEmitter, Event soundEvent, IRegisterDisposable registerDisposable) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

	private void StopSound() { }

}

