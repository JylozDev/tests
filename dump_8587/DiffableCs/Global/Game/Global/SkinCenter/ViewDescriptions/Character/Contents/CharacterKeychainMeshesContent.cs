namespace Game.Global.SkinCenter.ViewDescriptions.Character.Contents;

[CreateAssetMenu(fileName = "CharacterKeychainMeshesContent", menuName = "ScriptableObjects/ViewDescription/Customizer/Contents/KeychainMeshes")]
public class CharacterKeychainMeshesContent : ScriptableObject
{
	public Mesh[] RingMeshes; //Field offset: 0x18
	public Mesh[] ChainMeshes; //Field offset: 0x20

	public CharacterKeychainMeshesContent() { }

}

