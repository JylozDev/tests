namespace Game.Battle.EntityModel.Player;

public class PlayerCrouchSoundUpdater : IUpdater
{
	private readonly CrouchModel _crouchModel; //Field offset: 0x10
	private readonly Event _crouch; //Field offset: 0x18
	private readonly GameObject _objectEventView; //Field offset: 0x20
	private bool _isInCrouchState; //Field offset: 0x28

	public PlayerCrouchSoundUpdater(CrouchModel crouchModel, Event crouch, GameObject objectEventView) { }

	public override void Update() { }

}

