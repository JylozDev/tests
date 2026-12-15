namespace Game.Battle.HideObject;

public class HideObjectViewsDictionaryModel
{
	public readonly IReadOnlyDictionary<LocationHideObjectDescription, LocationHideObjectView> HideObjectViewsDictionary; //Field offset: 0x10

	public HideObjectViewsDictionaryModel(LocationScreenViewModel locationScreenViewModel, BattleModel battleModel) { }

}

