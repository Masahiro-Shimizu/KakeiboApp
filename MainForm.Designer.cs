namespace KakeiboApp
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            dateLabel = new Label();
            menuStrip1 = new MenuStrip();
            ファイルToolStripMenuItem = new ToolStripMenuItem();
            設定ToolStripMenuItem = new ToolStripMenuItem();
            fixedCostToolStripMenuItem = new ToolStripMenuItem();
            categoryComboBox = new ComboBox();
            categoryLabel = new Label();
            memoLabel = new Label();
            memoTextBox = new TextBox();
            incomeRadioButton = new RadioButton();
            expenseRadioButton = new RadioButton();
            recordsDataGridView = new DataGridView();
            dateTimePicker = new DateTimePicker();
            addButton = new Button();
            summaryLabel = new Label();
            amountLabel = new Label();
            amountTextBox = new TextBox();
            deleteButton = new Button();
            prevMonthButton = new Button();
            monthPicker = new DateTimePicker();
            nextMonthButton = new Button();
            totalSummaryLabel = new Label();
            yearSummaryLabel = new Label();
            shopLabel = new Label();
            shopTextBox = new TextBox();
            inputTableLayoutPanel = new TableLayoutPanel();
            updateButton = new Button();
            cancelButton = new Button();
            guideLabel = new Label();
            inputFiexdLabel = new Label();
            fixedCostComboBox = new ComboBox();
            fixedCostButton = new Button();
            summaryPanel = new Panel();
            summaryToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)recordsDataGridView).BeginInit();
            inputTableLayoutPanel.SuspendLayout();
            summaryPanel.SuspendLayout();
            SuspendLayout();
            // 
            // dateLabel
            // 
            dateLabel.AutoSize = true;
            dateLabel.Font = new Font("Yu Gothic UI", 19.875F, FontStyle.Regular, GraphicsUnit.Point, 128);
            dateLabel.Location = new Point(2, 0);
            dateLabel.Margin = new Padding(2, 0, 2, 0);
            dateLabel.Name = "dateLabel";
            dateLabel.Size = new Size(71, 37);
            dateLabel.TabIndex = 0;
            dateLabel.Text = "日付";
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(32, 32);
            menuStrip1.Items.AddRange(new ToolStripItem[] { ファイルToolStripMenuItem, 設定ToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(3, 1, 0, 1);
            menuStrip1.Size = new Size(1320, 36);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // ファイルToolStripMenuItem
            // 
            ファイルToolStripMenuItem.Font = new Font("Yu Gothic UI", 16.125F, FontStyle.Regular, GraphicsUnit.Point, 128);
            ファイルToolStripMenuItem.Name = "ファイルToolStripMenuItem";
            ファイルToolStripMenuItem.Size = new Size(87, 34);
            ファイルToolStripMenuItem.Text = "ファイル";
            // 
            // 設定ToolStripMenuItem
            // 
            設定ToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { fixedCostToolStripMenuItem, summaryToolStripMenuItem });
            設定ToolStripMenuItem.Font = new Font("Yu Gothic UI", 16.125F, FontStyle.Regular, GraphicsUnit.Point, 128);
            設定ToolStripMenuItem.Name = "設定ToolStripMenuItem";
            設定ToolStripMenuItem.Size = new Size(69, 34);
            設定ToolStripMenuItem.Text = "設定";
            // 
            // fixedCostToolStripMenuItem
            // 
            fixedCostToolStripMenuItem.Font = new Font("Yu Gothic UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 128);
            fixedCostToolStripMenuItem.Name = "fixedCostToolStripMenuItem";
            fixedCostToolStripMenuItem.Size = new Size(180, 34);
            fixedCostToolStripMenuItem.Text = "固定費設定";
            fixedCostToolStripMenuItem.Click += fixedCostToolStripMenuItem_Click;
            // 
            // categoryComboBox
            // 
            categoryComboBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            categoryComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            categoryComboBox.Font = new Font("Yu Gothic UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 128);
            categoryComboBox.FormattingEnabled = true;
            categoryComboBox.Location = new Point(262, 38);
            categoryComboBox.Margin = new Padding(2, 1, 2, 1);
            categoryComboBox.Name = "categoryComboBox";
            categoryComboBox.Size = new Size(256, 40);
            categoryComboBox.TabIndex = 4;
            categoryComboBox.SelectedIndexChanged += categoryComboBox_SelectedIndexChanged;
            categoryComboBox.Enter += categoryComboBox_Enter;
            // 
            // categoryLabel
            // 
            categoryLabel.AutoSize = true;
            categoryLabel.Font = new Font("Yu Gothic UI", 19.875F);
            categoryLabel.Location = new Point(262, 0);
            categoryLabel.Margin = new Padding(2, 0, 2, 0);
            categoryLabel.Name = "categoryLabel";
            categoryLabel.Size = new Size(112, 37);
            categoryLabel.TabIndex = 7;
            categoryLabel.Text = "カテゴリー";
            // 
            // memoLabel
            // 
            memoLabel.AutoSize = true;
            memoLabel.Font = new Font("Yu Gothic UI", 19.875F);
            memoLabel.Location = new Point(1042, 0);
            memoLabel.Margin = new Padding(2, 0, 2, 0);
            memoLabel.Name = "memoLabel";
            memoLabel.Size = new Size(56, 37);
            memoLabel.TabIndex = 8;
            memoLabel.Text = "メモ";
            // 
            // memoTextBox
            // 
            memoTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            memoTextBox.Font = new Font("Yu Gothic UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 128);
            memoTextBox.Location = new Point(1042, 38);
            memoTextBox.Margin = new Padding(2, 1, 2, 1);
            memoTextBox.Name = "memoTextBox";
            memoTextBox.Size = new Size(259, 39);
            memoTextBox.TabIndex = 9;
            memoTextBox.Enter += memoTextBox_Enter;
            // 
            // incomeRadioButton
            // 
            incomeRadioButton.AutoSize = true;
            incomeRadioButton.Font = new Font("Yu Gothic UI", 18F);
            incomeRadioButton.Location = new Point(6, 166);
            incomeRadioButton.Margin = new Padding(2, 1, 2, 1);
            incomeRadioButton.Name = "incomeRadioButton";
            incomeRadioButton.Size = new Size(80, 36);
            incomeRadioButton.TabIndex = 10;
            incomeRadioButton.Text = "収入";
            incomeRadioButton.UseVisualStyleBackColor = true;
            incomeRadioButton.Enter += incomeRadioButton_Enter;
            // 
            // expenseRadioButton
            // 
            expenseRadioButton.AutoSize = true;
            expenseRadioButton.Checked = true;
            expenseRadioButton.Font = new Font("Yu Gothic UI", 18F);
            expenseRadioButton.Location = new Point(131, 166);
            expenseRadioButton.Margin = new Padding(2, 1, 2, 1);
            expenseRadioButton.Name = "expenseRadioButton";
            expenseRadioButton.Size = new Size(80, 36);
            expenseRadioButton.TabIndex = 11;
            expenseRadioButton.TabStop = true;
            expenseRadioButton.Text = "支出";
            expenseRadioButton.UseVisualStyleBackColor = true;
            expenseRadioButton.Enter += incomeRadioButton_Enter;
            // 
            // recordsDataGridView
            // 
            recordsDataGridView.AllowUserToAddRows = false;
            recordsDataGridView.AllowUserToOrderColumns = true;
            recordsDataGridView.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            recordsDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Yu Gothic UI", 16.125F, FontStyle.Regular, GraphicsUnit.Point, 128);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            recordsDataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            recordsDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Yu Gothic UI", 16.125F, FontStyle.Regular, GraphicsUnit.Point, 128);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            recordsDataGridView.DefaultCellStyle = dataGridViewCellStyle2;
            recordsDataGridView.Location = new Point(12, 336);
            recordsDataGridView.Margin = new Padding(2, 1, 2, 1);
            recordsDataGridView.Name = "recordsDataGridView";
            recordsDataGridView.ReadOnly = true;
            recordsDataGridView.RowHeadersWidth = 82;
            recordsDataGridView.RowTemplate.Height = 50;
            recordsDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            recordsDataGridView.Size = new Size(1297, 678);
            recordsDataGridView.TabIndex = 12;
            recordsDataGridView.CellClick += recordsDataGridView_CellClick;
            // 
            // dateTimePicker
            // 
            dateTimePicker.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            dateTimePicker.CalendarFont = new Font("Yu Gothic UI", 16.125F, FontStyle.Regular, GraphicsUnit.Point, 128);
            dateTimePicker.Font = new Font("Yu Gothic UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 128);
            dateTimePicker.Location = new Point(2, 38);
            dateTimePicker.Margin = new Padding(2, 1, 2, 1);
            dateTimePicker.Name = "dateTimePicker";
            dateTimePicker.Size = new Size(256, 39);
            dateTimePicker.TabIndex = 13;
            dateTimePicker.Enter += dateTimePicker_Enter;
            // 
            // addButton
            // 
            addButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            addButton.Font = new Font("Yu Gothic UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 128);
            addButton.Location = new Point(1193, 286);
            addButton.Margin = new Padding(2, 1, 2, 1);
            addButton.Name = "addButton";
            addButton.Size = new Size(116, 48);
            addButton.TabIndex = 14;
            addButton.Text = "追加";
            addButton.UseVisualStyleBackColor = true;
            addButton.Click += addButton_Click;
            addButton.Enter += addButton_Enter;
            // 
            // summaryLabel
            // 
            summaryLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            summaryLabel.AutoSize = true;
            summaryLabel.Font = new Font("Yu Gothic UI", 19.875F, FontStyle.Regular, GraphicsUnit.Point, 128);
            summaryLabel.Location = new Point(12, 21);
            summaryLabel.Margin = new Padding(2, 0, 2, 0);
            summaryLabel.Name = "summaryLabel";
            summaryLabel.Size = new Size(71, 37);
            summaryLabel.TabIndex = 15;
            summaryLabel.Text = "今月";
            // 
            // amountLabel
            // 
            amountLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            amountLabel.AutoSize = true;
            amountLabel.Font = new Font("Yu Gothic UI", 19.875F, FontStyle.Regular, GraphicsUnit.Point, 128);
            amountLabel.Location = new Point(522, 0);
            amountLabel.Margin = new Padding(2, 0, 2, 0);
            amountLabel.Name = "amountLabel";
            amountLabel.Size = new Size(256, 37);
            amountLabel.TabIndex = 16;
            amountLabel.Text = "金額";
            // 
            // amountTextBox
            // 
            amountTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            amountTextBox.Font = new Font("Yu Gothic UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 128);
            amountTextBox.Location = new Point(522, 38);
            amountTextBox.Margin = new Padding(2, 1, 2, 1);
            amountTextBox.Name = "amountTextBox";
            amountTextBox.Size = new Size(256, 39);
            amountTextBox.TabIndex = 17;
            amountTextBox.Enter += amountTextBox_Enter;
            // 
            // deleteButton
            // 
            deleteButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            deleteButton.Font = new Font("Yu Gothic UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 128);
            deleteButton.Location = new Point(927, 286);
            deleteButton.Margin = new Padding(2, 1, 2, 1);
            deleteButton.Name = "deleteButton";
            deleteButton.Size = new Size(121, 48);
            deleteButton.TabIndex = 18;
            deleteButton.Text = "削除";
            deleteButton.UseVisualStyleBackColor = true;
            deleteButton.Click += deleteButton_Click;
            // 
            // prevMonthButton
            // 
            prevMonthButton.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 128);
            prevMonthButton.Location = new Point(9, 279);
            prevMonthButton.Margin = new Padding(2, 1, 2, 1);
            prevMonthButton.Name = "prevMonthButton";
            prevMonthButton.Size = new Size(71, 37);
            prevMonthButton.TabIndex = 19;
            prevMonthButton.Text = "◀";
            prevMonthButton.UseVisualStyleBackColor = true;
            prevMonthButton.Click += prevMonthButton_Click;
            // 
            // monthPicker
            // 
            monthPicker.CalendarFont = new Font("Yu Gothic UI", 16.125F, FontStyle.Regular, GraphicsUnit.Point, 128);
            monthPicker.CustomFormat = "yyyy年MM月";
            monthPicker.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 128);
            monthPicker.Format = DateTimePickerFormat.Custom;
            monthPicker.Location = new Point(103, 290);
            monthPicker.Margin = new Padding(2, 1, 2, 1);
            monthPicker.Name = "monthPicker";
            monthPicker.Size = new Size(122, 29);
            monthPicker.TabIndex = 20;
            monthPicker.ValueChanged += monthPicker_ValueChanged;
            // 
            // nextMonthButton
            // 
            nextMonthButton.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 128);
            nextMonthButton.Location = new Point(252, 279);
            nextMonthButton.Margin = new Padding(2, 1, 2, 1);
            nextMonthButton.Name = "nextMonthButton";
            nextMonthButton.Size = new Size(71, 37);
            nextMonthButton.TabIndex = 21;
            nextMonthButton.Text = "▶";
            nextMonthButton.UseVisualStyleBackColor = true;
            nextMonthButton.Click += nextMonthButton_Click;
            // 
            // totalSummaryLabel
            // 
            totalSummaryLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            totalSummaryLabel.AutoSize = true;
            totalSummaryLabel.Font = new Font("Yu Gothic UI", 19.875F, FontStyle.Regular, GraphicsUnit.Point, 128);
            totalSummaryLabel.Location = new Point(12, 119);
            totalSummaryLabel.Margin = new Padding(2, 0, 2, 0);
            totalSummaryLabel.Name = "totalSummaryLabel";
            totalSummaryLabel.Size = new Size(98, 37);
            totalSummaryLabel.TabIndex = 22;
            totalSummaryLabel.Text = "全期間";
            // 
            // yearSummaryLabel
            // 
            yearSummaryLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            yearSummaryLabel.AutoSize = true;
            yearSummaryLabel.Font = new Font("Yu Gothic UI", 19.875F, FontStyle.Regular, GraphicsUnit.Point, 128);
            yearSummaryLabel.Location = new Point(11, 69);
            yearSummaryLabel.Margin = new Padding(2, 0, 2, 0);
            yearSummaryLabel.Name = "yearSummaryLabel";
            yearSummaryLabel.Size = new Size(71, 37);
            yearSummaryLabel.TabIndex = 24;
            yearSummaryLabel.Text = "今年";
            // 
            // shopLabel
            // 
            shopLabel.AutoSize = true;
            shopLabel.Font = new Font("Yu Gothic UI", 19.875F);
            shopLabel.Location = new Point(782, 0);
            shopLabel.Margin = new Padding(2, 0, 2, 0);
            shopLabel.Name = "shopLabel";
            shopLabel.Size = new Size(66, 37);
            shopLabel.TabIndex = 25;
            shopLabel.Text = "お店";
            // 
            // shopTextBox
            // 
            shopTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            shopTextBox.Font = new Font("Yu Gothic UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 128);
            shopTextBox.Location = new Point(782, 38);
            shopTextBox.Margin = new Padding(2, 1, 2, 1);
            shopTextBox.Name = "shopTextBox";
            shopTextBox.Size = new Size(256, 39);
            shopTextBox.TabIndex = 26;
            shopTextBox.Enter += shopTextBox_Enter;
            // 
            // inputTableLayoutPanel
            // 
            inputTableLayoutPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            inputTableLayoutPanel.ColumnCount = 5;
            inputTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            inputTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            inputTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            inputTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            inputTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            inputTableLayoutPanel.Controls.Add(dateLabel, 0, 0);
            inputTableLayoutPanel.Controls.Add(shopTextBox, 3, 1);
            inputTableLayoutPanel.Controls.Add(categoryLabel, 1, 0);
            inputTableLayoutPanel.Controls.Add(amountLabel, 2, 0);
            inputTableLayoutPanel.Controls.Add(shopLabel, 3, 0);
            inputTableLayoutPanel.Controls.Add(memoLabel, 4, 0);
            inputTableLayoutPanel.Controls.Add(dateTimePicker, 0, 1);
            inputTableLayoutPanel.Controls.Add(categoryComboBox, 1, 1);
            inputTableLayoutPanel.Controls.Add(amountTextBox, 2, 1);
            inputTableLayoutPanel.Controls.Add(memoTextBox, 4, 1);
            inputTableLayoutPanel.Location = new Point(6, 201);
            inputTableLayoutPanel.Margin = new Padding(2, 1, 2, 1);
            inputTableLayoutPanel.Name = "inputTableLayoutPanel";
            inputTableLayoutPanel.RowCount = 2;
            inputTableLayoutPanel.RowStyles.Add(new RowStyle());
            inputTableLayoutPanel.RowStyles.Add(new RowStyle());
            inputTableLayoutPanel.Size = new Size(1303, 77);
            inputTableLayoutPanel.TabIndex = 27;
            // 
            // updateButton
            // 
            updateButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            updateButton.Enabled = false;
            updateButton.Font = new Font("Yu Gothic UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 128);
            updateButton.Location = new Point(1065, 285);
            updateButton.Margin = new Padding(2, 1, 2, 1);
            updateButton.Name = "updateButton";
            updateButton.Size = new Size(116, 49);
            updateButton.TabIndex = 28;
            updateButton.Text = "更新";
            updateButton.UseVisualStyleBackColor = true;
            updateButton.Click += updateButton_Click;
            // 
            // cancelButton
            // 
            cancelButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cancelButton.Enabled = false;
            cancelButton.Font = new Font("Yu Gothic UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 128);
            cancelButton.Location = new Point(703, 286);
            cancelButton.Margin = new Padding(2, 1, 2, 1);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new Size(201, 48);
            cancelButton.TabIndex = 29;
            cancelButton.Text = "入力をやめる";
            cancelButton.UseVisualStyleBackColor = true;
            cancelButton.Click += cancelButton_Click;
            // 
            // guideLabel
            // 
            guideLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            guideLabel.BackColor = Color.Aquamarine;
            guideLabel.Font = new Font("Yu Gothic UI", 19.875F, FontStyle.Regular, GraphicsUnit.Point, 128);
            guideLabel.Location = new Point(-32, 31);
            guideLabel.Margin = new Padding(2, 0, 2, 0);
            guideLabel.Name = "guideLabel";
            guideLabel.Size = new Size(1418, 50);
            guideLabel.TabIndex = 23;
            guideLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // inputFiexdLabel
            // 
            inputFiexdLabel.AutoSize = true;
            inputFiexdLabel.Font = new Font("Yu Gothic UI", 19.875F, FontStyle.Regular, GraphicsUnit.Point, 128);
            inputFiexdLabel.Location = new Point(12, 112);
            inputFiexdLabel.Margin = new Padding(2, 0, 2, 0);
            inputFiexdLabel.Name = "inputFiexdLabel";
            inputFiexdLabel.Size = new Size(193, 37);
            inputFiexdLabel.TabIndex = 30;
            inputFiexdLabel.Text = "固定費から入力";
            // 
            // fixedCostComboBox
            // 
            fixedCostComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            fixedCostComboBox.Font = new Font("Yu Gothic UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 128);
            fixedCostComboBox.FormattingEnabled = true;
            fixedCostComboBox.Location = new Point(224, 113);
            fixedCostComboBox.Margin = new Padding(2, 1, 2, 1);
            fixedCostComboBox.Name = "fixedCostComboBox";
            fixedCostComboBox.Size = new Size(448, 40);
            fixedCostComboBox.TabIndex = 31;
            fixedCostComboBox.SelectedIndexChanged += fixedCostComboBox_SelectedIndexChanged;
            // 
            // fixedCostButton
            // 
            fixedCostButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            fixedCostButton.Font = new Font("Yu Gothic UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 128);
            fixedCostButton.Location = new Point(1137, 113);
            fixedCostButton.Margin = new Padding(2, 1, 2, 1);
            fixedCostButton.Name = "fixedCostButton";
            fixedCostButton.Size = new Size(170, 40);
            fixedCostButton.TabIndex = 32;
            fixedCostButton.Text = "固定費の設定";
            fixedCostButton.UseVisualStyleBackColor = true;
            fixedCostButton.Click += fixedCostToolStripMenuItem_Click;
            // 
            // summaryPanel
            // 
            summaryPanel.Controls.Add(summaryLabel);
            summaryPanel.Controls.Add(yearSummaryLabel);
            summaryPanel.Controls.Add(totalSummaryLabel);
            summaryPanel.Dock = DockStyle.Bottom;
            summaryPanel.Location = new Point(0, 468);
            summaryPanel.Name = "summaryPanel";
            summaryPanel.Size = new Size(1320, 165);
            summaryPanel.TabIndex = 33;
            // 
            // summaryToolStripMenuItem
            // 
            summaryToolStripMenuItem.Name = "summaryToolStripMenuItem";
            summaryToolStripMenuItem.Size = new Size(180, 34);
            summaryToolStripMenuItem.Text = "集計";
            summaryToolStripMenuItem.Click += summaryToolStripMenuItem_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1320, 633);
            Controls.Add(summaryPanel);
            Controls.Add(fixedCostButton);
            Controls.Add(fixedCostComboBox);
            Controls.Add(inputFiexdLabel);
            Controls.Add(cancelButton);
            Controls.Add(updateButton);
            Controls.Add(inputTableLayoutPanel);
            Controls.Add(guideLabel);
            Controls.Add(nextMonthButton);
            Controls.Add(monthPicker);
            Controls.Add(prevMonthButton);
            Controls.Add(deleteButton);
            Controls.Add(addButton);
            Controls.Add(recordsDataGridView);
            Controls.Add(expenseRadioButton);
            Controls.Add(incomeRadioButton);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Margin = new Padding(2, 1, 2, 1);
            MinimumSize = new Size(1336, 672);
            Name = "MainForm";
            Text = "家計簿";
            WindowState = FormWindowState.Maximized;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)recordsDataGridView).EndInit();
            inputTableLayoutPanel.ResumeLayout(false);
            inputTableLayoutPanel.PerformLayout();
            summaryPanel.ResumeLayout(false);
            summaryPanel.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label dateLabel;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem ファイルToolStripMenuItem;
        private ToolStripMenuItem 設定ToolStripMenuItem;
        private ComboBox categoryComboBox;
        private Label categoryLabel;
        private Label memoLabel;
        private TextBox memoTextBox;
        private RadioButton incomeRadioButton;
        private RadioButton expenseRadioButton;
        private DataGridView recordsDataGridView;
        private DateTimePicker dateTimePicker;
        private Button addButton;
        private Label summaryLabel;
        private Label amountLabel;
        private TextBox amountTextBox;
        private Button deleteButton;
        private Button prevMonthButton;
        private DateTimePicker monthPicker;
        private Button nextMonthButton;
        private Label totalSummaryLabel;
        private Label yearSummaryLabel;
        private Label shopLabel;
        private TextBox shopTextBox;
        private TableLayoutPanel inputTableLayoutPanel;
        private Button updateButton;
        private Button cancelButton;
        private Label guideLabel;
        private ToolStripMenuItem fixedCostToolStripMenuItem;
        private Label inputFiexdLabel;
        private ComboBox fixedCostComboBox;
        private Button fixedCostButton;
        private Panel summaryPanel;
        private ToolStripMenuItem summaryToolStripMenuItem;
    }
}
