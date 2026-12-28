namespace GameRental_WinForms;

partial class ClientForm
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
        nameLabel = new System.Windows.Forms.Label();
        nameBox = new System.Windows.Forms.TextBox();
        phoneLabel = new System.Windows.Forms.Label();
        phoneBox = new System.Windows.Forms.TextBox();
        errorLabel = new System.Windows.Forms.Label();
        saveButton = new System.Windows.Forms.Button();
        cancelButton = new System.Windows.Forms.Button();
        SuspendLayout();
        //
        // nameLabel
        //
        nameLabel.Location = new System.Drawing.Point(20, 23);
        nameLabel.Name = "nameLabel";
        nameLabel.Size = new System.Drawing.Size(130, 24);
        nameLabel.TabIndex = 0;
        nameLabel.Text = "Фамилия и имя";
        Controls.Add(nameLabel);
        //
        // nameBox
        //
        nameBox.Location = new System.Drawing.Point(160, 20);
        nameBox.Name = "nameBox";
        nameBox.Size = new System.Drawing.Size(260, 25);
        nameBox.TabIndex = 1;
        nameBox.MaxLength = 100;
        Controls.Add(nameBox);
        //
        // phoneLabel
        //
        phoneLabel.Location = new System.Drawing.Point(20, 61);
        phoneLabel.Name = "phoneLabel";
        phoneLabel.Size = new System.Drawing.Size(130, 24);
        phoneLabel.TabIndex = 2;
        phoneLabel.Text = "Телефон";
        Controls.Add(phoneLabel);
        //
        // phoneBox
        //
        phoneBox.Location = new System.Drawing.Point(160, 58);
        phoneBox.Name = "phoneBox";
        phoneBox.Size = new System.Drawing.Size(260, 25);
        phoneBox.TabIndex = 3;
        phoneBox.MaxLength = 25;
        phoneBox.PlaceholderText = "+7 701 000 00 01";
        Controls.Add(phoneBox);
        //
        // errorLabel
        //
        errorLabel.Location = new System.Drawing.Point(20, 96);
        errorLabel.Name = "errorLabel";
        errorLabel.Size = new System.Drawing.Size(400, 44);
        errorLabel.TabIndex = 4;
        errorLabel.ForeColor = System.Drawing.Color.Firebrick;
        Controls.Add(errorLabel);
        //
        // saveButton
        //
        saveButton.Location = new System.Drawing.Point(190, 144);
        saveButton.Name = "saveButton";
        saveButton.Size = new System.Drawing.Size(110, 34);
        saveButton.TabIndex = 5;
        saveButton.Text = "Сохранить";
        saveButton.UseVisualStyleBackColor = true;
        saveButton.Click += Save_Click;
        Controls.Add(saveButton);
        //
        // cancelButton
        //
        cancelButton.Location = new System.Drawing.Point(310, 144);
        cancelButton.Name = "cancelButton";
        cancelButton.Size = new System.Drawing.Size(110, 34);
        cancelButton.TabIndex = 6;
        cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        cancelButton.Text = "Отмена";
        cancelButton.UseVisualStyleBackColor = true;
        Controls.Add(cancelButton);
        //
        // ClientForm
        //
        AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
        ClientSize = new System.Drawing.Size(440, 194);
        AcceptButton = saveButton;
        CancelButton = cancelButton;
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowIcon = false;
        ShowInTaskbar = false;
        StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        Name = "ClientForm";
        Text = "Клиент";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Label nameLabel;
    private System.Windows.Forms.TextBox nameBox;
    private System.Windows.Forms.Label phoneLabel;
    private System.Windows.Forms.TextBox phoneBox;
    private System.Windows.Forms.Label errorLabel;
    private System.Windows.Forms.Button saveButton;
    private System.Windows.Forms.Button cancelButton;
}
