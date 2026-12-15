namespace Models.Models.ProlongedInteractionHandler;

public interface ICommonProlongedInteractionHandlerModel
{

	public MutuallyExclusiveProcessesDescription Process
	{
		 get { } //Length: 0
	}

	public bool CheckInteractionStart(UseEntityCommandDescription command, int useEntityId, PlayerRoleDescription playerRole) { }

	public MutuallyExclusiveProcessesDescription get_Process() { }

	public void HandelRequest(long now, int entityId, ProlongedInteractionInputDescription prolongedInteractionInput, BattleCharacterModel characterModel) { }

	public void SetRequest(UseEntityCommandDescription command, int useEntityId, RequestModel<ValueTuple`3<ProlongedInteractionInputDescription, MutuallyExclusiveProcessesDescription, Int32>> prolongedInteractionRequest) { }

	public bool TryFinishPrediction(long now, BattleCharacterModel characterModel) { }

	public bool TryGetTargetPosition(int entityId, out Vector3 position) { }

}

