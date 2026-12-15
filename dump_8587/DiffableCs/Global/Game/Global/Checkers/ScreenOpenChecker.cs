namespace Game.Global.Checkers;

public class ScreenOpenChecker
{
	private readonly IScreenModel[] _screens; //Field offset: 0x10
	private bool _anyOpen; //Field offset: 0x18

	public ScreenOpenChecker(IScreenModel[] screens) { }

	public bool AllClose() { }

	public bool AllClose(out bool changed) { }

	public bool AnyOpen() { }

	public bool AnyOpen(out bool changed) { }

}

