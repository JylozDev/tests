namespace UnityEngine.UIElements;

public class TooltipIcon : VisualElement
{
	internal class UxmlFactory : UxmlFactory<TooltipIcon, UxmlTraits>
	{

		public UxmlFactory() { }

	}

	internal class UxmlTraits : UxmlTraits
	{
		private UxmlStringAttributeDescription _url; //Field offset: 0x88

		public UxmlTraits() { }

		public virtual void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc) { }

	}

	private string _url; //Field offset: 0x2C8

	public string Url
	{
		 get { } //Length: 8
		 set { } //Length: 114
	}

	public TooltipIcon() { }

	public TooltipIcon(string tooltip) { }

	public TooltipIcon(string tooltip, string url) { }

	public string get_Url() { }

	private void OnClick(ClickEvent evt) { }

	public void set_Url(string value) { }

}

