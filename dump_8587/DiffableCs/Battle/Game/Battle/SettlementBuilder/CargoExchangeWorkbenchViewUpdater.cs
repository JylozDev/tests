namespace Game.Battle.SettlementBuilder;

public class CargoExchangeWorkbenchViewUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <>c__DisplayClass1_0
	{
		public UpdaterPool updaterPool; //Field offset: 0x0
		public IRegisterDisposable registerDisposable; //Field offset: 0x8
		public GlobalModel globalModel; //Field offset: 0x10
		public BattleModel battleModel; //Field offset: 0x18
		public GlobalScreenContent globalScreenContent; //Field offset: 0x20
		public BattleScreenContent battleScreenContent; //Field offset: 0x28
		public GlobalLocalizationKeys localizationKeys; //Field offset: 0x30
		public ITargetSubsystem targetSubsystem; //Field offset: 0x38
		public InputActions inputActions; //Field offset: 0x40
		public InteractRaycastModel interactRaycastModel; //Field offset: 0x48

	}

	[CompilerGenerated]
	private struct <>c__DisplayClass1_1
	{
		public List<IUpdater> updaters; //Field offset: 0x0
		public int cargoExchangeWorkbenchEntityId; //Field offset: 0x8

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_2
	{
		public IPrimitiveModel<CargoExchangeWorkbenchSpeedupUpgradeDescription> speedupSlot; //Field offset: 0x10

		public <>c__DisplayClass1_2() { }

		internal bool <.ctor>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_3
	{
		public IPrimitiveModel<CargoExchangeWorkbenchAdditionalSlotUpgradeDescription> additionalSlot; //Field offset: 0x10

		public <>c__DisplayClass1_3() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_4
	{
		public int additionalSlotIndex; //Field offset: 0x10
		public <>c__DisplayClass1_3 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass1_4() { }

		internal bool <.ctor>b__2() { }

	}

	private readonly IUpdater _updater; //Field offset: 0x10

	public CargoExchangeWorkbenchViewUpdater(CargoExchangeWorkbenchModel cargoExchangeWorkbenchModel, GlobalModel globalModel, BattleModel battleModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, GlobalLocalizationKeys localizationKeys, ITargetSubsystem targetSubsystem, CargoExchangeWorkbenchView workbenchView, CargoExchangeWorkbenchDescription description, InputActions inputActions, InteractRaycastModel interactRaycastModel, UpdaterPool updaterPool, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	internal static void <.ctor>g__TryRegistryCargoSlot|1_0(CargoExchangeWorkbenchModel model, Transform cargoParent, Transform timerParent, int slotIndex, ref <>c__DisplayClass1_0 unnamed_param_4, ref <>c__DisplayClass1_1 unnamed_param_5) { }

	public override void Update() { }

}

