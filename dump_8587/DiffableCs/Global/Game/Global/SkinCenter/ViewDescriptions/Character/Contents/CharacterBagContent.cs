namespace Game.Global.SkinCenter.ViewDescriptions.Character.Contents;

[CreateAssetMenu(fileName = "CharacterBagContent", menuName = "ScriptableObjects/ViewDescription/Customizer/Contents/Bag")]
public class CharacterBagContent : ScriptableObject
{
	public Material BagMaterial; //Field offset: 0x18
	public Material StrapMaterial; //Field offset: 0x20
	public Mesh[] Lods; //Field offset: 0x28

	public CharacterBagContent() { }

}

