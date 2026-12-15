namespace Game.Battle.EntityModel.Mailbox;

public class MailboxIndicationUpdater : IUpdater
{
	private readonly Marker3DIconModel _markerModel; //Field offset: 0x10
	private readonly Marker3DIconModel _unreadMarkerModel; //Field offset: 0x18
	private readonly Markers3DModel _markersModel; //Field offset: 0x20
	private readonly MailIndicationModel _indicationModel; //Field offset: 0x28
	private Nullable<Boolean> _wasHasNewMail; //Field offset: 0x30

	public MailboxIndicationUpdater(Marker3DIconModel markerModel, Marker3DIconModel unreadMarkerModel, Markers3DModel markersModel, MailIndicationModel indicationModel, IRegisterDisposable registerDisposable) { }

	private void RemoveMarkers() { }

	public override void Update() { }

}

