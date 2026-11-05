# I2 — bounded pure size validation edit

Worktree: `C:/Tools/Search_everything_Levenshtein/EverythingToolbar-ornith-20261105`.
Ownership: only `EverythingToolbar.Core/Search/AdvancedSearchQuery.cs`.
You are not alone; preserve all other edits. No git writes, delegates, network, GUI, installs or owner configuration access.

Insert these methods immediately before `private static void AddDateRange`. Do not rewrite Compose or the existing helpers. Root designed this exact patch and owns the regression tests and dialog integration.

```csharp
        public static bool TryParseSize(string? text, long multiplier, out long? bytes)
        {
            bytes = null;
            if (multiplier <= 0)
                return false;
            if (string.IsNullOrWhiteSpace(text))
                return true;
            if (!decimal.TryParse(text.Trim(), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var value))
                return false;
            try
            {
                var scaled = checked(value * multiplier);
                if (scaled < 0 || scaled > long.MaxValue || decimal.Truncate(scaled) != scaled)
                    return false;
                bytes = (long)scaled;
                return true;
            }
            catch (OverflowException)
            {
                return false;
            }
        }

        public static string? GetValidationError(AdvancedSearchFields fields)
        {
            if (fields.SizeMinBytes < 0 || fields.SizeMaxBytes < 0)
                return "Sizes cannot be negative.";
            if (fields.SizeMinBytes > fields.SizeMaxBytes)
                return "Minimum size must not exceed maximum size.";
            if (fields.DateModifiedFrom?.Date > fields.DateModifiedTo?.Date)
                return "Modified from date must not follow the to date.";
            if (fields.DateCreatedFrom?.Date > fields.DateCreatedTo?.Date)
                return "Created from date must not follow the to date.";
            return null;
        }
```

Run `dotnet build EverythingToolbar.Core/EverythingToolbar.Core.csproj -c Release -p:Platform=x64 -p:SignAssembly=false` in that worktree. Report exact changed file and actual exit/result. Do not edit tests; the supervisor will run the new acceptance tests in the canonical checkout.
