namespace Game.Battle.Entities.SafeDoor;

public class SafeDoorViewStateUpdater : IStoppedUpdater
{
	private readonly SafeDoorView _view; //Field offset: 0x10
	private readonly SafeDoorModel _safeDoorModel; //Field offset: 0x18

	public SafeDoorViewStateUpdater(SafeDoorView view, SafeDoorModel safeDoorModel) { }

	public override void Stop() { }

	public override void Update() { }

}

