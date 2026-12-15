namespace Models.Utils.Extensions;

[Extension]
public static class BreachEntityExtensions
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<IEnumerable`1<InventoryItemDescription>> <>9__17_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal IEnumerable<InventoryItemDescription> <PlotContainerBreachItems>b__17_0() { }

	}

	[CompilerGenerated]
	private sealed class <GetShelvingBreachItems>d__4 : IEnumerable<InventoryItemDescription>, IEnumerable, IEnumerator<InventoryItemDescription>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private InventoryItemDescription <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20

		private override InventoryItemDescription System.Collections.Generic.IEnumerator<Models.References.Inventory.InventoryItemDescription>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <GetShelvingBreachItems>d__4(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<InventoryItemDescription> System.Collections.Generic.IEnumerable<Models.References.Inventory.InventoryItemDescription>.GetEnumerator() { }

		[DebuggerHidden]
		private override InventoryItemDescription System.Collections.Generic.IEnumerator<Models.References.Inventory.InventoryItemDescription>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <GetStorageBreachItems>d__6 : IEnumerable<InventoryItemDescription>, IEnumerable, IEnumerator<InventoryItemDescription>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private InventoryItemDescription <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20

		private override InventoryItemDescription System.Collections.Generic.IEnumerator<Models.References.Inventory.InventoryItemDescription>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <GetStorageBreachItems>d__6(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<InventoryItemDescription> System.Collections.Generic.IEnumerable<Models.References.Inventory.InventoryItemDescription>.GetEnumerator() { }

		[DebuggerHidden]
		private override InventoryItemDescription System.Collections.Generic.IEnumerator<Models.References.Inventory.InventoryItemDescription>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <GetVehicleTrunkBreachItems>d__8 : IEnumerable<InventoryItemDescription>, IEnumerable, IEnumerator<InventoryItemDescription>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private InventoryItemDescription <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20

		private override InventoryItemDescription System.Collections.Generic.IEnumerator<Models.References.Inventory.InventoryItemDescription>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <GetVehicleTrunkBreachItems>d__8(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<InventoryItemDescription> System.Collections.Generic.IEnumerable<Models.References.Inventory.InventoryItemDescription>.GetEnumerator() { }

		[DebuggerHidden]
		private override InventoryItemDescription System.Collections.Generic.IEnumerator<Models.References.Inventory.InventoryItemDescription>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}


	public static Func<IEnumerable`1<InventoryItemDescription>> EmptyBreachItems() { }

	public static bool FindAnyMatchingBreachItem(IEnumerable<InventoryItemDescription> matchingItems, IInventoryModel inventoryModel, out IInventorySlotModel inventorySlotModel) { }

	private static IEnumerable<InventoryItemDescription> GetEmptyBreachItems() { }

	[IteratorStateMachine(typeof(<GetShelvingBreachItems>d__4))]
	private static IEnumerable<InventoryItemDescription> GetShelvingBreachItems() { }

	[IteratorStateMachine(typeof(<GetStorageBreachItems>d__6))]
	private static IEnumerable<InventoryItemDescription> GetStorageBreachItems() { }

	[IteratorStateMachine(typeof(<GetVehicleTrunkBreachItems>d__8))]
	private static IEnumerable<InventoryItemDescription> GetVehicleTrunkBreachItems() { }

	public static bool IsBreachTimerActive(BreachStateEntityModel breachStateEntityModel, long now) { }

	public static bool IsRepairBreachAvailable(BreachStateEntityModel breachStateEntityModel, long now) { }

	public static Func<IEnumerable`1<InventoryItemDescription>> PlotContainerBreachItems() { }

	[Extension]
	public static void SetValue(BreachStateEntityModel first, BreachStateEntityModel second) { }

	public static Func<IEnumerable`1<InventoryItemDescription>> ShelvingBreachItems() { }

	public static Func<IEnumerable`1<InventoryItemDescription>> StorageBreachItems() { }

	[Extension]
	public static void SwapValue(BreachStateEntityModel first, BreachStateEntityModel second) { }

	public static bool ValidateBreachEnemyBase(int entityId, int characterId, WorldEntitiesModel worldEntitiesModel, ISettlementHelperModel settlementHelperModel, IPartyMemberAccessModel partyMemberAccessModel) { }

	public static bool ValidateBreachPlotVehicleTrunk(int vehicleTrunkEntityId, int characterId, WorldEntitiesModel worldEntitiesModel, ISettlementHelperModel settlementHelperModel, IPartyMemberAccessModel partyMemberAccessModel) { }

	public static bool ValidateBreachVehicleTrunk(int entityId, int characterId, WorldEntitiesModel worldEntitiesModel, IPartyMemberAccessModel partyMemberAccessModel, ICharacterSlotsModel characterSlotsModel, IClanBattleCharacterTeamModel clanBattleCharacterTeamModel) { }

	public static bool ValidateRepairBreachEntity(int entityId, int characterId, WorldEntitiesModel worldEntitiesModel, ISettlementHelperModel settlementHelperModel, ICharacterSlotsModel characterSlotsModel) { }

	public static Func<IEnumerable`1<InventoryItemDescription>> VehicleTrunkBreachItems() { }

}

