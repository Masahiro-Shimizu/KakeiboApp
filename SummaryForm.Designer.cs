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
            yearTabPage = new TabPage();
            yearPlot = new ScottPlot.WinForms.FormsPlot();
            summaryCloseButton = new Button();
            summaryTabControl.SuspendLayout();
            monthTabPage.SuspendLayout();
            yearTabPage.SuspendLayout();
            SuspendLayout();
            // 
            // prevMonthButton
            // 
            prevMonthButton.Font = new Font("Yu Gothic UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 128);
            prevMonthButton.Location = new Point(22, 26);
            prevMonthButton.Margin = new Padding(6);
            prevMonthButton.Name = "prevMonthButton";
            prevMonthButton.Size = new Size(80, 83);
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
            monthPicker.Location = new Point(113, 26);
            monthPicker.Margin = new Padding(6);
            monthPicker.Name = "monthPicker";
            monthPicker.Size = new Size(284, 71);
            monthPicker.TabIndex = 1;
            monthPicker.ValueChanged += monthPicker_ValueChanged;
            // 
            // nextMonthButton
            // 
            nextMonthButton.Font = new Font("Yu Gothic UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 128);
            nextMonthButton.Location = new Point(412, 21);
            nextMonthButton.Margin = new Padding(6);
            nextMonthButton.Name = "nextMonthButton";
            nextMonthButton.Size = new Size(89, 94);
            nextMonthButton.TabIndex = 2;
            nextMonthButton.Text = "▶";
            nextMonthButton.UseVisualStyleBackColor = true;
            nextMonthButton.Click += nextMonthButton_Click;
            // 
            // summaryTabControl
            // 
            summaryTabControl.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            summaryTabControl.Controls.Add(monthTabPage);
            summaryTabControl.Controls.Add(yearTabPage);
            summaryTabControl.Font = new Font("Yu Gothic UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 128);
            summaryTabControl.Location = new Point(22, 132);
            summaryTabControl.Margin = new Padding(6);
            summaryTabControl.Name = "summaryTabControl";
            summaryTabControl.SelectedIndex = 0;
            summaryTabControl.Size = new Size(1783, 907);
            summaryTabControl.TabIndex = 3;
            summaryTabControl.SelectedIndexChanged += summaryTabControl_SelectedIndexChanged;
            // 
            // monthTabPage
            // 
            monthTabPage.Controls.Add(categoryPlot);
            monthTabPage.Controls.Add(monthTotalLabel);
            monthTabPage.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 128);
            monthTabPage.Location = new Point(8, 79);
            monthTabPage.Margin = new Padding(6);
            monthTabPage.Name = "monthTabPage";
            monthTabPage.Padding = new Padding(6);
            monthTabPage.Size = new Size(1767, 820);
            monthTabPage.TabIndex = 0;
            monthTabPage.Text = "月別";
            monthTabPage.UseVisualStyleBackColor = true;
            // 
            // categoryPlot
            // 
            categoryPlot.Dock = DockStyle.Fill;
            categoryPlot.Font = new Font("Yu Gothic UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 128);
            categoryPlot.Location = new Point(6, 6);
            categoryPlot.Margin = new Padding(4);
            categoryPlot.MinimumSize = new Size(1746, 704);
            categoryPlot.Name = "categoryPlot";
            categoryPlot.Size = new Size(1755, 716);
            categoryPlot.TabIndex = 0;
            // 
            // monthTotalLabel
            // 
            monthTotalLabel.Dock = DockStyle.Bottom;
            monthTotalLabel.Font = new Font("Yu Gothic UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 128);
            monthTotalLabel.Location = new Point(6, 722);
            monthTotalLabel.Margin = new Padding(6, 0, 6, 0);
            monthTotalLabel.Name = "monthTotalLabel";
            monthTotalLabel.Size = new Size(1755, 92);
            monthTotalLabel.TabIndex = 1;
            monthTotalLabel.Text = "label1";
            monthTotalLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // yearTabPage
            // 
            yearTabPage.Controls.Add(yearPlot);
            yearTabPage.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 128);
            yearTabPage.Location = new Point(8, 79);
            yearTabPage.Margin = new Padding(6);
            yearTabPage.Name = "yearTabPage";
            yearTabPage.Padding = new Padding(6);
            yearTabPage.Size = new Size(1767, 820);
            yearTabPage.TabIndex = 1;
            yearTabPage.Text = "年別";
            yearTabPage.UseVisualStyleBackColor = true;
            // 
            // yearPlot
            // 
            yearPlot.Dock = DockStyle.Fill;
            yearPlot.Location = new Point(6, 6);
            yearPlot.Margin = new Padding(4);
            yearPlot.Name = "yearPlot";
            yearPlot.Size = new Size(1755, 808);
            yearPlot.TabIndex = 0;
            // 
            // summaryCloseButton
            // 
            summaryCloseButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            summaryCloseButton.Font = new Font("Yu Gothic UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 128);
            summaryCloseButton.Location = new Point(1614, 1050);
            summaryCloseButton.Margin = new Padding(4);
            summaryCloseButton.Name = "summaryCloseButton";
            summaryCloseButton.Size = new Size(191, 83);
            summaryCloseButton.TabIndex = 5;
            summaryCloseButton.Text = "閉じる";
            summaryCloseButton.UseVisualStyleBackColor = true;
            summaryCloseButton.Click += summaryCloseButton_Click;
            // 
            // SummaryForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1827, 1137);
            Controls.Add(summaryCloseButton);
            Controls.Add(summaryTabControl);
            Controls.Add(nextMonthButton);
            Controls.Add(monthPicker);
            Controls.Add(prevMonthButton);
            Margin = new Padding(6);
            Name = "SummaryForm";
            Text = "集計";
            summaryTabControl.ResumeLayout(false);
            monthTabPage.ResumeLayout(false);
            yearTabPage.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Button prevMonthButton;
        private DateTimePicker monthPicker;
        private Button nextMonthButton;
        private TabControl summaryTabControl;
        private TabPage monthTabPage;
        private TabPage yearTabPage;
        private Button summaryCloseButton;
        private ScottPlot.WinForms.FormsPlot categoryPlot;
        private ScottPlot.WinForms.FormsPlot yearPlot;
        private Label monthTotalLabel;
    }
}