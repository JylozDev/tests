namespace Models.Models.EquipSlotsModel;

public interface IEquipSlotsModel : IReadOnlyDictionaryModel<EquipSlotDescription, IEquipSlotModel>, IReadOnlyDictionary<EquipSlotDescription, IEquipSlotModel>, IEnumerable<KeyValuePair`2<EquipSlotDescription, IEquipSlotModel>>, IEnumerable, IReadOnlyCollection<KeyValuePair`2<EquipSlotDescription, IEquipSlotModel>>
{

}

