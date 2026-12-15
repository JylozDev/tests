namespace Game.Global.Reputation;

public class ReputationClothesToggleInputUpdater : IUpdater
{
	private readonly GlobalUISoundModel _soundModel; //Field offset: 0x10
	private readonly ToggleStateView _toggleView; //Field offset: 0x18
	private readonly Action<Boolean> _toggleAction; //Field offset: 0x20
	private bool _value; //Field offset: 0x28

	public ReputationClothesToggleInputUpdater(GlobalUISoundModel soundModel, ToggleStateView toggleView, Action<Boolean> toggleAction) { }

	public override void Update() { }

}

