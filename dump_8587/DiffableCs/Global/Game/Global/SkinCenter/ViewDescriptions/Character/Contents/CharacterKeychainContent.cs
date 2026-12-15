namespace Game.Global.SkinCenter.ViewDescriptions.Character.Contents;

[CreateAssetMenu(fileName = "CharacterKeychainContent", menuName = "ScriptableObjects/ViewDescription/Customizer/Contents/Keychain")]
public class CharacterKeychainContent : ScriptableObject
{
	public Material[] Materials; //Field offset: 0x18
	public Material ChainMaterial; //Field offset: 0x20
	public Mesh[] Lods; //Field offset: 0x28

	public CharacterKeychainContent() { }

}

