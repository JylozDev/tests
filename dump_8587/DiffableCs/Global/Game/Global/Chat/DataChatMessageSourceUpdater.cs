namespace Game.Global.Chat;

public class DataChatMessageSourceUpdater : IUpdater
{
	private readonly IUpdatedChatMessageSource _source; //Field offset: 0x10

	public DataChatMessageSourceUpdater(IUpdatedChatMessageSource source) { }

	public override void Update() { }

}

