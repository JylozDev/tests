namespace Game.Battle.Entities.BattleCharacter.SoundHandling.Updaters;

public class AudioListenerPositionUpdater : IUpdater
{
	private readonly BattleCameraModel _cameraModel; //Field offset: 0x10
	private readonly Transform _audioListenerTransform; //Field offset: 0x18

	public AudioListenerPositionUpdater(BattleCameraModel cameraModel, Transform audioListenerTransform) { }

	public override void Update() { }

}

