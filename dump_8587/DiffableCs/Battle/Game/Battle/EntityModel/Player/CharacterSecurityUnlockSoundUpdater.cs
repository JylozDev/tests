namespace Game.Battle.EntityModel.Player;

public class CharacterSecurityUnlockSoundUpdater : LODUpdater
{
	private readonly GameObject _soundEmitter; //Field offset: 0x18
	private readonly Event _soundEvent; //Field offset: 0x20
	private readonly ProlongedInteractionModel _prolongedInteractionModel; //Field offset: 0x28
	private readonly SecurityPanelViewDescriptions _securityPanelViewDescriptions; //Field offset: 0x30
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x38
	private bool _isActive; //Field offset: 0x40

	public CharacterSecurityUnlockSoundUpdater(GameObject soundEmitter, Event soundEvent, ProlongedInteractionModel prolongedInteractionModel, SecurityPanelViewDescriptions securityPanelViewDescriptions, IRegisterDisposable registerDisposable, WorldEntitiesModel worldEntitiesModel) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

}

