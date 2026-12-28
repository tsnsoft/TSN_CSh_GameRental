namespace GameRental_WinForms;

partial class RentalForm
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
        gameLabel = new System.Windows.Forms.Label();
        gameBox = new System.Windows.Forms.ComboBox();
        clientLabel = new System.Windows.Forms.Label();
        clientBox = new System.Windows.Forms.ComboBox();
        dateOutLabel = new System.Windows.Forms.Label();
        dateOutBox = new System.Windows.Forms.DateTimePicker();
        datePlannedLabel = new System.Windows.Forms.Label();
        datePlannedBox = new System.Windows.Forms.DateTimePicker();
        dateReturnedLabel = new System.Windows.Forms.Label();
        dateReturnedBox = new System.Windows.Forms.DateTimePicker();
        priceLabel = new System.Windows.Forms.Label();
        errorLabel = new System.Windows.Forms.Label();
        saveButton = new System.Windows.Forms.Button();
        cancelButton = new System.Windows.Forms.Button();
        SuspendLayout();
        //
        // gameLabel
        //
        gameLabel.Location = new System.Drawing.Point(20, 23);
        gameLabel.Name = "gameLabel";
        gameLabel.Size = new System.Drawing.Size(110, 24);
        gameLabel.TabIndex = 0;
        gameLabel.Text = "Игра";
        Controls.Add(gameLabel);
        //
        // gameBox
        //
        gameBox.Location = new System.Drawing.Point(140, 20);
        gameBox.Name = "gameBox";
        gameBox.Size = new System.Drawing.Size(340, 25);
        gameBox.TabIndex = 1;
        gameBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        gameBox.SelectedIndexChanged += GameBox_SelectedIndexChanged;
        Controls.Add(gameBox);
        //
        // clientLabel
        //
        clientLabel.Location = new System.Drawing.Point(20, 61);
        clientLabel.Name = "clientLabel";
        clientLabel.Size = new System.Drawing.Size(110, 24);
        clientLabel.TabIndex = 2;
        clientLabel.Text = "Клиент";
        Controls.Add(clientLabel);
        //
        // clientBox
        //
        clientBox.Location = new System.Drawing.Point(140, 58);
        clientBox.Name = "clientBox";
        clientBox.Size = new System.Drawing.Size(340, 25);
        clientBox.TabIndex = 3;
        clientBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        Controls.Add(clientBox);
        //
        // dateOutLabel
        //
        dateOutLabel.Location = new System.Drawing.Point(20, 99);
        dateOutLabel.Name = "dateOutLabel";
        dateOutLabel.Size = new System.Drawing.Size(110, 24);
        dateOutLabel.TabIndex = 4;
        dateOutLabel.Text = "Выдана";
        Controls.Add(dateOutLabel);
        //
        // dateOutBox
        //
        dateOutBox.Location = new System.Drawing.Point(140, 96);
        dateOutBox.Name = "dateOutBox";
        dateOutBox.Size = new System.Drawing.Size(340, 25);
        dateOutBox.TabIndex = 5;
        dateOutBox.CustomFormat = "dd.MM.yyyy";
        dateOutBox.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
        Controls.Add(dateOutBox);
        //
        // datePlannedLabel
        //
        datePlannedLabel.Location = new System.Drawing.Point(20, 137);
        datePlannedLabel.Name = "datePlannedLabel";
        datePlannedLabel.Size = new System.Drawing.Size(110, 24);
        datePlannedLabel.TabIndex = 6;
        datePlannedLabel.Text = "Вернуть до";
        Controls.Add(datePlannedLabel);
        //
        // datePlannedBox
        //
        datePlannedBox.Location = new System.Drawing.Point(140, 134);
        datePlannedBox.Name = "datePlannedBox";
        datePlannedBox.Size = new System.Drawing.Size(340, 25);
        datePlannedBox.TabIndex = 7;
        datePlannedBox.CustomFormat = "dd.MM.yyyy";
        datePlannedBox.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
        Controls.Add(datePlannedBox);
        //
        // dateReturnedLabel
        //
        dateReturnedLabel.Location = new System.Drawing.Point(20, 175);
        dateReturnedLabel.Name = "dateReturnedLabel";
        dateReturnedLabel.Size = new System.Drawing.Size(110, 24);
        dateReturnedLabel.TabIndex = 8;
        dateReturnedLabel.Text = "Возвращена";
        Controls.Add(dateReturnedLabel);
        //
        // dateReturnedBox
        //
        dateReturnedBox.Location = new System.Drawing.Point(140, 172);
        dateReturnedBox.Name = "dateReturnedBox";
        dateReturnedBox.Size = new System.Drawing.Size(340, 25);
        dateReturnedBox.TabIndex = 9;
        dateReturnedBox.CustomFormat = "dd.MM.yyyy";
        dateReturnedBox.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
        Controls.Add(dateReturnedBox);
        //
        // priceLabel
        //
        priceLabel.Location = new System.Drawing.Point(140, 210);
        priceLabel.Name = "priceLabel";
        priceLabel.Size = new System.Drawing.Size(340, 24);
        priceLabel.TabIndex = 10;
        priceLabel.ForeColor = System.Drawing.SystemColors.GrayText;
        Controls.Add(priceLabel);
        //
        // errorLabel
        //
        errorLabel.Location = new System.Drawing.Point(20, 238);
        errorLabel.Name = "errorLabel";
        errorLabel.Size = new System.Drawing.Size(460, 44);
        errorLabel.TabIndex = 11;
        errorLabel.ForeColor = System.Drawing.Color.Firebrick;
        Controls.Add(errorLabel);
        //
        // saveButton
        //
        saveButton.Location = new System.Drawing.Point(250, 286);
        saveButton.Name = "saveButton";
        saveButton.Size = new System.Drawing.Size(110, 34);
        saveButton.TabIndex = 12;
        saveButton.Text = "Сохранить";
        saveButton.UseVisualStyleBackColor = true;
        saveButton.Click += Save_Click;
        Controls.Add(saveButton);
        //
        // cancelButton
        //
        cancelButton.Location = new System.Drawing.Point(370, 286);
        cancelButton.Name = "cancelButton";
        cancelButton.Size = new System.Drawing.Size(110, 34);
        cancelButton.TabIndex = 13;
        cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        cancelButton.Text = "Отмена";
        cancelButton.UseVisualStyleBackColor = true;
        Controls.Add(cancelButton);
        //
        // RentalForm
        //
        AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
        ClientSize = new System.Drawing.Size(500, 336);
        AcceptButton = saveButton;
        CancelButton = cancelButton;
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowIcon = false;
        ShowInTaskbar = false;
        StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        Name = "RentalForm";
        Text = "Выдача";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Label gameLabel;
    private System.Windows.Forms.ComboBox gameBox;
    private System.Windows.Forms.Label clientLabel;
    private System.Windows.Forms.ComboBox clientBox;
    private System.Windows.Forms.Label dateOutLabel;
    private System.Windows.Forms.DateTimePicker dateOutBox;
    private System.Windows.Forms.Label datePlannedLabel;
    private System.Windows.Forms.DateTimePicker datePlannedBox;
    private System.Windows.Forms.Label dateReturnedLabel;
    private System.Windows.Forms.DateTimePicker dateReturnedBox;
    private System.Windows.Forms.Label priceLabel;
    private System.Windows.Forms.Label errorLabel;
    private System.Windows.Forms.Button saveButton;
    private System.Windows.Forms.Button cancelButton;
}
