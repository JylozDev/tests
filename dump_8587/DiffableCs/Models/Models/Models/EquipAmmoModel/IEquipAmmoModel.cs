namespace Models.Models.EquipAmmoModel;

public interface IEquipAmmoModel : IReadOnlyDictionaryModel<EquipAmmoOrArmorSlotDescription, IAmmoModel>, IReadOnlyDictionary<EquipAmmoOrArmorSlotDescription, IAmmoModel>, IEnumerable<KeyValuePair`2<EquipAmmoOrArmorSlotDescription, IAmmoModel>>, IEnumerable, IReadOnlyCollection<KeyValuePair`2<EquipAmmoOrArmorSlotDescription, IAmmoModel>>
{

}

