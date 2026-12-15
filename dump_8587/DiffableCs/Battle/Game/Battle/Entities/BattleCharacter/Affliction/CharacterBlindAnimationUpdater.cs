namespace Game.Battle.Entities.BattleCharacter.Affliction;

public class CharacterBlindAnimationUpdater : LODUpdater
{
	private readonly IPrimitiveModel<BlindedEffectDescription> _blindedEffectModel; //Field offset: 0x18
	private readonly CharacterAnimationView _animationView; //Field offset: 0x20
	private readonly CharacterUnderGasModel _underGas; //Field offset: 0x28

	public CharacterBlindAnimationUpdater(IPrimitiveModel<BlindedEffectDescription> blindedEffectModel, CharacterAnimationView animationView, CharacterUnderGasModel underGas) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

}

