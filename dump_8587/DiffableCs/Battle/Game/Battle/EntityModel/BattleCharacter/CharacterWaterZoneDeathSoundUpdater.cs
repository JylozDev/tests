namespace Game.Battle.EntityModel.BattleCharacter;

public class CharacterWaterZoneDeathSoundUpdater : LODUpdater
{
	private readonly ITransformModel _transformModel; //Field offset: 0x18
	private readonly IBattleCharacterStateModel _stateModel; //Field offset: 0x20
	private readonly BattleModel _battleModel; //Field offset: 0x28
	private readonly WorldWaterZonesClientModel _waterZones; //Field offset: 0x30
	private readonly GameObject _soundEmitter; //Field offset: 0x38
	private readonly Event _soundEvent; //Field offset: 0x40
	private BattleCharacterState _state; //Field offset: 0x48

	public CharacterWaterZoneDeathSoundUpdater(ITransformModel transformModel, IBattleCharacterStateModel stateModel, BattleModel battleModel, GameObject soundEmitter, Event soundEvent) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

	private bool InnerWater() { }

}

