namespace Game.Battle.Window;

public class WindowViewUpdater : IUpdater
{
	private readonly WindowModel _model; //Field offset: 0x10
	private readonly AkRoomPortal _roomPortal; //Field offset: 0x18

	public WindowViewUpdater(WindowModel model, WindowView view) { }

	public override void Update() { }

}

