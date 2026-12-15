namespace DevToDev.Core.Internal.Storages.Migration;

internal sealed class Migrator : IMigrator
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<KeyValuePair`2<Int64, String>, Int64> <>9__3_1; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal long <Migrate>b__3_1(KeyValuePair<Int64, String> x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public long version; //Field offset: 0x10

		public <>c__DisplayClass3_0() { }

		internal bool <Migrate>b__0(KeyValuePair<Int64, String> x) { }

	}

	private const long CURRENT_VERSION = 9; //Field offset: 0x0
	private const string VERSION_9 = "
alter table remoteConfigParameters add column isInvalidated integer default 0 not null;
"; //Field offset: 0x0
	private const string VERSION_8 = "
alter table projects add column reportMemorySize integer;
"; //Field offset: 0x0
	private const string VERSION_7 = "
create table remoteConfigParameters
(
    id             integer not null
            primary key autoincrement,
    projectId      integer,
    userId         integer,
    remoteVersion  integer,
    defaults       text,
    parameters     text
);

alter table abTestProject rename column version to experimentsVersion;
"; //Field offset: 0x0
	private const string VERSION_6 = "
create table sdkTools
(
    id             integer not null
            primary key autoincrement,
    metadata text default '[]'
);
"; //Field offset: 0x0
	private const string VERSION_5 = "
alter table projects add column devtodevIdTimeout integer;
"; //Field offset: 0x0
	private const string VERSION_4 = "
alter table projects add column numberOfCurrencies integer;
alter table projects add column userCardKeysCount integer;
"; //Field offset: 0x0
	private const string VERSION_3 = "
create table abTestProject
(
    id             integer not null
        constraint abTestProject_pk
            primary key autoincrement,
    projectId      integer not null
        references projects,
    version        integer default 0 not null,
    userProperties text
);

create table abTestExperiments
(
    id             integer not null
        constraint abTestExperiments_pk
            primary key autoincrement,
    projectId      integer not null
        references projects,
    experimentId   integer,
    creationDate   integer,
    updateDate     integer,
    completionDate integer,
    isTesting      integer default 0 not null,
    parameters     text,
    conditions     text
);

create table abTestExperimentsState
(
    id           integer not null
        constraint abTestExperimentsState_pk
            primary key autoincrement,
    userId       integer not null
        references users,
    experimentId integer not null,
    runAbility   integer,
    involvement  text
);
"; //Field offset: 0x0
	private const string VERSION_2 = "
alter table users
add column devtodevIdTimestamp integer;
"; //Field offset: 0x0
	private const string VERSION_1 = "
create table deviceIdentifiers
(
    id integer not null
		constraint device_pk
			primary key autoincrement,
	uuid text,
	deviceId text,
	previousDeviceId text
);

create table projects
(
	id integer not null
		constraint project_pk
			primary key autoincrement,
	applicationId text,
	trackingAvailable integer,
	sessionTimeout integer,
	aliveTimeout integer,
	currencyAggregationTimeout integer,
	countForRequest integer,
	eventParamsCount integer,
	serverTime integer,
	savedTime integer,
	timeForRequest integer,
	isUserCounting integer,
	isReferralSent integer,
	appVersion text,
	appBuildVersion text,
	excludeJson text,
	activeUserId integer
);

create table users
(
	id integer not null
		constraint user_pk
			primary key autoincrement,
	projectId integer
		references projects,
	isDefault integer,
	isLevelResourcesSuspended integer,
	level integer,
	registered integer,
	lastForeground integer,
	lastBackground integer,
    devtodevId integer,
	crossPlatformDevtodevId integer,
	crossPlatformId text,
	previousCrossPlatformId text,
	sessionId integer
);


create table realCurrencyPaymentMarks
(
	id integer not null
		constraint user_pk
			primary key autoincrement,
	projectId integer
		references projects,
	orderId text
);

create table events
(
	id integer not null
		constraint event_pk
			primary key autoincrement,
	userId integer
		references users,
	code text,
	json text
);

create table packages
(
	id integer not null
		constraint request_pk
			primary key autoincrement,
	userId integer
		references users,
	json text,
    uuid text
);

create table tutorialStepMarks
(
	id integer not null
		constraint level_resource_pk
			primary key autoincrement,
	userId integer
		references users,
	step integer
);

create table levelResources
(
	id integer not null
		constraint level_resource_pk
			primary key autoincrement,
	userId integer
		references users,
	type integer,
	name text,
	amount integer
);

create table currencyAccrualsInfo
(
	id integer not null
		constraint currency_accrual_info_pk
			primary key autoincrement,
	userId integer
		references users,
	updateTimestamp integer,
    updateSessionId integer
);

create table currencyAccruals
(
	id integer not null
		constraint currency_accrual_pk
			primary key autoincrement,
	userId integer
		references users,
	type integer,
	source text,
	name text,
	amount integer
);


create table userParameters
(
	id integer not null
		constraint currency_accrual_pk
			primary key autoincrement,
	userId integer
		references users,
	key text,
	updated integer,
	boolValue integer,
	longValue integer,
	doubleValue real,
	stringValue text
);


create table userParametersInfo
(
	id integer not null
		constraint currency_accrual_pk
			primary key autoincrement,
	userId integer
		references users,
	key text,
	clearMark integer
);
"; //Field offset: 0x0
	private readonly IDatabase database; //Field offset: 0x10
	private readonly Dictionary<Int64, String> updates; //Field offset: 0x18

	public Migrator(IDatabase database) { }

	public override void Migrate() { }

}

