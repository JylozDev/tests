namespace Tripolygon.UModelerX.Runtime;

public interface IEditorObject
{

	public string CurrentEditor
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public string GUID
	{
		 get { } //Length: 0
	}

	public bool IsEnabled
	{
		 get { } //Length: 0
	}

	public string get_CurrentEditor() { }

	public string get_GUID() { }

	public bool get_IsEnabled() { }

	public GameObject GetGameObject() { }

	public int GetInstanceID() { }

	public Transform GetTransform() { }

	public bool IsCheckActivate() { }

	public void OnEnterEditor() { }

	public void OnExitEditor() { }

	public void OnInitialize() { }

	public void set_CurrentEditor(string value) { }

}

