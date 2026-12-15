namespace Models.References;

public class MainMenuExitReasonDescription : EnumItem
{
	private static readonly Enum<MainMenuExitReasonDescription> _enum; //Field offset: 0x0
	public static MainMenuExitReasonDescription ByUser; //Field offset: 0x8
	public static MainMenuExitReasonDescription ByAfk; //Field offset: 0x10

	public static ReadOnlyEnum<MainMenuExitReasonDescription> Enum
	{
		 get { } //Length: 78
	}

	private static MainMenuExitReasonDescription() { }

	private MainMenuExitReasonDescription(string id) { }

	public static ReadOnlyEnum<MainMenuExitReasonDescription> get_Enum() { }

}

