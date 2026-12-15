namespace Game.Global.SkinCenter.ViewDescriptions.Character.Contents;

[CreateAssetMenu(fileName = "CharacterBeardMaterialsContent", menuName = "ScriptableObjects/ViewDescription/Customizer/Contents/BeardMaterials")]
public class CharacterBeardMaterialsContent : ScriptableObject
{
	public Material[] Materials; //Field offset: 0x18
	public Material BristleMaterial; //Field offset: 0x20

	public CharacterBeardMaterialsContent() { }

}

