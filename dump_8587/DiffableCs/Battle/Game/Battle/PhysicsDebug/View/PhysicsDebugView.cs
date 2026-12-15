namespace Game.Battle.PhysicsDebug.View;

public class PhysicsDebugView : MonoBehaviour
{
	[SerializeField]
	private int _maxTimelineLength; //Field offset: 0x20
	[SerializeField]
	[Space]
	public bool Enabled; //Field offset: 0x24
	[SerializeField]
	public bool DebugMode; //Field offset: 0x25
	[SerializeField]
	[Space]
	private int _recordIndex; //Field offset: 0x28
	[SerializeField]
	private int _recordSubIndex; //Field offset: 0x2C
	[SerializeField]
	private int _recordsCount; //Field offset: 0x30
	[SerializeField]
	private bool _stepForward; //Field offset: 0x34
	[SerializeField]
	private bool _stepBackward; //Field offset: 0x35
	[SerializeField]
	[Space]
	private bool _debugSubSteps; //Field offset: 0x36
	[SerializeField]
	[Space]
	private bool _debugModeShowServer; //Field offset: 0x37
	[SerializeField]
	private bool _debugModeShowClient; //Field offset: 0x38
	[SerializeField]
	private bool _debugModeShowView; //Field offset: 0x39

	public bool DebugModeShowClient
	{
		 get { } //Length: 5
	}

	public bool DebugModeShowServer
	{
		 get { } //Length: 5
	}

	public bool DebugModeShowView
	{
		 get { } //Length: 5
	}

	public bool DebugSubSteps
	{
		 get { } //Length: 5
	}

	public int MaxTimelineLength
	{
		 get { } //Length: 4
	}

	public int RecordIndex
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public int RecordsCount
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public int RecordSubIndex
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public bool StepBackward
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public bool StepForward
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public PhysicsDebugView() { }

	public bool get_DebugModeShowClient() { }

	public bool get_DebugModeShowServer() { }

	public bool get_DebugModeShowView() { }

	public bool get_DebugSubSteps() { }

	public int get_MaxTimelineLength() { }

	public int get_RecordIndex() { }

	public int get_RecordsCount() { }

	public int get_RecordSubIndex() { }

	public bool get_StepBackward() { }

	public bool get_StepForward() { }

	public void set_RecordIndex(int value) { }

	public void set_RecordsCount(int value) { }

	public void set_RecordSubIndex(int value) { }

	public void set_StepBackward(bool value) { }

	public void set_StepForward(bool value) { }

}

