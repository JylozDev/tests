namespace Game.Battle.EntityModel.Player.Crouch;

public class SwitchCrouchUIUpdater : IUpdater
{
	private enum State : int
	{
		Standing = 0,
		Crouching = 1,
	}

	private readonly StateElementBase _crouchButtonState; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private State _oldState; //Field offset: 0x20

	public SwitchCrouchUIUpdater(StateElementBase crouchButtonState, IBattleEntitiesModel battleEntitiesModel) { }

	public override void Update() { }

}

