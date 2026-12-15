namespace Models.Models.EmotionSlots;

[DefaultMember("Item")]
public class EmotionSlotsModel
{
	private readonly Dictionary<EmotionSlotDescription, IPrimitiveModel`1<EmotionDescription>> _models; //Field offset: 0x10

	public IPrimitiveModel<EmotionDescription> Item
	{
		 get { } //Length: 83
	}

	public EmotionSlotsModel(ReferenceMapData<EmotionSlotDescription, IPrimitiveData`1<EmotionDescription>> data) { }

	public void Clear() { }

	public IPrimitiveModel<EmotionDescription> get_Item(EmotionSlotDescription slot) { }

}

