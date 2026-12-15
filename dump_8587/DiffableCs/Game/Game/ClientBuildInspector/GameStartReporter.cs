namespace Game.ClientBuildInspector;

public class GameStartReporter : IClientBuildInspectorReporter
{
	private readonly BuiltInModel _builtInModel; //Field offset: 0x10
	private readonly int _buildNumber; //Field offset: 0x18

	public override string Title
	{
		 get { } //Length: 44
	}

	public GameStartReporter(BuiltInModel builtInModel, int buildNumber) { }

	public override string get_Title() { }

	public override void Report(StringBuilder report) { }

}

