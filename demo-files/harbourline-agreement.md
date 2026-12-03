# Harbourline Logistics: Customer Service Agreement and Operations Handbook

Fictional company and data, created for testing Agent File Navigator. Version 3.2, effective 1 July 2026.

## 1. Definitions

### 1.1 Customer

"Customer" means the business that signs this agreement with Harbourline Logistics.

### 1.2 Shipment

"Shipment" means one consignment collected from a single address under one booking reference.

### 1.3 Business Day

"Business Day" means Monday to Friday, excluding public holidays in Victoria, Australia.

### 1.4 Incident

"Incident" means any event that delays, damages or loses a Shipment, logged with an incident code.

### 1.5 Service Credit

"Service Credit" means an amount credited to the Customer's next invoice when a service level is missed.

### 1.6 Termination

"Termination" means ending this agreement by either party under Chapter 7.

## 2. Services

### 2.1 Standard Freight

Pallets and cartons between metro depots, collected next Business Day.

Each Standard Freight Shipment receives a booking reference in the format HL-STD-000000.

### 2.2 Express Freight

Same-day collection and delivery within 120 km of a depot, booked before 11:00.

Each Express Freight Shipment receives a booking reference in the format HL-EXP-000000.

### 2.3 Cold Chain

Temperature-controlled transport between 2 °C and 8 °C with continuous logging.

Each Cold Chain Shipment receives a booking reference in the format HL-CLD-000000.

### 2.4 Warehousing

Storage at the Dandenong and Altona depots, billed per pallet per week.

Each Warehousing Shipment receives a booking reference in the format HL-WHS-000000.

## 3. Service Levels

The table below sets the on-time delivery targets. Performance is measured per calendar month.

| Service | On-time target | Service Credit if missed |
|---|---|---|
| Standard Freight | 97.0% | 5% of monthly Standard Freight charges |
| Express Freight | 99.0% | 10% of monthly Express Freight charges |
| Cold Chain | 99.5% | 15% of monthly Cold Chain charges |
| Warehousing (pick accuracy) | 99.8% | 5% of monthly storage charges |

### 3.1 Claiming Service Credits

The Customer must claim a Service Credit in writing within 30 days of the end of the month in which the service level was missed. Service Credits are capped at 25% of the total monthly invoice.

### 3.2 Exclusions

- Delays caused by incorrect addresses supplied by the Customer.
- Road closures declared by VicRoads or emergency services.
- Shipments refused by the receiver.
- Force majeure events under clause 9.2.

## 4. Incident Handling

Every Incident is logged with a code. The codes below are used in all incident reports and on the customer portal.

| Code | Meaning | Required action |
|---|---|---|
| HL-ERR-1001 | Address not found | Contact the Customer within 2 business hours. |
| HL-ERR-1002 | Receiver unavailable | Attempt redelivery next Business Day. |
| HL-ERR-2041 | Temperature excursion | Quarantine the Shipment and notify the Customer within 1 hour. |
| HL-ERR-2042 | Data logger failure | Check backup logger; treat as HL-ERR-2041 if no backup reading. |
| HL-ERR-3105 | Damaged in transit | Photograph, hold for inspection for 5 Business Days. |
| HL-ERR-3106 | Lost Shipment | Start a trace; declare lost after 10 Business Days. |
| HL-ERR-4400 | Customs hold | Forward customs documents to the Customer's broker. |

### 4.1 HL-ERR-1001: Address not found

When HL-ERR-1001 is raised, the depot team must: Contact the Customer within 2 business hours.

The Incident report for HL-ERR-1001 records the Shipment booking reference, the depot, the time of detection and the person responsible.

### 4.2 HL-ERR-1002: Receiver unavailable

When HL-ERR-1002 is raised, the depot team must: Attempt redelivery next Business Day.

The Incident report for HL-ERR-1002 records the Shipment booking reference, the depot, the time of detection and the person responsible.

### 4.3 HL-ERR-2041: Temperature excursion

When HL-ERR-2041 is raised, the depot team must: Quarantine the Shipment and notify the Customer within 1 hour.

The Incident report for HL-ERR-2041 records the Shipment booking reference, the depot, the time of detection and the person responsible.

### 4.4 HL-ERR-2042: Data logger failure

When HL-ERR-2042 is raised, the depot team must: Check backup logger; treat as HL-ERR-2041 if no backup reading.

The Incident report for HL-ERR-2042 records the Shipment booking reference, the depot, the time of detection and the person responsible.

### 4.5 HL-ERR-3105: Damaged in transit

When HL-ERR-3105 is raised, the depot team must: Photograph, hold for inspection for 5 Business Days.

The Incident report for HL-ERR-3105 records the Shipment booking reference, the depot, the time of detection and the person responsible.

### 4.6 HL-ERR-3106: Lost Shipment

When HL-ERR-3106 is raised, the depot team must: Start a trace; declare lost after 10 Business Days.

The Incident report for HL-ERR-3106 records the Shipment booking reference, the depot, the time of detection and the person responsible.

### 4.7 HL-ERR-4400: Customs hold

When HL-ERR-4400 is raised, the depot team must: Forward customs documents to the Customer's broker.

The Incident report for HL-ERR-4400 records the Shipment booking reference, the depot, the time of detection and the person responsible.

## 5. Liability and Claims

### 5.1 Limit of liability

Harbourline's liability for loss of or damage to a Shipment is limited to AUD 20 per kilogram of the affected goods, up to AUD 50,000 per Shipment, unless the Customer has purchased Declared Value Cover.

### 5.2 Declared Value Cover

Declared Value Cover raises the limit to the declared value of the goods, up to AUD 500,000 per Shipment, for a premium of 0.35% of the declared value.

### 5.3 Making a claim

Claims must be lodged within 7 days of delivery for damage, or within 14 days of the expected delivery date for loss. Harbourline will respond to a complete claim within 21 Business Days.

## 6. Pricing and Payment

### 6.1 Invoices

Invoices are issued monthly in arrears and are payable within 30 days of the invoice date.

### 6.2 Fuel levy

A fuel levy is reviewed on the first Business Day of each month and published on the customer portal. The levy for July 2026 is 18.4%.

### 6.3 Late payment

Overdue amounts attract interest at 1.5% per month, calculated daily. Harbourline may suspend new bookings when an invoice is more than 45 days overdue.

## 7. Term and Termination

### 7.1 Term

This agreement starts on the effective date and continues for an initial term of 24 months, then renews automatically for 12-month periods.

### 7.2 Termination for convenience

Either party may end this agreement for convenience by giving 90 days' written notice, but not during the first 12 months of the initial term.

### 7.3 Termination for cause

Either party may end this agreement immediately by written notice if the other party commits a material breach and does not remedy it within 30 days of being notified.

### 7.4 Effect of termination

On Termination the Customer must collect all goods held in Warehousing within 14 days. Goods not collected may be returned to the Customer at the Customer's cost.

#### 7.4.1 Final invoice

Harbourline will issue a final invoice within 10 Business Days of Termination.

#### 7.4.2 Prepaid charges

Any prepaid charges for services not yet performed are refunded within 14 Business Days of the final invoice.

## 8. Data and Privacy

Harbourline handles personal information of receivers in line with the Australian Privacy Principles. Delivery photos are kept for 90 days, then deleted.

## 9. General

### 9.1 Notices

Notices must be sent by email to the addresses in Schedule A and are effective on the next Business Day.

### 9.2 Force majeure

Neither party is liable for failure caused by events beyond its reasonable control, including floods, bushfires, pandemics and industrial action outside Harbourline's own workforce.

### 9.3 Governing law

This agreement is governed by the laws of Victoria, Australia.

## Appendix A. Depot Shipment Log, June 2026

Sample of the June 2026 Shipment log. Each row is one Shipment.

| Booking | Depot | Service | Status |
|---|---|---|---|
| HL-STD-100037 | Laverton | Standard Freight | Delivered |
| HL-STD-100074 | Altona | Standard Freight | Delivered |
| HL-STD-100111 | Tullamarine | Standard Freight | Delivered |
| HL-STD-100148 | Dandenong | Standard Freight | Delivered |
| HL-STD-100185 | Dandenong | Standard Freight | Delivered |
| HL-STD-100222 | Altona | Standard Freight | HL-ERR-3105 |
| HL-CLD-100259 | Dandenong | Cold Chain | HL-ERR-1002 |
| HL-STD-100296 | Laverton | Standard Freight | HL-ERR-3105 |
| HL-EXP-100333 | Altona | Express Freight | Delivered |
| HL-EXP-100370 | Dandenong | Express Freight | Delivered |
| HL-CLD-100407 | Laverton | Cold Chain | Delivered |
| HL-EXP-100444 | Dandenong | Express Freight | HL-ERR-1002 |
| HL-CLD-100481 | Tullamarine | Cold Chain | Delivered |
| HL-STD-100518 | Laverton | Standard Freight | HL-ERR-1002 |
| HL-STD-100555 | Dandenong | Standard Freight | Delivered |
| HL-STD-100592 | Dandenong | Standard Freight | HL-ERR-1002 |
| HL-STD-100629 | Tullamarine | Standard Freight | Delivered |
| HL-EXP-100666 | Laverton | Express Freight | HL-ERR-2041 |
| HL-STD-100703 | Laverton | Standard Freight | HL-ERR-1001 |
| HL-STD-100740 | Dandenong | Standard Freight | HL-ERR-1002 |
| HL-STD-100777 | Altona | Standard Freight | Delivered |
| HL-CLD-100814 | Laverton | Cold Chain | HL-ERR-3105 |
| HL-STD-100851 | Dandenong | Standard Freight | HL-ERR-1001 |
| HL-STD-100888 | Laverton | Standard Freight | Delivered |
| HL-CLD-100925 | Dandenong | Cold Chain | HL-ERR-1002 |
| HL-STD-100962 | Altona | Standard Freight | HL-ERR-1001 |
| HL-CLD-100999 | Tullamarine | Cold Chain | HL-ERR-3105 |
| HL-STD-101036 | Altona | Standard Freight | HL-ERR-1002 |
| HL-STD-101073 | Tullamarine | Standard Freight | HL-ERR-1002 |
| HL-CLD-101110 | Altona | Cold Chain | HL-ERR-1001 |
| HL-STD-101147 | Dandenong | Standard Freight | HL-ERR-2041 |
| HL-STD-101184 | Altona | Standard Freight | Delivered |
| HL-STD-101221 | Dandenong | Standard Freight | HL-ERR-3105 |
| HL-CLD-101258 | Tullamarine | Cold Chain | HL-ERR-3105 |
| HL-EXP-101295 | Dandenong | Express Freight | Delivered |
| HL-EXP-101332 | Dandenong | Express Freight | HL-ERR-1001 |
| HL-EXP-101369 | Altona | Express Freight | HL-ERR-3105 |
| HL-CLD-101406 | Laverton | Cold Chain | Delivered |
| HL-STD-101443 | Laverton | Standard Freight | Delivered |
| HL-STD-101480 | Laverton | Standard Freight | Delivered |
| HL-STD-101517 | Laverton | Standard Freight | Delivered |
| HL-CLD-101554 | Dandenong | Cold Chain | Delivered |
| HL-EXP-101591 | Altona | Express Freight | HL-ERR-1002 |
| HL-STD-101628 | Dandenong | Standard Freight | Delivered |
| HL-STD-101665 | Dandenong | Standard Freight | HL-ERR-2041 |
| HL-STD-101702 | Tullamarine | Standard Freight | Delivered |
| HL-STD-101739 | Tullamarine | Standard Freight | HL-ERR-1002 |
| HL-STD-101776 | Laverton | Standard Freight | Delivered |
| HL-CLD-101813 | Tullamarine | Cold Chain | HL-ERR-1001 |
| HL-CLD-101850 | Altona | Cold Chain | Delivered |
| HL-STD-101887 | Laverton | Standard Freight | Delivered |
| HL-STD-101924 | Altona | Standard Freight | Delivered |
| HL-STD-101961 | Dandenong | Standard Freight | Delivered |
| HL-STD-101998 | Dandenong | Standard Freight | Delivered |
| HL-EXP-102035 | Altona | Express Freight | Delivered |
| HL-EXP-102072 | Altona | Express Freight | HL-ERR-2041 |
| HL-STD-102109 | Altona | Standard Freight | HL-ERR-2041 |
| HL-CLD-102146 | Altona | Cold Chain | HL-ERR-3105 |
| HL-STD-102183 | Tullamarine | Standard Freight | Delivered |
| HL-EXP-102220 | Tullamarine | Express Freight | HL-ERR-3105 |
| HL-CLD-102257 | Dandenong | Cold Chain | Delivered |
| HL-STD-102294 | Laverton | Standard Freight | HL-ERR-3105 |
| HL-STD-102331 | Altona | Standard Freight | Delivered |
| HL-STD-102368 | Altona | Standard Freight | HL-ERR-2041 |
| HL-CLD-102405 | Laverton | Cold Chain | Delivered |
| HL-CLD-102442 | Dandenong | Cold Chain | Delivered |
| HL-CLD-102479 | Dandenong | Cold Chain | Delivered |
| HL-STD-102516 | Altona | Standard Freight | Delivered |
| HL-STD-102553 | Tullamarine | Standard Freight | HL-ERR-3105 |
| HL-CLD-102590 | Tullamarine | Cold Chain | Delivered |
| HL-STD-102627 | Tullamarine | Standard Freight | Delivered |
| HL-STD-102664 | Laverton | Standard Freight | HL-ERR-3105 |
| HL-CLD-102701 | Tullamarine | Cold Chain | HL-ERR-1002 |
| HL-CLD-102738 | Altona | Cold Chain | Delivered |
| HL-EXP-102775 | Dandenong | Express Freight | Delivered |
| HL-STD-102812 | Dandenong | Standard Freight | HL-ERR-1001 |
| HL-STD-102849 | Altona | Standard Freight | HL-ERR-2041 |
| HL-STD-102886 | Altona | Standard Freight | Delivered |
| HL-STD-102923 | Altona | Standard Freight | Delivered |
| HL-CLD-102960 | Altona | Cold Chain | Delivered |
| HL-STD-102997 | Tullamarine | Standard Freight | Delivered |
| HL-EXP-103034 | Altona | Express Freight | HL-ERR-1002 |
| HL-EXP-103071 | Laverton | Express Freight | Delivered |
| HL-CLD-103108 | Laverton | Cold Chain | Delivered |
| HL-CLD-103145 | Dandenong | Cold Chain | HL-ERR-1001 |
| HL-STD-103182 | Dandenong | Standard Freight | HL-ERR-2041 |
| HL-STD-103219 | Laverton | Standard Freight | Delivered |
| HL-STD-103256 | Dandenong | Standard Freight | HL-ERR-1001 |
| HL-STD-103293 | Laverton | Standard Freight | HL-ERR-1001 |
| HL-STD-103330 | Laverton | Standard Freight | HL-ERR-2041 |
| HL-STD-103367 | Dandenong | Standard Freight | HL-ERR-1002 |
| HL-STD-103404 | Dandenong | Standard Freight | HL-ERR-1002 |
| HL-STD-103441 | Laverton | Standard Freight | Delivered |
| HL-EXP-103478 | Laverton | Express Freight | Delivered |
| HL-STD-103515 | Tullamarine | Standard Freight | HL-ERR-1002 |
| HL-EXP-103552 | Dandenong | Express Freight | Delivered |
| HL-CLD-103589 | Dandenong | Cold Chain | HL-ERR-1002 |
| HL-STD-103626 | Altona | Standard Freight | HL-ERR-1001 |
| HL-EXP-103663 | Tullamarine | Express Freight | Delivered |
| HL-CLD-103700 | Dandenong | Cold Chain | Delivered |
| HL-STD-103737 | Dandenong | Standard Freight | Delivered |
| HL-EXP-103774 | Tullamarine | Express Freight | Delivered |
| HL-STD-103811 | Laverton | Standard Freight | Delivered |
| HL-EXP-103848 | Laverton | Express Freight | Delivered |
| HL-STD-103885 | Dandenong | Standard Freight | Delivered |
| HL-EXP-103922 | Altona | Express Freight | HL-ERR-3105 |
| HL-STD-103959 | Altona | Standard Freight | Delivered |
| HL-CLD-103996 | Altona | Cold Chain | Delivered |
| HL-EXP-104033 | Altona | Express Freight | HL-ERR-3105 |
| HL-EXP-104070 | Dandenong | Express Freight | Delivered |
| HL-CLD-104107 | Tullamarine | Cold Chain | Delivered |
| HL-STD-104144 | Tullamarine | Standard Freight | Delivered |
| HL-EXP-104181 | Altona | Express Freight | HL-ERR-1002 |
| HL-STD-104218 | Altona | Standard Freight | Delivered |
| HL-CLD-104255 | Laverton | Cold Chain | HL-ERR-1001 |
| HL-STD-104292 | Laverton | Standard Freight | HL-ERR-1002 |
| HL-CLD-104329 | Dandenong | Cold Chain | HL-ERR-1001 |
| HL-STD-104366 | Altona | Standard Freight | HL-ERR-1002 |
| HL-EXP-104403 | Dandenong | Express Freight | Delivered |
| HL-CLD-104440 | Laverton | Cold Chain | HL-ERR-1001 |
| HL-CLD-104477 | Tullamarine | Cold Chain | Delivered |
| HL-STD-104514 | Dandenong | Standard Freight | HL-ERR-1002 |
| HL-CLD-104551 | Altona | Cold Chain | Delivered |
| HL-EXP-104588 | Dandenong | Express Freight | HL-ERR-3105 |
| HL-EXP-104625 | Dandenong | Express Freight | HL-ERR-1001 |
| HL-EXP-104662 | Tullamarine | Express Freight | HL-ERR-1002 |
| HL-EXP-104699 | Laverton | Express Freight | HL-ERR-3105 |
| HL-STD-104736 | Tullamarine | Standard Freight | Delivered |
| HL-CLD-104773 | Laverton | Cold Chain | Delivered |
| HL-CLD-104810 | Laverton | Cold Chain | Delivered |
| HL-EXP-104847 | Tullamarine | Express Freight | Delivered |
| HL-EXP-104884 | Tullamarine | Express Freight | HL-ERR-2041 |
| HL-CLD-104921 | Tullamarine | Cold Chain | Delivered |
| HL-STD-104958 | Laverton | Standard Freight | Delivered |
| HL-EXP-104995 | Altona | Express Freight | Delivered |
| HL-EXP-105032 | Altona | Express Freight | Delivered |
| HL-STD-105069 | Dandenong | Standard Freight | Delivered |
| HL-STD-105106 | Dandenong | Standard Freight | HL-ERR-2041 |
| HL-CLD-105143 | Altona | Cold Chain | HL-ERR-3105 |
| HL-CLD-105180 | Tullamarine | Cold Chain | HL-ERR-2041 |
| HL-STD-105217 | Dandenong | Standard Freight | Delivered |
| HL-STD-105254 | Altona | Standard Freight | HL-ERR-3105 |
| HL-STD-105291 | Dandenong | Standard Freight | HL-ERR-2041 |
| HL-STD-105328 | Tullamarine | Standard Freight | Delivered |
| HL-STD-105365 | Laverton | Standard Freight | HL-ERR-2041 |
| HL-CLD-105402 | Tullamarine | Cold Chain | HL-ERR-3105 |
| HL-STD-105439 | Tullamarine | Standard Freight | HL-ERR-2041 |
| HL-EXP-105476 | Laverton | Express Freight | Delivered |
| HL-CLD-105513 | Laverton | Cold Chain | Delivered |
| HL-CLD-105550 | Laverton | Cold Chain | Delivered |
| HL-STD-105587 | Laverton | Standard Freight | HL-ERR-1002 |
| HL-EXP-105624 | Altona | Express Freight | Delivered |
| HL-STD-105661 | Tullamarine | Standard Freight | Delivered |
| HL-STD-105698 | Dandenong | Standard Freight | Delivered |
| HL-CLD-105735 | Laverton | Cold Chain | HL-ERR-3105 |
| HL-CLD-105772 | Dandenong | Cold Chain | HL-ERR-3105 |
| HL-STD-105809 | Tullamarine | Standard Freight | HL-ERR-3105 |
| HL-STD-105846 | Tullamarine | Standard Freight | HL-ERR-3105 |
| HL-STD-105883 | Laverton | Standard Freight | HL-ERR-1001 |
| HL-CLD-105920 | Altona | Cold Chain | HL-ERR-3105 |
