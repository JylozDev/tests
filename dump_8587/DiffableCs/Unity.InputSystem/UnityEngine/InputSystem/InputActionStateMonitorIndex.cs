namespace UnityEngine.InputSystem;

[IsReadOnly]
internal struct InputActionStateMonitorIndex
{
	private readonly long m_Packed; //Field offset: 0x0

	public int BindingIndex
	{
		 get { } //Length: 11
	}

	public int ControlIndex
	{
		 get { } //Length: 8
	}

	public int MapIndex
	{
		 get { } //Length: 11
	}

	public long Packed
	{
		 get { } //Length: 4
	}

	public int Priority
	{
		 get { } //Length: 5
	}

	private InputActionStateMonitorIndex(long packed) { }

	public static InputActionStateMonitorIndex Create(int mapIndex, int controlIndex, int bindingIndex, int priority) { }

	public static InputActionStateMonitorIndex FromPacked(long packed) { }

	public int get_BindingIndex() { }

	public int get_ControlIndex() { }

	public int get_MapIndex() { }

	public long get_Packed() { }

	public int get_Priority() { }

	public static long op_Implicit(InputActionStateMonitorIndex index) { }

}

