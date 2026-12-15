namespace Game.Global.SkinCenter.ViewDescriptions.Character.Contents;

[CreateAssetMenu(fileName = "CharacterBodyContent", menuName = "ScriptableObjects/ViewDescription/Customizer/Contents/Body")]
public class CharacterBodyContent : ScriptableObject
{
	public Material[] Materials; //Field offset: 0x18
	public Mesh[] Lods; //Field offset: 0x20
	public Mesh[] StrapLods; //Field offset: 0x28

	public CharacterBodyContent() { }

}

