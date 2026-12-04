# Running the System Acceptance Tests Locally

This guide covers running the system acceptance tests on your machine against locally running services.
Work through the sections in order.

> Config values (Azurite rows, `local.settings.json`, user secrets) are not covered here yet.

---

## 1. Required repos

Clone these alongside this repo. Repo locations to be added.

| Component | Repo | Used for |
|---|---|---|
| System Acceptance Tests (this repo) | _TBC_ | The tests |
| Learning (inner API, functions, database) | _TBC_ | Learning service |
| Apprenticeship Earnings (inner API, message handlers, database) | _TBC_ | Earnings service |
| LearnerData API (inner API, database) | _TBC_ | Stores learner data submitted by providers |
| LearnerData outer API | _TBC_ | Outer API the tests call |
| LearnerData Jobs (ProcessLearners function) | _TBC_ | Picks up `LearnerDataEvent` and calls the Jobs outer API |
| LearnerDataJobs outer API | _TBC_ | Course lookup, then saves to the LearnerData inner API |
| API stub (WireMock) | _TBC_ | Approvals and other HTTP stubs |
| Commitments stubs (node) | _TBC_ | Courses, collection calendar and SLD data stubs |
| Courses database | _TBC_ | The tests update `dbo.ApprenticeshipFunding` |

---

## 2. Prerequisites

### Azurite

- Azurite must be running. It is used as Functions storage (`UseDevelopmentStorage=true`) and as the config store.
- Each service reads its config from the Azurite table **`Configuration`**:
  - PartitionKey: `LOCAL`
  - RowKey: `<ConfigName>_1.0`
- A config row is needed for every app in [section 4](#4-apps-to-run).

### Azure Service Bus

- An emulator is not supported. You need a **real Azure Service Bus namespace**, and the shared local/dev namespace works.
- Auth is `DefaultAzureCredential`:
  - Run `az login` with an account that has the **Azure Service Bus Data Owner** role on the namespace.
- All endpoints publish to and subscribe from topic **`bundle-1`**.
- The tests create and delete their own queue and subscription for each run.
- **NServiceBus function apps start their endpoint lazily, on the first message.** Their `bundle-1` subscriptions are not created on startup. If an app never receives its first message, create its subscription manually:
  1. Forward to the app's queue.
  2. Delete the `$Default` rule.
  3. Add a SQL rule on `[NServiceBus.EnclosedMessageTypes]`.

  This applies to `SFA.DAS.LearnerData.Functions.ProcessLearners`, which handles `SFA.DAS.LearnerData.Events.LearnerDataEvent`.

### SQL Server

- A local SQL Server instance using Windows auth (`Trusted_Connection=True`).
- Connection strings must use integrated security. Otherwise some APIs try managed identity.

### Test project

- `EnvironmentName` must be **`LOCAL`**. Set it in `appsettings.ProjectConfig.json` or as an environment variable.
- With `LOCAL`, the LearnerData outer API URLs drop the APIM `/learnerdata` prefix.

---

## 3. Setup steps

### 3.1 Publish the databases

Publish each database project to your local SQL Server:

| Database project | Repo |
|---|---|
| `SFA.DAS.Funding.ApprenticeshipEarnings.Database` | Apprenticeship Earnings |
| `SFA.DAS.Learning.Database` (default name `SFA.DAS.Apprenticeships.Database`) | Learning |
| `SFA.DAS.LearnerData.Database` | LearnerData API |
| Courses database | _TBC_ |



### 3.2 Enable read committed snapshot on all databases

Run **[`EnableReadCommittedSnapshot.sql`](EnableReadCommittedSnapshot.sql)** against your local SQL Server. If your database names differ, edit the list at the top of the script first.

**Why:** Azure SQL Database has `READ_COMMITTED_SNAPSHOT` ON by default, but a local publish leaves it OFF.

- Without it, services block each other. Earnings is the clearest example: its provider read blocks its update.
- The tests then fail in `OneTimeSetUp` with a SQL `Execution Timeout Expired`.

**Re-run the script after every publish.**

### 3.3 Azurite config

Load a `Configuration` table row for each app in section 4. _Details to follow._

### 3.4 Service Bus

1. Run `az login`.
2. Make sure your account has the Data Owner role on the namespace.
3. Create any subscriptions that don't create themselves (see section 2).

---

## 4. Apps to run

Start these before running the tests:

| App | Type | Port |
|---|---|---|
| Azurite | Storage emulator | 10000–10002 |
| WireMock API (`SFA.DAS.WireMockServiceApi`) | Stub: serves mappings | 8089 |
| WireMock Web (`SFA.DAS.WireMockServiceWeb`) | Stub: `api-stub/save` and `api-stub/delete` used by the tests | 5001 (https) / 5000 |
| Commitments stubs (node, `run.cmd`) | Stub: courses, collection calendar, SLD data | 3999 |
| Learning InnerApi | API | 7013 (https) |
| Learning Functions | Azure Function (NServiceBus) | 7222 |
| Earnings InnerApi | API | 7020 (https) |
| Earnings MessageHandlers | Azure Function (NServiceBus) | 7175 |
| LearnerData outer API | API | 7091 (https) |
| LearnerData InnerApi (`SFA.DAS.LearnerData.Api`) | API | 5248 (https) |
| LearnerData Jobs: ProcessLearners | Azure Function (NServiceBus) | 7261 |
| LearnerDataJobs outer API | API | 7054 (https) |

Notes:

- The LearnerData outer API and the LearnerData InnerApi both build an exe called `SFA.DAS.LearnerData.Api.exe`. If your app runner tracks processes by exe name, check that both are actually running, for example by opening `https://localhost:5248/ping`.
- Restart the LearnerData outer API after changing stub data, because it caches standards.

---

## 5. Troubleshooting

| Symptom | Likely cause |
|---|---|
| `OneTimeSetUp` SQL `Execution Timeout Expired` | Read committed snapshot is off. Re-run step 3.2. |
| `Unable to find LearnerData for Uln` | The LearnerData Jobs chain isn't running, or the ProcessLearners subscription is missing. |
| `MessagingEntityNotFound` | A queue or subscription is missing on the Service Bus namespace. |
| Connection refused on a localhost port | An app isn't running, or it's on its http port instead of https. |
| Messages in a `*-error` queue | A downstream call failed. Check that app's log. |
