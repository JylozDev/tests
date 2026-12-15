namespace Tripolygon.UModeler.UI;

public interface IApplicationUtilityService
{

	public void ClearProgressBar() { }

	public bool DisplayDialog(string title, string message, string ok) { }

	public bool DisplayDialog(string title, string message, string ok, string cancel) { }

	public int DisplayDialogComplex(string title, string message, string ok, string cancel, string alt) { }

	public void DisplayProgressBar(string title, string info, float progress) { }

	public string SaveFilePanel(string title, string directory, string defaultName, string extension) { }

}

