# Smart X-RAYS Version 7.0.0 (HIWIN / Smart HI7 Radiology Module)

ระบบงานรังสีวิทยา (**Radiology Information System - RIS**) สำหรับโรงพยาบาลที่ใช้ฐานข้อมูล **HIWIN / Smart HI7** พัฒนาด้วย C# (.NET Framework 4.x WinForms) เพื่อทดแทนและยกระดับโมดูล X-Ray เดิม (FoxPro-9) ให้รวดเร็ว น้ำหนักเบา รองรับคีย์ลัด (Hot Keys) และสแกน QR Code จากใบคิวผู้ป่วยได้ทันที

---

## ความสามารถหลัก (Key Features - ภาษาไทย)

- **คิวรอตรวจ OPD & IPD รวมในหน้าเดียว**: แสดงรายการส่งตรวจจาก `xryrqt` เรียงตามเวลาแพทย์สั่ง พร้อมแยกสี OPD/IPD และรีเฟรชอัตโนมัติ (5 / 10 / 15 วินาที)
- **รองรับเครื่องอ่าน QR Code (เช่น Zebra DS2208)**: สแกนใบคิวเพื่อดึง HN เข้าหน้าบันทึก/ดูประวัติ/พิมพ์สติ๊กเกอร์ได้ทันที (รองรับทั้งแป้นพิมพ์ EN และ TH Kedmanee โดยไม่แสดง Tag รกหน้าจอ)
- **เชื่อมต่อ PACS Broker & PACS Image Server**:
  - สร้างไฟล์ Worklist `.TXT` ส่งเข้า Share Drive (`X:\` / `Y:\`) อัตโนมัติ พร้อมตรวจจับสถานะ Map Drive (`Success / Failed`)
  - ดึงข้อมูลภาพจาก PACS Server (`tools/dcmtk/findscu.exe`) ลงตาราง `xray_pacs` อัตโนมัติและแบบ Manual
  - เปิดดูภาพเอกซเรย์บน PACS Web Viewer (`[F11] SHOW IMAGE X-Ray` รองรับ `pacstype` เช่น INFINITT PACS และปรับ Template เองได้)
- **ระบบแจ้งเตือนและคัดกรองผู้ป่วย**:
  - แจ้งเตือนผู้ป่วยวัณโรค (`registertb` / `statustb`)
  - บันทึกการคัดกรองการตั้งครรภ์ในหญิงวัยเจริญพันธุ์ 12–50 ปี (`xrynote.ncd_flg`)
  - สร้างเลข `XN` 8 หลักตามปี พ.ศ. อัตโนมัติ (ใช้ XN เดิมตลอดปีสำหรับ HN เดิม)
- **คีย์ลัดครบครันสไตล์ FoxPro-9**:
  - `Ctrl+F1`: ข้อมูลทั่วไปผู้ป่วย + คัดลอกสรุป 4 บรรทัด (`Ctrl+F2`)
  - `F1`: ประวัติเอกซเรย์เก่า + บันทึกผลอ่านฟิล์ม (`F5` -> `xryrgt.fread`) + เปิดภาพ (`F11`)
  - `F2`: ซักประวัติ / Vital Sign / DX / LAB / X-RAY / RX Visit ปัจจุบัน
  - `F3`: ดูผลแล็บเก่า
  - `INS`: เพิ่มรายการเอกซเรย์เข้าลิสต์
  - `F6`: พิมพ์สติ๊กเกอร์ / `F8`: ลบรายการรอทำ (บันทึกเหตุผลลง `xryremark`) / `F9`: รายชื่อผู้มาเอกซเรย์วันนี้ (ส่งออก XLSX)
- **ระบบรายงาน 14 รายงาน พร้อมกราฟ KPI และส่งออก XLSX / PDF**:
  - รายงานผลงานตามท่า, การใช้ฟิล์ม, ผู้ป่วยนัด, รายได้ตามสิทธิ์, Turnaround Time, ผลงานเจ้าหน้าที่ (Drill down), รายได้ตามปีงบประมาณ, เวลาแพทย์สั่ง-PACS, เวลารับเอกซเรย์-PACS, ผลงานรายเดือน, แยกคลินิกรายวัน, แยกตามส่วน (เช้า/บ่าย/ดึก), การคัดกรองหญิงวัยเจริญพันธุ์
- **จัดการระบบ (Admin Only)**: ตั้งค่าการเชื่อมต่อ, จัดการรายการตรวจตาราง `xray` (เพิ่ม/แก้ไข), และ **Auto-Update** อัตโนมัติผ่านอินเทอร์เน็ต/เซิร์ฟเวอร์โรงพยาบาล

---

## Key Features (English)

- **Unified OPD/IPD Worklist**: Real-time pending X-Ray queue (`xryrqt`) with configurable auto-refresh and keyboard-first navigation.
- **Silent QR Code Integration**: Instant HN extraction from hospital queue QR tags (Zebra DS2208 compatible, auto-handles Thai Kedmanee layout).
- **PACS Integration**:
  - Automatic `.TXT` worklist generation to mapped PACS Broker Drive (`X:\` / `Y:\`) with live drive-status monitoring.
  - DICOM C-FIND sync (`dcmtk`) to `xray_pacs` for turnaround-time analytics.
  - Direct PACS Image Viewer launch (`[F11] SHOW IMAGE X-Ray`) configurable via `hi.setup` (`pacstype`).
- **Clinical Safety & Screening**: TB surveillance alerts, pregnancy screening for females aged 12–50 (`xrynote`), and automatic 8-digit Buddhist-year `XN` assignment.
- **14 Built-in Reports**: Interactive KPI cards, GDI+ charts, drill-down views, and one-click **XLSX** & **PDF** export.
- **Lightweight & Self-Updating**: Single `.NET Framework 4.x` executable (`HiwinXray.exe`) with background `version.json` auto-updater.

---

## การติดตั้งและอัพเดทอัตโนมัติ (Installation & Auto-Update)

1. ติดตั้งครั้งแรกด้วยไฟล์ `SmartX-RAYS_HiWiN_V-7.0.0_Setup.exe` (ติดตั้งที่ `C:\Program Files\Smart X-RAYS\`)
2. ตั้งค่าการเชื่อมต่อ PHP API (`csv.php` / `gen.php`), Drive PACS และ `URL อัพเดท (version.json)` ในเมนู **จัดการระบบ → ตั้งค่าระบบ (F10)**
3. สำหรับการอัพเดทในอนาคต ระบบจะตรวจสอบ `version.json` ทุก 15 นาที และดาวน์โหลดเฉพาะ `HiwinXray.exe` มาอัพเดทให้อัตโนมัติ

---

## ผู้พัฒนา (Author)

- **Mr.Karun Bunkhrob** — Radiological Technologist @ TanSum Hospital (โรงพยาบาลตาลสุม จ.อุบลราชธานี)

## สัญญาอนุญาต (License)

เผยแพร่ภายใต้สัญญาอนุญาต **MIT License** — โรงพยาบาลและผู้พัฒนาสามารถนำไปใช้งานและปรับปรุงต่อได้ฟรี โดยคงเครดิตผู้พัฒนาไว้
