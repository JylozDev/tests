namespace Utils.UiState;

public class StateLocalizeStringInfo : StateInfo<LocalizeStringEvent>
{
	[SerializeField]
	private LocalizedString _localizeString; //Field offset: 0x18

	public StateLocalizeStringInfo() { }

	public virtual void Apply(LocalizeStringEvent target) { }

	public virtual void Take(LocalizeStringEvent target) { }

}

