namespace Game.Battle.Entities.BattleCharacter.Customize.Views;

public class BattleCharacterCustomizationView : MonoBehaviour, ISharedMaterialsProvider
{
	[SerializeField]
	private CharacterCustomizationView _view; //Field offset: 0x20

	private override event Action Utils.LightProbesManager.ISharedMaterialsProvider.MaterialsUpdated
	{
		private add { } //Length: 68
		private remove { } //Length: 68
	}

	public BattleCharacterCustomizationView() { }

	public void GetRenderers() { }

	private override void Utils.LightProbesManager.ISharedMaterialsProvider.add_MaterialsUpdated(Action value) { }

	private override List<Material> Utils.LightProbesManager.ISharedMaterialsProvider.GetMaterials() { }

	private override void Utils.LightProbesManager.ISharedMaterialsProvider.remove_MaterialsUpdated(Action value) { }

}

