namespace Models.Models.ProlongedInteractionHandler.Handlers;

public class CloseSafeModel : CommonProlongedInteractionHandlerModel
{
	private readonly Dictionary<Int32, SafeDoorModel> _safeDoors; //Field offset: 0x10
	private readonly Dictionary<Int32, SafeClosePanelModel> _safeClosePanels; //Field offset: 0x18
	private readonly Dictionary<Int32, KinematicObjectsControllerModel> _kinematicObjectsControllers; //Field offset: 0x20
	private readonly IWorldInterruptModel _worldInterruptModel; //Field offset: 0x28
	private readonly bool _isServer; //Field offset: 0x30

	public virtual MutuallyExclusiveProcessesDescription Process
	{
		 get { } //Length: 138
	}

	internal virtual UseEntityCommandDescription StartCommand
	{
		internal get { } //Length: 141
	}

	internal virtual UseEntityCommandDescription StopCommand
	{
		internal get { } //Length: 141
	}

	public CloseSafeModel(Dictionary<Int32, SafeDoorModel> safeDoors, Dictionary<Int32, SafeClosePanelModel> safeClosePanels, Dictionary<Int32, KinematicObjectsControllerModel> kinematicObjectsControllers, IWorldInterruptModel worldInterruptModel, bool isServer) { }

	public virtual bool CheckInteractionStart(UseEntityCommandDescription command, int useEntityId, PlayerRoleDescription playerRole) { }

	public virtual MutuallyExclusiveProcessesDescription get_Process() { }

	internal virtual UseEntityCommandDescription get_StartCommand() { }

	internal virtual UseEntityCommandDescription get_StopCommand() { }

	public virtual void HandelRequest(long now, int entityId, ProlongedInteractionInputDescription prolongedInteractionInput, BattleCharacterModel characterModel) { }

	public virtual bool TryFinishPrediction(long now, BattleCharacterModel characterModel) { }

	public virtual bool TryGetTargetPosition(int entityId, out Vector3 position) { }

}

