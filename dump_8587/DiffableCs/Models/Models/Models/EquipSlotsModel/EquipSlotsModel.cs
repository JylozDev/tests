namespace Models.Models.EquipSlotsModel;

public class EquipSlotsModel : ReadOnlyDictionaryModel<EquipSlotDescription, IEquipSlotModel>, IEquipSlotsModel, IReadOnlyDictionaryModel<EquipSlotDescription, IEquipSlotModel>, IReadOnlyDictionary<EquipSlotDescription, IEquipSlotModel>, IEnumerable<KeyValuePair`2<EquipSlotDescription, IEquipSlotModel>>, IEnumerable, IReadOnlyCollection<KeyValuePair`2<EquipSlotDescription, IEquipSlotModel>>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		public ReferenceMapData<EquipSlotDescription, EquipSlotData> data; //Field offset: 0x10

		public <>c__DisplayClass0_0() { }

		internal IEquipSlotModel <.ctor>b__0(EquipSlotDescription description) { }

	}


	public EquipSlotsModel(ReferenceMapData<EquipSlotDescription, EquipSlotData> data) { }

}

