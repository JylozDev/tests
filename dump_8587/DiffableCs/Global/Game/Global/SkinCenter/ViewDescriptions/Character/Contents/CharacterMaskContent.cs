namespace Game.Global.SkinCenter.ViewDescriptions.Character.Contents;

[CreateAssetMenu(fileName = "CharacterMaskContent", menuName = "ScriptableObjects/ViewDescription/Customizer/Contents/Mask")]
public class CharacterMaskContent : ScriptableObject
{
	public Material[] Materials; //Field offset: 0x18
	public Mesh[] Lods; //Field offset: 0x20

	public CharacterMaskContent() { }

}

