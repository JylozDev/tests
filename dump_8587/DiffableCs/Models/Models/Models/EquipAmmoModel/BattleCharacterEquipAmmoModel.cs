namespace Models.Models.EquipAmmoModel;

public class BattleCharacterEquipAmmoModel : ReadOnlyDictionaryModel<EquipAmmoOrArmorSlotDescription, IAmmoModel>, IEquipAmmoModel, IReadOnlyDictionaryModel<EquipAmmoOrArmorSlotDescription, IAmmoModel>, IReadOnlyDictionary<EquipAmmoOrArmorSlotDescription, IAmmoModel>, IEnumerable<KeyValuePair`2<EquipAmmoOrArmorSlotDescription, IAmmoModel>>, IEnumerable, IReadOnlyCollection<KeyValuePair`2<EquipAmmoOrArmorSlotDescription, IAmmoModel>>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		public ReferenceMapData<EquipAmmoOrArmorSlotDescription, IPrimitiveData`1<Int32>> data; //Field offset: 0x10
		public IPrimitiveData<Boolean> hasArmorData; //Field offset: 0x18

		public <>c__DisplayClass0_0() { }

		internal IAmmoModel <.ctor>b__0(EquipAmmoOrArmorSlotDescription description) { }

	}


	public BattleCharacterEquipAmmoModel(ReferenceMapData<EquipAmmoOrArmorSlotDescription, IPrimitiveData`1<Int32>> data, IPrimitiveData<Boolean> hasArmorData) { }

}

