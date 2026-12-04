# Running the System Acceptance Tests Locally

This guide covers running the system acceptance tests on your machine against locally running services.
Work through the sections in order.

> Config values (Azurite rows, `local.settings.json`, user secrets) are not covered here yet.

---

## 1. Required repos

Clone these alongside this repo. Repo locations to be added.

| Component | Repo |
|---|---|
| System Acceptance Tests (this repo) | This Repo|
| Learning | https://github.com/SkillsFundingAgency/das-learning |
| Apprenticeship Earnings | https://github.com/SkillsFundingAgency/das-funding-apprenticeship-earnings |
| LearnerData API | https://github.com/SkillsFundingAgency/das-learner-data-api |
| LearnerData outer API | https://github.com/SkillsFundingAgency/das-apim-endpoints |
| LearnerData Jobs | https://github.com/SkillsFundingAgency/das-learner-data-jobs |
| LearnerDataJobs outer API | https://github.com/SkillsFundingAgency/das-apim-endpoints |
| API stub (WireMock) | https://github.com/SkillsFundingAgency/das-api-stub |
| Commitments stubs (node) | https://github.com/SkillsFundingAgency/das-commitments-stubs |
| Courses database | https://github.com/SkillsFundingAgency/das-courses-api |

---

## 2. Prerequisites

### Azurite

- Azurite must be running. It is used as Functions storage (`UseDevelopmentStorage=true`) and as the config store.
- Each service reads its config from the Azurite table **`Configuration`**:
  - PartitionKey: `LOCAL`
  - RowKey: `<ConfigName>_1.0`
- A config row is needed for every app in [section 4](#4-apps-to-run).

### Azure Service Bus

- You need a **real Azure Service Bus namespace**
- Auth is `DefaultAzureCredential`:
  - Run `az login` with an account that has the **Azure Service Bus Data Owner** role on the namespace.
- All endpoints publish to and subscribe from topic **`bundle-1`**.
- The tests create and delete their own queue and subscription for each run.
- `SFA.DAS.LearnerData.Functions.ProcessLearners` requires its subscription to be created manually `SFA.DAS.LearnerData.Events.LearnerDataEvent`.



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
| Courses database | CoursesApi |



### 3.2 Enable read committed snapshot on all databases

Run **[`EnableReadCommittedSnapshot.sql`](EnableReadCommittedSnapshot.sql)** against your local SQL Server.

**Why:** Azure SQL Database has `READ_COMMITTED_SNAPSHOT` ON by default, but a local publish leaves it OFF.

- Without it, services block each other. Earnings is the clearest example: its provider read blocks its update.
- The tests then fail in `OneTimeSetUp` with a SQL `Execution Timeout Expired`.

**Re-run the script after every publish.**

### 3.3 Azurite config

TBD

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



---