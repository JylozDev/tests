namespace UnityEngine.Localization.Settings;

public class CommandLineLocaleSelector : IStartupLocaleSelector
{
	[SerializeField]
	private string m_CommandLineArgument; //Field offset: 0x10

	public string CommandLineArgument
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public CommandLineLocaleSelector() { }

	public string get_CommandLineArgument() { }

	public override Locale GetStartupLocale(ILocalesProvider availableLocales) { }

	public void set_CommandLineArgument(string value) { }

}

