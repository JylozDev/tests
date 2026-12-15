namespace UI.InputValidators;

[CreateAssetMenu(fileName = "RealmIdInputValidator", menuName = "ScriptableObjects/InputValidation/RealmIdInputValidator")]
public class RealmIdInputValidator : TextValidator
{

	public RealmIdInputValidator() { }

	public virtual char Validate(ref string text, ref int pos, char ch) { }

}

