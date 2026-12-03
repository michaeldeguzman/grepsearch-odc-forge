# Test plan: tallowmere-asset-standard

A fictional 9-page maintenance standard (Tallowmere Water Authority does not exist).
- `tallowmere-asset-standard.pdf`: for the binary rejection test and the PDF-to-Markdown route.
- `tallowmere-asset-standard.md`: same content, 358 lines, 38 headings. Upload this one as a demo document.

Counts are matching lines (what the library reports), measured on the .md file.

## 1. Keyword tests (Grep screen)

### Literal
| Pattern | Ignore case | Expect | What it shows |
|---|---|---|---|
| `FC-470` | off | 5 | Exact code across table, section 5.7 and log rows |
| `75 kW` | off | 1 (line 47) | One precise fact |
| `Northgate` | off | 42 | "Showing 20 of 42", truncation |
| `Critical Asset` | off | 5 | Defined term reused across chapters |
| `Decommissioning` | off | 4 | Case-sensitive |
| `decommission` | **on** | **5** | Picks up "decommissioned" in 8.3 too |
| `retire` | off | 1 | Only the word "retired" in 8.2: the doc says "decommission" |
| `FC-999` | off | 0 | Honest absence |

### Regex (Regex on)
| Pattern | Expect | What it shows |
|---|---|---|
| `FC-\d{3}` | 83 | Every fault code mention |
| `TWA-PMP-\d{4}` | 58 | Pump asset tags only |
| `TWA-(VLV\|RES)-\d{4}` | 67 | Alternation |
| `WO-2026-\d{5}` | 180 | Every work order row |
| `^### 6\.` | 3 (lines 136, 140, 144) | Chapter 6's sections, by structure |
| `^## ` | 10 | All chapters, a table of contents in one call |
| `\d+ (business )?(days\|hours\|minutes)` | 16 | Every deadline in the document |

### Inspect
- Outline: 358 lines, 38 headings.
- Read lines 152 to 168: the whole of Chapter 8, Decommissioning.

## 2. Agent tests (Ask the Agent, document tallowmere-asset-standard.md)

| # | Question | Expected answer | What it tests |
|---|---|---|---|
| 1 | What must the crew do when FC-470 is recorded? | Notify the water quality team within 1 hour (line 99 table; section 5.7, line 128) | Exact code, one grep |
| 2 | When does a pump count as a Critical Asset? | When it serves more than 500 properties, or when its rated power is above 75 kW regardless of properties (definition 2.1; line 47) | Combining a definition with a rule in another chapter |
| 3 | How quickly must an asset be isolated after a shutdown-level vibration reading? | Within 30 minutes (line 81) | Grep then read |
| 4 | Can someone work alone on a Critical Asset? | No. Lone working is not permitted on Critical Assets; on other assets, check in with the control room every 60 minutes (6.3, line 146) | Negative rule, honest "no" |
| 5 | How do we retire an old pump? | Follow Chapter 8, Decommissioning: written approval (Asset Manager, plus Operations Director for Critical Assets), then confirm not needed, isolate and drain, remove the Asset Tag and record as retired, dispose via an approved recycler. Records kept 10 years | Vocabulary gap: "retire" only appears once; the agent should find Decommissioning via the outline or a broader search |
| 6 | Summarise Chapter 6. | Isolation and a second-person lockout check before work; confined space permit, gas test and standby person; no lone working on Critical Assets, 60-minute check-ins otherwise | Section bounding: should grep `## 7.` (line 148) before reading |
| 7 | List every fault code and its required response. | The 8 codes FC-110 to FC-580 from the table in Chapter 5 | Reading a table rather than counting log rows |
| 8 | Does the standard mention fault code FC-999? | Not found, naming the pattern | Honest absence |
| 9 | How many February Work Orders recorded FC-110? | 10 rows in Appendix A (13 lines in the file mention FC-110, including the table and section 5.1) | Counting rows vs lines |
| 10 | How often are flow meters inspected, and what is their vibration shutdown level? | Every 6 months; shutdown at 2.8 mm/s | Two facts from two tables |

## 3. PDF
- Upload `tallowmere-asset-standard.pdf`: expect the binary-file error suggesting OmniDoc2MD.
- Optional: convert it with OmniDoc2MD, upload the Markdown, and compare tables and headings with the provided .md.
