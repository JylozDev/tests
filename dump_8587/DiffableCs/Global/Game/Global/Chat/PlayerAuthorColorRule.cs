namespace Game.Global.Chat;

public class PlayerAuthorColorRule : IChatAuthorColorRule
{
	private readonly PublicIdModel _publicIdModel; //Field offset: 0x10

	public PlayerAuthorColorRule(PublicIdModel publicIdModel) { }

	public override bool TryGetColorType(long publicId, out UserColorType colorType) { }

}

