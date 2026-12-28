namespace GameRental_WinForms;

partial class ReportForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Код, который создаёт конструктор форм

    private void InitializeComponent()
    {
        reportBox = new System.Windows.Forms.ComboBox();
        fromLabel = new System.Windows.Forms.Label();
        fromBox = new System.Windows.Forms.DateTimePicker();
        toLabel = new System.Windows.Forms.Label();
        toBox = new System.Windows.Forms.DateTimePicker();
        reportText = new System.Windows.Forms.TextBox();
        infoLabel = new System.Windows.Forms.Label();
        saveButton = new System.Windows.Forms.Button();
        closeButton = new System.Windows.Forms.Button();
        SuspendLayout();
        //
        // reportBox
        //
        reportBox.Location = new System.Drawing.Point(16, 16);
        reportBox.Name = "reportBox";
        reportBox.Size = new System.Drawing.Size(230, 25);
        reportBox.TabIndex = 0;
        reportBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        reportBox.SelectedIndexChanged += Report_Changed;
        Controls.Add(reportBox);
        //
        // fromLabel
        //
        fromLabel.Location = new System.Drawing.Point(262, 19);
        fromLabel.Name = "fromLabel";
        fromLabel.Size = new System.Drawing.Size(20, 24);
        fromLabel.TabIndex = 1;
        fromLabel.Text = "с";
        Controls.Add(fromLabel);
        //
        // fromBox
        //
        fromBox.Location = new System.Drawing.Point(284, 16);
        fromBox.Name = "fromBox";
        fromBox.Size = new System.Drawing.Size(130, 25);
        fromBox.TabIndex = 2;
        fromBox.CustomFormat = "dd.MM.yyyy";
        fromBox.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
        fromBox.ValueChanged += Report_Changed;
        Controls.Add(fromBox);
        //
        // toLabel
        //
        toLabel.Location = new System.Drawing.Point(424, 19);
        toLabel.Name = "toLabel";
        toLabel.Size = new System.Drawing.Size(28, 24);
        toLabel.TabIndex = 3;
        toLabel.Text = "по";
        Controls.Add(toLabel);
        //
        // toBox
        //
        toBox.Location = new System.Drawing.Point(454, 16);
        toBox.Name = "toBox";
        toBox.Size = new System.Drawing.Size(130, 25);
        toBox.TabIndex = 4;
        toBox.CustomFormat = "dd.MM.yyyy";
        toBox.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
        toBox.ValueChanged += Report_Changed;
        Controls.Add(toBox);
        //
        // reportText
        //
        reportText.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        reportText.Location = new System.Drawing.Point(16, 54);
        reportText.Name = "reportText";
        reportText.Size = new System.Drawing.Size(728, 374);
        reportText.TabIndex = 5;
        reportText.BackColor = System.Drawing.SystemColors.Window;
        reportText.Font = new System.Drawing.Font("Consolas", 10F);
        reportText.Multiline = true;
        reportText.ReadOnly = true;
        reportText.ScrollBars = System.Windows.Forms.ScrollBars.Both;
        reportText.WordWrap = false;
        Controls.Add(reportText);
        //
        // infoLabel
        //
        infoLabel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        infoLabel.Location = new System.Drawing.Point(16, 436);
        infoLabel.Name = "infoLabel";
        infoLabel.Size = new System.Drawing.Size(728, 24);
        infoLabel.TabIndex = 6;
        infoLabel.AutoEllipsis = true;
        Controls.Add(infoLabel);
        //
        // saveButton
        //
        saveButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
        saveButton.Location = new System.Drawing.Point(454, 468);
        saveButton.Name = "saveButton";
        saveButton.Size = new System.Drawing.Size(170, 34);
        saveButton.TabIndex = 7;
        saveButton.Text = "Сохранить в файл";
        saveButton.UseVisualStyleBackColor = true;
        saveButton.Click += Save_Click;
        Controls.Add(saveButton);
        //
        // closeButton
        //
        closeButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
        closeButton.Location = new System.Drawing.Point(634, 468);
        closeButton.Name = "closeButton";
        closeButton.Size = new System.Drawing.Size(110, 34);
        closeButton.TabIndex = 8;
        closeButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        closeButton.Text = "Закрыть";
        closeButton.UseVisualStyleBackColor = true;
        Controls.Add(closeButton);
        //
        // ReportForm
        //
        AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
        ClientSize = new System.Drawing.Size(760, 516);
        CancelButton = closeButton;
        MinimizeBox = false;
        MinimumSize = new System.Drawing.Size(640, 360);
        ShowIcon = false;
        ShowInTaskbar = false;
        StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        Name = "ReportForm";
        Text = "Отчёты";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private System.Windows.Forms.ComboBox reportBox;
    private System.Windows.Forms.Label fromLabel;
    private System.Windows.Forms.DateTimePicker fromBox;
    private System.Windows.Forms.Label toLabel;
    private System.Windows.Forms.DateTimePicker toBox;
    private System.Windows.Forms.TextBox reportText;
    private System.Windows.Forms.Label infoLabel;
    private System.Windows.Forms.Button saveButton;
    private System.Windows.Forms.Button closeButton;
}
