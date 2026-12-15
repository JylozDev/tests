namespace UI;

public class TMP_UpdatableDropdown : TMP_Dropdown
{
	private GameObject _recentlyCreatedDropdown; //Field offset: 0x180

	public TMP_UpdatableDropdown() { }

	protected virtual GameObject CreateDropdownList(GameObject template) { }

	public void UpdateText() { }

}

