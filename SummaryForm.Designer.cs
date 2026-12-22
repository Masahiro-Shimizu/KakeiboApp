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
            TabPage = new TabPage();
            yearPlot = new ScottPlot.WinForms.FormsPlot();
            closeButton = new Button();
            summaryCloseButton = new Button();
            summaryTabControl.SuspendLayout();
            monthTabPage.SuspendLayout();
            TabPage.SuspendLayout();
            SuspendLayout();
            // 
            // prevMonthButton
            // 
            prevMonthButton.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 128);
            prevMonthButton.Location = new Point(12, 12);
            prevMonthButton.Name = "prevMonthButton";
            prevMonthButton.Size = new Size(27, 27);
            prevMonthButton.TabIndex = 0;
            prevMonthButton.Text = "◀";
            prevMonthButton.UseVisualStyleBackColor = true;
            prevMonthButton.Click += prevMonthButton_Click;
            // 
            // monthPicker
            // 
            monthPicker.CalendarFont = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 128);
            monthPicker.CustomFormat = "yyyy年MM月";
            monthPicker.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 128);
            monthPicker.Format = DateTimePickerFormat.Custom;
            monthPicker.Location = new Point(45, 14);
            monthPicker.Name = "monthPicker";
            monthPicker.Size = new Size(155, 29);
            monthPicker.TabIndex = 1;
            monthPicker.ValueChanged += monthPicker_ValueChanged;
            // 
            // nextMonthButton
            // 
            nextMonthButton.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 128);
            nextMonthButton.Location = new Point(206, 12);
            nextMonthButton.Name = "nextMonthButton";
            nextMonthButton.Size = new Size(37, 26);
            nextMonthButton.TabIndex = 2;
            nextMonthButton.Text = "▶";
            nextMonthButton.UseVisualStyleBackColor = true;
            nextMonthButton.Click += nextMonthButton_Click;
            // 
            // summaryTabControl
            // 
            summaryTabControl.Controls.Add(monthTabPage);
            summaryTabControl.Controls.Add(TabPage);
            summaryTabControl.Location = new Point(12, 62);
            summaryTabControl.Name = "summaryTabControl";
            summaryTabControl.SelectedIndex = 0;
            summaryTabControl.Size = new Size(960, 361);
            summaryTabControl.TabIndex = 3;
            // 
            // monthTabPage
            // 
            monthTabPage.Controls.Add(categoryPlot);
            monthTabPage.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 128);
            monthTabPage.Location = new Point(4, 24);
            monthTabPage.Name = "monthTabPage";
            monthTabPage.Padding = new Padding(3);
            monthTabPage.Size = new Size(952, 333);
            monthTabPage.TabIndex = 0;
            monthTabPage.Text = "月別";
            monthTabPage.UseVisualStyleBackColor = true;
            // 
            // categoryPlot
            // 
            categoryPlot.Dock = DockStyle.Fill;
            categoryPlot.Location = new Point(3, 3);
            categoryPlot.Margin = new Padding(2);
            categoryPlot.Name = "categoryPlot";
            categoryPlot.Size = new Size(946, 327);
            categoryPlot.TabIndex = 0;
            // 
            // TabPage
            // 
            TabPage.Controls.Add(yearPlot);
            TabPage.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 128);
            TabPage.Location = new Point(4, 24);
            TabPage.Name = "TabPage";
            TabPage.Padding = new Padding(3);
            TabPage.Size = new Size(952, 333);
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
            yearPlot.Size = new Size(946, 327);
            yearPlot.TabIndex = 0;
            // 
            // closeButton
            // 
            closeButton.Location = new Point(0, 0);
            closeButton.Name = "closeButton";
            closeButton.Size = new Size(75, 23);
            closeButton.TabIndex = 6;
            // 
            // summaryCloseButton
            // 
            summaryCloseButton.Location = new Point(869, 437);
            summaryCloseButton.Margin = new Padding(2);
            summaryCloseButton.Name = "summaryCloseButton";
            summaryCloseButton.Size = new Size(99, 30);
            summaryCloseButton.TabIndex = 5;
            summaryCloseButton.Text = "閉じる";
            summaryCloseButton.UseVisualStyleBackColor = true;
            summaryCloseButton.Click += summaryCloseButton_Click;
            // 
            // SummaryForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 476);
            Controls.Add(summaryCloseButton);
            Controls.Add(closeButton);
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
        private Button closeButton;
        private Button summaryCloseButton;
        private ScottPlot.WinForms.FormsPlot categoryPlot;
        private ScottPlot.WinForms.FormsPlot yearPlot;
    }
}