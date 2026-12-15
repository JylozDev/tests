namespace Game.Global.CustomizeScene;

public class CustomizeSceneSelectionViewUpdater : IUpdater
{
	private readonly ISexModel _sexModel; //Field offset: 0x10
	private readonly GameObject _selectMale; //Field offset: 0x18
	private readonly GameObject _selectFemale; //Field offset: 0x20
	private bool _isMaleSelected; //Field offset: 0x28

	public CustomizeSceneSelectionViewUpdater(ISexModel sexModel, GameObject selectMale, GameObject selectFemale) { }

	public override void Update() { }

}

