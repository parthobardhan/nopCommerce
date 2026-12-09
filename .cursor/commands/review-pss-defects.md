---
description: Code-review Medium/High defects, file PSS Bugs (do not transition), and post one Slack message per ticket in #pb-commerce
---

Review relevant code with a code-review mindset, then file Jira Bugs and notify Slack. Do not change Jira status.

## Review

1. Review **relevant code** the same way `/code-review` does: the working tree and the diff versus `develop`. Do not scan all of nopCommerce.
2. Keep only **Medium** and **High** findings. Treat Critical as High. Drop Low findings and nits.
3. If there are zero Medium/High findings, tell the user that, create no Jira issues, post nothing to Slack, and stop.

## Jira (PSS Bugs)

For each remaining finding, create one Bug with Atlassian `createJiraIssue`. Use namespace `user-Atlassian-MCP-Server`.

- `cloudId`: `fe-anysphere-demo.atlassian.net`
- `projectKey`: `PSS`
- `issueTypeName`: `Bug`
- `summary`: `[HIGH|MEDIUM] <short title> in <path>`
- `description` (markdown): severity, CWE if any, file/function, impact, 1–3 repro steps, suggested fix (no full patch), repo `parthobardhan/nopCommerce`
- `additional_fields`: `{ "labels": ["security", "code-review"] }` and a CWE label (for example `cwe-89`) when known
- **Do not** pass `transition`. Do not call `transitionJiraIssue`. Leave the work item in the default backlog / To Do status.

## Slack (one message per defect)

After each successful create, post **one** message to `#pb-commerce` (`C0BTWVDV0BG`) with `user-slack-cursor-solutions` `slack_send_message`. Set `unfurl_app_links` to true. Do not batch tickets into one message.

Use this shape (replace placeholders with the created issue):

```text
**{{issue.key}}** — {{issue.summary}}
{{issue.url}}

Severity: High or Medium
Location: `path` / function
Impact: ...
Suggested fix: ...

React with :rocket: to start a Cursor Cloud Agent on this ticket.
```

`{{issue.url}}` must be `https://fe-anysphere-demo.atlassian.net/browse/{{issue.key}}` if the create response does not include a browse URL.

## Finish

End the chat with a short table: severity, issue key, Slack message link. Never move tickets to In Progress.
