using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace HiwinXray
{
    public class XrayProductivityReportForm : Form
    {
        private readonly HiApiClient _api;
        private readonly UserSession _user;
        private readonly AppConfig _config;

        private string _shiftFilter = "all";
        private readonly Dictionary<string, Button> _shiftBtns = new Dictionary<string, Button>();

        private RadioButton rdoFy, rdoRange;
        private ComboBox cboFy, cboMethod;
        private Button btnPrevFy, btnNextFy;
        private Label lblStart, lblEnd, lblStdMin, lblShiftCompare;
        private DateTimePicker dtpStart, dtpEnd;
        private NumericUpDown nudActualFte, nudStdMinutes, nudNcPct;
        private CheckBox chkSaveDefault;

        private ReportChartPanel chartPanel;
        private TabControl tabs;
        private DataGridView gridMonthly, gridFiscal;
        private DataTable _dtMonthly, _dtFiscal;
        private XrayProductivityResult _lastResult;
        private string _lastPeriodTitle = "";

        public XrayProductivityReportForm(HiApiClient api, UserSession user, AppConfig config)
        {
            _api = api;
            _user = user;
            _config = config;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Text = "รายงาน Productivity ฝ่ายรังสี (คำนวณ Productivity นักรังสีการแพทย์) - Smart X-RAYS";
            Icon = UiHelper.AppIcon;
            Size = new Size(1460, 860);
            MinimumSize = new Size(1180, 700);
            StartPosition = FormStartPosition.CenterParent;
            WindowState = FormWindowState.Maximized;
            BackColor = UiHelper.BgSoft;
            Font = new Font("Tahoma", 9.5f);
            KeyPreview = true;
            KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) Close(); };

            // Top Panel (3 compact rows: Title+Exports, Shift Filter Buttons, Parameters)
            var top = new Panel { Dock = DockStyle.Top, Height = 128, BackColor = Color.White, Padding = new Padding(12, 6, 12, 6) };

            top.Controls.Add(new Label
            {
                Text = "คำนวณ Productivity นักรังสีการแพทย์ (แนวทางที่ 1: 1 FTE = 140 ชม./เดือน | เกณฑ์ 85 - 110%)",
                Location = new Point(12, 8),
                Size = new Size(820, 24),
                ForeColor = Color.FromArgb(67, 56, 202),
                Font = new Font("Tahoma", 11.5f, FontStyle.Bold)
            });

            var btnFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                Width = 440,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                Padding = new Padding(0, 2, 4, 0),
                BackColor = Color.White
            };

            var btnFte = UiHelper.CreateFlatButton("ดูกรอบ FTE", UiHelper.PrimaryBlue, Color.White, 115, 30, "users");
            btnFte.Margin = new Padding(6, 0, 0, 0);
            btnFte.Click += (s, e) =>
            {
                using (var f = new XrayFteReportForm(_api, _user, _config)) f.ShowDialog(this);
            };
            btnFlow.Controls.Add(btnFte);

            var btnPdf = UiHelper.CreateFlatButton("ส่งออก PDF", Color.FromArgb(220, 38, 38), Color.White, 115, 30, "pdf");
            btnPdf.Margin = new Padding(6, 0, 0, 0);
            btnPdf.Click += (s, e) => ExportPdf();
            btnFlow.Controls.Add(btnPdf);

            var btnXlsx = UiHelper.CreateFlatButton("ส่งออก XLSX", UiHelper.SuccessGreen, Color.White, 130, 30, "excel");
            btnXlsx.Margin = new Padding(6, 0, 0, 0);
            btnXlsx.Click += (s, e) => ExportXlsx();
            btnFlow.Controls.Add(btnXlsx);
            top.Controls.Add(btnFlow);

            // Row 2: Shift Filter Buttons
            top.Controls.Add(new Label
            {
                Text = "ช่วงเวลาขึ้นเวร:",
                Location = new Point(12, 42),
                Size = new Size(105, 22),
                ForeColor = UiHelper.NavyHeader,
                Font = new Font("Tahoma", 9f, FontStyle.Bold)
            });

            var shiftDefs = new[]
            {
                Tuple.Create("all", "ทุกช่วงเวลา", 102),
                Tuple.Create("in_hours", "ในเวลาราชการ", 118),
                Tuple.Create("out_hours", "นอกเวลาทั้งหมด", 122),
                Tuple.Create("evening", "เวรบ่าย (16:30-24)", 130),
                Tuple.Create("night", "เวรดึก (00-08:30)", 128),
                Tuple.Create("weekend", "วันหยุด ส.-อา.", 116)
            };
            int sx = 120;
            foreach (var sd in shiftDefs)
            {
                string key = sd.Item1;
                var b = UiHelper.CreateFlatButton(sd.Item2, Color.White, UiHelper.NavyHeader, sd.Item3, 26);
                b.Location = new Point(sx, 39);
                b.Font = new Font("Tahoma", 8.5f, FontStyle.Bold);
                b.FlatAppearance.BorderSize = 1;
                b.FlatAppearance.BorderColor = Color.FromArgb(190, 204, 220);
                b.Click += (s, e) => { _shiftFilter = key; UpdateShiftButtonStyles(); RunReport(); };
                top.Controls.Add(b);
                _shiftBtns[key] = b;
                sx += sd.Item3 + 6;
            }
            UpdateShiftButtonStyles();

            // Row 3: Fiscal Year / Date Range + Parameters
            int fyNow = (DateTime.Today.Month >= 10 ? DateTime.Today.Year + 1 : DateTime.Today.Year) + 543;
            rdoFy = new RadioButton { Text = "ปีงบ", Location = new Point(12, 76), Size = new Size(56, 22), Checked = true, Font = new Font("Tahoma", 9f, FontStyle.Bold), ForeColor = UiHelper.NavyHeader };
            rdoRange = new RadioButton { Text = "ช่วงวันที่", Location = new Point(70, 76), Size = new Size(76, 22), Font = new Font("Tahoma", 9f, FontStyle.Bold), ForeColor = UiHelper.NavyHeader };
            rdoFy.CheckedChanged += (s, e) => { if (rdoFy.Checked) { UpdateModeVisibility(); RunReport(); } };
            rdoRange.CheckedChanged += (s, e) => { if (rdoRange.Checked) UpdateModeVisibility(); };
            top.Controls.Add(rdoFy);
            top.Controls.Add(rdoRange);

            btnPrevFy = UiHelper.CreateFlatButton("<", Color.White, UiHelper.NavyHeader, 30, 25);
            btnPrevFy.Location = new Point(150, 74);
            btnPrevFy.FlatAppearance.BorderSize = 1;
            btnPrevFy.FlatAppearance.BorderColor = Color.FromArgb(190, 204, 220);
            btnPrevFy.Click += (s, e) => { if (cboFy.SelectedIndex + 1 < cboFy.Items.Count) cboFy.SelectedIndex++; };
            top.Controls.Add(btnPrevFy);

            cboFy = new ComboBox { Location = new Point(184, 74), Size = new Size(92, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            for (int y = fyNow + 1; y >= 2560; y--) cboFy.Items.Add("พ.ศ. " + y);
            cboFy.SelectedIndex = 1;
            cboFy.SelectedIndexChanged += (s, e) => { if (rdoFy.Checked) RunReport(); };
            top.Controls.Add(cboFy);

            btnNextFy = UiHelper.CreateFlatButton(">", Color.White, UiHelper.NavyHeader, 30, 25);
            btnNextFy.Location = new Point(280, 74);
            btnNextFy.FlatAppearance.BorderSize = 1;
            btnNextFy.FlatAppearance.BorderColor = Color.FromArgb(190, 204, 220);
            btnNextFy.Click += (s, e) => { if (cboFy.SelectedIndex > 0) cboFy.SelectedIndex--; };
            top.Controls.Add(btnNextFy);

            lblStart = new Label { Text = "ตั้งแต่:", Location = new Point(150, 78), Size = new Size(44, 20), Visible = false };
            dtpStart = new DateTimePicker { Location = new Point(194, 74), Size = new Size(106, 25), Format = DateTimePickerFormat.Short, Value = new DateTime(DateTime.Today.Year, 1, 1), Visible = false };
            lblEnd = new Label { Text = "ถึง:", Location = new Point(304, 78), Size = new Size(24, 20), Visible = false };
            dtpEnd = new DateTimePicker { Location = new Point(328, 74), Size = new Size(106, 25), Format = DateTimePickerFormat.Short, Value = DateTime.Today, Visible = false };
            top.Controls.Add(lblStart); top.Controls.Add(dtpStart); top.Controls.Add(lblEnd); top.Controls.Add(dtpEnd);

            var ps = XrayProductivityService.LoadSettings(_api);

            top.Controls.Add(new Label { Text = "FTE จริง:", Location = new Point(442, 78), Size = new Size(56, 20), Font = new Font("Tahoma", 9f, FontStyle.Bold) });
            nudActualFte = new NumericUpDown { Location = new Point(498, 74), Size = new Size(58, 25), Minimum = 0.5m, Maximum = 50m, DecimalPlaces = 1, Increment = 0.5m, Value = (decimal)ps["xray_prod_actual_fte"] };
            top.Controls.Add(nudActualFte);

            top.Controls.Add(new Label { Text = "วิธีคิด:", Location = new Point(564, 78), Size = new Size(46, 20), Font = new Font("Tahoma", 9f, FontStyle.Bold) });
            cboMethod = new ComboBox { Location = new Point(610, 74), Size = new Size(220, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cboMethod.Items.AddRange(new object[] { "ตามเกณฑ์ FTE สธ. (แยกรายรหัส)", "วิธีอย่างง่าย (เวลามาตรฐาน/เคส)" });
            cboMethod.SelectedIndex = 0;
            cboMethod.SelectedIndexChanged += (s, e) =>
            {
                bool simple = cboMethod.SelectedIndex == 1;
                lblStdMin.Visible = simple;
                nudStdMinutes.Visible = simple;
            };
            top.Controls.Add(cboMethod);

            lblStdMin = new Label { Text = "นาที/เคส:", Location = new Point(836, 78), Size = new Size(60, 20), Visible = false };
            nudStdMinutes = new NumericUpDown { Location = new Point(896, 74), Size = new Size(54, 25), Minimum = 1, Maximum = 120, Value = (decimal)ps["xray_prod_std_minutes"], Visible = false };
            top.Controls.Add(lblStdMin);
            top.Controls.Add(nudStdMinutes);

            top.Controls.Add(new Label { Text = "Non-clin (%):", Location = new Point(956, 78), Size = new Size(82, 20), Font = new Font("Tahoma", 9f, FontStyle.Bold) });
            nudNcPct = new NumericUpDown { Location = new Point(1038, 74), Size = new Size(54, 25), Minimum = 0, Maximum = 50, DecimalPlaces = 1, Value = (decimal)ps["xray_prod_nonclinical_pct"] };
            top.Controls.Add(nudNcPct);

            var btnCalc = UiHelper.CreateFlatButton("คำนวณ", Color.FromArgb(67, 56, 202), Color.White, 84, 27, "search");
            btnCalc.Location = new Point(1100, 73);
            btnCalc.Click += (s, e) => RunReport();
            top.Controls.Add(btnCalc);

            if (_user != null && _user.IsAdmin)
            {
                chkSaveDefault = new CheckBox { Text = "บันทึกค่าเริ่มต้น (Admin)", Location = new Point(1190, 76), Size = new Size(168, 22), ForeColor = UiHelper.NavyHeader };
                top.Controls.Add(chkSaveDefault);
            }

            // In-Hours vs Out-Hours Comparison Banner
            lblShiftCompare = new Label
            {
                Dock = DockStyle.Top,
                Height = 30,
                BackColor = Color.FromArgb(238, 242, 255),
                ForeColor = Color.FromArgb(49, 46, 129),
                Font = new Font("Tahoma", 9.5f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(12, 0, 12, 0)
            };

            // Chart + KPI Cards
            chartPanel = new ReportChartPanel { Dock = DockStyle.Top, Height = 290 };

            // Tabs
            tabs = new TabControl { Dock = DockStyle.Fill, Font = new Font("Tahoma", 9.5f, FontStyle.Bold) };
            gridMonthly = CreateStyledGrid();
            gridMonthly.CellFormatting += Grid_CellFormatting;
            gridFiscal = CreateStyledGrid();
            gridFiscal.CellFormatting += Grid_CellFormatting;

            var tp1 = new TabPage("1. Productivity และสถิติแยกเวรรายเดือน") { BackColor = Color.White, Padding = new Padding(4) };
            tp1.Controls.Add(gridMonthly);
            var tp2 = new TabPage("2. สรุปรายปีงบประมาณ") { BackColor = Color.White, Padding = new Padding(4) };
            tp2.Controls.Add(gridFiscal);
            tabs.TabPages.Add(tp1);
            tabs.TabPages.Add(tp2);

            // Bottom Bar
            var bottom = new Panel { Dock = DockStyle.Bottom, Height = 42, BackColor = Color.FromArgb(240, 243, 247), Padding = new Padding(10, 6, 10, 6) };
            bottom.Controls.Add(new Label
            {
                Text = "เกณฑ์แปลผล Productivity: < 85% ต่ำกว่าเกณฑ์ (อัตรากำลังเกินภาระงาน) | 85 - 110% เหมาะสม (สมดุล) | > 110% สูงกว่าเกณฑ์ (ภาระงานล้นมือ)",
                Dock = DockStyle.Fill,
                ForeColor = Color.FromArgb(71, 85, 105),
                Font = new Font("Tahoma", 8.5f),
                TextAlign = ContentAlignment.MiddleLeft
            });
            var btnClose = UiHelper.CreateFlatButton("ปิด (ESC)", UiHelper.SlateHeader, Color.White, 110, 30);
            btnClose.Dock = DockStyle.Right;
            btnClose.Click += (s, e) => Close();
            bottom.Controls.Add(btnClose);

            Controls.Add(tabs);
            Controls.Add(chartPanel);
            Controls.Add(lblShiftCompare);
            Controls.Add(top);
            Controls.Add(bottom);

            Shown += (s, e) => RunReport();
        }

        private static DataGridView CreateStyledGrid()
        {
            var g = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            UiHelper.StyleGrid(g);
            return g;
        }

        private void UpdateShiftButtonStyles()
        {
            foreach (var kv in _shiftBtns)
            {
                bool active = kv.Key == _shiftFilter;
                kv.Value.BackColor = active ? Color.FromArgb(67, 56, 202) : Color.White;
                kv.Value.ForeColor = active ? Color.White : UiHelper.NavyHeader;
            }
        }

        private void UpdateModeVisibility()
        {
            bool fy = rdoFy.Checked;
            btnPrevFy.Visible = fy;
            cboFy.Visible = fy;
            btnNextFy.Visible = fy;
            lblStart.Visible = !fy;
            dtpStart.Visible = !fy;
            lblEnd.Visible = !fy;
            dtpEnd.Visible = !fy;
        }

        private void RunReport()
        {
            try
            {
                DateTime startDate, endDate;
                if (rdoFy.Checked)
                {
                    int fyTh = 2569;
                    string sel = Convert.ToString(cboFy.SelectedItem ?? "").Replace("พ.ศ.", "").Trim();
                    int.TryParse(sel, out fyTh);
                    int fyCe = fyTh - 543;
                    startDate = new DateTime(fyCe - 1, 10, 1);
                    endDate = new DateTime(fyCe, 9, 30);
                    _lastPeriodTitle = string.Format("ปีงบประมาณ {0} (ต.ค. {1} - ก.ย. {0})", fyTh, fyTh - 1);
                }
                else
                {
                    startDate = dtpStart.Value.Date;
                    endDate = dtpEnd.Value.Date;
                    if (endDate < startDate) endDate = startDate;
                    _lastPeriodTitle = string.Format("ช่วงวันที่ {0:dd/MM/yyyy} - {1:dd/MM/yyyy}", startDate, endDate);
                }

                string method = cboMethod.SelectedIndex == 1 ? "simple" : "moph";
                double actualFte = (double)nudActualFte.Value;
                double stdMin = (double)nudStdMinutes.Value;
                double ncPct = (double)nudNcPct.Value;

                if (chkSaveDefault != null && chkSaveDefault.Checked && _user != null && _user.IsAdmin)
                {
                    XrayProductivityService.SaveSettings(_api, actualFte, stdMin, ncPct);
                    chkSaveDefault.Checked = false;
                }

                _lastResult = XrayProductivityService.Calculate(_api, startDate, endDate, method, _shiftFilter, actualFte, stdMin, ncPct);
                BindResult(_lastResult);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "คำนวณ Productivity ไม่สำเร็จ: " + ex.Message, "ผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BindResult(XrayProductivityResult res)
        {
            lblShiftCompare.Text = string.Format(
                "ในเวลาราชการ (จ.-ศ. 08:30-16:30 น.): {0:N0} เคส ({1:0.0}%) | ภาระงาน {2:N1} ชม. | Prod {3:0.0}%     ||     นอกเวลาราชการ (บ่าย {4:N0} + ดึก {5:N0} + วันหยุด {6:N0}): {7:N0} เคส ({8:0.0}%) | ภาระงาน {9:N1} ชม. | Prod {10:0.0}%",
                res.InRecords, res.InCasePct, res.InWorkloadHours, res.InProductivity,
                res.EveningRecords, res.NightRecords, res.WeekendRecords,
                res.OutRecords, res.OutCasePct, res.OutWorkloadHours, res.OutProductivity);

            var kpis = new List<KpiCardData>
            {
                new KpiCardData
                {
                    Title = "Productivity รวม (" + XrayProductivityService.GetShiftLabel(res.ShiftFilter) + ")",
                    Value = string.Format("{0:0.00}%", res.OverallPct),
                    SubText = res.OverallStatusLabel,
                    ColorStart = res.OverallStatusKey == "ok" ? Color.FromArgb(5, 150, 105) : (res.OverallStatusKey == "high" ? Color.FromArgb(220, 38, 38) : Color.FromArgb(2, 132, 199)),
                    ColorEnd = res.OverallStatusKey == "ok" ? Color.FromArgb(16, 185, 129) : (res.OverallStatusKey == "high" ? Color.FromArgb(185, 28, 28) : Color.FromArgb(3, 105, 161))
                },
                new KpiCardData
                {
                    Title = "ภาระงานรวม (Workload)",
                    Value = string.Format("{0:N1} ชม.", res.TotalWorkloadHours),
                    SubText = string.Format("หลัก {0:N1} + สนับสนุน {1:N1} ชม.", res.TotalCoreHours, res.TotalNcHours),
                    ColorStart = Color.FromArgb(79, 70, 229),
                    ColorEnd = Color.FromArgb(109, 40, 217)
                },
                new KpiCardData
                {
                    Title = "เวลาทำงานที่มี (Capacity)",
                    Value = string.Format("{0:N0} ชม.", res.TotalCapacityHours),
                    SubText = string.Format("{0:0.#} FTE x {1:0.#} ชม. x {2} เดือน", res.ActualFte, res.HoursPerMonth, res.Months.Count),
                    ColorStart = Color.FromArgb(13, 148, 136),
                    ColorEnd = Color.FromArgb(15, 118, 110)
                },
                new KpiCardData
                {
                    Title = "FTE ที่ควรมี (100%)",
                    Value = string.Format("{0:0.00} คน", res.RequiredFte),
                    SubText = string.Format("สูงสุด {0:0.0}% ({1})", res.MaxPct, res.MaxMonthLabel),
                    ColorStart = Color.FromArgb(245, 158, 11),
                    ColorEnd = Color.FromArgb(217, 119, 6)
                }
            };

            var pts = new List<ChartPointData>();
            foreach (var m in res.Months)
            {
                Color? barCol = null;
                if (m.StatusKey == "ok") barCol = Color.FromArgb(16, 185, 129);
                else if (m.StatusKey == "high") barCol = Color.FromArgb(239, 68, 68);
                else if (m.StatusKey == "low") barCol = Color.FromArgb(56, 189, 248);

                pts.Add(new ChartPointData
                {
                    Label = m.ShortLabel,
                    Value1 = Math.Round(m.WorkloadHours, 1),
                    TrendValue = Math.Round(m.Productivity, 2),
                    CustomBarColor = barCol
                });
            }

            chartPanel.SetData(
                "กราฟ Productivity (%) และภาระงานรวมรายเดือน — " + _lastPeriodTitle,
                kpis, pts,
                "ภาระงานรวม (ชม.)", Color.FromArgb(79, 70, 229),
                null, null,
                "Productivity (%)", Color.FromArgb(245, 158, 11),
                res.TargetLow, string.Format("เกณฑ์ {0:0.#}%", res.TargetLow),
                "#,##0.0");

            // Tab 1: Monthly Table
            _dtMonthly = new DataTable();
            _dtMonthly.Columns.Add("#", typeof(string));
            _dtMonthly.Columns.Add("เดือน/ปี", typeof(string));
            _dtMonthly.Columns.Add("เคสรวม", typeof(string));
            _dtMonthly.Columns.Add("ในเวลา", typeof(string));
            _dtMonthly.Columns.Add("นอกเวลา", typeof(string));
            _dtMonthly.Columns.Add("Exposure", typeof(string));
            _dtMonthly.Columns.Add("ผู้รับบริการ (VN)", typeof(string));
            _dtMonthly.Columns.Add("ภาระงานหลัก (ชม.)", typeof(string));
            _dtMonthly.Columns.Add("สนับสนุน (ชม.)", typeof(string));
            _dtMonthly.Columns.Add("ภาระงานรวม (ชม.)", typeof(string));
            _dtMonthly.Columns.Add("FTE จริง", typeof(string));
            _dtMonthly.Columns.Add("เวลาที่มี (ชม.)", typeof(string));
            _dtMonthly.Columns.Add("Productivity (%)", typeof(string));
            _dtMonthly.Columns.Add("แปลผล", typeof(string));

            for (int i = 0; i < res.Months.Count; i++)
            {
                var m = res.Months[i];
                _dtMonthly.Rows.Add(
                    (i + 1).ToString(),
                    m.Label,
                    m.Records.ToString("N0"),
                    m.InRecords.ToString("N0"),
                    m.OutRecords.ToString("N0"),
                    m.Exposures.ToString("N0"),
                    m.Visits.ToString("N0"),
                    m.CoreHours.ToString("N2"),
                    m.NcHours.ToString("N2"),
                    m.WorkloadHours.ToString("N2"),
                    res.ActualFte.ToString("0.0"),
                    m.CapacityHours.ToString("N0"),
                    m.Productivity.ToString("0.00") + "%",
                    m.StatusLabel);
            }
            _dtMonthly.Rows.Add(
                "รวม",
                "รวมทั้งสิ้น",
                res.TotalRecords.ToString("N0"),
                res.InRecords.ToString("N0"),
                res.OutRecords.ToString("N0"),
                res.TotalExposures.ToString("N0"),
                res.TotalVisits.ToString("N0"),
                res.TotalCoreHours.ToString("N2"),
                res.TotalNcHours.ToString("N2"),
                res.TotalWorkloadHours.ToString("N2"),
                res.ActualFte.ToString("0.0"),
                res.TotalCapacityHours.ToString("N0"),
                res.OverallPct.ToString("0.00") + "%",
                res.OverallStatusLabel);

            gridMonthly.DataSource = _dtMonthly;
            SetCol(gridMonthly, "#", 4f, DataGridViewContentAlignment.MiddleCenter);
            SetCol(gridMonthly, "เดือน/ปี", 8.5f, DataGridViewContentAlignment.MiddleLeft);
            SetCol(gridMonthly, "เคสรวม", 5.5f, DataGridViewContentAlignment.MiddleRight);
            SetCol(gridMonthly, "ในเวลา", 5.5f, DataGridViewContentAlignment.MiddleRight);
            SetCol(gridMonthly, "นอกเวลา", 5.5f, DataGridViewContentAlignment.MiddleRight);
            SetCol(gridMonthly, "Exposure", 6.5f, DataGridViewContentAlignment.MiddleRight);
            SetCol(gridMonthly, "ผู้รับบริการ (VN)", 7.5f, DataGridViewContentAlignment.MiddleRight);
            SetCol(gridMonthly, "ภาระงานหลัก (ชม.)", 7.5f, DataGridViewContentAlignment.MiddleRight);
            SetCol(gridMonthly, "สนับสนุน (ชม.)", 6.5f, DataGridViewContentAlignment.MiddleRight);
            SetCol(gridMonthly, "ภาระงานรวม (ชม.)", 7.5f, DataGridViewContentAlignment.MiddleRight);
            SetCol(gridMonthly, "FTE จริง", 5f, DataGridViewContentAlignment.MiddleCenter);
            SetCol(gridMonthly, "เวลาที่มี (ชม.)", 6.5f, DataGridViewContentAlignment.MiddleRight);
            SetCol(gridMonthly, "Productivity (%)", 8f, DataGridViewContentAlignment.MiddleCenter);
            SetCol(gridMonthly, "แปลผล", 16f, DataGridViewContentAlignment.MiddleLeft);

            // Tab 2: Fiscal Year Table
            _dtFiscal = new DataTable();
            _dtFiscal.Columns.Add("ปีงบประมาณ", typeof(string));
            _dtFiscal.Columns.Add("จำนวนเดือน", typeof(string));
            _dtFiscal.Columns.Add("เคสรวม", typeof(string));
            _dtFiscal.Columns.Add("ในเวลา", typeof(string));
            _dtFiscal.Columns.Add("นอกเวลา", typeof(string));
            _dtFiscal.Columns.Add("ภาระงานหลัก (ชม.)", typeof(string));
            _dtFiscal.Columns.Add("สนับสนุน (ชม.)", typeof(string));
            _dtFiscal.Columns.Add("ภาระงานรวม (ชม.)", typeof(string));
            _dtFiscal.Columns.Add("เวลาทำงานที่มี (ชม.)", typeof(string));
            _dtFiscal.Columns.Add("FTE ที่ควรมี", typeof(string));
            _dtFiscal.Columns.Add("Productivity (%)", typeof(string));
            _dtFiscal.Columns.Add("แปลผล", typeof(string));

            foreach (var fy in res.FiscalYears)
            {
                _dtFiscal.Rows.Add(
                    fy.Label,
                    fy.MonthCount.ToString(),
                    fy.Records.ToString("N0"),
                    fy.InRecords.ToString("N0"),
                    fy.OutRecords.ToString("N0"),
                    fy.CoreHours.ToString("N2"),
                    fy.NcHours.ToString("N2"),
                    fy.WorkloadHours.ToString("N2"),
                    fy.CapacityHours.ToString("N0"),
                    fy.RequiredFte.ToString("0.00"),
                    fy.Productivity.ToString("0.00") + "%",
                    fy.StatusLabel);
            }
            gridFiscal.DataSource = _dtFiscal;
            SetCol(gridFiscal, "ปีงบประมาณ", 11f, DataGridViewContentAlignment.MiddleLeft);
            SetCol(gridFiscal, "จำนวนเดือน", 6f, DataGridViewContentAlignment.MiddleCenter);
            SetCol(gridFiscal, "เคสรวม", 7f, DataGridViewContentAlignment.MiddleRight);
            SetCol(gridFiscal, "ในเวลา", 7f, DataGridViewContentAlignment.MiddleRight);
            SetCol(gridFiscal, "นอกเวลา", 7f, DataGridViewContentAlignment.MiddleRight);
            SetCol(gridFiscal, "ภาระงานหลัก (ชม.)", 8.5f, DataGridViewContentAlignment.MiddleRight);
            SetCol(gridFiscal, "สนับสนุน (ชม.)", 7.5f, DataGridViewContentAlignment.MiddleRight);
            SetCol(gridFiscal, "ภาระงานรวม (ชม.)", 8.5f, DataGridViewContentAlignment.MiddleRight);
            SetCol(gridFiscal, "เวลาทำงานที่มี (ชม.)", 8.5f, DataGridViewContentAlignment.MiddleRight);
            SetCol(gridFiscal, "FTE ที่ควรมี", 6.5f, DataGridViewContentAlignment.MiddleCenter);
            SetCol(gridFiscal, "Productivity (%)", 8.5f, DataGridViewContentAlignment.MiddleCenter);
            SetCol(gridFiscal, "แปลผล", 14f, DataGridViewContentAlignment.MiddleLeft);
        }

        private static void SetCol(DataGridView g, string name, float weight, DataGridViewContentAlignment align)
        {
            if (!g.Columns.Contains(name)) return;
            g.Columns[name].FillWeight = weight;
            g.Columns[name].DefaultCellStyle.Alignment = align;
        }

        private void Grid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            var g = sender as DataGridView;
            if (g == null || e.RowIndex < 0) return;

            string first = Convert.ToString(g.Rows[e.RowIndex].Cells[0].Value ?? "").Trim();
            if (first == "รวม")
            {
                e.CellStyle.BackColor = Color.FromArgb(224, 231, 255);
                e.CellStyle.ForeColor = Color.FromArgb(49, 46, 129);
                e.CellStyle.Font = new Font(g.Font, FontStyle.Bold);
                return;
            }

            if (g.Columns.Contains("แปลผล") && (g.Columns[e.ColumnIndex].Name == "แปลผล" || g.Columns[e.ColumnIndex].Name == "Productivity (%)"))
            {
                string st = Convert.ToString(g.Rows[e.RowIndex].Cells["แปลผล"].Value ?? "");
                if (st.Contains("เหมาะสม"))
                {
                    e.CellStyle.BackColor = Color.FromArgb(209, 250, 229);
                    e.CellStyle.ForeColor = Color.FromArgb(6, 95, 70);
                    e.CellStyle.Font = new Font(g.Font, FontStyle.Bold);
                }
                else if (st.Contains("สูงกว่าเกณฑ์"))
                {
                    e.CellStyle.BackColor = Color.FromArgb(254, 226, 226);
                    e.CellStyle.ForeColor = Color.FromArgb(185, 28, 28);
                    e.CellStyle.Font = new Font(g.Font, FontStyle.Bold);
                }
                else if (st.Contains("ต่ำกว่าเกณฑ์"))
                {
                    e.CellStyle.BackColor = Color.FromArgb(224, 242, 254);
                    e.CellStyle.ForeColor = Color.FromArgb(3, 105, 161);
                }
            }
        }

        private void ExportXlsx()
        {
            if (_lastResult == null) return;
            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "Excel Workbook (*.xlsx)|*.xlsx";
                sfd.FileName = string.Format("XRay_Productivity_{0:yyyyMMdd}_{1:yyyyMMdd}.xlsx", _lastResult.StartDate, _lastResult.EndDate);
                if (sfd.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    XrayProductivityService.ExportWorkbook(_lastResult, _config, _lastPeriodTitle, sfd.FileName);
                    if (MessageBox.Show(this, "ส่งออกไฟล์ XLSX (2 ชีท) สำเร็จ:\n" + sfd.FileName + "\n\nต้องการเปิดไฟล์ทันทีหรือไม่?",
                        "ส่งออกสำเร็จ", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                    {
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(sfd.FileName) { UseShellExecute = true });
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, "ส่งออก XLSX ไม่สำเร็จ: " + ex.Message, "ผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ExportPdf()
        {
            if (_lastResult == null) return;
            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "PDF Document (*.pdf)|*.pdf";
                sfd.FileName = string.Format("XRay_Productivity_{0:yyyyMMdd}_{1:yyyyMMdd}.pdf", _lastResult.StartDate, _lastResult.EndDate);
                if (sfd.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    DataTable activeDt = tabs.SelectedIndex == 1 ? _dtFiscal : _dtMonthly;
                    PdfExporter.ExportReportToPdf(
                        sfd.FileName,
                        HospitalSetup.GetHeaderTitle(_config),
                        "รายงานคำนวณ Productivity ฝ่ายรังสีวิทยา",
                        _lastPeriodTitle + " | " + XrayProductivityService.GetShiftLabel(_lastResult.ShiftFilter),
                        chartPanel,
                        activeDt);

                    if (MessageBox.Show(this, "ส่งออกไฟล์ PDF สำเร็จ:\n" + sfd.FileName + "\n\nต้องการเปิดดูไฟล์ PDF ทันทีหรือไม่?",
                        "สำเร็จ", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                    {
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(sfd.FileName) { UseShellExecute = true });
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, "ส่งออก PDF ไม่สำเร็จ: " + ex.Message, "ผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
