namespace Game.ClientBuildInspector;

public interface IClientBuildInspectorReporter
{

	public string Title
	{
		 get { } //Length: 0
	}

	public string get_Title() { }

	public void Report(StringBuilder report) { }

}

