namespace Game.Global.Chat;

public class PartyAuthorColorRule : IChatAuthorColorRule
{
	private readonly PartyModel _partyModel; //Field offset: 0x10

	public PartyAuthorColorRule(PartyModel partyModel) { }

	public override bool TryGetColorType(long publicId, out UserColorType colorType) { }

}

