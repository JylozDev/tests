namespace Game.Battle.Entities.BattleCharacter.SoundHandling.Updaters;

public class AudioListenerViewUpdater : IUpdater
{
	private readonly IUpdater[] _updaters; //Field offset: 0x10

	public AudioListenerViewUpdater(BattleCameraModel cameraModel, BattleScreenContent battleScreenContent, AkGameObj akGameObject, AkRoomAwareObject playerRoomVisitor, IntroCinematicModel introCinematicModel, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

