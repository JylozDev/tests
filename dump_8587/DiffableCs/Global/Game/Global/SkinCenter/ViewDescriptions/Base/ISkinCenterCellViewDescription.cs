namespace Game.Global.SkinCenter.ViewDescriptions.Base;

public interface ISkinCenterCellViewDescription : IIdentified
{

	public bool Empty
	{
		 get { } //Length: 0
	}

	public LocalizedString Name
	{
		 get { } //Length: 0
	}

	public RarityItem Rare
	{
		 get { } //Length: 0
	}

	public bool CanInteractWithSkin() { }

	public bool get_Empty() { }

	public LocalizedString get_Name() { }

	public RarityItem get_Rare() { }

	public LoadedContent<Sprite> GetIconBySexData(CharacterSexDescription sexData) { }

}

