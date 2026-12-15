namespace Game.Battle.Player;

public class BackInputUpdater : IUpdater
{
	private readonly IScreenModel _sideMenuDialog; //Field offset: 0x10
	private readonly InputModel _backInputModel; //Field offset: 0x18

	public BackInputUpdater(IScreenModel sideMenuDialog, InputModel backInputModel) { }

	public override void Update() { }

}

