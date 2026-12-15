namespace Game.Battle.Cinematic;

public class CinematicBecomeRobberSoundUpdater : IUpdater
{
	private readonly IPrimitiveModel<PlayerRoleDescription> _role; //Field offset: 0x10
	private readonly GameObject _emitter; //Field offset: 0x18
	private readonly Event _cinematicJingle; //Field offset: 0x20
	private bool _isRobber; //Field offset: 0x28

	public CinematicBecomeRobberSoundUpdater(IPrimitiveModel<PlayerRoleDescription> role, GameObject emitter, Event cinematicJingle) { }

	public override void Update() { }

}

