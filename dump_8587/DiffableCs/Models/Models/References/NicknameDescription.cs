namespace Models.References;

public static class NicknameDescription
{
	public static readonly int MinLength; //Field offset: 0x0
	public static readonly int MaxLength; //Field offset: 0x4

	private static NicknameDescription() { }

	public static bool Validate(string name) { }

}

