namespace Game.Global.Chat;

public interface IChatAuthorColorRule
{

	public bool TryGetColorType(long publicId, out UserColorType colorType) { }

}

