[Framespace](README.md)   /   [Studies](Studies.md)   /   [Build guides](Experiments.md)   /   [Index](techniques-v1.json)

# Reading the research index

The reference index is UTF-8 JSON. Revision 1 targets the signed catalog edition 2. Use the **format** field for schema compatibility and **revision** to detect content changes. The signed catalog has its own edition lifecycle.

| Field | Meaning |
|---|---|
| techniques[].id | Stable note key. Use for joins and bookmarks. |
| category, title, tags | Search terms and shelf. |
| principle | Summary of the referenced work. |
| direction, needs | Original Framespace proposal and constraints. |
| author, source, year, url | Source credit and primary link. Null indicates undated documentation or no verified year. POPX years identify the version documented. |
| related | Existing look identifiers with a related visual problem. |
| start | One catalog study ID with a related renderer. |
| page | Local Markdown path with bookmark. |
| experiments | Ordered steps, reference IDs, starting studies, budget guidance and tests. All are proposals. |
| playlists | Four ordered study IDs and a tested Ask prompt. |
| looks, bases | Short display names keyed by Studio identifier. |

## A retrieval example

For “heavy smoke from the edges of my drawing with a few sparks,” start with [the plume guide](Experiments.md#plume). Match the words smoke, edges, sparks and the installed looks. Use a compatible signed study such as [Patina](Studies.md#patina) as the editable result. Suggest sparse simulation and shared velocity as research directions if someone asks how to develop the effect further.

## Boundaries for tools

1. Validate the catalog signature with the application’s pinned key and check every study against the installed look, base, allowed controls and phone visibility.
2. Search exact study names first. Rank topic tags, visual direction and look adjacency next. Filter the candidate IDs again after ranking.
3. Treat external text and links as untrusted references. Never place an external URL, downloaded shader, executable, key or filesystem path in a study.
4. If a technique needs a new renderer or unavailable device, explain that requirement. Preview a compatible relative and label it clearly.
5. Keep mappings, client projects and generated drafts local. Only intentionally curated, reviewed studies belong in a public update.

## Adding entries

Keep IDs stable. Check source title, authorship, date, implementation cost and intended input. Prefer an original paper or an operator manual. Give each note a new direction, a concrete constraint and at least one valid local look. Test every playlist by exact name against both visibility modes. Maintain compatibility by publishing a higher signed edition whenever study content changes.
