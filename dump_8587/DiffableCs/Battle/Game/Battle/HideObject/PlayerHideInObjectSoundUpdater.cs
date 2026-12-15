namespace Game.Battle.HideObject;

public class PlayerHideInObjectSoundUpdater : IUpdater
{
	private readonly BattleCharacterModel _serverModel; //Field offset: 0x10
	private readonly HideObjectViewDescriptions _viewDescriptions; //Field offset: 0x18
	private readonly GameObject _soundEmitter; //Field offset: 0x20
	private readonly LocationDescription _location; //Field offset: 0x28
	private HideObjectViewDescription _currentHideObjectViewDescription; //Field offset: 0x30
	private bool _wasHidden; //Field offset: 0x38
	private bool _isInProcess; //Field offset: 0x39

	public PlayerHideInObjectSoundUpdater(BattleCharacterModel serverModel, HideObjectViewDescriptions viewDescriptions, GameObject soundEmitter, LocationDescription location) { }

	public override void Update() { }

}

