namespace Models.Models.ProlongedInteractionHandler;

public abstract class CommonProlongedInteractionHandlerModel : ICommonProlongedInteractionHandlerModel
{

	public abstract MutuallyExclusiveProcessesDescription Process
	{
		 get { } //Length: 0
	}

	internal abstract UseEntityCommandDescription StartCommand
	{
		internal get { } //Length: 0
	}

	internal abstract UseEntityCommandDescription StopCommand
	{
		internal get { } //Length: 0
	}

	protected CommonProlongedInteractionHandlerModel() { }

	public abstract bool CheckInteractionStart(UseEntityCommandDescription command, int useEntityId, PlayerRoleDescription playerRole) { }

	public abstract MutuallyExclusiveProcessesDescription get_Process() { }

	internal abstract UseEntityCommandDescription get_StartCommand() { }

	internal abstract UseEntityCommandDescription get_StopCommand() { }

	public abstract void HandelRequest(long now, int entityId, ProlongedInteractionInputDescription prolongedInteractionInput, BattleCharacterModel characterModel) { }

	public override void SetRequest(UseEntityCommandDescription command, int useEntityId, RequestModel<ValueTuple`3<ProlongedInteractionInputDescription, MutuallyExclusiveProcessesDescription, Int32>> prolongedInteractionRequest) { }

	public abstract bool TryFinishPrediction(long now, BattleCharacterModel characterModel) { }

	public abstract bool TryGetTargetPosition(int entityId, out Vector3 position) { }

}

