namespace UI.InputValidators;

[CreateAssetMenu(fileName = "OnlyDigitInputValidator", menuName = "ScriptableObjects/InputValidation/OnlyDigitInputValidator")]
public class OnlyDigitInputValidator : TextValidator
{

	public OnlyDigitInputValidator() { }

	public virtual char Validate(ref string text, ref int pos, char ch) { }

}

