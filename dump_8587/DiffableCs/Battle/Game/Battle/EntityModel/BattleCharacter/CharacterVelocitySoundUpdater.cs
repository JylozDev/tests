namespace Game.Battle.EntityModel.BattleCharacter;

public class CharacterVelocitySoundUpdater : LODUpdater
{
	private readonly CharacterRelativeVelocityModel _relativeVelocity; //Field offset: 0x18
	private readonly RTPC _velocityRTPC; //Field offset: 0x20
	private readonly GameObject _soundEmitter; //Field offset: 0x28
	private readonly IBattleCharacterStateModel _stateModel; //Field offset: 0x30
	private readonly KnockdownModel _knockdownModel; //Field offset: 0x38
	private float _velocity; //Field offset: 0x40

	public CharacterVelocitySoundUpdater(CharacterRelativeVelocityModel relativeVelocity, GameObject soundEmitter, RTPC velocityRTPC, IBattleCharacterStateModel stateModel, KnockdownModel knockdownModel) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

}

