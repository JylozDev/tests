namespace Models.Systems;

public class CharacterControllerStateInAirSystem : System<CharacterControllerModel>
{

	public CharacterControllerStateInAirSystem() { }

	private CharacterControllerStateDescription GetNewState(CharacterControllerStateDescription oldState, float airVelocityY) { }

	protected virtual void Tick(ITick tick) { }

}

