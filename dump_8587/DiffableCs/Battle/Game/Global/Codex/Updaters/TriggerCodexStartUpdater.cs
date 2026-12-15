namespace Game.Global.Codex.Updaters;

public class TriggerCodexStartUpdater : IUpdater
{
	private bool _wasTriggered; //Field offset: 0x10
	private readonly ClientCodexModel _clientCodexModel; //Field offset: 0x18
	private readonly Func<Boolean> _check; //Field offset: 0x20
	private readonly CodexDescription _codexDescription; //Field offset: 0x28

	public TriggerCodexStartUpdater(ClientCodexModel clientCodexModel, CodexDescription description, Func<Boolean> check) { }

	public override void Update() { }

}

