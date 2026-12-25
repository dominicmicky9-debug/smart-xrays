# Smart X-RAYS Version 7.0.1 (HIWIN / Smart HI7 Radiology Module)

ระบบงานรังสีวิทยา (**Radiology Information System - RIS**) สำหรับโรงพยาบาลที่ใช้ระบบ **HIWIN / Smart HI7** พัฒนาด้วย C# (.NET Framework 4.x WinForms) เพื่อทดแทนและยกระดับโมดูล X-Ray เดิม (FoxPro-9) ให้รวดเร็ว น้ำหนักเบา ใช้งานผ่านคีย์บอร์ดได้เต็มรูปแบบ และรองรับการสแกน QR Code จากใบคิวผู้ป่วยได้ทันที

---

## ความสามารถหลัก (Key Features - ภาษาไทย)

- **คิวรอตรวจ OPD & IPD รวมในหน้าเดียว**: แสดงรายการส่งตรวจเรียงตามเวลาแพทย์สั่ง แยกสี OPD/IPD ชัดเจน พร้อมรีเฟรชอัตโนมัติ (5 / 10 / 15 วินาที)
- **รองรับเครื่องอ่าน QR Code (เช่น Zebra DS2208)**: สแกนใบคิวเพื่อดึง HN เข้าหน้าบันทึก/ดูประวัติ/พิมพ์สติ๊กเกอร์ได้ทันที (รองรับทั้งแป้นพิมพ์ EN และ TH Kedmanee โดยไม่แสดง Tag รกหน้าจอ)
- **คีย์บอร์ดเวิร์กโฟลว์รวดเร็วสไตล์ FoxPro-9**:
  - ในหน้าลงทะเบียนและบันทึกจำนวนภาพดี–ภาพเสีย สามารถใช้ **Arrow Key (`↑` `↓` `←` `→`)** หรือกด **`Enter`** ไล่จากตารางรายการตรวจไปยังช่องจำนวนแผ่นดี–แผ่นเสียจนถึงปุ่มบันทึกได้ทันที (หาก VN นั้นยังมีรายการรอทำเหลืออยู่ ระบบจะเปิดฟอร์มต่อให้อัตโนมัติจนครบทุกรายการ)
- **เชื่อมต่อ PACS Broker & PACS Image Server**:
  - ส่งข้อมูล Worklist เข้าสู่ระบบ PACS Broker อัตโนมัติ พร้อมแสดงสถานะการเชื่อมต่อ Drive (`Success / Failed`)
  - ซิงค์ข้อมูลเวลาการส่งภาพจาก PACS Server เพื่อใช้คำนวณ Turnaround Time (สำหรับ Admin)
  - เปิดดูภาพเอกซเรย์บน PACS Image Viewer ได้ทันทีด้วยปุ่ม **`[F11] SHOW IMAGE X-Ray`** (รองรับหลายระบบ PACS เช่น INFINITT PACS)
- **ระบบแจ้งเตือนและคัดกรองผู้ป่วย**:
  - แจ้งเตือนผู้ป่วยวัณโรคอัตโนมัติ
  - บันทึกการคัดกรองการตั้งครรภ์ในหญิงวัยเจริญพันธุ์ (อายุ 12–50 ปี)
  - ออกเลข `XN` 8 หลักตามปี พ.ศ. อัตโนมัติ (ใช้เลข XN เดิมตลอดปีสำหรับผู้ป่วยคนเดิม)
- **คีย์ลัดครบครันในหน้าหลัก**:
  - `Ctrl+F1`: ข้อมูลทั่วไปผู้ป่วย + คัดลอกสรุป 4 บรรทัด (`Ctrl+F2`)
  - `F1`: ประวัติเอกซเรย์เก่า + บันทึกผลอ่านฟิล์ม (`F5`) + เปิดภาพ PACS (`F11`)
  - `F2`: ดูประวัติเก่าผู้ป่วย (ทั้งส่วน OPD และ IPD: ซักประวัติ / Vital Sign / DX / หัตถการ / ยา / LAB / การส่งต่อ) พร้อมปิดล็อครหัสวินิจฉัยปกปิด
  - `F3`: ดูผลแล็บเก่าแบบรวมฟอร์ม พร้อมปิดล็อคผลแล็บปกปิดสำหรับผู้ที่ไม่มีสิทธิ์
  - `INS`: เพิ่มรายการเอกซเรย์เข้าลิสต์
  - `F6`: พิมพ์สติ๊กเกอร์ / `F8`: ลบรายการรอทำพร้อมบันทึกเหตุผล / `F9`: รายชื่อผู้มาเอกซเรย์วันนี้ (ส่งออก XLSX)
- **ระบบรายงานวิเคราะห์ครบวงจร (พร้อมกราฟ KPI และส่งออก XLSX / PDF ใส่หัวกระดาษชื่อและรหัสโรงพยาบาล)**:
  - รายงานผลงานตามท่า, การใช้ฟิล์ม, ผู้ป่วยนัด, รายได้ตามสิทธิ์, รายได้พึงรับตามปีงบประมาณ, Turnaround Time (แพทย์สั่ง–รับตรวจ, รับตรวจ–PACS, แพทย์สั่ง–PACS), ความหนาแน่นรายชั่วโมงวันนี้, ผลงานเจ้าหน้าที่ (Drill down), ผลงานรายเดือน, แยกคลินิกรายวัน, แยกตามส่วน (เวรเช้า/บ่าย/ดึก), การคัดกรองหญิงวัยเจริญพันธุ์
  - **รายงานคำนวณกรอบ FTE รังสีเทคนิค** (อ้างอิงเกณฑ์กระทรวงสาธารณสุข พร้อมส่งออก XLSX ตามแบบฟอร์มมาตรฐาน 5 ปี และหน้าตั้งค่าพารามิเตอร์/จับคู่รหัสรายการตรวจสำหรับ Admin)
  - **รายงาน Productivity ฝ่ายรังสีวิทยา** (วิเคราะห์ภาระงานในเวลาราชการ vs นอกเวลาราชการ เวรบ่าย–ดึก–วันหยุด พร้อมกราฟและส่งออก XLSX/PDF)
- **จัดการระบบ (Admin Only) & Auto-Update**:
  - ตั้งค่าระบบ (`F10`), จัดการรายการตรวจเอกซเรย์ (เพิ่ม/แก้ไข), ตั้งค่าพารามิเตอร์และจับคู่รหัส FTE สำหรับใช้งานได้กับทุกโรงพยาบาลที่ใช้ระบบ HI
  - ระบบตรวจสอบอัพเดทอัตโนมัติเมื่อเปิดโปรแกรมและทุกๆ 6 ชั่วโมง (วันละ 4 ครั้ง) พร้อมเมนู **ตรวจสอบอัพเดทโปรแกรม** ด้วยตนเอง

---

## Key Features (English)

- **Unified OPD/IPD Worklist**: Real-time pending X-Ray queue sorted by order time with color-coded OPD/IPD status and configurable auto-refresh.
- **Silent QR Code Integration**: Instant HN extraction from hospital queue QR tags (Zebra DS2208 compatible, auto-handles Thai Kedmanee layout).
- **Keyboard-First Registration Workflow**: Full Arrow-key (`↑` `↓` `←` `→`) and `Enter` navigation across exam selection, good/rejected film counters, and save confirmation; multi-order visits stay open seamlessly until all items are completed.
- **PACS Integration**:
  - Automated PACS Broker Worklist dispatch with live drive-status monitoring.
  - Background/manual PACS study timestamp sync for Turnaround Time analytics (Admin).
  - One-key PACS Image Viewer launch (`[F11] SHOW IMAGE X-Ray`) supporting configurable PACS URL templates.
- **Clinical Safety & Screening**: Automated TB alerts, pregnancy screening for females aged 12–50, confidential diagnosis/lab protection, and automatic 8-digit Buddhist-year `XN` assignment.
- **Comprehensive Reports & Workforce Analytics**: Interactive KPI dashboards, GDI+ charts, drill-down views, **Radiology FTE Framework**, and **Radiographer Productivity** reports with one-click **XLSX** and **PDF** export.
- **Lightweight & Self-Updating**: Single `.NET Framework 4.x` executable with background auto-update checks and manual update trigger.

---

## การติดตั้งและอัพเดทอัตโนมัติ (Installation & Auto-Update)

1. **ติดตั้งครั้งแรก**: รันไฟล์ติดตั้ง `SmartX-RAYS_HiWiN_V-7.0.1_Setup.exe` (ติดตั้งที่ `C:\Program Files\Smart X-RAYS\`)
2. **ตั้งค่าเบื้องต้น**: เข้าเมนู **จัดการระบบ → ตั้งค่าระบบ (F10)** เพื่อกำหนดการเชื่อมต่อเซิร์ฟเวอร์โรงพยาบาลและระบบ PACS
3. **การอัพเดทอัตโนมัติ**:
   - โปรแกรมจะตรวจสอบเวอร์ชันใหม่ให้อัตโนมัติตอนเปิดโปรแกรม และตรวจสอบซ้ำในพื้นหลังทุกๆ **6 ชั่วโมง (วันละ 4 ครั้ง)**
   - หากมีเวอร์ชันใหม่ จะแสดงแถบแจ้งเตือนสีส้มที่มุมขวาบนของหน้าหลัก หรือผู้ใช้สามารถกดตรวจสอบเองได้ตลอดเวลาที่เมนู **จัดการระบบ → ตรวจสอบอัพเดทโปรแกรม**
   - เมื่อยืนยันอัพเดท โปรแกรมจะดาวน์โหลดเฉพาะไฟล์โปรแกรมหลักมาแทนที่และรีสตาร์ทให้อัตโนมัติ โดย**ไม่ต้องติดตั้ง Setup ใหม่ทุกครั้ง**

---

## เอกสารเพิ่มเติม (Documentation)

- [HISTORY.md](HISTORY.md) — บันทึกประวัติการเพิ่มฟีเจอร์และรายงานใหม่ๆ
- [RELEASES.md](RELEASES.md) — บันทึกการเปลี่ยนแปลงแต่ละเวอร์ชัน (Release Notes)

---

## ผู้พัฒนา (Author)

- **Mr.Karun Bunkhrob** — Radiological Technologist @ TanSum Hospital (โรงพยาบาลตาลสุม จ.อุบลราชธานี)

## สัญญาอนุญาต (License)

เผยแพร่ภายใต้สัญญาอนุญาต **MIT License** — โรงพยาบาลและผู้พัฒนาสามารถนำไปใช้งานและปรับปรุงต่อได้ฟรี โดยคงเครดิตผู้พัฒนาไว้
