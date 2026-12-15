namespace Utils.UiState;

public class StateLayoutElementInfo : StateBehaviourInfoBase<LayoutElement>
{
	[SerializeField]
	private bool _ignoreLayout; //Field offset: 0x20
	[SerializeField]
	private float _minWidth; //Field offset: 0x24
	[SerializeField]
	private float _minHeight; //Field offset: 0x28
	[SerializeField]
	private float _preferredWidth; //Field offset: 0x2C
	[SerializeField]
	private float _preferredHeight; //Field offset: 0x30
	[SerializeField]
	private float _flexibleWidth; //Field offset: 0x34
	[SerializeField]
	private float _flexibleHeight; //Field offset: 0x38

	public float FlexibleHeight
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public float FlexibleWidth
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public float MinHeight
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public float MinWidth
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public float PreferredHeight
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public float PreferredWidth
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public StateLayoutElementInfo() { }

	public virtual void Apply(LayoutElement target) { }

	public float get_FlexibleHeight() { }

	public float get_FlexibleWidth() { }

	public float get_MinHeight() { }

	public float get_MinWidth() { }

	public float get_PreferredHeight() { }

	public float get_PreferredWidth() { }

	public void set_FlexibleHeight(float value) { }

	public void set_FlexibleWidth(float value) { }

	public void set_MinHeight(float value) { }

	public void set_MinWidth(float value) { }

	public void set_PreferredHeight(float value) { }

	public void set_PreferredWidth(float value) { }

	public virtual void Take(LayoutElement target) { }

}

