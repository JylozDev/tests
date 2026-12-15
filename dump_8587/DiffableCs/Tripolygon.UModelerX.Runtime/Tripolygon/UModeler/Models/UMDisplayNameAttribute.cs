namespace Tripolygon.UModeler.Models;

[AttributeUsage(980)]
public class UMDisplayNameAttribute : DisplayNameAttribute
{
	private string multilineDisplayName; //Field offset: 0x18

	public string MultilineDisplayName
	{
		 get { } //Length: 5
		 set { } //Length: 118
	}

	public UMDisplayNameAttribute() { }

	public UMDisplayNameAttribute(string displayName) { }

	public string get_MultilineDisplayName() { }

	public void set_MultilineDisplayName(string value) { }

}

