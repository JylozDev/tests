namespace Game.Battle.Entities.Helicopter.Updaters;

public class HelicopterSoundUpdater : IUpdater
{
	private const float Eps = 0,01; //Field offset: 0x0
	private readonly HelicopterEntityModel _model; //Field offset: 0x10
	private readonly HelicopterViewDescriptions _viewDescriptions; //Field offset: 0x18
	private readonly GameObject _soundEmitter; //Field offset: 0x20
	private bool _enginePosted; //Field offset: 0x28
	private bool _hasDriver; //Field offset: 0x29

	public HelicopterSoundUpdater(HelicopterEntityModel model, HelicopterViewDescriptions viewDescriptions, GameObject soundEmitter, IRegisterDisposable registerDisposable) { }

	private void Dispose() { }

	private bool HasDriver() { }

	private void StartEngine() { }

	public override void Update() { }

}

