namespace Game.Battle.Entities.BattleCharacter.SoundHandling.Updaters;

public class AudioListenerDistanceProbeUpdater : IUpdater
{
	private readonly IntroCinematicModel _introCinematicModel; //Field offset: 0x10
	private readonly AudioListenerView _listener; //Field offset: 0x18
	private readonly AkGameObj _characterProbe; //Field offset: 0x20
	private bool _cinematicCameraActive; //Field offset: 0x28

	public AudioListenerDistanceProbeUpdater(IntroCinematicModel introCinematicModel, AudioListenerView listener, AkGameObj characterProbe) { }

	public override void Update() { }

}

