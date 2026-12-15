namespace Game.Battle.Entities.BattleCharacter.Updaters;

public class CharacterCargoAnimationUpdater : LODUpdater
{
	private readonly CharacterCargoModel _cargoModel; //Field offset: 0x18
	private readonly CharacterAnimationView _view; //Field offset: 0x20
	private CargoDescription _cargo; //Field offset: 0x28

	public CharacterCargoAnimationUpdater(CharacterCargoModel cargoModel, CharacterAnimationView view, IRegisterDisposable registerDisposable) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

}

