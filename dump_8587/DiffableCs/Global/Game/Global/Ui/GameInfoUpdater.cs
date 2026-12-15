namespace Game.Global.UI;

public class GameInfoUpdater : IUpdater
{
	private readonly PublicIdModel _publicIdModel; //Field offset: 0x10
	private readonly string _version; //Field offset: 0x18
	private readonly int _buildNumber; //Field offset: 0x20
	private readonly TextLabel<String, Int32, String> _idLabel; //Field offset: 0x28
	private long _publicId; //Field offset: 0x30

	public GameInfoUpdater(TextLabel<String, Int32, String> idLabel, PublicIdModel publicIdModel, string version, int buildNumber) { }

	public override void Update() { }

}

