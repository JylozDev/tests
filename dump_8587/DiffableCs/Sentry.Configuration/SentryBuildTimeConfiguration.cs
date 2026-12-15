//Type is in global namespace

[CreateAssetMenu(fileName = "Assets/Resources/Sentry/SentryBuildTimeConfiguration.asset", menuName = "Sentry/SentryBuildTimeConfiguration", order = 999)]
public class SentryBuildTimeConfiguration : SentryCliOptionsConfiguration
{

	public SentryBuildTimeConfiguration() { }

	public virtual void Configure(SentryCliOptions cliOptions) { }

}

