namespace Game.Global.Chat;

public class ChatContextViewUpdater : IUpdater
{
	private readonly ChatContextView _view; //Field offset: 0x10
	private readonly ChatContextModel _contextModel; //Field offset: 0x18

	public ChatContextViewUpdater(ChatContextView view, ChatContextModel contextModel) { }

	public override void Update() { }

}

