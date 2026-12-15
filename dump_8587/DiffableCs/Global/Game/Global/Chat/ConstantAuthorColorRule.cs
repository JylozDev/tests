namespace Game.Global.Chat;

public class ConstantAuthorColorRule : IChatAuthorColorRule
{
	private readonly UserColorType _colorType; //Field offset: 0x10

	public ConstantAuthorColorRule(UserColorType colorType) { }

	public override bool TryGetColorType(long publicId, out UserColorType colorType) { }

}

