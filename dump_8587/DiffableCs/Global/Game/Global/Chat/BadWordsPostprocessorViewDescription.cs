namespace Game.Global.Chat;

[CreateAssetMenu(fileName = "BadWords", menuName = "ScriptableObjects/BadWords/BadWordsPostprocessor")]
public class BadWordsPostprocessorViewDescription : ScriptableObject
{
	[SerializeField]
	private string _replacement; //Field offset: 0x18
	[SerializeField]
	private String[] _patterns; //Field offset: 0x20

	public BadWordsPostprocessorViewDescription() { }

	public string ReplaceBadWords(string message) { }

}

