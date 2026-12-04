## Summary & Root Cause
- **Related issue(s)**: Closes # / Fixes #
- **Root cause & scope**: Briefly explain why the bug happened or what capability this change adds, and which platform targets (Windows/macOS/Linux/Android) are touched.

## Testing Environment & Hardware
- **OS & Architecture**: (e.g., Windows 11 x64, macOS Apple Silicon, Linux ARM64/x64, Android/Quest)
- **Tested with**:
  - [ ] Unit tests only
  - [ ] Real USB hardware (`VID:PID`, device name, client/server versions):

## AI-Assistance Disclosure
- [ ] No AI tools were used
- [ ] AI tools assisted — I have personally audited every line of the diff for concurrency, USB/IP protocol correctness, resource cleanup, and edge cases

## Verification Checklist
- [ ] `dotnet format --verify-no-changes` and `dotnet test -c Release` pass
- [ ] Applicable platform checks pass (`swift test`, `./gradlew testDebugUnitTest`, ShellCheck/Python syntax)
- [ ] USB/IP wire-protocol, concurrency/locks, and handle/resource cleanup audited
- [ ] Regression/unit tests added for the new behavior or bug fix
- [ ] No hardcoded local paths, secrets, tokens, or personal data

> All pull requests require maintainer review and explicit approval before merging.
