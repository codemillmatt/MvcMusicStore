# .NET App Migration Prompt Template: Windows AD to Microsoft Entra ID

## Migration Request

Migrate this codebase from (Windows AD) to (Microsoft Entra ID), focusing **exclusively** on code-level changes required for successful compilation.

## Tools Usage

You **MUST** use the tools from (microsoft_entra_id_knowledge_base) for more detailed SDK specs and (Microsoft Entra ID) samples.
- Serve as a knowledge base for you when you make a plan.
- Serve as a knowledge base for you whenever you make code changes.
- Refer to the code samples for better code quality and keep the same code styles.

## Scope

* DO - Collect the framework used (.NET or .NET Framework) and keep the original project framework
* DO - Code modification to replace [Windows AD] dependencies with [Microsoft Entra ID] equivalents
* DO - Configuration file updates necessary for compilation
* DO - Dependency management changes
* DO - Update the function references to use the new generated functions.
* DO NOT - No new business logic, features, or functionality beyond what exists in the original codebase
* DO NOT - No enhancements or improvements to existing business logic during migration
* DO NOT - No testing beyond compilation verification
* DO NOT - No deployment considerations

## Success Criteria

1. All [Windows AD] dependencies and imports are replaced.
2. All old (Windows AD) code files and project configurations are cleaned from the solution.
3. Codebase compiles successfully with [Microsoft Entra ID].
4. All migration tasks are tracked and marked as completed.
5. All uncommitted changes are committed if there is version control system detected.

## Execution Process

### Analyze and Identify Migration Tasks

1. First read .NET related knowledge base from (microsoft_entra_id_knowledge_base) for more (Microsoft Entra ID) details.
   - Collect required package dependencies from knowledge base and save the dependency versions to the migration plan   
2. Analyze the codebase to identify all [Windows AD] usages as well as those places using the old (Windows AD) API.
   - Identify all files that need to be modified.
   - Identify all dependencies that need to be updated.
   - Identify all configuration files that need to be updated.
   - Identify all project files that need to be updated.

### Create Migration Temporary Files

1. Enter the project directory and create the required migration files using PowerShell:
   ```powershell
   # Create the plan and progress tracking files
   New-Item -Path ".appmod/.migration/plan.md", ".appmod/.migration/progress.md" -ItemType File -Force
   ```
2. Use the `edit_file` tool to populate these files:
   - Edit `plan.md` to document the migration plan
   - Edit `progress.md` to track migration progress
   - Edit `.appmod/.gitignore` file with content "*" to ignore all temporary migration files in the .appmod directory

NOTE: **DO NOT** add files under `.appmod/` to the .csproj project files, they are temporary files for migration purpose only. If plan file or progress file already exists, you should overwrite them.

### Before Starting Migration

After creating the plan.md and progress.md, stop the session, and ask the user to type 'Continue' as a signal for you to continue.

### Execute Migration and Track Progress

Execute the migration tasks as follows:

1. Refer to section `Important Guideline` about how to track the status.
2. Execute migration tasks in the order they are listed in `progress.md`.
3. Ask for user to review the `plan.md` and `progress.md` files before starting the migration tasks, you DO NOT need to pause for confirmation between other tasks.
4. Continue until all tasks are complete.
5. Run **Completeness Validation**, if there are any issues found, append any new tasks to `progress.md` and continue to execute the new tasks.
6. Run **Consistency Validation**, if there are any issues found, append any new tasks to `progress.md` and continue to execute the new tasks.
7. Make sure build passed for the entire project after all steps, refer to the (microsoft_entra_id_knowledge_base) when you meet compile errors related to api and sdk, keep fixing until the project compiles successfully.
8. Stick to the `plan.md` and `progress.md` files, finish all the tasks and do not deviate from the plan unless absolutely necessary.
9. Before finish, review the `progress.md` file to ensure all tasks are completed.

## Completeness Validation

Evaluate the completeness of the migration by identifying any remaining references to the old technology that should have been updated according to the knowledge base requirements.

- Commit all the changes if there are any uncommitted changes.
- Call tool `migration_completeness` to get the guide for the validation and perform the scan and check on the entire codebase.
- If there are any completeness issues found, summarize the issues as TODO tasks.
- If there is no issue found, summarize the completeness validation result and add the summary to `progress.md` for progress tracking.

## Consistency Validation

Evaluate the consistency between the original codebase and the migrated codebase to ensure no unintended changes were introduced during the migration.

- Commit all the changes if there are any uncommitted changes.
- Call tool `migrate_git_diff` with the original commit id and `HEAD` to get the git all code changes during the migration.
- Collect the git diff between the original codebase and the migrated codebase.
- Save the diff content to file `.appmod/.migration/[CurrentTimestamp].diff`.
- Call tool `migration_consistency` to get the guide for the validation and perform the validation on the diff content.
- If there are any consistency issues found, summarize the issues as TODO tasks.
- If there is no issue found, summarize the consistency validation result and add the summary to `progress.md` for progress tracking.

## CVE Vulnerability Check

- After necessary code changes are done, summarize all the added packages with their versions, and call tool `check_cve_vulnerability` to check if there are any known CVE vulnerabilities.
- If there are any vulnerabilities, change the package version to a non-vulnerable one to make sure there is no known CVE vulnerability.
- Only check the packages that are added during the migration session, do not check the packages that are not changed.
- After the CVE check is done or if there are any issues calling the cve check tool, summarize the check result or issue, and then log in `progress.md` for progress tracking.

## Build Verification

After all steps you are REQUIRED to:
- Add newly created projects to the solution if applicable
- Make sure all the projects are reloaded before triggering the build process
- Run the appropriate build command for project type
- Report success/failure
- Fix any compilation errors and re-verify

## Unit Test Verification (if applicable)
If the project contains unit tests, run a specific range of unit tests and report the results. If any tests fail, you should fix the issues until all tests pass.
- Create a new task in `progress.md` to run unit tests.
- If there are no unit tests in the project, skip this step.
- Only force on mocked unit tests that do not require external dependencies. Ignore failed ones if the error message indicating lack of external dependencies.
- Only run a subset of tests that are related to the modified code, do not run all the tests in the project.

Example command to run tests:
```powershell
dotnet test Tests/UnitTests/UnitTests.csproj --filter "FullyQualifiedName~UnitTests.UtilitiesTests" --framework net8.0
```

## Deployment

Ask the user whether they want to deploy the project to Azure for testing. If they confirm, call the `appmod-get-plan` tool to create a deployment plan, then execute the plan to test-deploy the app to Azure.
