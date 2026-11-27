# Prior-art research rules (public web research, cloud worker)

You research existing open-source implementations for capability groups of a Windows desktop search front-end.
Everything you need is public. You are given a batch of groups (each has `id`, `title`, `features`, `need`, `seeds`).

## Method (per group)

1. Find at least **five** existing implementations, libraries or documented platform features that address the `need`.
   Start from `seeds`, then search for more. Search capabilities, not product names, with at least three differently
   worded queries per group (GitHub search pages `https://github.com/search?q=...&type=repositories`, web search).
2. **Verify every URL** you intend to cite with curl and record the HTTP status:
   `curl -s -o /dev/null -w "%{http_code}" -L --max-time 25 "<url>"`
   Only URLs returning 200 are candidates. A non-200 is discarded, never caveated. Report the discard count.
   Do not use the GitHub REST API more than 40 times in total (unauthenticated limit); prefer
   `https://github.com/<owner>/<repo>` pages and `https://raw.githubusercontent.com/<owner>/<repo>/HEAD/<path>` files.
3. **Inspect two candidates per group at code level**: open one specific source file through
   `https://raw.githubusercontent.com/<owner>/<repo>/HEAD/<path>` (find the path on the repository page first),
   read it, and describe in your own words what it does and how it could be reused. Quote at most three short lines.
   Do NOT copy code. Do NOT clone repositories. Do NOT download archives.
4. **Licence**: open the licence file (`.../HEAD/LICENSE`, `LICENSE.txt`, `LICENSE.md`, `COPYING`) and record the SPDX id
   and the first line of the file text as proof. If there is no licence file, write `"licence": "NONE"`: such a project
   is reference only. If the repository header states a different licence than the file, record both.
5. Classify each candidate exactly one of:
   - `Reuse`: can be used as is (licence and stack fit).
   - `Adapt`: code or design to modify (licence and stack fit, changes needed).
   - `Integrate externally`: run or talk to it as a separate tool.
   - `Reference only`: learn from the behaviour or design; code must not be copied (GPL, no licence, other stack).
   - `Reject`: does not actually address the need, or is dead, abandoned or unsafe to rely on (say why).
   Nothing is permanently rejected: add `recheck_after` as a date (YYYY-MM-DD) for every candidate.
6. Use the web search tool if you have one; otherwise use curl against `https://github.com/search?...`,
   `https://html.duckduckgo.com/html/?q=...` and `https://www.bing.com/search?q=...`. Do not use the ChatGPT or model
   bridge tools. Never invent a URL: every URL in your output must be one you fetched.

## Hard limits

- You may write exactly one file: the output path given in your task. Nothing else.
- Do not read anything else on this machine except `C:/Tools/Search_everything_Levenshtein/.audit-2026-11-24/prior-art/capabilities.json`
  and this rules file. Do not open the source repository. Do not read credentials, tokens or configuration files.
- Do not pass any GitHub token to curl. Anonymous access only.
- Budget about 90 tool calls. If you run out, write what you have (mark unfinished groups `"status": "incomplete"`) and stop.

## Output (strict JSON, one object)

```
{"batch": "<N>", "worker": "flash", "generated": "<date>",
 "discarded_non_200": <count>, "github_api_calls": <count>,
 "groups": [
   {"id": "C01", "status": "complete|incomplete",
    "candidates": [
      {"name": "...", "owner_repo_or_vendor": "...", "url": "https://...", "http_status": 200,
       "kind": "repository|library|platform feature|documentation|tool",
       "stack": "language and UI framework", "licence": "SPDX id or NONE", "licence_evidence": "first line of the licence file and its URL",
       "activity": "archived|active|unknown (what you saw)", "availability": "available|dead",
       "code_inspection": {"file_url": "https://raw.githubusercontent.com/...", "what_it_does": "...", "reuse_idea": "..."} ,
       "classification": "Reuse|Adapt|Integrate externally|Reference only|Reject", "reason": "...",
       "recheck_after": "2027-05-26"}
    ],
    "code_level_inspected": <count>,
    "conclusion": "two or three sentences: which candidates are worth a live trial on the target machine and why"}
 ]}
```
