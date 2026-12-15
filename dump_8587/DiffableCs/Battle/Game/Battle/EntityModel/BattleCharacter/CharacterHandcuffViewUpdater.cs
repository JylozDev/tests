namespace Game.Battle.EntityModel.BattleCharacter;

public class CharacterHandcuffViewUpdater : LODUpdater
{
	private readonly BattleCharacterModel _serverModel; //Field offset: 0x18
	private readonly CharacterClientModel _clientModel; //Field offset: 0x20
	private readonly PooledLoadedComponentContent<HandcuffView> _screenContentHandcuffView; //Field offset: 0x28
	private readonly Transform _viewWeaponParent; //Field offset: 0x30
	private readonly HandcuffEventView _handcuffEventView; //Field offset: 0x38
	private IDisposableContent<HandcuffView> _view; //Field offset: 0x40
	private IUpdater _updater; //Field offset: 0x48

	public CharacterHandcuffViewUpdater(BattleCharacterModel serverModel, CharacterClientModel clientModel, PooledLoadedComponentContent<HandcuffView> screenContentHandcuffView, Transform viewWeaponParent, IRegisterDisposable registerDisposable, HandcuffEventView handcuffEventView) { }

	private void Dispose() { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

}

