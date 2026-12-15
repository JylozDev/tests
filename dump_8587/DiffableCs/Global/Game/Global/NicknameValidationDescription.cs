namespace Game.Global;

[CreateAssetMenu(fileName = "NicknameValidationDescription", menuName = "ScriptableObjects/NicknameValidationDescription")]
public class NicknameValidationDescription : ScriptableObject
{
	[SerializeField]
	private Text _empty; //Field offset: 0x18
	[SerializeField]
	private Text _invalidLength; //Field offset: 0x20
	[SerializeField]
	private Text _containsOnlyNumbers; //Field offset: 0x28
	[SerializeField]
	private Text _firstOrLastCharAreSpace; //Field offset: 0x30
	[SerializeField]
	private Text _moreThanTwoSpacesInRow; //Field offset: 0x38
	[SerializeField]
	private Text _containsSpecialSymbols; //Field offset: 0x40
	[SerializeField]
	private Text _internalError; //Field offset: 0x48

	public Text ContainsOnlyNumbers
	{
		 get { } //Length: 5
	}

	public Text ContainsSpecialSymbols
	{
		 get { } //Length: 5
	}

	public Text Empty
	{
		 get { } //Length: 5
	}

	public Text FirstOrLastCharAreSpace
	{
		 get { } //Length: 5
	}

	public Text InternalError
	{
		 get { } //Length: 5
	}

	public Text InvalidLength
	{
		 get { } //Length: 5
	}

	public Text MoreThanTwoSpacesInRow
	{
		 get { } //Length: 5
	}

	public NicknameValidationDescription() { }

	public Text get_ContainsOnlyNumbers() { }

	public Text get_ContainsSpecialSymbols() { }

	public Text get_Empty() { }

	public Text get_FirstOrLastCharAreSpace() { }

	public Text get_InternalError() { }

	public Text get_InvalidLength() { }

	public Text get_MoreThanTwoSpacesInRow() { }

}

