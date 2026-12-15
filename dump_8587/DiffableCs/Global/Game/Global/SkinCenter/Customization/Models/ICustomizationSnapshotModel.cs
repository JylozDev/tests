namespace Game.Global.SkinCenter.Customization.Models;

public interface ICustomizationSnapshotModel
{

	public IEnumerable<ILoadedContent> GetContentToLoad() { }

	public bool IsEquals(int version, CharacterCustomizationModel characterCustomizationModel) { }

	public void Set(ICustomizationModel customizationModel, int version, CharacterCustomizationModel characterCustomizationModel) { }

}

