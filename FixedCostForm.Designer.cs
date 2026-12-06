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
            guideLabel.Location = new Point(-16, -4);
            guideLabel.Name = "guideLabel";
            guideLabel.Size = new Size(2567, 106);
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
            fixedTableLayoutPanel.Location = new Point(12, 105);
            fixedTableLayoutPanel.Name = "fixedTableLayoutPanel";
            fixedTableLayoutPanel.RowCount = 2;
            fixedTableLayoutPanel.RowStyles.Add(new RowStyle());
            fixedTableLayoutPanel.RowStyles.Add(new RowStyle());
            fixedTableLayoutPanel.Size = new Size(2417, 176);
            fixedTableLayoutPanel.TabIndex = 25;
            // 
            // fixedCategoryLabel
            // 
            fixedCategoryLabel.AutoSize = true;
            fixedCategoryLabel.Font = new Font("Yu Gothic UI", 19.875F);
            fixedCategoryLabel.Location = new Point(486, 0);
            fixedCategoryLabel.Name = "fixedCategoryLabel";
            fixedCategoryLabel.Size = new Size(218, 71);
            fixedCategoryLabel.TabIndex = 35;
            fixedCategoryLabel.Text = "カテゴリー";
            // 
            // fixedMemoLabel
            // 
            fixedMemoLabel.AutoSize = true;
            fixedMemoLabel.Font = new Font("Yu Gothic UI", 19.875F);
            fixedMemoLabel.Location = new Point(1935, 0);
            fixedMemoLabel.Name = "fixedMemoLabel";
            fixedMemoLabel.Size = new Size(106, 71);
            fixedMemoLabel.TabIndex = 34;
            fixedMemoLabel.Text = "メモ";
            // 
            // payeeTextBox
            // 
            payeeTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            payeeTextBox.Font = new Font("Yu Gothic UI", 18F);
            payeeTextBox.Location = new Point(1452, 88);
            payeeTextBox.Name = "payeeTextBox";
            payeeTextBox.Size = new Size(477, 71);
            payeeTextBox.TabIndex = 33;
            // 
            // payeeLabel
            // 
            payeeLabel.AutoSize = true;
            payeeLabel.Font = new Font("Yu Gothic UI", 19.875F);
            payeeLabel.Location = new Point(1452, 0);
            payeeLabel.Name = "payeeLabel";
            payeeLabel.Size = new Size(189, 71);
            payeeLabel.TabIndex = 32;
            payeeLabel.Text = "支払先";
            // 
            // fixedAmountLabel
            // 
            fixedAmountLabel.AutoSize = true;
            fixedAmountLabel.Font = new Font("Yu Gothic UI", 19.875F);
            fixedAmountLabel.Location = new Point(969, 0);
            fixedAmountLabel.Name = "fixedAmountLabel";
            fixedAmountLabel.Size = new Size(136, 71);
            fixedAmountLabel.TabIndex = 31;
            fixedAmountLabel.Text = "金額";
            // 
            // fixedMemoTextBox
            // 
            fixedMemoTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            fixedMemoTextBox.Font = new Font("Yu Gothic UI", 18F);
            fixedMemoTextBox.Location = new Point(1935, 88);
            fixedMemoTextBox.Name = "fixedMemoTextBox";
            fixedMemoTextBox.Size = new Size(479, 71);
            fixedMemoTextBox.TabIndex = 30;
            // 
            // fixedAmountTextBox
            // 
            fixedAmountTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            fixedAmountTextBox.Font = new Font("Yu Gothic UI", 18F);
            fixedAmountTextBox.Location = new Point(969, 88);
            fixedAmountTextBox.Name = "fixedAmountTextBox";
            fixedAmountTextBox.Size = new Size(477, 71);
            fixedAmountTextBox.TabIndex = 28;
            // 
            // fixedNameTextBox
            // 
            fixedNameTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            fixedNameTextBox.Font = new Font("Yu Gothic UI", 18F);
            fixedNameTextBox.Location = new Point(3, 88);
            fixedNameTextBox.Name = "fixedNameTextBox";
            fixedNameTextBox.Size = new Size(477, 71);
            fixedNameTextBox.TabIndex = 26;
            // 
            // fixedCategoryComboBox
            // 
            fixedCategoryComboBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            fixedCategoryComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            fixedCategoryComboBox.Font = new Font("Yu Gothic UI", 18F);
            fixedCategoryComboBox.FormattingEnabled = true;
            fixedCategoryComboBox.Items.AddRange(new object[] { "食費", "生活用品費", "交際費", "交通費", "衣服費", "教養娯楽費", "医療費", "特別費", "通信費", "車両費", "住居費", "水道光熱費", "税金・社会保険料", "保険料", "給料", "年金", "その他の収入" });
            fixedCategoryComboBox.Location = new Point(486, 87);
            fixedCategoryComboBox.Name = "fixedCategoryComboBox";
            fixedCategoryComboBox.Size = new Size(477, 73);
            fixedCategoryComboBox.TabIndex = 27;
            // 
            // fixedNameLabel
            // 
            fixedNameLabel.AutoSize = true;
            fixedNameLabel.Font = new Font("Yu Gothic UI", 19.875F);
            fixedNameLabel.Location = new Point(3, 0);
            fixedNameLabel.Name = "fixedNameLabel";
            fixedNameLabel.Size = new Size(136, 71);
            fixedNameLabel.TabIndex = 0;
            fixedNameLabel.Text = "名前";
            // 
            // fixedDeleteButton
            // 
            fixedDeleteButton.Font = new Font("Yu Gothic UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 128);
            fixedDeleteButton.Location = new Point(1947, 287);
            fixedDeleteButton.Name = "fixedDeleteButton";
            fixedDeleteButton.Size = new Size(225, 75);
            fixedDeleteButton.TabIndex = 26;
            fixedDeleteButton.Text = "削除";
            fixedDeleteButton.UseVisualStyleBackColor = true;
            fixedDeleteButton.Click += fixedDeleteButton_Click;
            // 
            // fixedAddButton
            // 
            fixedAddButton.Font = new Font("Yu Gothic UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 128);
            fixedAddButton.Location = new Point(2201, 287);
            fixedAddButton.Name = "fixedAddButton";
            fixedAddButton.Size = new Size(225, 75);
            fixedAddButton.TabIndex = 27;
            fixedAddButton.Text = "追加";
            fixedAddButton.UseVisualStyleBackColor = true;
            fixedAddButton.Click += fixedAddButton_Click;
            // 
            // closeButton
            // 
            closeButton.Font = new Font("Yu Gothic UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 128);
            closeButton.Location = new Point(2204, 1311);
            closeButton.Name = "closeButton";
            closeButton.Size = new Size(225, 75);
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
            fixedCostsDataGridView.Location = new Point(12, 397);
            fixedCostsDataGridView.Name = "fixedCostsDataGridView";
            fixedCostsDataGridView.ReadOnly = true;
            fixedCostsDataGridView.RowHeadersWidth = 82;
            fixedCostsDataGridView.RowTemplate.Height = 50;
            fixedCostsDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            fixedCostsDataGridView.Size = new Size(2417, 870);
            fixedCostsDataGridView.TabIndex = 29;
            // 
            // FixedCostForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(2441, 1398);
            Controls.Add(fixedCostsDataGridView);
            Controls.Add(closeButton);
            Controls.Add(fixedAddButton);
            Controls.Add(fixedDeleteButton);
            Controls.Add(fixedTableLayoutPanel);
            Controls.Add(guideLabel);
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