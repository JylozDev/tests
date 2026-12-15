namespace Game.Battle.Inventory.DummyInventory;

public class DummyEquipSlotsModel : ReadOnlyDictionaryModel<EquipSlotDescription, IEquipSlotModel>, IEquipSlotsModel, IReadOnlyDictionaryModel<EquipSlotDescription, IEquipSlotModel>, IReadOnlyDictionary<EquipSlotDescription, IEquipSlotModel>, IEnumerable<KeyValuePair`2<EquipSlotDescription, IEquipSlotModel>>, IEnumerable, IReadOnlyCollection<KeyValuePair`2<EquipSlotDescription, IEquipSlotModel>>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<EquipSlotDescription, IEquipSlotModel> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal IEquipSlotModel <.ctor>b__0_0(EquipSlotDescription description) { }

	}


	public DummyEquipSlotsModel() { }

	public void Set(IEquipSlotsModel equipSlots) { }

}

