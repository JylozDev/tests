namespace Game.Battle.Player;

public class UseInputUpdater : IUpdater
{
	private readonly InputModel _useInputModel; //Field offset: 0x10
	private readonly TargetModel _targetModel; //Field offset: 0x18
	private readonly InputModel _backInputModel; //Field offset: 0x20

	public UseInputUpdater(InputModel useInputModel, TargetModel targetModel, InputModel backInputModel) { }

	public override void Update() { }

}

