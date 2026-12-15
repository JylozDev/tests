namespace Game.Battle;

public class UiVisibleCheatUpdater : IUpdater
{
	private readonly InputAction _inputAction; //Field offset: 0x10
	private readonly UiContainersView _uiContainersView; //Field offset: 0x18

	public UiVisibleCheatUpdater(InputAction inputAction, UiContainersView uiContainersView) { }

	public override void Update() { }

}

