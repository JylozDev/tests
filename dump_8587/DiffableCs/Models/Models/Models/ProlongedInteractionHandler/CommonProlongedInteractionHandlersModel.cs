namespace Models.Models.ProlongedInteractionHandler;

public class CommonProlongedInteractionHandlersModel
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public WorldEntitiesModel worldEntitiesModel; //Field offset: 0x10
		public IWorldInterruptModel interruptModel; //Field offset: 0x18
		public ISettlementHelperModel settlementHelperModel; //Field offset: 0x20
		public IPartyMemberAccessModel partyMemberAccessModel; //Field offset: 0x28
		public ICharacterSlotsModel occupiedCharacterSlotsModel; //Field offset: 0x30
		public IClanBattleCharacterTeamModel clanBattleCharacterTeamModel; //Field offset: 0x38
		public IRobberLocationEventModels robberLocationEventModels; //Field offset: 0x40
		public PredictionExtraTimeModel predictionExtraTimeModel; //Field offset: 0x48
		public CrouchStandUpModel crouchStandUpModel; //Field offset: 0x50
		public ComputedLocationDescription computedLocation; //Field offset: 0x58
		public IDropCargoModel dropCargoModel; //Field offset: 0x60
		public bool isServer; //Field offset: 0x68
		public IItemActionsController itemActionsController; //Field offset: 0x70
		public SettlementBonusModel settlementBonusModel; //Field offset: 0x78
		public CheckTakeLootObjectModel checkTakeLootObjectModel; //Field offset: 0x80
		public InteractRaycastModel interactRaycastModel; //Field offset: 0x88
		public BattleModeDescription battleMode; //Field offset: 0x90
		public IAssistingCopsFinderModel assistingCopsFinder; //Field offset: 0x98

		public <>c__DisplayClass2_0() { }

		internal CommonProlongedInteractionHandlerModel <Initialize>b__0() { }

		internal CommonProlongedInteractionHandlerModel <Initialize>b__1() { }

		internal CommonProlongedInteractionHandlerModel <Initialize>b__10() { }

		internal CommonProlongedInteractionHandlerModel <Initialize>b__11() { }

		internal CommonProlongedInteractionHandlerModel <Initialize>b__12() { }

		internal CommonProlongedInteractionHandlerModel <Initialize>b__13() { }

		internal CommonProlongedInteractionHandlerModel <Initialize>b__14() { }

		internal CommonProlongedInteractionHandlerModel <Initialize>b__15() { }

		internal CommonProlongedInteractionHandlerModel <Initialize>b__16() { }

		internal CommonProlongedInteractionHandlerModel <Initialize>b__17() { }

		internal CommonProlongedInteractionHandlerModel <Initialize>b__18() { }

		internal CommonProlongedInteractionHandlerModel <Initialize>b__19() { }

		internal CommonProlongedInteractionHandlerModel <Initialize>b__2() { }

		internal CommonProlongedInteractionHandlerModel <Initialize>b__20() { }

		internal CommonProlongedInteractionHandlerModel <Initialize>b__21() { }

		internal CommonProlongedInteractionHandlerModel <Initialize>b__22() { }

		internal CommonProlongedInteractionHandlerModel <Initialize>b__23() { }

		internal CommonProlongedInteractionHandlerModel <Initialize>b__24() { }

		internal CommonProlongedInteractionHandlerModel <Initialize>b__25() { }

		internal CommonProlongedInteractionHandlerModel <Initialize>b__26() { }

		internal CommonProlongedInteractionHandlerModel <Initialize>b__27() { }

		internal CommonProlongedInteractionHandlerModel <Initialize>b__28() { }

		internal CommonProlongedInteractionHandlerModel <Initialize>b__29() { }

		internal CommonProlongedInteractionHandlerModel <Initialize>b__3() { }

		internal CommonProlongedInteractionHandlerModel <Initialize>b__30() { }

		internal CommonProlongedInteractionHandlerModel <Initialize>b__4() { }

		internal CommonProlongedInteractionHandlerModel <Initialize>b__5() { }

		internal CommonProlongedInteractionHandlerModel <Initialize>b__6() { }

		internal CommonProlongedInteractionHandlerModel <Initialize>b__7() { }

		internal CommonProlongedInteractionHandlerModel <Initialize>b__8() { }

		internal CommonProlongedInteractionHandlerModel <Initialize>b__9() { }

	}

	private readonly Dictionary<MutuallyExclusiveProcessesDescription, ICommonProlongedInteractionHandlerModel> _handlersByProcess; //Field offset: 0x10
	private readonly Dictionary<UseEntityCommandDescription, ICommonProlongedInteractionHandlerModel> _handlersByCommand; //Field offset: 0x18

	public CommonProlongedInteractionHandlersModel() { }

	private void AddProlongedHandler(bool condition, Func<CommonProlongedInteractionHandlerModel> build) { }

	public ICommonProlongedInteractionHandlerModel Get(MutuallyExclusiveProcessesDescription process) { }

	public void Initialize(WorldEntitiesModel worldEntitiesModel, InteractRaycastModel interactRaycastModel, IWorldInterruptModel interruptModel, BattleModeDescription battleMode, CrouchStandUpModel crouchStandUpModel, ISettlementHelperModel settlementHelperModel, IPartyMemberAccessModel partyMemberAccessModel, ICharacterSlotsModel occupiedCharacterSlotsModel, bool hasAccessEntities, bool hasHideObjects, ComputedLocationDescription computedLocation, bool hasPlot, bool isServer, bool canTakeCashLoot, IItemActionsController itemActionsController, SettlementBonusModel settlementBonusModel, IDropCargoModel dropCargoModel, IClanBattleCharacterTeamModel clanBattleCharacterTeamModel, PredictionExtraTimeModel predictionExtraTimeModel, IAssistingCopsFinderModel assistingCopsFinder, IRobberLocationEventModels robberLocationEventModels) { }

	public bool TryGet(MutuallyExclusiveProcessesDescription process, out ICommonProlongedInteractionHandlerModel handler) { }

	public bool TryGet(UseEntityCommandDescription command, out ICommonProlongedInteractionHandlerModel handler) { }

}

