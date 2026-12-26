namespace KakeiboApp
{
    partial class SummaryForm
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
            prevMonthButton = new Button();
            monthPicker = new DateTimePicker();
            nextMonthButton = new Button();
            summaryTabControl = new TabControl();
            monthTabPage = new TabPage();
            categoryPlot = new ScottPlot.WinForms.FormsPlot();
            monthTotalLabel = new Label();
            TabPage = new TabPage();
            yearPlot = new ScottPlot.WinForms.FormsPlot();
            summaryCloseButton = new Button();
            summaryTabControl.SuspendLayout();
            monthTabPage.SuspendLayout();
            TabPage.SuspendLayout();
            SuspendLayout();
            // 
            // prevMonthButton
            // 
            prevMonthButton.Font = new Font("Yu Gothic UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 128);
            prevMonthButton.Location = new Point(12, 12);
            prevMonthButton.Name = "prevMonthButton";
            prevMonthButton.Size = new Size(43, 39);
            prevMonthButton.TabIndex = 0;
            prevMonthButton.Text = "◀";
            prevMonthButton.UseVisualStyleBackColor = true;
            prevMonthButton.Click += prevMonthButton_Click;
            // 
            // monthPicker
            // 
            monthPicker.CalendarFont = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 128);
            monthPicker.CustomFormat = "yyyy年MM月";
            monthPicker.Font = new Font("Yu Gothic UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 128);
            monthPicker.Format = DateTimePickerFormat.Custom;
            monthPicker.Location = new Point(61, 12);
            monthPicker.Name = "monthPicker";
            monthPicker.Size = new Size(155, 39);
            monthPicker.TabIndex = 1;
            monthPicker.ValueChanged += monthPicker_ValueChanged;
            // 
            // nextMonthButton
            // 
            nextMonthButton.Font = new Font("Yu Gothic UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 128);
            nextMonthButton.Location = new Point(222, 10);
            nextMonthButton.Name = "nextMonthButton";
            nextMonthButton.Size = new Size(48, 44);
            nextMonthButton.TabIndex = 2;
            nextMonthButton.Text = "▶";
            nextMonthButton.UseVisualStyleBackColor = true;
            nextMonthButton.Click += nextMonthButton_Click;
            // 
            // summaryTabControl
            // 
            summaryTabControl.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            summaryTabControl.Controls.Add(monthTabPage);
            summaryTabControl.Controls.Add(TabPage);
            summaryTabControl.Font = new Font("Yu Gothic UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 128);
            summaryTabControl.Location = new Point(12, 62);
            summaryTabControl.Name = "summaryTabControl";
            summaryTabControl.SelectedIndex = 0;
            summaryTabControl.Size = new Size(960, 425);
            summaryTabControl.TabIndex = 3;
            // 
            // monthTabPage
            // 
            monthTabPage.Controls.Add(categoryPlot);
            monthTabPage.Controls.Add(monthTotalLabel);
            monthTabPage.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 128);
            monthTabPage.Location = new Point(4, 41);
            monthTabPage.Name = "monthTabPage";
            monthTabPage.Padding = new Padding(3);
            monthTabPage.Size = new Size(952, 380);
            monthTabPage.TabIndex = 0;
            monthTabPage.Text = "月別";
            monthTabPage.UseVisualStyleBackColor = true;
            // 
            // categoryPlot
            // 
            categoryPlot.Dock = DockStyle.Fill;
            categoryPlot.Font = new Font("Yu Gothic UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 128);
            categoryPlot.Location = new Point(3, 3);
            categoryPlot.Margin = new Padding(2);
            categoryPlot.MinimumSize = new Size(940, 330);
            categoryPlot.Name = "categoryPlot";
            categoryPlot.Size = new Size(946, 331);
            categoryPlot.TabIndex = 0;
            // 
            // monthTotalLabel
            // 
            monthTotalLabel.Dock = DockStyle.Bottom;
            monthTotalLabel.Font = new Font("Yu Gothic UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 128);
            monthTotalLabel.Location = new Point(3, 334);
            monthTotalLabel.Name = "monthTotalLabel";
            monthTotalLabel.Size = new Size(946, 43);
            monthTotalLabel.TabIndex = 1;
            monthTotalLabel.Text = "label1";
            monthTotalLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // TabPage
            // 
            TabPage.Controls.Add(yearPlot);
            TabPage.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 128);
            TabPage.Location = new Point(4, 24);
            TabPage.Name = "TabPage";
            TabPage.Padding = new Padding(3);
            TabPage.Size = new Size(952, 381);
            TabPage.TabIndex = 1;
            TabPage.Text = "年別";
            TabPage.UseVisualStyleBackColor = true;
            // 
            // yearPlot
            // 
            yearPlot.Dock = DockStyle.Fill;
            yearPlot.Location = new Point(3, 3);
            yearPlot.Margin = new Padding(2);
            yearPlot.Name = "yearPlot";
            yearPlot.Size = new Size(946, 375);
            yearPlot.TabIndex = 0;
            // 
            // summaryCloseButton
            // 
            summaryCloseButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            summaryCloseButton.Font = new Font("Yu Gothic UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 128);
            summaryCloseButton.Location = new Point(869, 492);
            summaryCloseButton.Margin = new Padding(2);
            summaryCloseButton.Name = "summaryCloseButton";
            summaryCloseButton.Size = new Size(103, 39);
            summaryCloseButton.TabIndex = 5;
            summaryCloseButton.Text = "閉じる";
            summaryCloseButton.UseVisualStyleBackColor = true;
            summaryCloseButton.Click += summaryCloseButton_Click;
            // 
            // SummaryForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 533);
            Controls.Add(summaryCloseButton);
            Controls.Add(summaryTabControl);
            Controls.Add(nextMonthButton);
            Controls.Add(monthPicker);
            Controls.Add(prevMonthButton);
            Name = "SummaryForm";
            Text = "集計";
            summaryTabControl.ResumeLayout(false);
            monthTabPage.ResumeLayout(false);
            TabPage.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Button prevMonthButton;
        private DateTimePicker monthPicker;
        private Button nextMonthButton;
        private TabControl summaryTabControl;
        private TabPage monthTabPage;
        private TabPage TabPage;
        private Button summaryCloseButton;
        private ScottPlot.WinForms.FormsPlot categoryPlot;
        private ScottPlot.WinForms.FormsPlot yearPlot;
        private Label monthTotalLabel;
    }
}