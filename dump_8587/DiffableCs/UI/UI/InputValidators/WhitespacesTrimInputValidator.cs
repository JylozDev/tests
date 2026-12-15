namespace UI.InputValidators;

[CreateAssetMenu(fileName = "WhitespacesTrimInputValidator", menuName = "ScriptableObjects/InputValidation/WhitespacesTrimInputValidator")]
public class WhitespacesTrimInputValidator : TextValidator
{

	public WhitespacesTrimInputValidator() { }

	private void OnValidate() { }

	public virtual char Validate(ref string text, ref int pos, char ch) { }

	private char Validate(ref string text, ref int pos, char ch, int limit) { }

	private bool WhiteSpaceIsAllowedAtThisPosition(string text, int pos, char ch, int length) { }

}

