namespace UI.InputValidators;

[CreateAssetMenu(fileName = "NoWhitespacesTrimInputValidator", menuName = "ScriptableObjects/InputValidation/NoWhitespacesTrimInputValidator")]
public class NoWhitespacesTrimInputValidator : TextValidator
{

	public NoWhitespacesTrimInputValidator() { }

	private void OnValidate() { }

	public virtual char Validate(ref string text, ref int pos, char ch) { }

	private char Validate(ref string text, ref int pos, char ch, int limit) { }

}

