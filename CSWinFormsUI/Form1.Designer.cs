namespace CSWinFormsUI
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.MenuStrip menuMain;
        private System.Windows.Forms.ToolStripMenuItem mnuFile;
        private System.Windows.Forms.ToolStripMenuItem mnuSelectDb;
        private System.Windows.Forms.ToolStripMenuItem mnuCloseDb;
        private System.Windows.Forms.ToolStripMenuItem mnuOptions;
        private System.Windows.Forms.ToolStripMenuItem mnuLang;
        private System.Windows.Forms.ToolStripMenuItem mnuLangEn;
        private System.Windows.Forms.ToolStripMenuItem mnuLangVi;
        private System.Windows.Forms.ToolStripMenuItem mnuLangZhTw;
        private System.Windows.Forms.ToolStripMenuItem mnuConfirmClose;
        private System.Windows.Forms.ToolStripMenuItem mnuLockFullScreen;
        private System.Windows.Forms.ToolStripMenuItem mnuExit;

        private System.Windows.Forms.ToolStripMenuItem mnuEdit;
        private System.Windows.Forms.ToolStripMenuItem mnuFilterSearch;
        private System.Windows.Forms.ToolStripMenuItem mnuClearFilterSort;
        private System.Windows.Forms.ToolStripSeparator sepEdit1;
        private System.Windows.Forms.ToolStripMenuItem mnuAddRow;
        private System.Windows.Forms.ToolStripMenuItem mnuDeleteRow;
        private System.Windows.Forms.ToolStripMenuItem mnuSaveChanges;
        private System.Windows.Forms.ToolStripMenuItem mnuReload;
        private System.Windows.Forms.ToolStripSeparator sepEdit2;
        private System.Windows.Forms.ToolStripMenuItem mnuToggleEdit;

        private System.Windows.Forms.ToolStripMenuItem mnuView;
        private System.Windows.Forms.ToolStripMenuItem mnuTableKhoa;
        private System.Windows.Forms.ToolStripMenuItem mnuTableNganh;
        private System.Windows.Forms.ToolStripMenuItem mnuTableLop;
        private System.Windows.Forms.ToolStripMenuItem mnuTableMon;
        private System.Windows.Forms.ToolStripMenuItem mnuTableHssv;
        private System.Windows.Forms.ToolStripMenuItem mnuTableDiem;

        private System.Windows.Forms.ToolStripMenuItem mnuHelp;
        private System.Windows.Forms.ToolStripMenuItem mnuHowToUse;
        private System.Windows.Forms.ToolStripMenuItem mnuAbout;

        private System.Windows.Forms.DataGridView dgvData;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.menuMain = new System.Windows.Forms.MenuStrip();
            this.mnuFile = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSelectDb = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCloseDb = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuOptions = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuLang = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuLangEn = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuLangVi = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuLangZhTw = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuConfirmClose = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuLockFullScreen = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuExit = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEdit = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFilterSearch = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuClearFilterSort = new System.Windows.Forms.ToolStripMenuItem();
            this.sepEdit1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuAddRow = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDeleteRow = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSaveChanges = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuReload = new System.Windows.Forms.ToolStripMenuItem();
            this.sepEdit2 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuToggleEdit = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuView = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTableKhoa = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTableNganh = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTableLop = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTableMon = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTableHssv = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTableDiem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuHelp = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuHowToUse = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAbout = new System.Windows.Forms.ToolStripMenuItem();
            this.dgvData = new System.Windows.Forms.DataGridView();
            this.menuMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvData)).BeginInit();
            this.SuspendLayout();
            // 
            // menuMain
            // 
            this.menuMain.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuFile,
            this.mnuEdit,
            this.mnuView,
            this.mnuHelp});
            this.menuMain.Location = new System.Drawing.Point(0, 0);
            this.menuMain.Name = "menuMain";
            this.menuMain.Size = new System.Drawing.Size(960, 28);
            this.menuMain.TabIndex = 1;
            // 
            // mnuFile
            // 
            this.mnuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuSelectDb,
            this.mnuCloseDb,
            this.mnuOptions,
            this.mnuExit});
            this.mnuFile.Name = "mnuFile";
            this.mnuFile.Size = new System.Drawing.Size(46, 24);
            this.mnuFile.Text = "&File";
            // 
            // mnuSelectDb
            // 
            this.mnuSelectDb.Name = "mnuSelectDb";
            this.mnuSelectDb.Size = new System.Drawing.Size(208, 26);
            this.mnuSelectDb.Text = "Select Database...";
            this.mnuSelectDb.Click += new System.EventHandler(this.mnuSelectDb_Click);
            // 
            // mnuCloseDb
            // 
            this.mnuCloseDb.Name = "mnuCloseDb";
            this.mnuCloseDb.Size = new System.Drawing.Size(208, 26);
            this.mnuCloseDb.Text = "Close Database";
            this.mnuCloseDb.Click += new System.EventHandler(this.mnuCloseDb_Click);
            // 
            // mnuOptions
            // 
            this.mnuOptions.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuLang,
            this.mnuConfirmClose,
            this.mnuLockFullScreen});
            this.mnuOptions.Name = "mnuOptions";
            this.mnuOptions.Size = new System.Drawing.Size(208, 26);
            this.mnuOptions.Text = "Options";
            // 
            // mnuLang
            // 
            this.mnuLang.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuLangEn,
            this.mnuLangVi,
            this.mnuLangZhTw});
            this.mnuLang.Name = "mnuLang";
            this.mnuLang.Size = new System.Drawing.Size(258, 26);
            this.mnuLang.Text = "Language";
            // 
            // mnuLangEn
            // 
            this.mnuLangEn.Checked = true;
            this.mnuLangEn.CheckState = System.Windows.Forms.CheckState.Checked;
            this.mnuLangEn.Name = "mnuLangEn";
            this.mnuLangEn.Size = new System.Drawing.Size(202, 26);
            this.mnuLangEn.Text = "English";
            this.mnuLangEn.Click += new System.EventHandler(this.mnuLangEn_Click);
            // 
            // mnuLangVi
            // 
            this.mnuLangVi.Name = "mnuLangVi";
            this.mnuLangVi.Size = new System.Drawing.Size(202, 26);
            this.mnuLangVi.Text = "Tiếng Việt";
            this.mnuLangVi.Click += new System.EventHandler(this.mnuLangVi_Click);
            // 
            // mnuLangZhTw
            // 
            this.mnuLangZhTw.Name = "mnuLangZhTw";
            this.mnuLangZhTw.Size = new System.Drawing.Size(202, 26);
            this.mnuLangZhTw.Text = "繁體中文 (台灣)";
            this.mnuLangZhTw.Click += new System.EventHandler(this.mnuLangZhTw_Click);
            // 
            // mnuConfirmClose
            // 
            this.mnuConfirmClose.Checked = true;
            this.mnuConfirmClose.CheckOnClick = true;
            this.mnuConfirmClose.CheckState = System.Windows.Forms.CheckState.Checked;
            this.mnuConfirmClose.Name = "mnuConfirmClose";
            this.mnuConfirmClose.Size = new System.Drawing.Size(258, 26);
            this.mnuConfirmClose.Text = "Confirm when closing (X)";
            // 
            // mnuLockFullScreen
            // 
            this.mnuLockFullScreen.Checked = true;
            this.mnuLockFullScreen.CheckOnClick = true;
            this.mnuLockFullScreen.CheckState = System.Windows.Forms.CheckState.Checked;
            this.mnuLockFullScreen.Name = "mnuLockFullScreen";
            this.mnuLockFullScreen.Size = new System.Drawing.Size(258, 26);
            this.mnuLockFullScreen.Text = "Lock Full-Screen";
            this.mnuLockFullScreen.CheckedChanged += new System.EventHandler(this.mnuLockFullScreen_CheckedChanged);
            // 
            // mnuExit
            // 
            this.mnuExit.Name = "mnuExit";
            this.mnuExit.Size = new System.Drawing.Size(208, 26);
            this.mnuExit.Text = "Exit";
            this.mnuExit.Click += new System.EventHandler(this.mnuExit_Click);
            // 
            // mnuEdit
            // 
            this.mnuEdit.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuFilterSearch,
            this.mnuClearFilterSort,
            this.sepEdit1,
            this.mnuAddRow,
            this.mnuDeleteRow,
            this.mnuSaveChanges,
            this.mnuReload,
            this.sepEdit2,
            this.mnuToggleEdit});
            this.mnuEdit.Name = "mnuEdit";
            this.mnuEdit.Size = new System.Drawing.Size(49, 24);
            this.mnuEdit.Text = "&Edit";
            // 
            // mnuFilterSearch
            // 
            this.mnuFilterSearch.Name = "mnuFilterSearch";
            this.mnuFilterSearch.Size = new System.Drawing.Size(224, 26);
            this.mnuFilterSearch.Text = "Filter / Search...";
            this.mnuFilterSearch.Click += new System.EventHandler(this.mnuFilterSearch_Click);
            // 
            // mnuClearFilterSort
            // 
            this.mnuClearFilterSort.Name = "mnuClearFilterSort";
            this.mnuClearFilterSort.Size = new System.Drawing.Size(224, 26);
            this.mnuClearFilterSort.Text = "Clear Filter & Sort";
            this.mnuClearFilterSort.Click += new System.EventHandler(this.mnuClearFilterSort_Click);
            // 
            // sepEdit1
            // 
            this.sepEdit1.Name = "sepEdit1";
            this.sepEdit1.Size = new System.Drawing.Size(221, 6);
            // 
            // mnuAddRow
            // 
            this.mnuAddRow.Name = "mnuAddRow";
            this.mnuAddRow.Size = new System.Drawing.Size(224, 26);
            this.mnuAddRow.Text = "Add Row...";
            this.mnuAddRow.Click += new System.EventHandler(this.mnuAddRow_Click);
            // 
            // mnuDeleteRow
            // 
            this.mnuDeleteRow.Name = "mnuDeleteRow";
            this.mnuDeleteRow.Size = new System.Drawing.Size(224, 26);
            this.mnuDeleteRow.Text = "Delete Row...";
            this.mnuDeleteRow.Click += new System.EventHandler(this.mnuDeleteRow_Click);
            // 
            // mnuSaveChanges
            // 
            this.mnuSaveChanges.Name = "mnuSaveChanges";
            this.mnuSaveChanges.Size = new System.Drawing.Size(224, 26);
            this.mnuSaveChanges.Text = "Save Changes";
            this.mnuSaveChanges.Click += new System.EventHandler(this.mnuSaveChanges_Click);
            // 
            // mnuReload
            // 
            this.mnuReload.Name = "mnuReload";
            this.mnuReload.Size = new System.Drawing.Size(224, 26);
            this.mnuReload.Text = "Reload / Discard";
            this.mnuReload.Click += new System.EventHandler(this.mnuReload_Click);
            // 
            // sepEdit2
            // 
            this.sepEdit2.Name = "sepEdit2";
            this.sepEdit2.Size = new System.Drawing.Size(221, 6);
            // 
            // mnuToggleEdit
            // 
            this.mnuToggleEdit.Checked = true;
            this.mnuToggleEdit.CheckOnClick = true;
            this.mnuToggleEdit.CheckState = System.Windows.Forms.CheckState.Checked;
            this.mnuToggleEdit.Name = "mnuToggleEdit";
            this.mnuToggleEdit.Size = new System.Drawing.Size(224, 26);
            this.mnuToggleEdit.Text = "Enable Cell Editing";
            this.mnuToggleEdit.Visible = false;
            this.mnuToggleEdit.CheckedChanged += new System.EventHandler(this.mnuToggleEdit_CheckedChanged);
            // 
            // mnuView
            // 
            this.mnuView.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuTableKhoa,
            this.mnuTableNganh,
            this.mnuTableLop,
            this.mnuTableMon,
            this.mnuTableHssv,
            this.mnuTableDiem});
            this.mnuView.Name = "mnuView";
            this.mnuView.Size = new System.Drawing.Size(55, 24);
            this.mnuView.Text = "&View";
            // 
            // mnuTableKhoa
            // 
            this.mnuTableKhoa.Name = "mnuTableKhoa";
            this.mnuTableKhoa.Size = new System.Drawing.Size(145, 26);
            this.mnuTableKhoa.Text = "KHOA";
            this.mnuTableKhoa.Click += new System.EventHandler(this.mnuTable_Click);
            // 
            // mnuTableNganh
            // 
            this.mnuTableNganh.Name = "mnuTableNganh";
            this.mnuTableNganh.Size = new System.Drawing.Size(145, 26);
            this.mnuTableNganh.Text = "NGANH";
            this.mnuTableNganh.Click += new System.EventHandler(this.mnuTable_Click);
            // 
            // mnuTableLop
            // 
            this.mnuTableLop.Name = "mnuTableLop";
            this.mnuTableLop.Size = new System.Drawing.Size(145, 26);
            this.mnuTableLop.Text = "LOP";
            this.mnuTableLop.Click += new System.EventHandler(this.mnuTable_Click);
            // 
            // mnuTableMon
            // 
            this.mnuTableMon.Name = "mnuTableMon";
            this.mnuTableMon.Size = new System.Drawing.Size(145, 26);
            this.mnuTableMon.Text = "MON";
            this.mnuTableMon.Click += new System.EventHandler(this.mnuTable_Click);
            // 
            // mnuTableHssv
            // 
            this.mnuTableHssv.Name = "mnuTableHssv";
            this.mnuTableHssv.Size = new System.Drawing.Size(145, 26);
            this.mnuTableHssv.Text = "HSSV";
            this.mnuTableHssv.Click += new System.EventHandler(this.mnuTable_Click);
            // 
            // mnuTableDiem
            // 
            this.mnuTableDiem.Name = "mnuTableDiem";
            this.mnuTableDiem.Size = new System.Drawing.Size(145, 26);
            this.mnuTableDiem.Text = "DIEM";
            this.mnuTableDiem.Click += new System.EventHandler(this.mnuTable_Click);
            // 
            // mnuHelp
            // 
            this.mnuHelp.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuHowToUse,
            this.mnuAbout});
            this.mnuHelp.Name = "mnuHelp";
            this.mnuHelp.Size = new System.Drawing.Size(55, 24);
            this.mnuHelp.Text = "&Help";
            // 
            // mnuHowToUse
            // 
            this.mnuHowToUse.Name = "mnuHowToUse";
            this.mnuHowToUse.Size = new System.Drawing.Size(169, 26);
            this.mnuHowToUse.Text = "How to Use";
            this.mnuHowToUse.Click += new System.EventHandler(this.mnuHowToUse_Click);
            // 
            // mnuAbout
            // 
            this.mnuAbout.Name = "mnuAbout";
            this.mnuAbout.Size = new System.Drawing.Size(169, 26);
            this.mnuAbout.Text = "About";
            this.mnuAbout.Click += new System.EventHandler(this.mnuAbout_Click);
            // 
            // dgvData
            // 
            this.dgvData.AllowUserToAddRows = false;
            this.dgvData.AllowUserToDeleteRows = false;
            this.dgvData.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvData.ColumnHeadersHeight = 29;
            this.dgvData.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvData.Location = new System.Drawing.Point(0, 28);
            this.dgvData.MultiSelect = false;
            this.dgvData.Name = "dgvData";
            this.dgvData.RowHeadersWidth = 51;
            this.dgvData.Size = new System.Drawing.Size(960, 532);
            this.dgvData.TabIndex = 0;
            this.dgvData.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvData_CellEndEdit);
            this.dgvData.ColumnHeaderMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvData_ColumnHeaderMouseClick);
            this.dgvData.CurrentCellDirtyStateChanged += new System.EventHandler(this.dgvData_CurrentCellDirtyStateChanged);
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(960, 560);
            this.Controls.Add(this.dgvData);
            this.Controls.Add(this.menuMain);
            this.MainMenuStrip = this.menuMain;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.Text = "QLSV Management Client (.NET Framework 4.7.2)";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.menuMain.ResumeLayout(false);
            this.menuMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvData)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}