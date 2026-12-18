namespace View
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освобождает ресурсы формы и её элементов управления.
        /// </summary>
        /// <param name="disposing">Указывает, требуется ли освободить управляемые ресурсы.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Код конструктора Windows Forms

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle baseSalaryColumnStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle calculatedSalaryColumnStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.mainLayout = new System.Windows.Forms.TableLayoutPanel();
            this.employeesGroupBox = new System.Windows.Forms.GroupBox();
            this.employeesDataGridView = new System.Windows.Forms.DataGridView();
            this.nameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.positionColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.baseSalaryColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bankNameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.calculatedSalaryColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.operationsTabControl = new System.Windows.Forms.TabControl();
            this.addTab = new System.Windows.Forms.TabPage();
            this.salaryTab = new System.Windows.Forms.TabPage();
            this.bankTab = new System.Windows.Forms.TabPage();
            this.englishTab = new System.Windows.Forms.TabPage();
            this.degreeTab = new System.Windows.Forms.TabPage();
            this.nameCaption = new System.Windows.Forms.Label();
            this.nameTextBox = new System.Windows.Forms.TextBox();
            this.positionCaption = new System.Windows.Forms.Label();
            this.positionComboBox = new System.Windows.Forms.ComboBox();
            this.salaryCaption = new System.Windows.Forms.Label();
            this.salaryNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.bankCaption = new System.Windows.Forms.Label();
            this.bankComboBox = new System.Windows.Forms.ComboBox();
            this.addEmployeeButton = new System.Windows.Forms.Button();
            this.currentSalaryCaption = new System.Windows.Forms.Label();
            this.currentSalaryLabel = new System.Windows.Forms.Label();
            this.newSalaryCaption = new System.Windows.Forms.Label();
            this.newSalaryNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.changeSalaryButton = new System.Windows.Forms.Button();
            this.currentBankCaption = new System.Windows.Forms.Label();
            this.currentBankLabel = new System.Windows.Forms.Label();
            this.newBankCaption = new System.Windows.Forms.Label();
            this.newBankComboBox = new System.Windows.Forms.ComboBox();
            this.changeBankButton = new System.Windows.Forms.Button();
            this.languageLevelCaption = new System.Windows.Forms.Label();
            this.languageLevelLabel = new System.Windows.Forms.Label();
            this.certificateTitleCaption = new System.Windows.Forms.Label();
            this.certificateTitleTextBox = new System.Windows.Forms.TextBox();
            this.certificateYearCaption = new System.Windows.Forms.Label();
            this.certificateYearNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.addEnglishButton = new System.Windows.Forms.Button();
            this.scienceAreaCaption = new System.Windows.Forms.Label();
            this.scienceAreaTextBox = new System.Windows.Forms.TextBox();
            this.dissertationTitleCaption = new System.Windows.Forms.Label();
            this.dissertationTitleTextBox = new System.Windows.Forms.TextBox();
            this.degreeYearCaption = new System.Windows.Forms.Label();
            this.degreeYearNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.addDegreeButton = new System.Windows.Forms.Button();
            this.detailsGroupBox = new System.Windows.Forms.GroupBox();
            this.employeeInfoTextBox = new System.Windows.Forms.TextBox();
            this.deleteEmployeeButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.employeesDataGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.salaryNumericUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.newSalaryNumericUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.certificateYearNumericUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.degreeYearNumericUpDown)).BeginInit();
            this.mainLayout.SuspendLayout();
            this.employeesGroupBox.SuspendLayout();
            this.operationsTabControl.SuspendLayout();
            this.addTab.SuspendLayout();
            this.salaryTab.SuspendLayout();
            this.bankTab.SuspendLayout();
            this.englishTab.SuspendLayout();
            this.degreeTab.SuspendLayout();
            this.detailsGroupBox.SuspendLayout();
            this.SuspendLayout();
            //
            // mainLayout
            //
            this.mainLayout.Location = new System.Drawing.Point(12, 12);
            this.mainLayout.Name = "mainLayout";
            this.mainLayout.Size = new System.Drawing.Size(1076, 606);
            this.mainLayout.TabIndex = 0;
            this.mainLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainLayout.ColumnCount = 2;
            this.mainLayout.RowCount = 2;
            this.mainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 56F));
            this.mainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 44F));
            this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 290F));
            this.mainLayout.SetColumnSpan(this.employeesGroupBox, 2);
            this.mainLayout.Controls.Add(this.employeesGroupBox, 0, 0);
            this.mainLayout.Controls.Add(this.operationsTabControl, 0, 1);
            this.mainLayout.Controls.Add(this.detailsGroupBox, 1, 1);
            //
            // employeesGroupBox
            //
            this.employeesGroupBox.Location = new System.Drawing.Point(0, 0);
            this.employeesGroupBox.Name = "employeesGroupBox";
            this.employeesGroupBox.Size = new System.Drawing.Size(1076, 306);
            this.employeesGroupBox.TabIndex = 0;
            this.employeesGroupBox.Text = "Сотрудники (0)";
            this.employeesGroupBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.employeesGroupBox.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.employeesGroupBox.Padding = new System.Windows.Forms.Padding(9, 6, 9, 9);
            this.employeesGroupBox.TabStop = false;
            this.employeesGroupBox.Controls.Add(this.employeesDataGridView);
            //
            // employeesDataGridView
            //
            this.employeesDataGridView.Location = new System.Drawing.Point(9, 22);
            this.employeesDataGridView.Name = "employeesDataGridView";
            this.employeesDataGridView.Size = new System.Drawing.Size(1058, 275);
            this.employeesDataGridView.TabIndex = 0;
            this.employeesDataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.employeesDataGridView.AllowUserToAddRows = false;
            this.employeesDataGridView.AllowUserToDeleteRows = false;
            this.employeesDataGridView.AllowUserToResizeRows = false;
            this.employeesDataGridView.MultiSelect = false;
            this.employeesDataGridView.RowHeadersVisible = false;
            this.employeesDataGridView.ReadOnly = true;
            this.employeesDataGridView.BackgroundColor = System.Drawing.SystemColors.Window;
            this.employeesDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.employeesDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.employeesDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.employeesDataGridView.RowTemplate.Height = 26;
            this.employeesDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.nameColumn,
                this.positionColumn,
                this.baseSalaryColumn,
                this.bankNameColumn,
                this.calculatedSalaryColumn });
            this.employeesDataGridView.CurrentCellChanged += new System.EventHandler(this.EmployeesDataGridView_CurrentCellChanged);
            //
            // nameColumn
            //
            this.nameColumn.Name = "nameColumn";
            this.nameColumn.DataPropertyName = "Name";
            this.nameColumn.HeaderText = "ФИО";
            this.nameColumn.MinimumWidth = 170;
            this.nameColumn.FillWeight = 31F;
            this.nameColumn.ReadOnly = true;
            this.nameColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // positionColumn
            //
            this.positionColumn.Name = "positionColumn";
            this.positionColumn.DataPropertyName = "Position";
            this.positionColumn.HeaderText = "Должность";
            this.positionColumn.MinimumWidth = 115;
            this.positionColumn.FillWeight = 16F;
            this.positionColumn.ReadOnly = true;
            this.positionColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // baseSalaryColumn
            //
            baseSalaryColumnStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            baseSalaryColumnStyle.Format = "N2";
            this.baseSalaryColumn.Name = "baseSalaryColumn";
            this.baseSalaryColumn.DataPropertyName = "BaseSalary";
            this.baseSalaryColumn.HeaderText = "Оклад, руб.";
            this.baseSalaryColumn.MinimumWidth = 112;
            this.baseSalaryColumn.FillWeight = 17F;
            this.baseSalaryColumn.ReadOnly = true;
            this.baseSalaryColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.baseSalaryColumn.DefaultCellStyle = baseSalaryColumnStyle;
            //
            // bankNameColumn
            //
            this.bankNameColumn.Name = "bankNameColumn";
            this.bankNameColumn.DataPropertyName = "BankName";
            this.bankNameColumn.HeaderText = "Банк";
            this.bankNameColumn.MinimumWidth = 115;
            this.bankNameColumn.FillWeight = 18F;
            this.bankNameColumn.ReadOnly = true;
            this.bankNameColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // calculatedSalaryColumn
            //
            calculatedSalaryColumnStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            calculatedSalaryColumnStyle.Format = "N2";
            this.calculatedSalaryColumn.Name = "calculatedSalaryColumn";
            this.calculatedSalaryColumn.DataPropertyName = "CalculatedSalary";
            this.calculatedSalaryColumn.HeaderText = "К выплате, руб.";
            this.calculatedSalaryColumn.MinimumWidth = 130;
            this.calculatedSalaryColumn.FillWeight = 18F;
            this.calculatedSalaryColumn.ReadOnly = true;
            this.calculatedSalaryColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.calculatedSalaryColumn.DefaultCellStyle = calculatedSalaryColumnStyle;
            //
            // operationsTabControl
            //
            this.operationsTabControl.Location = new System.Drawing.Point(0, 316);
            this.operationsTabControl.Name = "operationsTabControl";
            this.operationsTabControl.Size = new System.Drawing.Size(596, 290);
            this.operationsTabControl.TabIndex = 1;
            this.operationsTabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.operationsTabControl.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.operationsTabControl.SelectedIndex = 0;
            this.operationsTabControl.Controls.Add(this.addTab);
            this.operationsTabControl.Controls.Add(this.salaryTab);
            this.operationsTabControl.Controls.Add(this.bankTab);
            this.operationsTabControl.Controls.Add(this.englishTab);
            this.operationsTabControl.Controls.Add(this.degreeTab);
            this.operationsTabControl.Selecting += new System.Windows.Forms.TabControlCancelEventHandler(this.OperationsTabControl_Selecting);
            //
            // addTab
            //
            this.addTab.Location = new System.Drawing.Point(4, 24);
            this.addTab.Name = "addTab";
            this.addTab.Size = new System.Drawing.Size(588, 262);
            this.addTab.TabIndex = 0;
            this.addTab.Text = "Добавление";
            this.addTab.UseVisualStyleBackColor = true;
            this.addTab.Controls.Add(this.nameCaption);
            this.addTab.Controls.Add(this.nameTextBox);
            this.addTab.Controls.Add(this.positionCaption);
            this.addTab.Controls.Add(this.positionComboBox);
            this.addTab.Controls.Add(this.salaryCaption);
            this.addTab.Controls.Add(this.salaryNumericUpDown);
            this.addTab.Controls.Add(this.bankCaption);
            this.addTab.Controls.Add(this.bankComboBox);
            this.addTab.Controls.Add(this.addEmployeeButton);
            //
            // salaryTab
            //
            this.salaryTab.Location = new System.Drawing.Point(4, 24);
            this.salaryTab.Name = "salaryTab";
            this.salaryTab.Size = new System.Drawing.Size(588, 262);
            this.salaryTab.TabIndex = 1;
            this.salaryTab.Text = "Оклад";
            this.salaryTab.UseVisualStyleBackColor = true;
            this.salaryTab.Controls.Add(this.currentSalaryCaption);
            this.salaryTab.Controls.Add(this.currentSalaryLabel);
            this.salaryTab.Controls.Add(this.newSalaryCaption);
            this.salaryTab.Controls.Add(this.newSalaryNumericUpDown);
            this.salaryTab.Controls.Add(this.changeSalaryButton);
            //
            // bankTab
            //
            this.bankTab.Location = new System.Drawing.Point(4, 24);
            this.bankTab.Name = "bankTab";
            this.bankTab.Size = new System.Drawing.Size(588, 262);
            this.bankTab.TabIndex = 2;
            this.bankTab.Text = "Банк";
            this.bankTab.UseVisualStyleBackColor = true;
            this.bankTab.Controls.Add(this.currentBankCaption);
            this.bankTab.Controls.Add(this.currentBankLabel);
            this.bankTab.Controls.Add(this.newBankCaption);
            this.bankTab.Controls.Add(this.newBankComboBox);
            this.bankTab.Controls.Add(this.changeBankButton);
            //
            // englishTab
            //
            this.englishTab.Location = new System.Drawing.Point(4, 24);
            this.englishTab.Name = "englishTab";
            this.englishTab.Size = new System.Drawing.Size(588, 262);
            this.englishTab.TabIndex = 3;
            this.englishTab.Text = "Английский язык";
            this.englishTab.UseVisualStyleBackColor = true;
            this.englishTab.Controls.Add(this.languageLevelCaption);
            this.englishTab.Controls.Add(this.languageLevelLabel);
            this.englishTab.Controls.Add(this.certificateTitleCaption);
            this.englishTab.Controls.Add(this.certificateTitleTextBox);
            this.englishTab.Controls.Add(this.certificateYearCaption);
            this.englishTab.Controls.Add(this.certificateYearNumericUpDown);
            this.englishTab.Controls.Add(this.addEnglishButton);
            //
            // degreeTab
            //
            this.degreeTab.Location = new System.Drawing.Point(4, 24);
            this.degreeTab.Name = "degreeTab";
            this.degreeTab.Size = new System.Drawing.Size(588, 262);
            this.degreeTab.TabIndex = 4;
            this.degreeTab.Text = "Учёная степень";
            this.degreeTab.UseVisualStyleBackColor = true;
            this.degreeTab.Controls.Add(this.scienceAreaCaption);
            this.degreeTab.Controls.Add(this.scienceAreaTextBox);
            this.degreeTab.Controls.Add(this.dissertationTitleCaption);
            this.degreeTab.Controls.Add(this.dissertationTitleTextBox);
            this.degreeTab.Controls.Add(this.degreeYearCaption);
            this.degreeTab.Controls.Add(this.degreeYearNumericUpDown);
            this.degreeTab.Controls.Add(this.addDegreeButton);
            //
            // nameCaption
            //
            this.nameCaption.Location = new System.Drawing.Point(17, 18);
            this.nameCaption.Name = "nameCaption";
            this.nameCaption.Size = new System.Drawing.Size(174, 26);
            this.nameCaption.TabIndex = 0;
            this.nameCaption.Text = "ФИО сотрудника";
            this.nameCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // nameTextBox
            //
            this.nameTextBox.Location = new System.Drawing.Point(195, 19);
            this.nameTextBox.Name = "nameTextBox";
            this.nameTextBox.Size = new System.Drawing.Size(374, 24);
            this.nameTextBox.TabIndex = 0;
            this.nameTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            //
            // positionCaption
            //
            this.positionCaption.Location = new System.Drawing.Point(17, 62);
            this.positionCaption.Name = "positionCaption";
            this.positionCaption.Size = new System.Drawing.Size(174, 26);
            this.positionCaption.TabIndex = 0;
            this.positionCaption.Text = "Должность";
            this.positionCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // positionComboBox
            //
            this.positionComboBox.Location = new System.Drawing.Point(195, 63);
            this.positionComboBox.Name = "positionComboBox";
            this.positionComboBox.Size = new System.Drawing.Size(374, 24);
            this.positionComboBox.TabIndex = 1;
            this.positionComboBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.positionComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.positionComboBox.FormattingEnabled = true;
            //
            // salaryCaption
            //
            this.salaryCaption.Location = new System.Drawing.Point(17, 106);
            this.salaryCaption.Name = "salaryCaption";
            this.salaryCaption.Size = new System.Drawing.Size(174, 26);
            this.salaryCaption.TabIndex = 0;
            this.salaryCaption.Text = "Оклад, руб.";
            this.salaryCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // salaryNumericUpDown
            //
            this.salaryNumericUpDown.Location = new System.Drawing.Point(195, 107);
            this.salaryNumericUpDown.Name = "salaryNumericUpDown";
            this.salaryNumericUpDown.Size = new System.Drawing.Size(374, 24);
            this.salaryNumericUpDown.TabIndex = 2;
            this.salaryNumericUpDown.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.salaryNumericUpDown.DecimalPlaces = 2;
            this.salaryNumericUpDown.ThousandsSeparator = true;
            this.salaryNumericUpDown.Maximum = new decimal(new int[] { -727379968, 232, 0, 0 });
            this.salaryNumericUpDown.Increment = new decimal(new int[] { 1000, 0, 0, 0 });
            //
            // bankCaption
            //
            this.bankCaption.Location = new System.Drawing.Point(17, 150);
            this.bankCaption.Name = "bankCaption";
            this.bankCaption.Size = new System.Drawing.Size(174, 26);
            this.bankCaption.TabIndex = 0;
            this.bankCaption.Text = "Банк";
            this.bankCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // bankComboBox
            //
            this.bankComboBox.Location = new System.Drawing.Point(195, 151);
            this.bankComboBox.Name = "bankComboBox";
            this.bankComboBox.Size = new System.Drawing.Size(374, 24);
            this.bankComboBox.TabIndex = 3;
            this.bankComboBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.bankComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.bankComboBox.FormattingEnabled = true;
            //
            // addEmployeeButton
            //
            this.addEmployeeButton.Location = new System.Drawing.Point(353, 215);
            this.addEmployeeButton.Name = "addEmployeeButton";
            this.addEmployeeButton.Size = new System.Drawing.Size(216, 34);
            this.addEmployeeButton.TabIndex = 4;
            this.addEmployeeButton.Text = "Добавить сотрудника";
            this.addEmployeeButton.UseVisualStyleBackColor = true;
            this.addEmployeeButton.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.addEmployeeButton.Click += new System.EventHandler(this.AddEmployeeButton_Click);
            //
            // currentSalaryCaption
            //
            this.currentSalaryCaption.Location = new System.Drawing.Point(17, 18);
            this.currentSalaryCaption.Name = "currentSalaryCaption";
            this.currentSalaryCaption.Size = new System.Drawing.Size(174, 26);
            this.currentSalaryCaption.TabIndex = 0;
            this.currentSalaryCaption.Text = "Текущий оклад";
            this.currentSalaryCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // currentSalaryLabel
            //
            this.currentSalaryLabel.Location = new System.Drawing.Point(195, 19);
            this.currentSalaryLabel.Name = "currentSalaryLabel";
            this.currentSalaryLabel.Size = new System.Drawing.Size(374, 24);
            this.currentSalaryLabel.TabIndex = 0;
            this.currentSalaryLabel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.currentSalaryLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // newSalaryCaption
            //
            this.newSalaryCaption.Location = new System.Drawing.Point(17, 62);
            this.newSalaryCaption.Name = "newSalaryCaption";
            this.newSalaryCaption.Size = new System.Drawing.Size(174, 26);
            this.newSalaryCaption.TabIndex = 0;
            this.newSalaryCaption.Text = "Новый оклад, руб.";
            this.newSalaryCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // newSalaryNumericUpDown
            //
            this.newSalaryNumericUpDown.Location = new System.Drawing.Point(195, 63);
            this.newSalaryNumericUpDown.Name = "newSalaryNumericUpDown";
            this.newSalaryNumericUpDown.Size = new System.Drawing.Size(374, 24);
            this.newSalaryNumericUpDown.TabIndex = 1;
            this.newSalaryNumericUpDown.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.newSalaryNumericUpDown.DecimalPlaces = 2;
            this.newSalaryNumericUpDown.ThousandsSeparator = true;
            this.newSalaryNumericUpDown.Maximum = new decimal(new int[] { -727379968, 232, 0, 0 });
            this.newSalaryNumericUpDown.Increment = new decimal(new int[] { 1000, 0, 0, 0 });
            //
            // changeSalaryButton
            //
            this.changeSalaryButton.Location = new System.Drawing.Point(353, 215);
            this.changeSalaryButton.Name = "changeSalaryButton";
            this.changeSalaryButton.Size = new System.Drawing.Size(216, 34);
            this.changeSalaryButton.TabIndex = 2;
            this.changeSalaryButton.Text = "Изменить оклад";
            this.changeSalaryButton.UseVisualStyleBackColor = true;
            this.changeSalaryButton.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.changeSalaryButton.Click += new System.EventHandler(this.ChangeSalaryButton_Click);
            //
            // currentBankCaption
            //
            this.currentBankCaption.Location = new System.Drawing.Point(17, 18);
            this.currentBankCaption.Name = "currentBankCaption";
            this.currentBankCaption.Size = new System.Drawing.Size(174, 26);
            this.currentBankCaption.TabIndex = 0;
            this.currentBankCaption.Text = "Текущий банк";
            this.currentBankCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // currentBankLabel
            //
            this.currentBankLabel.Location = new System.Drawing.Point(195, 19);
            this.currentBankLabel.Name = "currentBankLabel";
            this.currentBankLabel.Size = new System.Drawing.Size(374, 24);
            this.currentBankLabel.TabIndex = 0;
            this.currentBankLabel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.currentBankLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // newBankCaption
            //
            this.newBankCaption.Location = new System.Drawing.Point(17, 62);
            this.newBankCaption.Name = "newBankCaption";
            this.newBankCaption.Size = new System.Drawing.Size(174, 26);
            this.newBankCaption.TabIndex = 0;
            this.newBankCaption.Text = "Новый банк";
            this.newBankCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // newBankComboBox
            //
            this.newBankComboBox.Location = new System.Drawing.Point(195, 63);
            this.newBankComboBox.Name = "newBankComboBox";
            this.newBankComboBox.Size = new System.Drawing.Size(374, 24);
            this.newBankComboBox.TabIndex = 1;
            this.newBankComboBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.newBankComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.newBankComboBox.FormattingEnabled = true;
            //
            // changeBankButton
            //
            this.changeBankButton.Location = new System.Drawing.Point(353, 215);
            this.changeBankButton.Name = "changeBankButton";
            this.changeBankButton.Size = new System.Drawing.Size(216, 34);
            this.changeBankButton.TabIndex = 2;
            this.changeBankButton.Text = "Сменить банк";
            this.changeBankButton.UseVisualStyleBackColor = true;
            this.changeBankButton.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.changeBankButton.Click += new System.EventHandler(this.ChangeBankButton_Click);
            //
            // languageLevelCaption
            //
            this.languageLevelCaption.Location = new System.Drawing.Point(17, 18);
            this.languageLevelCaption.Name = "languageLevelCaption";
            this.languageLevelCaption.Size = new System.Drawing.Size(174, 26);
            this.languageLevelCaption.TabIndex = 0;
            this.languageLevelCaption.Text = "Уровень английского";
            this.languageLevelCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // languageLevelLabel
            //
            this.languageLevelLabel.Location = new System.Drawing.Point(195, 19);
            this.languageLevelLabel.Name = "languageLevelLabel";
            this.languageLevelLabel.Size = new System.Drawing.Size(374, 24);
            this.languageLevelLabel.TabIndex = 0;
            this.languageLevelLabel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.languageLevelLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.languageLevelLabel.Text = "Intermediate";
            //
            // certificateTitleCaption
            //
            this.certificateTitleCaption.Location = new System.Drawing.Point(17, 62);
            this.certificateTitleCaption.Name = "certificateTitleCaption";
            this.certificateTitleCaption.Size = new System.Drawing.Size(174, 26);
            this.certificateTitleCaption.TabIndex = 0;
            this.certificateTitleCaption.Text = "Название сертификата";
            this.certificateTitleCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // certificateTitleTextBox
            //
            this.certificateTitleTextBox.Location = new System.Drawing.Point(195, 63);
            this.certificateTitleTextBox.Name = "certificateTitleTextBox";
            this.certificateTitleTextBox.Size = new System.Drawing.Size(374, 24);
            this.certificateTitleTextBox.TabIndex = 1;
            this.certificateTitleTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            //
            // certificateYearCaption
            //
            this.certificateYearCaption.Location = new System.Drawing.Point(17, 106);
            this.certificateYearCaption.Name = "certificateYearCaption";
            this.certificateYearCaption.Size = new System.Drawing.Size(174, 26);
            this.certificateYearCaption.TabIndex = 0;
            this.certificateYearCaption.Text = "Год получения";
            this.certificateYearCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // certificateYearNumericUpDown
            //
            this.certificateYearNumericUpDown.Location = new System.Drawing.Point(195, 107);
            this.certificateYearNumericUpDown.Name = "certificateYearNumericUpDown";
            this.certificateYearNumericUpDown.Size = new System.Drawing.Size(160, 24);
            this.certificateYearNumericUpDown.TabIndex = 2;
            this.certificateYearNumericUpDown.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            this.certificateYearNumericUpDown.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.certificateYearNumericUpDown.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // addEnglishButton
            //
            this.addEnglishButton.Location = new System.Drawing.Point(353, 215);
            this.addEnglishButton.Name = "addEnglishButton";
            this.addEnglishButton.Size = new System.Drawing.Size(216, 34);
            this.addEnglishButton.TabIndex = 3;
            this.addEnglishButton.Text = "Добавить сертификат";
            this.addEnglishButton.UseVisualStyleBackColor = true;
            this.addEnglishButton.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.addEnglishButton.Click += new System.EventHandler(this.AddEnglishButton_Click);
            //
            // scienceAreaCaption
            //
            this.scienceAreaCaption.Location = new System.Drawing.Point(17, 18);
            this.scienceAreaCaption.Name = "scienceAreaCaption";
            this.scienceAreaCaption.Size = new System.Drawing.Size(174, 26);
            this.scienceAreaCaption.TabIndex = 0;
            this.scienceAreaCaption.Text = "Область наук";
            this.scienceAreaCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // scienceAreaTextBox
            //
            this.scienceAreaTextBox.Location = new System.Drawing.Point(195, 19);
            this.scienceAreaTextBox.Name = "scienceAreaTextBox";
            this.scienceAreaTextBox.Size = new System.Drawing.Size(374, 24);
            this.scienceAreaTextBox.TabIndex = 0;
            this.scienceAreaTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            //
            // dissertationTitleCaption
            //
            this.dissertationTitleCaption.Location = new System.Drawing.Point(17, 62);
            this.dissertationTitleCaption.Name = "dissertationTitleCaption";
            this.dissertationTitleCaption.Size = new System.Drawing.Size(174, 26);
            this.dissertationTitleCaption.TabIndex = 0;
            this.dissertationTitleCaption.Text = "Тема диссертации";
            this.dissertationTitleCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // dissertationTitleTextBox
            //
            this.dissertationTitleTextBox.Location = new System.Drawing.Point(195, 63);
            this.dissertationTitleTextBox.Name = "dissertationTitleTextBox";
            this.dissertationTitleTextBox.Size = new System.Drawing.Size(374, 24);
            this.dissertationTitleTextBox.TabIndex = 1;
            this.dissertationTitleTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            //
            // degreeYearCaption
            //
            this.degreeYearCaption.Location = new System.Drawing.Point(17, 106);
            this.degreeYearCaption.Name = "degreeYearCaption";
            this.degreeYearCaption.Size = new System.Drawing.Size(174, 26);
            this.degreeYearCaption.TabIndex = 0;
            this.degreeYearCaption.Text = "Год защиты";
            this.degreeYearCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // degreeYearNumericUpDown
            //
            this.degreeYearNumericUpDown.Location = new System.Drawing.Point(195, 107);
            this.degreeYearNumericUpDown.Name = "degreeYearNumericUpDown";
            this.degreeYearNumericUpDown.Size = new System.Drawing.Size(160, 24);
            this.degreeYearNumericUpDown.TabIndex = 2;
            this.degreeYearNumericUpDown.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            this.degreeYearNumericUpDown.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.degreeYearNumericUpDown.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // addDegreeButton
            //
            this.addDegreeButton.Location = new System.Drawing.Point(353, 215);
            this.addDegreeButton.Name = "addDegreeButton";
            this.addDegreeButton.Size = new System.Drawing.Size(216, 34);
            this.addDegreeButton.TabIndex = 3;
            this.addDegreeButton.Text = "Добавить учёную степень";
            this.addDegreeButton.UseVisualStyleBackColor = true;
            this.addDegreeButton.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.addDegreeButton.Click += new System.EventHandler(this.AddDegreeButton_Click);
            //
            // detailsGroupBox
            //
            this.detailsGroupBox.Location = new System.Drawing.Point(608, 316);
            this.detailsGroupBox.Name = "detailsGroupBox";
            this.detailsGroupBox.Size = new System.Drawing.Size(468, 290);
            this.detailsGroupBox.TabIndex = 2;
            this.detailsGroupBox.Text = "Сведения о сотруднике";
            this.detailsGroupBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.detailsGroupBox.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.detailsGroupBox.TabStop = false;
            this.detailsGroupBox.Controls.Add(this.employeeInfoTextBox);
            this.detailsGroupBox.Controls.Add(this.deleteEmployeeButton);
            //
            // employeeInfoTextBox
            //
            this.employeeInfoTextBox.Location = new System.Drawing.Point(13, 27);
            this.employeeInfoTextBox.Name = "employeeInfoTextBox";
            this.employeeInfoTextBox.Size = new System.Drawing.Size(442, 202);
            this.employeeInfoTextBox.TabIndex = 0;
            this.employeeInfoTextBox.Multiline = true;
            this.employeeInfoTextBox.ReadOnly = true;
            this.employeeInfoTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.employeeInfoTextBox.BackColor = System.Drawing.SystemColors.Window;
            this.employeeInfoTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            //
            // deleteEmployeeButton
            //
            this.deleteEmployeeButton.Location = new System.Drawing.Point(239, 239);
            this.deleteEmployeeButton.Name = "deleteEmployeeButton";
            this.deleteEmployeeButton.Size = new System.Drawing.Size(216, 34);
            this.deleteEmployeeButton.TabIndex = 1;
            this.deleteEmployeeButton.Text = "Удалить сотрудника…";
            this.deleteEmployeeButton.UseVisualStyleBackColor = true;
            this.deleteEmployeeButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.deleteEmployeeButton.Click += new System.EventHandler(this.DeleteEmployeeButton_Click);
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1100, 630);
            this.Controls.Add(this.mainLayout);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(980, 580);
            this.Name = "MainForm";
            this.Padding = new System.Windows.Forms.Padding(12);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Учёт сотрудников";
            ((System.ComponentModel.ISupportInitialize)(this.employeesDataGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.salaryNumericUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.newSalaryNumericUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.certificateYearNumericUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.degreeYearNumericUpDown)).EndInit();
            this.detailsGroupBox.ResumeLayout(false);
            this.detailsGroupBox.PerformLayout();
            this.degreeTab.ResumeLayout(false);
            this.degreeTab.PerformLayout();
            this.englishTab.ResumeLayout(false);
            this.englishTab.PerformLayout();
            this.bankTab.ResumeLayout(false);
            this.salaryTab.ResumeLayout(false);
            this.addTab.ResumeLayout(false);
            this.addTab.PerformLayout();
            this.operationsTabControl.ResumeLayout(false);
            this.employeesGroupBox.ResumeLayout(false);
            this.mainLayout.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel mainLayout;
        private System.Windows.Forms.GroupBox employeesGroupBox;
        private System.Windows.Forms.DataGridView employeesDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn nameColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn positionColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn baseSalaryColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn bankNameColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn calculatedSalaryColumn;
        private System.Windows.Forms.TabControl operationsTabControl;
        private System.Windows.Forms.TabPage addTab;
        private System.Windows.Forms.TabPage salaryTab;
        private System.Windows.Forms.TabPage bankTab;
        private System.Windows.Forms.TabPage englishTab;
        private System.Windows.Forms.TabPage degreeTab;
        private System.Windows.Forms.Label nameCaption;
        private System.Windows.Forms.TextBox nameTextBox;
        private System.Windows.Forms.Label positionCaption;
        private System.Windows.Forms.ComboBox positionComboBox;
        private System.Windows.Forms.Label salaryCaption;
        private System.Windows.Forms.NumericUpDown salaryNumericUpDown;
        private System.Windows.Forms.Label bankCaption;
        private System.Windows.Forms.ComboBox bankComboBox;
        private System.Windows.Forms.Button addEmployeeButton;
        private System.Windows.Forms.Label currentSalaryCaption;
        private System.Windows.Forms.Label currentSalaryLabel;
        private System.Windows.Forms.Label newSalaryCaption;
        private System.Windows.Forms.NumericUpDown newSalaryNumericUpDown;
        private System.Windows.Forms.Button changeSalaryButton;
        private System.Windows.Forms.Label currentBankCaption;
        private System.Windows.Forms.Label currentBankLabel;
        private System.Windows.Forms.Label newBankCaption;
        private System.Windows.Forms.ComboBox newBankComboBox;
        private System.Windows.Forms.Button changeBankButton;
        private System.Windows.Forms.Label languageLevelCaption;
        private System.Windows.Forms.Label languageLevelLabel;
        private System.Windows.Forms.Label certificateTitleCaption;
        private System.Windows.Forms.TextBox certificateTitleTextBox;
        private System.Windows.Forms.Label certificateYearCaption;
        private System.Windows.Forms.NumericUpDown certificateYearNumericUpDown;
        private System.Windows.Forms.Button addEnglishButton;
        private System.Windows.Forms.Label scienceAreaCaption;
        private System.Windows.Forms.TextBox scienceAreaTextBox;
        private System.Windows.Forms.Label dissertationTitleCaption;
        private System.Windows.Forms.TextBox dissertationTitleTextBox;
        private System.Windows.Forms.Label degreeYearCaption;
        private System.Windows.Forms.NumericUpDown degreeYearNumericUpDown;
        private System.Windows.Forms.Button addDegreeButton;
        private System.Windows.Forms.GroupBox detailsGroupBox;
        private System.Windows.Forms.TextBox employeeInfoTextBox;
        private System.Windows.Forms.Button deleteEmployeeButton;
    }
}

