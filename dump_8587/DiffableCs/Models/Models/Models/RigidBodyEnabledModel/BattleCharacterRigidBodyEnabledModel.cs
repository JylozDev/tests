namespace Models.Models.RigidBodyEnabledModel;

public class BattleCharacterRigidBodyEnabledModel : IRigidBodyEnabledModel
{
	private readonly IBattleCharacterStateModel _stateModel; //Field offset: 0x10

	public override bool Value
	{
		 get { } //Length: 113
	}

	public BattleCharacterRigidBodyEnabledModel(IBattleCharacterStateModel stateModel) { }

	public override bool get_Value() { }

}

