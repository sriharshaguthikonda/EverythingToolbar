# Repository agent instructions

- After significant development work is finished and the relevant checks pass, install the tested current EverythingToolbar build to the existing per-user installation. Preserve the user's settings and prepare a rollback backup first. Record the installed commit, checks, and any remaining acceptance gaps.
- Before packaging an update, advance the file and assembly versions in `Directory.Build.props` beyond the installed version; the installer identifies updates by the executable's file version. Rebuild and verify the package from that versioned commit.
- Check `Q and A.qanda` for owner comments during the work and incorporate applicable instructions.
