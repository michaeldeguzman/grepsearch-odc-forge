# Test plan: harbourline-agreement

A fictional 9-page service agreement (Harbourline Logistics does not exist). Two versions of the same content:
- `harbourline-agreement.pdf`: the realistic input. Use it to test the binary rejection and the PDF-to-Markdown route.
- `harbourline-agreement.md`: the same content as Markdown, 372 lines, 45 headings. Line numbers below refer to this file. If you convert the PDF yourself, line numbers will differ.

## 1. PDF rejection (library guard)
Upload the PDF as a demo document, or run Grep on it.
Expect: an error telling you the file is binary and to convert it first (OmniDoc2MD). No scan.

## 2. Raw library (Grep / Inspect screens)
| Test | Expect |
|---|---|
| Grep `HL-ERR-2041` | 21 matching lines (the code table, the 4.3 section, a cross-reference in HL-ERR-2042, and Appendix A rows) |
| Grep `HL-ERR-\d+` (regex) | 105 matching lines |
| Grep `18.4%` | 1 match, line 157 (fuel levy) |
| Outline | 372 lines, 45 headings, H1 on line 1 |
| Read lines 163 to 188 | Chapter 7, Term and Termination, through 7.4.2 |

## 3. Agent questions
| Question | Expected answer | Shows |
|---|---|---|
| What must the depot do when HL-ERR-2041 is raised? | Quarantine the Shipment and notify the Customer within 1 hour (code table line 87, section 4.3 from line 105) | Exact code lookup |
| What is Harbourline's liability limit for a damaged shipment? | AUD 20 per kg, up to AUD 50,000 per Shipment, unless Declared Value Cover (line 139) | Grep then read |
| How much notice is needed to cancel the agreement? | 90 days' written notice, not in the first 12 months (7.2, from line 169). The document says "Termination", never "cancel" | Vocabulary mismatch: a good test of grep's weakness. See whether the agent tries other words or the outline |
| When are prepaid charges refunded after the agreement ends? | Within 14 Business Days of the final invoice (7.4.2, line 187) | Deep heading (####) and outline use |
| Summarise Chapter 7. | Term (24 months, auto-renew 12), convenience (90 days), cause (30 days to remedy), effect (collect goods in 14 days, final invoice in 10 Business Days, refunds in 14) | Section bounding: should grep the next chapter heading ("## 8.") before reading |
| Does the agreement mention HL-ERR-9999? | Not found; names the pattern | Honest absence |
| How many Shipments in Appendix A have status HL-ERR-3105? | Count rows in the appendix with that status. Total lines with HL-ERR-3105 in the file: 28, including the code table and section 4.5 | Counting with care (lines vs rows) |

## 4. PDF-to-Markdown route (optional)
Convert the PDF with OmniDoc2MD, upload the Markdown, and ask the same agent questions. Compare against the provided .md: headings kept? tables kept? page footers left in the text? This shows what conversion does to line-level navigation.
