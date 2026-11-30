# ITSD81 Laboratory 6 — Automated Testing, Verification, and Execution Record

- **Contributors:** Shekinah (Implementation & Automated Testing) & Claire Jasper Mancawan (Documentation & Verification)
- **Repository:** `Lab5-Equipment-Borrowing-System` (`master`)
- **Test Project:** `EquipmentBorrowing.Tests` (xUnit + `WebApplicationFactory` + PostgreSQL)

---

## 1. Implementation Baseline Record

| Field | Entry |
| --- | --- |
| Authentic Lab 5 submitted commit, existing `lab5-submitted` tag, or verifiable snapshot | Commit `0b1316f8` ("Complete Lab 5 HTTP migration and execution record") tagged as `lab5-submitted` |
| How the baseline was verified; missing history or limitations | Verified in Git history on `master` prior to Lab 6 commits (`2fa881a6` and `fea3087a`). Earlier history is present in the repository; no missing baseline history is claimed beyond what is shown in Git history |
| Final Lab 6 commit and `lab6-submitted` tag | Automated test suite commit: `fea3087a` on `master` ("Add Lab 6 edge-case integration tests (TC6-E01 to TC6-E08) and finalize test DB isolation"); `lab6-submitted` tag to be applied on the final Lab 6 documentation commit |
| Test project(s), isolated PostgreSQL setup, fixture/reset and `D` | `EquipmentBorrowing.Tests` (`Lab6PostgresFixture`, `PostgresTestDatabase`, `[Collection("Lab6Postgres")]` with `DisableTestParallelization = true`). Uses an isolated PostgreSQL test database configured via `EBS_CONNECTION_STRING` (guarded to require `"Test"` in the connection string), ordered `DELETE FROM` + `setval` sequence reset + `NpgsqlConnection.ClearAllPools()`, `S1–S4`/`E1–E7` seed fixtures, and `DateTime.Today`-relative test dates |
| Significant refactoring and reproducible execution instructions | Replaced `TRUNCATE TABLE ... CASCADE` with ordered `DELETE FROM` and sequence reset under `SemaphoreSlim` with serial test execution to prevent `40P01` deadlocks and `23505` duplicate-key collisions. Run with `EBS_CONNECTION_STRING` set in the session: `dotnet test EquipmentBorrowing.Tests/EquipmentBorrowing.Tests.csproj` |

---

## 2. Requirements Traceability Matrix (All 14 Use Cases)

| UC | BR | API | TC6 | Actual Test Implementation | Execution Result | Evidence |
| --- | --- | --- | --- | --- | --- | --- |
| UC-01 | BR-05–07, 10, 19 | API-01 | U01, E07 | `TC6_U01_CatalogTests.TC6_U01_GetCatalog_SeededAndEmpty_ReturnsExpectedItemsAndNoWrites`; `TC6_E07_TransportAndUncertainOutcomeTests.TC6_E07_TransportFailure_UnreachableEndpointThrowsWithoutHttpResponseAndLeavesDbClean` | Passed (25/25 suite run) | `dotnet test` output; PostgreSQL test DB (`EBS_CONNECTION_STRING`) |
| UC-02 | BR-10, 19 | API-01 | U02 | `TC6_U02_AvailableFilteringTests.TC6_U02_GetAvailableEquipment_SeededAndNoneAvailable_FiltersProperly` | Passed (25/25 suite run) | `dotnet test` output; PostgreSQL test DB (`EBS_CONNECTION_STRING`) |
| UC-03 | BR-08–11, 14–16, 19 | API-10, 13 | U03, E02, E03, E05, E07, E08 | `TC6_U03_SingleBorrowingTests`; `TC6_E02_LimitBoundariesTests`; `TC6_E03_ProtocolErrorsTests`; `TC6_E05_StaleAndConflictingStateTests`; `TC6_E07_TransportAndUncertainOutcomeTests`; `TC6_E08_FreshConnectionsAndRestartTests` | Passed (25/25 suite run) | `dotnet test` output; fresh `BorrowingDbContext` readbacks |
| UC-04 | BR-14, 19 | API-14 | U04, U09 | `TC6_U04_MultiBorrowingTests.TC6_U04_MultiBorrowing_S4BorrowsE6AndE7_CreatesActiveRecordsAndUpdatesEquipment`; `TC6_U09_ReturnBorrowingTests` (plus `TC6_U11_BorrowingQueryTests` in suite) | Passed (25/25 suite run) | `dotnet test` output; PostgreSQL test DB (`EBS_CONNECTION_STRING`) |
| UC-05 | BR-10, 13–14, 19 | API-12, 13 | U05, U14, E08 | `TC6_U05_IneligibleStudentBorrowingTests`; `TC6_U14_EquipmentUpdateTests`; `TC6_E08_FreshConnectionsAndRestartTests` | Passed (25/25 suite run) | `dotnet test` output; fresh `BorrowingDbContext` readbacks |
| UC-06 | BR-08–12, 14–16, 19 | API-11 | U06, E02–E05, E07 | `TC6_U06_UnavailableEquipmentBorrowingTests`; `TC6_E02_LimitBoundariesTests`; `TC6_E03_ProtocolErrorsTests`; `TC6_E04_PostgresRollbackTests`; `TC6_E05_StaleAndConflictingStateTests`; `TC6_E07_TransportAndUncertainOutcomeTests` | Passed (25/25 suite run) | `dotnet test` output; fresh `BorrowingDbContext` readbacks |
| UC-07 | BR-14, 19 | API-03, 15 | U07 | `TC6_U07_BorrowingLimitTests.TC6_U07_BorrowingLimit_S4ReachesMax3ActiveAndTries4th_RejectedWithConflict` | Passed (25/25 suite run) | `dotnet test` output; PostgreSQL test DB (`EBS_CONNECTION_STRING`) |
| UC-08 | BR-14, 19 | API-07, 16 | U08, U16 | `TC6_U08_InvalidReturnDateTests`; `TC6_U16_BorrowingHistoryTests` | Passed (25/25 suite run) | `dotnet test` output; PostgreSQL test DB (`EBS_CONNECTION_STRING`) |
| UC-09 | BR-17, 19 | API-14 | U09, E03 | `TC6_U09_ReturnBorrowingTests`; `TC6_E03_ProtocolErrorsTests` (plus `TC6_U11_BorrowingQueryTests` in suite) | Passed (25/25 suite run) | `dotnet test` output; PostgreSQL test DB (`EBS_CONNECTION_STRING`) |
| UC-12 | BR-01–02, 16, 19 | API-03, 04 | U12, E01, E08 | `TC6_U12_StudentApiTests`; `TC6_E01_NormalizedUniquenessTests`; `TC6_E08_FreshConnectionsAndRestartTests` | Passed (25/25 suite run) | `dotnet test` output; fresh `BorrowingDbContext` readbacks |
| UC-13 | BR-01–03, 14, 16, 19 | API-02, 03, 05, 15 | U13, E01, E06 | `TC6_U13_EquipmentCreateTests`; `TC6_E01_NormalizedUniquenessTests`; `TC6_E06_OptionalAndProtectedFieldsTests` | Passed (25/25 suite run) | `dotnet test` output; fresh `BorrowingDbContext` readbacks |
| UC-14 | BR-04, 08, 13–14, 19 | API-06, 10, 12 | U14 | `TC6_U14_EquipmentUpdateTests.TC6_U14_UpdateEquipment_ExistingAndMissing_UpdatesDbOrReturnsNotFound` | Passed (25/25 suite run) | `dotnet test` output; PostgreSQL test DB (`EBS_CONNECTION_STRING`) |
| UC-15 | BR-05–06, 10, 16, 19 | API-07, 08 | U15, E01, E08 | `TC6_U15_StudentRegisterTests`; `TC6_E01_NormalizedUniquenessTests`; `TC6_E08_FreshConnectionsAndRestartTests` | Passed (25/25 suite run) | `dotnet test` output; fresh `BorrowingDbContext` readbacks |
| UC-16 | BR-05–07, 10, 14, 16, 19 | API-07, 09, 16 | U16, E01, E06 | `TC6_U16_BorrowingHistoryTests`; `TC6_E01_NormalizedUniquenessTests`; `TC6_E06_OptionalAndProtectedFieldsTests` | Passed (25/25 suite run) | `dotnet test` output; fresh `BorrowingDbContext` readbacks |

---

## 3. API Contract Coverage (`API-01`–`API-16`)

| API Contract | Automated Scenario(s) | Actual HTTP Test / Result / Evidence |
| --- | --- | --- |
| API-01 | U01, U02 | `TC6_U01_CatalogTests`, `TC6_U02_AvailableFilteringTests` — Passed (`200 OK` catalog & availability filter checks); `dotnet test` output |
| API-02 | U13 | `TC6_U13_EquipmentCreateTests` — Passed (`POST /api/v1/equipment` create & duplicate conflict); `dotnet test` output |
| API-03 | U07, U12, U13 | `TC6_U07_BorrowingLimitTests`, `TC6_U12_StudentApiTests`, `TC6_U13_EquipmentCreateTests` — Passed; `dotnet test` output |
| API-04 | U12, E01 | `TC6_U12_StudentApiTests`, `TC6_E01_NormalizedUniquenessTests` — Passed (`POST /api/v1/students` & duplicate conflict); `dotnet test` output |
| API-05 | U13, E01, E06 | `TC6_U13_EquipmentCreateTests`, `TC6_E01_NormalizedUniquenessTests`, `TC6_E06_OptionalAndProtectedFieldsTests` — Passed; `dotnet test` output |
| API-06 | U14 | `TC6_U14_EquipmentUpdateTests` — Passed (`PUT /api/v1/equipment/{id}` & 404 on missing); `dotnet test` output |
| API-07 | U08, U15, U16 | `TC6_U08_InvalidReturnDateTests`, `TC6_U15_StudentRegisterTests`, `TC6_U16_BorrowingHistoryTests` — Passed; `dotnet test` output |
| API-08 | U15, E01 | `TC6_U15_StudentRegisterTests`, `TC6_E01_NormalizedUniquenessTests` — Passed; `dotnet test` output |
| API-09 | U16, E01, E06 | `TC6_U16_BorrowingHistoryTests`, `TC6_E01_NormalizedUniquenessTests`, `TC6_E06_OptionalAndProtectedFieldsTests` — Passed; `dotnet test` output |
| API-10 | U03, U14, E02, E03, E05, E07, E08 | `TC6_U03_SingleBorrowingTests`, `TC6_E02_LimitBoundariesTests`, `TC6_E03_ProtocolErrorsTests`, `TC6_E05_StaleAndConflictingStateTests`, `TC6_E07_TransportAndUncertainOutcomeTests`, `TC6_E08_FreshConnectionsAndRestartTests` — Passed; `dotnet test` output |
| API-11 | U06, E02–E05, E07 | `TC6_U06_UnavailableEquipmentBorrowingTests`, `TC6_E02_LimitBoundariesTests`, `TC6_E03_ProtocolErrorsTests`, `TC6_E04_PostgresRollbackTests`, `TC6_E05_StaleAndConflictingStateTests`, `TC6_E07_TransportAndUncertainOutcomeTests` — Passed; `dotnet test` output |
| API-12 | U05, U14, E08 | `TC6_U05_IneligibleStudentBorrowingTests`, `TC6_E08_FreshConnectionsAndRestartTests` — Passed; `dotnet test` output |
| API-13 | U03, U05, E08 | `TC6_U03_SingleBorrowingTests`, `TC6_U05_IneligibleStudentBorrowingTests`, `TC6_E08_FreshConnectionsAndRestartTests` — Passed; `dotnet test` output |
| API-14 | U04, U09, E03 | `TC6_U04_MultiBorrowingTests`, `TC6_U09_ReturnBorrowingTests`, `TC6_E03_ProtocolErrorsTests` — Passed; `dotnet test` output |
| API-15 | U07, U13 | `TC6_U07_BorrowingLimitTests`, `TC6_U13_EquipmentCreateTests` — Passed; `dotnet test` output |
| API-16 | U08, U16 | `TC6_U08_InvalidReturnDateTests`, `TC6_U16_BorrowingHistoryTests` — Passed; `dotnet test` output |

---

## 4. Test Execution Record

| Test Case ID | Actual Test Implementation / Manual Method | Expected Result | Observed Result | Execution Status | Defect Reference | Correction | Retest Result | Evidence Location |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| TC6-U01–U16 (suite) | xUnit HTTP tests in `EquipmentBorrowing.Tests/Tests/TC6_U*.cs` (`Lab6PostgresFixture`) | Expected HTTP status codes, payloads, and fresh DB readbacks pass | All 17 use-case/query tests executed and passed with 0 failures | Passed | DEF-01, DEF-02 | Serial collection + ordered `DELETE` & `setval` + session `EBS_CONNECTION_STRING` | Passed (25/25 full suite) | `dotnet test` output; commits `2fa881a6` & `fea3087a` |
| TC6-E01 | `TC6_E01_NormalizedUniquenessTests.TC6_E01_NormalizedUniqueness_DuplicateStudentAndEquipmentAndDbConstraint_RejectedCleanly` | Duplicate student/equipment rejected (`409`) and raw DB constraint rejects duplicate with counts unchanged | Rejected cleanly with no extra rows in PostgreSQL | Passed | None | N/A | Passed | `dotnet test` output; commit `fea3087a` |
| TC6-E02 | `TC6_E02_LimitBoundariesTests.TC6_E02_LimitBoundaries_ExactLimitSucceedsAndOverLimitRejectedWithNoPartialWrites` | Reaches limit (`201`) and rejects over-limit (`409`) with no partial writes | Subcases A, B, and C passed (`201`, `201`, then `409` with `E6` still available) | Passed | DEF-03 | Added explicit `ResetAndSeedAsync()` before Subcase C limit check | Passed | `dotnet test` output; commit `fea3087a` |
| TC6-E03 | `TC6_E03_ProtocolErrorsTests.TC6_E03_ProtocolErrors_MalformedMissingMethodAndConflict_ReturnExpectedStatusesAndPreserveDb` | `400` malformed JSON, `404` missing/unknown, `405` unsupported method, `409` conflict; DB unchanged | Matched expected HTTP statuses and preserved row counts | Passed | None | N/A | Passed | `dotnet test` output; commit `fea3087a` |
| TC6-E04 | `TC6_E04_PostgresRollbackTests.TC6_E04_PostgresRollback_FailedWriteAndRolledBackTx_LeaveFreshStateUnchanged` | Rejected write and rolled-back DB transaction leave fresh state identical to baseline | Fresh context confirmed unchanged borrowing count and equipment availability | Passed | None | N/A | Passed | `dotnet test` output; commit `fea3087a` |
| TC6-E05 | `TC6_E05_StaleAndConflictingStateTests.TC6_E05_StaleAndConflictingState_SecondBorrowConflictAndDbCheck_LeavesSingleActiveRecord` | First borrow `201`, second/stale borrow `409`, single active borrowing for `E2` | Passed with 1 active `E2` borrowing and `E6` still available | Passed | None | N/A | Passed | `dotnet test` output; commit `fea3087a` |
| TC6-E06 | `TC6_E06_OptionalAndProtectedFieldsTests.TC6_E06_OptionalAndProtectedFields_UpdateEquipment_PreservesAvailabilityAndHistory` | `PUT /api/v1/equipment/1` updates name/description while preserving availability & history | Returned `200 OK` and fresh DB readback confirmed `IsAvailable` and history intact | Passed | None | N/A | Passed | `dotnet test` output; commit `fea3087a` |
| TC6-E07 | `TC6_E07_TransportAndUncertainOutcomeTests.TC6_E07_TransportFailure_UnreachableEndpointThrowsWithoutHttpResponseAndLeavesDbClean` | Unreachable endpoint throws transport exception without HTTP response and leaves DB clean | Threw `TaskCanceledException` on unreachable port, left DB clean, health check `200 OK` | Passed | DEF-04 | Changed assertion from exact `HttpRequestException` to `ThrowsAnyAsync<Exception>` (`HttpRequestException or TaskCanceledException`) | Passed (8/8 `TC6_E0` run) | `dotnet test` output; commit `fea3087a` |
| TC6-E08 | `TC6_E08_FreshConnectionsAndRestartTests.TC6_E08_FreshConnections_CreateBorrowAndReturn_PersistAcrossDisposedContexts` | Borrow (`201`) and return (`200`) persist across separate fresh `DbContext` instances | Verified active state in first fresh context and returned state + restored availability in second fresh context | Passed | None | N/A | Passed | `dotnet test` output; commit `fea3087a` |
| MA6-01 | Manual run of `EquipmentBorrowing.Api` (`http://localhost:5000`) + `EquipmentBorrowing.Desktop` | Responsive UI, clear unreachable-API message with no unintended writes, and recovery on retry | UI stayed responsive, showed *"Cannot reach the API server. Make sure the API is running and check the configured API base URL."* with Retry when stopped/mismatched, and loaded `EQ-001`–`EQ-007` & students after starting API on `http://localhost:5000` and clicking Retry | Passed | DEF-05 | Ran API with `--urls "http://localhost:5000"` and set `EBS_CONNECTION_STRING` in shell | Passed (UI loaded `200 OK`) | Desktop & Developer PowerShell session observations |
| MA6-02 | Standalone API run on `http://localhost:5000` + desktop HTTP source check (`App.axaml.cs`) | API runs independently over HTTP/PostgreSQL; desktop client uses HTTP rather than direct DB access | API served `200 OK` on `/api/v1/equipment` and `/api/v1/students` backed by PostgreSQL; `App.axaml.cs` targets `http://localhost:5000` | Passed | None | N/A | Passed | Developer PowerShell API logs & `App.axaml.cs` inspection |

---

## 5. Defect and Regression Evidence

| Field | DEF-01 & DEF-02: Parallel/Lock Deadlocks & Env Reset | DEF-03 & DEF-04: Test Assertion/Setup Fixes | DEF-05: API Port Mismatch During Desktop Check |
| --- | --- | --- | --- |
| Defect ID and affected TC6 / UC / BR / API | `DEF-01` / `DEF-02` — `TC6-U01`–`U16` (`UC-01`–`UC-16`, `BR-01`–`BR-19`, `API-01`–`API-16`) | `DEF-03` (`TC6-E02`, `UC-03`/`UC-06`, `API-10`/`API-11`) & `DEF-04` (`TC6-E07`, `UC-03`/`UC-06`, `BR-18`–`19`, `API-10`/`API-11`) | `DEF-05` — `MA6-01` (`UC-01`–`UC-09`/`UC-12`–`UC-16`, `BR-18`–`19`, `API-01`–`API-16`) |
| Environment, deterministic data / `D`, reproduction | Isolated PostgreSQL test DB via `EBS_CONNECTION_STRING`, `S1–S4`/`E1–E7` fixtures, `DateTime.Today` relative dates; reproduced during parallel test runs and after terminal/session reset | Isolated PostgreSQL test DB (`EBS_CONNECTION_STRING`), `S1–S4`/`E1–E7` fixtures; reproduced in initial `TC6_E02` and `TC6_E07` runs | `EquipmentBorrowing.Api` launched from `launchSettings.json` vs. `EquipmentBorrowing.Desktop` (`App.axaml.cs` at `http://localhost:5000`) |
| Expected vs observed; likely layer and diagnostic evidence | Expected clean serial DB reset & active `EBS_CONNECTION_STRING`; observed `40P01` deadlock, `23505` duplicate key, and `InvalidOperationException` when `EBS_CONNECTION_STRING` wasn't set in a new shell (test fixture & environment layer) | `TC6_E02` expected 3 active borrowings after Subcase C reset; `TC6_E07` threw `TaskCanceledException` on 2s timeout vs exact `HttpRequestException` (test code layer) | Expected desktop to reach API immediately; observed connection error banner because API defaulted to `49710`/`49711` instead of `http://localhost:5000` (launch config / environment layer) |
| Correction or reason unresolved; revision | Enforced serial test execution (`DisableTestParallelization = true` + `SemaphoreSlim`), replaced `TRUNCATE ... CASCADE` with ordered `DELETE FROM` + `setval` + `NpgsqlConnection.ClearAllPools()`, and set `EBS_CONNECTION_STRING` per shell; committed in `2fa881a6` and `fea3087a` | Reset before Subcase C in `TC6_E02_LimitBoundariesTests.cs` and accepted `HttpRequestException or TaskCanceledException` in `TC6_E07_TransportAndUncertainOutcomeTests.cs`; committed in `fea3087a` | Started `EquipmentBorrowing.Api` with `--urls "http://localhost:5000"` and `EBS_CONNECTION_STRING` set |
| Targeted retest and broader regression results | Re-ran full `EquipmentBorrowing.Tests` suite: all 17 `TC6-U` tests passed, then all 25 tests in the full suite passed | Re-ran `--filter "FullyQualifiedName~TC6_E0"` (8/8 passed) and full suite (25/25 passed) | Clicked Retry in `EquipmentBorrowing.Desktop`: equipment and students loaded (`200 OK`) |
| Fresh PostgreSQL readback / HTTP / UI / source evidence locations | Developer PowerShell `dotnet test` output; `PostgresTestDatabase.cs`; `TestCollectionConfig.cs`; Git commits `2fa881a6` & `fea3087a` | Developer PowerShell `dotnet test` output; `TC6_E02_LimitBoundariesTests.cs`; `TC6_E07_TransportAndUncertainOutcomeTests.cs`; Git commit `fea3087a` | `App.axaml.cs`; `launchSettings.json`; Developer PowerShell API log (`200 OK`); Avalonia UI window |
