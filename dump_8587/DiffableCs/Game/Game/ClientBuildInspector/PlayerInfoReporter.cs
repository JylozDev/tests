namespace Game.ClientBuildInspector;

public class PlayerInfoReporter : IClientBuildInspectorReporter
{
	private readonly Game _game; //Field offset: 0x10

	public override string Title
	{
		 get { } //Length: 44
	}

	public PlayerInfoReporter(Game game) { }

	public override string get_Title() { }

	public override void Report(StringBuilder report) { }

}

