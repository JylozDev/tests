namespace Models.Models.HitBoxAccessModel;

public class BattleCharacterHitBoxAccessModel : IHitBoxAccessModel
{
	private readonly IBattleCharacterStateModel _battleCharacterStateModel; //Field offset: 0x10

	public override bool IsHaveAccess
	{
		 get { } //Length: 105
	}

	public BattleCharacterHitBoxAccessModel(IBattleCharacterStateModel battleCharacterStateModel) { }

	public override bool get_IsHaveAccess() { }

}

