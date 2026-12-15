namespace Models.Models.SecurityAlarmQueue;

public class SecurityAlarmQueueModel
{
	private readonly ILinkedQueue<SecurityAlarmModel> _queue; //Field offset: 0x10

	public SecurityAlarmQueueModel() { }

	public void Add(SecurityAlarmModel model) { }

	public SecurityAlarmModel ClosestEnd() { }

	public bool IsEmpty() { }

	public void Remove(SecurityAlarmModel model) { }

}

