namespace Game.Battle;

public class AmbienceUpdater : IUpdater
{
	private readonly Event _locationAmbience; //Field offset: 0x10
	private readonly GameObject _gameObject; //Field offset: 0x18
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x20
	private readonly Transform _transform; //Field offset: 0x28

	public AmbienceUpdater(Event locationAmbience, GameObject gameObject, Switch locationSwitch, IBattleEntitiesModel battleEntitiesModel, IRegisterDisposable registerDisposable) { }

	private void Dispose() { }

	public override void Update() { }

}

