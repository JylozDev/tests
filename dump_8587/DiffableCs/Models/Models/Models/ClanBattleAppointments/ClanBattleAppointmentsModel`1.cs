namespace Models.Models.ClanBattleAppointments;

[DefaultMember("Item")]
public class ClanBattleAppointmentsModel : IEnumerable<ClanBattleAppointmentModel`1<T>>, IEnumerable
{
	private readonly Dictionary<T, ClanBattleAppointmentModel`1<T>> _models; //Field offset: 0x0

	public ClanBattleAppointmentModel<T> Item
	{
		 get { } //Length: 45
	}

	public ClanBattleAppointmentsModel`1(ReadOnlyEnum<T> enum, IReferenceMapData<T, ClanBattleAppointmentData> data) { }

	public ClanBattleAppointmentModel<T> get_Item(T description) { }

	public override IEnumerator<ClanBattleAppointmentModel`1<T>> GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

