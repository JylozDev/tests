namespace Sentry.Internal;

internal interface IReplaySession
{

	public Nullable<SentryId> ActiveReplayId
	{
		 get { } //Length: 0
	}

	public Nullable<SentryId> get_ActiveReplayId() { }

}

