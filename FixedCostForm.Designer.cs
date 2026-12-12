namespace KakeiboApp
{
    partial class FixedCostForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            guideLabel = new Label();
            fixedTableLayoutPanel = new TableLayoutPanel();
            fixedCategoryLabel = new Label();
            fixedMemoLabel = new Label();
            payeeTextBox = new TextBox();
            payeeLabel = new Label();
            fixedAmountLabel = new Label();
            fixedMemoTextBox = new TextBox();
            fixedAmountTextBox = new TextBox();
            fixedNameTextBox = new TextBox();
            fixedCategoryComboBox = new ComboBox();
            fixedNameLabel = new Label();
            fixedDeleteButton = new Button();
            fixedAddButton = new Button();
            closeButton = new Button();
            fixedCostsDataGridView = new DataGridView();
            fixedTableLayoutPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)fixedCostsDataGridView).BeginInit();
            SuspendLayout();
            // 
            // guideLabel
            // 
            guideLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            guideLabel.BackColor = Color.Aquamarine;
            guideLabel.Font = new Font("Yu Gothic UI", 19.875F, FontStyle.Regular, GraphicsUnit.Point, 128);
            guideLabel.Location = new Point(-9, -2);
            guideLabel.Margin = new Padding(2, 0, 2, 0);
            guideLabel.Name = "guideLabel";
            guideLabel.Size = new Size(1382, 50);
            guideLabel.TabIndex = 24;
            guideLabel.Text = "よく払うもの(家賃・新聞代など)を登録してね。登録したものは、家計簿の画面で選べるようになるよ";
            guideLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // fixedTableLayoutPanel
            // 
            fixedTableLayoutPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            fixedTableLayoutPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            fixedTableLayoutPanel.ColumnCount = 5;
            fixedTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            fixedTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            fixedTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            fixedTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            fixedTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            fixedTableLayoutPanel.Controls.Add(fixedCategoryLabel, 1, 0);
            fixedTableLayoutPanel.Controls.Add(fixedMemoLabel, 4, 0);
            fixedTableLayoutPanel.Controls.Add(payeeTextBox, 3, 1);
            fixedTableLayoutPanel.Controls.Add(payeeLabel, 3, 0);
            fixedTableLayoutPanel.Controls.Add(fixedAmountLabel, 2, 0);
            fixedTableLayoutPanel.Controls.Add(fixedMemoTextBox, 4, 1);
            fixedTableLayoutPanel.Controls.Add(fixedAmountTextBox, 2, 1);
            fixedTableLayoutPanel.Controls.Add(fixedNameTextBox, 0, 1);
            fixedTableLayoutPanel.Controls.Add(fixedCategoryComboBox, 1, 1);
            fixedTableLayoutPanel.Controls.Add(fixedNameLabel, 0, 0);
            fixedTableLayoutPanel.Location = new Point(6, 49);
            fixedTableLayoutPanel.Margin = new Padding(2, 1, 2, 1);
            fixedTableLayoutPanel.Name = "fixedTableLayoutPanel";
            fixedTableLayoutPanel.RowCount = 2;
            fixedTableLayoutPanel.RowStyles.Add(new RowStyle());
            fixedTableLayoutPanel.RowStyles.Add(new RowStyle());
            fixedTableLayoutPanel.Size = new Size(1301, 82);
            fixedTableLayoutPanel.TabIndex = 25;
            // 
            // fixedCategoryLabel
            // 
            fixedCategoryLabel.AutoSize = true;
            fixedCategoryLabel.Font = new Font("Yu Gothic UI", 19.875F);
            fixedCategoryLabel.Location = new Point(262, 0);
            fixedCategoryLabel.Margin = new Padding(2, 0, 2, 0);
            fixedCategoryLabel.Name = "fixedCategoryLabel";
            fixedCategoryLabel.Size = new Size(112, 37);
            fixedCategoryLabel.TabIndex = 35;
            fixedCategoryLabel.Text = "カテゴリー";
            // 
            // fixedMemoLabel
            // 
            fixedMemoLabel.AutoSize = true;
            fixedMemoLabel.Font = new Font("Yu Gothic UI", 19.875F);
            fixedMemoLabel.Location = new Point(1042, 0);
            fixedMemoLabel.Margin = new Padding(2, 0, 2, 0);
            fixedMemoLabel.Name = "fixedMemoLabel";
            fixedMemoLabel.Size = new Size(56, 37);
            fixedMemoLabel.TabIndex = 34;
            fixedMemoLabel.Text = "メモ";
            // 
            // payeeTextBox
            // 
            payeeTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            payeeTextBox.Font = new Font("Yu Gothic UI", 18F);
            payeeTextBox.Location = new Point(782, 40);
            payeeTextBox.Margin = new Padding(2, 1, 2, 1);
            payeeTextBox.Name = "payeeTextBox";
            payeeTextBox.Size = new Size(256, 39);
            payeeTextBox.TabIndex = 33;
            // 
            // payeeLabel
            // 
            payeeLabel.AutoSize = true;
            payeeLabel.Font = new Font("Yu Gothic UI", 19.875F);
            payeeLabel.Location = new Point(782, 0);
            payeeLabel.Margin = new Padding(2, 0, 2, 0);
            payeeLabel.Name = "payeeLabel";
            payeeLabel.Size = new Size(98, 37);
            payeeLabel.TabIndex = 32;
            payeeLabel.Text = "支払先";
            // 
            // fixedAmountLabel
            // 
            fixedAmountLabel.AutoSize = true;
            fixedAmountLabel.Font = new Font("Yu Gothic UI", 19.875F);
            fixedAmountLabel.Location = new Point(522, 0);
            fixedAmountLabel.Margin = new Padding(2, 0, 2, 0);
            fixedAmountLabel.Name = "fixedAmountLabel";
            fixedAmountLabel.Size = new Size(71, 37);
            fixedAmountLabel.TabIndex = 31;
            fixedAmountLabel.Text = "金額";
            // 
            // fixedMemoTextBox
            // 
            fixedMemoTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            fixedMemoTextBox.Font = new Font("Yu Gothic UI", 18F);
            fixedMemoTextBox.Location = new Point(1042, 40);
            fixedMemoTextBox.Margin = new Padding(2, 1, 2, 1);
            fixedMemoTextBox.Name = "fixedMemoTextBox";
            fixedMemoTextBox.Size = new Size(257, 39);
            fixedMemoTextBox.TabIndex = 30;
            // 
            // fixedAmountTextBox
            // 
            fixedAmountTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            fixedAmountTextBox.Font = new Font("Yu Gothic UI", 18F);
            fixedAmountTextBox.Location = new Point(522, 40);
            fixedAmountTextBox.Margin = new Padding(2, 1, 2, 1);
            fixedAmountTextBox.Name = "fixedAmountTextBox";
            fixedAmountTextBox.Size = new Size(256, 39);
            fixedAmountTextBox.TabIndex = 28;
            // 
            // fixedNameTextBox
            // 
            fixedNameTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            fixedNameTextBox.Font = new Font("Yu Gothic UI", 18F);
            fixedNameTextBox.Location = new Point(2, 40);
            fixedNameTextBox.Margin = new Padding(2, 1, 2, 1);
            fixedNameTextBox.Name = "fixedNameTextBox";
            fixedNameTextBox.Size = new Size(256, 39);
            fixedNameTextBox.TabIndex = 26;
            // 
            // fixedCategoryComboBox
            // 
            fixedCategoryComboBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            fixedCategoryComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            fixedCategoryComboBox.Font = new Font("Yu Gothic UI", 18F);
            fixedCategoryComboBox.FormattingEnabled = true;
            fixedCategoryComboBox.Location = new Point(262, 39);
            fixedCategoryComboBox.Margin = new Padding(2, 1, 2, 1);
            fixedCategoryComboBox.Name = "fixedCategoryComboBox";
            fixedCategoryComboBox.Size = new Size(256, 40);
            fixedCategoryComboBox.TabIndex = 27;
            // 
            // fixedNameLabel
            // 
            fixedNameLabel.AutoSize = true;
            fixedNameLabel.Font = new Font("Yu Gothic UI", 19.875F);
            fixedNameLabel.Location = new Point(2, 0);
            fixedNameLabel.Margin = new Padding(2, 0, 2, 0);
            fixedNameLabel.Name = "fixedNameLabel";
            fixedNameLabel.Size = new Size(71, 37);
            fixedNameLabel.TabIndex = 0;
            fixedNameLabel.Text = "名前";
            // 
            // fixedDeleteButton
            // 
            fixedDeleteButton.Font = new Font("Yu Gothic UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 128);
            fixedDeleteButton.Location = new Point(1048, 135);
            fixedDeleteButton.Margin = new Padding(2, 1, 2, 1);
            fixedDeleteButton.Name = "fixedDeleteButton";
            fixedDeleteButton.Size = new Size(121, 35);
            fixedDeleteButton.TabIndex = 26;
            fixedDeleteButton.Text = "削除";
            fixedDeleteButton.UseVisualStyleBackColor = true;
            fixedDeleteButton.Click += fixedDeleteButton_Click;
            // 
            // fixedAddButton
            // 
            fixedAddButton.Font = new Font("Yu Gothic UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 128);
            fixedAddButton.Location = new Point(1185, 135);
            fixedAddButton.Margin = new Padding(2, 1, 2, 1);
            fixedAddButton.Name = "fixedAddButton";
            fixedAddButton.Size = new Size(121, 35);
            fixedAddButton.TabIndex = 27;
            fixedAddButton.Text = "追加";
            fixedAddButton.UseVisualStyleBackColor = true;
            fixedAddButton.Click += fixedAddButton_Click;
            // 
            // closeButton
            // 
            closeButton.Font = new Font("Yu Gothic UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 128);
            closeButton.Location = new Point(1187, 615);
            closeButton.Margin = new Padding(2, 1, 2, 1);
            closeButton.Name = "closeButton";
            closeButton.Size = new Size(121, 35);
            closeButton.TabIndex = 28;
            closeButton.Text = "閉じる";
            closeButton.UseVisualStyleBackColor = true;
            closeButton.Click += closeButton_Click;
            // 
            // fixedCostsDataGridView
            // 
            fixedCostsDataGridView.AllowUserToAddRows = false;
            fixedCostsDataGridView.AllowUserToDeleteRows = false;
            fixedCostsDataGridView.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            fixedCostsDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Yu Gothic UI", 16.125F, FontStyle.Regular, GraphicsUnit.Point, 128);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            fixedCostsDataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            fixedCostsDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Yu Gothic UI", 16.125F, FontStyle.Regular, GraphicsUnit.Point, 128);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            fixedCostsDataGridView.DefaultCellStyle = dataGridViewCellStyle2;
            fixedCostsDataGridView.Location = new Point(6, 186);
            fixedCostsDataGridView.Margin = new Padding(2, 1, 2, 1);
            fixedCostsDataGridView.Name = "fixedCostsDataGridView";
            fixedCostsDataGridView.ReadOnly = true;
            fixedCostsDataGridView.RowHeadersWidth = 82;
            fixedCostsDataGridView.RowTemplate.Height = 50;
            fixedCostsDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            fixedCostsDataGridView.Size = new Size(1301, 408);
            fixedCostsDataGridView.TabIndex = 29;
            // 
            // FixedCostForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1314, 655);
            Controls.Add(fixedCostsDataGridView);
            Controls.Add(closeButton);
            Controls.Add(fixedAddButton);
            Controls.Add(fixedDeleteButton);
            Controls.Add(fixedTableLayoutPanel);
            Controls.Add(guideLabel);
            Margin = new Padding(2, 1, 2, 1);
            Name = "FixedCostForm";
            Text = "固定費の設定";
            fixedTableLayoutPanel.ResumeLayout(false);
            fixedTableLayoutPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)fixedCostsDataGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label guideLabel;
        private TableLayoutPanel fixedTableLayoutPanel;
        private TextBox fixedMemoTextBox;
        private Label fixedNameLabel;
        private TextBox fixedAmountTextBox;
        private TextBox fixedNameTextBox;
        private ComboBox fixedCategoryComboBox;
        private Label fixedAmountLabel;
        private Label payeeLabel;
        private TextBox payeeTextBox;
        private Label fixedMemoLabel;
        private Button fixedDeleteButton;
        private Button fixedAddButton;
        private Button closeButton;
        private DataGridView fixedCostsDataGridView;
        private Label fixedCategoryLabel;
    }
}