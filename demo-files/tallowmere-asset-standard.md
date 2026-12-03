# Tallowmere Water Authority: Asset Maintenance Standard

Fictional organisation and data, created for testing Agent File Navigator. Standard AMS-04, revision 6, effective 1 March 2026.

## 1. Purpose and Scope

This standard sets the minimum maintenance requirements for pumps, valves, reservoirs and treatment equipment owned by Tallowmere Water Authority.

It applies to all field crews, contractors and control room operators. It does not apply to customer-owned plumbing.

## 2. Definitions

### 2.1 Critical Asset

Critical Asset means an asset whose failure would interrupt supply to more than 500 properties.

### 2.2 Work Order

Work Order means a numbered instruction to inspect, repair or replace an asset, in the format WO-YYYY-NNNNN.

### 2.3 Asset Tag

Asset Tag means the unique identifier fixed to each asset, in the format TWA-XXX-NNNN where XXX is the asset class.

### 2.4 Decommissioning

Decommissioning means the planned and permanent removal of an asset from service under Chapter 8.

### 2.5 Isolation

Isolation means closing valves and locking out power so an asset can be worked on safely.

## 3. Asset Classes

| Class code | Asset class | Inspection interval |
|---|---|---|
| PMP | Pumps | Every 3 months |
| VLV | Valves | Every 6 months |
| RES | Reservoirs | Every 12 months |
| TRT | Treatment units | Every month |
| MTR | Flow meters | Every 6 months |

### 3.1 Pumps (PMP)

Pumps carry Asset Tags beginning TWA-PMP-. Routine inspection is required every 3 months.

Pumps with a rated power above 75 kW are Critical Assets regardless of the number of properties served.

### 3.2 Valves (VLV)

Valves carry Asset Tags beginning TWA-VLV-. Routine inspection is required every 6 months.

### 3.3 Reservoirs (RES)

Reservoirs carry Asset Tags beginning TWA-RES-. Routine inspection is required every 12 months.

### 3.4 Treatment units (TRT)

Treatment units carry Asset Tags beginning TWA-TRT-. Routine inspection is required every month.

Chlorine dosing units must be calibrated at every inspection. Calibration records are kept for 7 years.

### 3.5 Flow meters (MTR)

Flow meters carry Asset Tags beginning TWA-MTR-. Routine inspection is required every 6 months.

## 4. Inspection Requirements

### 4.1 Routine inspection

A routine inspection checks vibration, temperature, leaks, noise and the condition of guards and signage.

### 4.2 Vibration limits

| Asset class | Alert level (mm/s) | Shutdown level (mm/s) |
|---|---|---|
| Pumps | 4.5 | 7.1 |
| Treatment units | 2.8 | 4.5 |
| Flow meters | 1.8 | 2.8 |

Readings at or above the shutdown level require the asset to be isolated within 30 minutes.

### 4.3 Recording results

Results are recorded against the Work Order in the maintenance system before the crew leaves site.

## 5. Fault Codes

Field crews use these fault codes on every Work Order that finds a defect.

| Code | Fault | Required response |
|---|---|---|
| FC-110 | Seal leak | Replace seal within 5 business days. |
| FC-120 | Bearing noise | Schedule bearing replacement within 10 business days. |
| FC-230 | Valve will not close | Isolate upstream and repair within 24 hours. |
| FC-240 | Valve passing | Repair within 10 business days. |
| FC-350 | Reservoir crack | Engineer inspection within 48 hours. |
| FC-460 | Dosing pump failure | Switch to standby unit immediately and repair within 24 hours. |
| FC-470 | Low chlorine residual | Notify water quality team within 1 hour. |
| FC-580 | Meter drift | Recalibrate within 20 business days. |

### 5.1 FC-110: Seal leak

When FC-110 is recorded, the crew leader must: Replace seal within 5 business days.

### 5.2 FC-120: Bearing noise

When FC-120 is recorded, the crew leader must: Schedule bearing replacement within 10 business days.

### 5.3 FC-230: Valve will not close

When FC-230 is recorded, the crew leader must: Isolate upstream and repair within 24 hours.

### 5.4 FC-240: Valve passing

When FC-240 is recorded, the crew leader must: Repair within 10 business days.

### 5.5 FC-350: Reservoir crack

When FC-350 is recorded, the crew leader must: Engineer inspection within 48 hours.

### 5.6 FC-460: Dosing pump failure

When FC-460 is recorded, the crew leader must: Switch to standby unit immediately and repair within 24 hours.

### 5.7 FC-470: Low chlorine residual

When FC-470 is recorded, the crew leader must: Notify water quality team within 1 hour.

### 5.8 FC-580: Meter drift

When FC-580 is recorded, the crew leader must: Recalibrate within 20 business days.

## 6. Safety

### 6.1 Isolation before work

No work may start on a pump, valve or treatment unit until Isolation is complete and a second person has checked the lockout.

### 6.2 Confined spaces

Entry into a reservoir or valve pit is confined space entry. A permit, gas test and standby person are required every time.

### 6.3 Lone working

Lone working is not permitted on Critical Assets. On other assets the crew must check in with the control room every 60 minutes.

## 7. Spare Parts

Each depot keeps a minimum stock of seals, bearings and dosing pump heads. Minimum stock is reviewed every quarter.

## 8. Decommissioning

### 8.1 Approval

Decommissioning requires written approval from the Asset Manager and, for Critical Assets, the Operations Director.

### 8.2 Steps

- Confirm the asset is no longer needed for supply or redundancy.
- Isolate and drain the asset.
- Remove the Asset Tag and record it as retired in the asset register.
- Dispose of the asset through an approved recycler.

### 8.3 Records

Records for a decommissioned asset are kept for 10 years after removal.

## 9. Review

This standard is reviewed every two years by the Maintenance Engineering Manager.

## Appendix A. Work Order Log, February 2026

Sample of completed Work Orders. Each row is one Work Order.

| Work Order | Asset Tag | Depot | Result |
|---|---|---|---|
| WO-2026-10013 | TWA-VLV-7468 | Northgate | No defect |
| WO-2026-10026 | TWA-PMP-2542 | Ashby | FC-230 |
| WO-2026-10039 | TWA-MTR-9313 | Riverside | No defect |
| WO-2026-10052 | TWA-PMP-8104 | Kellen Ridge | No defect |
| WO-2026-10065 | TWA-PMP-2486 | Kellen Ridge | No defect |
| WO-2026-10078 | TWA-PMP-3028 | Riverside | No defect |
| WO-2026-10091 | TWA-RES-2013 | Kellen Ridge | FC-580 |
| WO-2026-10104 | TWA-PMP-1763 | Riverside | No defect |
| WO-2026-10117 | TWA-VLV-3363 | Northgate | FC-110 |
| WO-2026-10130 | TWA-MTR-3961 | Northgate | No defect |
| WO-2026-10143 | TWA-MTR-4078 | Ashby | No defect |
| WO-2026-10156 | TWA-PMP-2028 | Northgate | FC-230 |
| WO-2026-10169 | TWA-MTR-9133 | Kellen Ridge | No defect |
| WO-2026-10182 | TWA-VLV-8424 | Ashby | FC-120 |
| WO-2026-10195 | TWA-VLV-3945 | Riverside | No defect |
| WO-2026-10208 | TWA-PMP-5919 | Kellen Ridge | No defect |
| WO-2026-10221 | TWA-VLV-5717 | Northgate | FC-120 |
| WO-2026-10234 | TWA-PMP-7850 | Riverside | FC-230 |
| WO-2026-10247 | TWA-VLV-9011 | Kellen Ridge | No defect |
| WO-2026-10260 | TWA-PMP-2271 | Ashby | FC-580 |
| WO-2026-10273 | TWA-VLV-9137 | Kellen Ridge | No defect |
| WO-2026-10286 | TWA-PMP-5422 | Kellen Ridge | No defect |
| WO-2026-10299 | TWA-RES-2064 | Northgate | FC-580 |
| WO-2026-10312 | TWA-RES-8301 | Ashby | No defect |
| WO-2026-10325 | TWA-RES-6685 | Northgate | FC-110 |
| WO-2026-10338 | TWA-TRT-3753 | Northgate | No defect |
| WO-2026-10351 | TWA-TRT-4575 | Ashby | No defect |
| WO-2026-10364 | TWA-PMP-7519 | Kellen Ridge | No defect |
| WO-2026-10377 | TWA-TRT-3725 | Kellen Ridge | No defect |
| WO-2026-10390 | TWA-TRT-5552 | Riverside | FC-230 |
| WO-2026-10403 | TWA-TRT-5561 | Kellen Ridge | FC-230 |
| WO-2026-10416 | TWA-VLV-7233 | Riverside | FC-580 |
| WO-2026-10429 | TWA-PMP-3887 | Riverside | No defect |
| WO-2026-10442 | TWA-PMP-4822 | Northgate | FC-580 |
| WO-2026-10455 | TWA-TRT-3987 | Ashby | FC-470 |
| WO-2026-10468 | TWA-VLV-3386 | Kellen Ridge | No defect |
| WO-2026-10481 | TWA-MTR-6220 | Riverside | No defect |
| WO-2026-10494 | TWA-RES-1884 | Kellen Ridge | FC-230 |
| WO-2026-10507 | TWA-RES-7428 | Kellen Ridge | FC-230 |
| WO-2026-10520 | TWA-TRT-2696 | Kellen Ridge | FC-110 |
| WO-2026-10533 | TWA-RES-2019 | Riverside | FC-110 |
| WO-2026-10546 | TWA-PMP-8219 | Riverside | No defect |
| WO-2026-10559 | TWA-PMP-1861 | Northgate | No defect |
| WO-2026-10572 | TWA-PMP-3478 | Northgate | No defect |
| WO-2026-10585 | TWA-VLV-1417 | Northgate | No defect |
| WO-2026-10598 | TWA-PMP-7164 | Riverside | No defect |
| WO-2026-10611 | TWA-RES-6691 | Ashby | No defect |
| WO-2026-10624 | TWA-TRT-2889 | Kellen Ridge | No defect |
| WO-2026-10637 | TWA-TRT-8927 | Ashby | FC-120 |
| WO-2026-10650 | TWA-PMP-2674 | Ashby | No defect |
| WO-2026-10663 | TWA-RES-8841 | Riverside | No defect |
| WO-2026-10676 | TWA-MTR-4362 | Ashby | No defect |
| WO-2026-10689 | TWA-PMP-1443 | Ashby | FC-230 |
| WO-2026-10702 | TWA-RES-5278 | Ashby | No defect |
| WO-2026-10715 | TWA-PMP-4650 | Ashby | No defect |
| WO-2026-10728 | TWA-RES-4197 | Riverside | No defect |
| WO-2026-10741 | TWA-TRT-4275 | Kellen Ridge | No defect |
| WO-2026-10754 | TWA-VLV-1457 | Ashby | No defect |
| WO-2026-10767 | TWA-TRT-4172 | Ashby | No defect |
| WO-2026-10780 | TWA-TRT-6974 | Northgate | No defect |
| WO-2026-10793 | TWA-PMP-4716 | Kellen Ridge | No defect |
| WO-2026-10806 | TWA-PMP-4348 | Kellen Ridge | No defect |
| WO-2026-10819 | TWA-MTR-1031 | Kellen Ridge | No defect |
| WO-2026-10832 | TWA-RES-2389 | Northgate | No defect |
| WO-2026-10845 | TWA-TRT-8832 | Riverside | No defect |
| WO-2026-10858 | TWA-TRT-6447 | Northgate | FC-580 |
| WO-2026-10871 | TWA-RES-8588 | Kellen Ridge | FC-110 |
| WO-2026-10884 | TWA-RES-3602 | Riverside | No defect |
| WO-2026-10897 | TWA-PMP-3476 | Kellen Ridge | No defect |
| WO-2026-10910 | TWA-RES-8771 | Ashby | No defect |
| WO-2026-10923 | TWA-PMP-9983 | Riverside | FC-230 |
| WO-2026-10936 | TWA-PMP-2683 | Riverside | No defect |
| WO-2026-10949 | TWA-TRT-4457 | Northgate | No defect |
| WO-2026-10962 | TWA-VLV-5799 | Riverside | No defect |
| WO-2026-10975 | TWA-MTR-5249 | Kellen Ridge | No defect |
| WO-2026-10988 | TWA-PMP-6796 | Kellen Ridge | No defect |
| WO-2026-11001 | TWA-RES-9466 | Kellen Ridge | No defect |
| WO-2026-11014 | TWA-MTR-9713 | Riverside | No defect |
| WO-2026-11027 | TWA-MTR-1306 | Kellen Ridge | FC-230 |
| WO-2026-11040 | TWA-PMP-1064 | Riverside | No defect |
| WO-2026-11053 | TWA-PMP-8757 | Northgate | No defect |
| WO-2026-11066 | TWA-MTR-6340 | Kellen Ridge | No defect |
| WO-2026-11079 | TWA-PMP-1930 | Riverside | FC-230 |
| WO-2026-11092 | TWA-PMP-1691 | Northgate | No defect |
| WO-2026-11105 | TWA-MTR-1456 | Northgate | FC-120 |
| WO-2026-11118 | TWA-TRT-9282 | Riverside | No defect |
| WO-2026-11131 | TWA-RES-8411 | Kellen Ridge | No defect |
| WO-2026-11144 | TWA-MTR-9572 | Ashby | No defect |
| WO-2026-11157 | TWA-MTR-8332 | Riverside | No defect |
| WO-2026-11170 | TWA-TRT-7428 | Kellen Ridge | No defect |
| WO-2026-11183 | TWA-VLV-4942 | Kellen Ridge | No defect |
| WO-2026-11196 | TWA-PMP-5960 | Northgate | No defect |
| WO-2026-11209 | TWA-PMP-6999 | Riverside | FC-580 |
| WO-2026-11222 | TWA-VLV-8663 | Riverside | No defect |
| WO-2026-11235 | TWA-RES-7525 | Kellen Ridge | No defect |
| WO-2026-11248 | TWA-PMP-4665 | Riverside | FC-580 |
| WO-2026-11261 | TWA-RES-9447 | Kellen Ridge | FC-110 |
| WO-2026-11274 | TWA-VLV-4207 | Ashby | FC-110 |
| WO-2026-11287 | TWA-VLV-6995 | Northgate | No defect |
| WO-2026-11300 | TWA-VLV-8514 | Kellen Ridge | FC-230 |
| WO-2026-11313 | TWA-RES-7297 | Ashby | No defect |
| WO-2026-11326 | TWA-MTR-5840 | Northgate | No defect |
| WO-2026-11339 | TWA-PMP-2716 | Northgate | No defect |
| WO-2026-11352 | TWA-VLV-1648 | Riverside | No defect |
| WO-2026-11365 | TWA-VLV-7918 | Ashby | No defect |
| WO-2026-11378 | TWA-TRT-9791 | Kellen Ridge | No defect |
| WO-2026-11391 | TWA-RES-2465 | Ashby | No defect |
| WO-2026-11404 | TWA-PMP-7968 | Northgate | No defect |
| WO-2026-11417 | TWA-VLV-2451 | Ashby | No defect |
| WO-2026-11430 | TWA-PMP-4643 | Northgate | No defect |
| WO-2026-11443 | TWA-VLV-8434 | Northgate | No defect |
| WO-2026-11456 | TWA-VLV-7844 | Ashby | FC-230 |
| WO-2026-11469 | TWA-MTR-1707 | Riverside | No defect |
| WO-2026-11482 | TWA-PMP-5290 | Northgate | No defect |
| WO-2026-11495 | TWA-PMP-6111 | Ashby | No defect |
| WO-2026-11508 | TWA-MTR-5750 | Kellen Ridge | No defect |
| WO-2026-11521 | TWA-MTR-3914 | Ashby | FC-580 |
| WO-2026-11534 | TWA-VLV-5103 | Northgate | No defect |
| WO-2026-11547 | TWA-PMP-9284 | Riverside | No defect |
| WO-2026-11560 | TWA-MTR-5025 | Kellen Ridge | FC-120 |
| WO-2026-11573 | TWA-PMP-8080 | Kellen Ridge | FC-580 |
| WO-2026-11586 | TWA-MTR-9301 | Ashby | FC-110 |
| WO-2026-11599 | TWA-RES-4761 | Ashby | No defect |
| WO-2026-11612 | TWA-PMP-3289 | Kellen Ridge | FC-580 |
| WO-2026-11625 | TWA-VLV-3126 | Northgate | No defect |
| WO-2026-11638 | TWA-PMP-5187 | Kellen Ridge | FC-580 |
| WO-2026-11651 | TWA-PMP-2384 | Kellen Ridge | No defect |
| WO-2026-11664 | TWA-MTR-5619 | Riverside | FC-580 |
| WO-2026-11677 | TWA-RES-1741 | Kellen Ridge | No defect |
| WO-2026-11690 | TWA-PMP-5407 | Kellen Ridge | No defect |
| WO-2026-11703 | TWA-PMP-6966 | Ashby | No defect |
| WO-2026-11716 | TWA-MTR-5005 | Northgate | No defect |
| WO-2026-11729 | TWA-VLV-6842 | Riverside | No defect |
| WO-2026-11742 | TWA-PMP-7252 | Northgate | No defect |
| WO-2026-11755 | TWA-TRT-9237 | Riverside | No defect |
| WO-2026-11768 | TWA-PMP-1081 | Northgate | FC-230 |
| WO-2026-11781 | TWA-VLV-3357 | Kellen Ridge | No defect |
| WO-2026-11794 | TWA-MTR-7454 | Northgate | No defect |
| WO-2026-11807 | TWA-VLV-4814 | Northgate | No defect |
| WO-2026-11820 | TWA-MTR-3543 | Kellen Ridge | FC-230 |
| WO-2026-11833 | TWA-VLV-3448 | Ashby | FC-120 |
| WO-2026-11846 | TWA-RES-3371 | Northgate | No defect |
| WO-2026-11859 | TWA-RES-8032 | Riverside | FC-230 |
| WO-2026-11872 | TWA-MTR-1263 | Riverside | FC-230 |
| WO-2026-11885 | TWA-PMP-1685 | Riverside | No defect |
| WO-2026-11898 | TWA-RES-2718 | Kellen Ridge | No defect |
| WO-2026-11911 | TWA-TRT-1831 | Northgate | FC-230 |
| WO-2026-11924 | TWA-RES-5006 | Kellen Ridge | FC-230 |
| WO-2026-11937 | TWA-VLV-8486 | Northgate | No defect |
| WO-2026-11950 | TWA-RES-9768 | Northgate | FC-230 |
| WO-2026-11963 | TWA-RES-2082 | Kellen Ridge | FC-230 |
| WO-2026-11976 | TWA-VLV-5350 | Riverside | No defect |
| WO-2026-11989 | TWA-RES-4780 | Kellen Ridge | No defect |
| WO-2026-12002 | TWA-TRT-2257 | Kellen Ridge | FC-110 |
| WO-2026-12015 | TWA-RES-1765 | Riverside | No defect |
| WO-2026-12028 | TWA-PMP-3415 | Ashby | No defect |
| WO-2026-12041 | TWA-VLV-5987 | Riverside | FC-580 |
| WO-2026-12054 | TWA-PMP-1993 | Kellen Ridge | FC-120 |
| WO-2026-12067 | TWA-VLV-2630 | Riverside | FC-580 |
| WO-2026-12080 | TWA-RES-5765 | Ashby | FC-120 |
| WO-2026-12093 | TWA-TRT-8640 | Northgate | FC-120 |
| WO-2026-12106 | TWA-MTR-6106 | Northgate | No defect |
| WO-2026-12119 | TWA-TRT-5744 | Kellen Ridge | No defect |
| WO-2026-12132 | TWA-PMP-8363 | Ashby | FC-230 |
| WO-2026-12145 | TWA-TRT-4452 | Northgate | No defect |
| WO-2026-12158 | TWA-MTR-3322 | Ashby | No defect |
| WO-2026-12171 | TWA-VLV-9335 | Ashby | No defect |
| WO-2026-12184 | TWA-PMP-4790 | Kellen Ridge | No defect |
| WO-2026-12197 | TWA-TRT-1406 | Riverside | FC-110 |
| WO-2026-12210 | TWA-PMP-8385 | Kellen Ridge | FC-120 |
| WO-2026-12223 | TWA-VLV-7818 | Ashby | No defect |
| WO-2026-12236 | TWA-TRT-2980 | Ashby | No defect |
| WO-2026-12249 | TWA-PMP-6542 | Kellen Ridge | No defect |
| WO-2026-12262 | TWA-PMP-1192 | Ashby | No defect |
| WO-2026-12275 | TWA-VLV-2064 | Kellen Ridge | No defect |
| WO-2026-12288 | TWA-TRT-2251 | Ashby | FC-470 |
| WO-2026-12301 | TWA-TRT-1790 | Ashby | No defect |
| WO-2026-12314 | TWA-PMP-5679 | Riverside | No defect |
| WO-2026-12327 | TWA-PMP-8147 | Ashby | No defect |
| WO-2026-12340 | TWA-PMP-8008 | Northgate | No defect |
