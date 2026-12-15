namespace Game.Global.PlayerPrefsFile;

public class ResetPlayerPrefsUpdater : IUpdater
{
	private readonly PrimitiveModel<Int64> _creationTs; //Field offset: 0x10
	private readonly PlayerPrefsModel _playerPrefsModel; //Field offset: 0x18

	public ResetPlayerPrefsUpdater(PrimitiveModel<Int64> creationTs, PlayerPrefsModel playerPrefsModel) { }

	public override void Update() { }

}

