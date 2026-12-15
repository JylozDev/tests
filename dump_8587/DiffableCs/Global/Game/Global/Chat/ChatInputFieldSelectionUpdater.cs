namespace Game.Global.Chat;

public class ChatInputFieldSelectionUpdater : IUpdater
{
	private readonly ChatDialogModel _chatDialogModel; //Field offset: 0x10
	private readonly InputFieldView _view; //Field offset: 0x18

	public ChatInputFieldSelectionUpdater(ChatDialogModel chatDialogModel, ChatDialogView view) { }

	public override void Update() { }

}

