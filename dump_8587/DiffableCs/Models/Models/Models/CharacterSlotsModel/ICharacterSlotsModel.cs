namespace Models.Models.CharacterSlotsModel;

public interface ICharacterSlotsModel
{

	public int Count
	{
		 get { } //Length: 0
	}

	public int get_Count() { }

	public bool TryGetEntityIdByPublicId(long publicId, out int entityId) { }

	public bool TryGetPublicIdByEntityId(int entityId, out long publicId) { }

	public bool TryGetSlotByEntityId(int entityId, out BattleCharacterSlotModel model) { }

	public bool TryGetSlotByPublicId(long publicId, out BattleCharacterSlotModel model) { }

}

