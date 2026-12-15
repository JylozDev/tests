namespace Game.Battle.Entities.Door.Updaters;

public class DisableDoorCollisionVsCameraDuringAnimationUpdater : IStoppedUpdater
{
	private readonly DoorEntityView _view; //Field offset: 0x10
	private bool _wasPlaying; //Field offset: 0x18

	public DisableDoorCollisionVsCameraDuringAnimationUpdater(DoorEntityView view) { }

	public override void Stop() { }

	public override void Update() { }

}

