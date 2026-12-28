namespace GameRental_WinForms;

partial class GameForm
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
        titleLabel = new System.Windows.Forms.Label();
        titleBox = new System.Windows.Forms.TextBox();
        genreLabel = new System.Windows.Forms.Label();
        genreBox = new System.Windows.Forms.TextBox();
        minPlayersLabel = new System.Windows.Forms.Label();
        minPlayersBox = new System.Windows.Forms.NumericUpDown();
        maxPlayersLabel = new System.Windows.Forms.Label();
        maxPlayersBox = new System.Windows.Forms.NumericUpDown();
        priceLabel = new System.Windows.Forms.Label();
        priceBox = new System.Windows.Forms.NumericUpDown();
        copiesLabel = new System.Windows.Forms.Label();
        copiesBox = new System.Windows.Forms.NumericUpDown();
        errorLabel = new System.Windows.Forms.Label();
        saveButton = new System.Windows.Forms.Button();
        cancelButton = new System.Windows.Forms.Button();
        SuspendLayout();
        //
        // titleLabel
        //
        titleLabel.Location = new System.Drawing.Point(20, 23);
        titleLabel.Name = "titleLabel";
        titleLabel.Size = new System.Drawing.Size(130, 24);
        titleLabel.TabIndex = 0;
        titleLabel.Text = "Название";
        Controls.Add(titleLabel);
        //
        // titleBox
        //
        titleBox.Location = new System.Drawing.Point(160, 20);
        titleBox.Name = "titleBox";
        titleBox.Size = new System.Drawing.Size(260, 25);
        titleBox.TabIndex = 1;
        titleBox.MaxLength = 80;
        Controls.Add(titleBox);
        //
        // genreLabel
        //
        genreLabel.Location = new System.Drawing.Point(20, 61);
        genreLabel.Name = "genreLabel";
        genreLabel.Size = new System.Drawing.Size(130, 24);
        genreLabel.TabIndex = 2;
        genreLabel.Text = "Жанр";
        Controls.Add(genreLabel);
        //
        // genreBox
        //
        genreBox.Location = new System.Drawing.Point(160, 58);
        genreBox.Name = "genreBox";
        genreBox.Size = new System.Drawing.Size(260, 25);
        genreBox.TabIndex = 3;
        genreBox.MaxLength = 40;
        Controls.Add(genreBox);
        //
        // minPlayersLabel
        //
        minPlayersLabel.Location = new System.Drawing.Point(20, 99);
        minPlayersLabel.Name = "minPlayersLabel";
        minPlayersLabel.Size = new System.Drawing.Size(130, 24);
        minPlayersLabel.TabIndex = 4;
        minPlayersLabel.Text = "Игроков от";
        Controls.Add(minPlayersLabel);
        //
        // minPlayersBox
        //
        minPlayersBox.Location = new System.Drawing.Point(160, 96);
        minPlayersBox.Name = "minPlayersBox";
        minPlayersBox.Size = new System.Drawing.Size(260, 25);
        minPlayersBox.TabIndex = 5;
        minPlayersBox.Minimum = 1;
        minPlayersBox.Maximum = 100;
        minPlayersBox.Increment = 1;
        Controls.Add(minPlayersBox);
        //
        // maxPlayersLabel
        //
        maxPlayersLabel.Location = new System.Drawing.Point(20, 137);
        maxPlayersLabel.Name = "maxPlayersLabel";
        maxPlayersLabel.Size = new System.Drawing.Size(130, 24);
        maxPlayersLabel.TabIndex = 6;
        maxPlayersLabel.Text = "Игроков до";
        Controls.Add(maxPlayersLabel);
        //
        // maxPlayersBox
        //
        maxPlayersBox.Location = new System.Drawing.Point(160, 134);
        maxPlayersBox.Name = "maxPlayersBox";
        maxPlayersBox.Size = new System.Drawing.Size(260, 25);
        maxPlayersBox.TabIndex = 7;
        maxPlayersBox.Minimum = 1;
        maxPlayersBox.Maximum = 100;
        maxPlayersBox.Increment = 1;
        Controls.Add(maxPlayersBox);
        //
        // priceLabel
        //
        priceLabel.Location = new System.Drawing.Point(20, 175);
        priceLabel.Name = "priceLabel";
        priceLabel.Size = new System.Drawing.Size(130, 24);
        priceLabel.TabIndex = 8;
        priceLabel.Text = "Тенге в сутки";
        Controls.Add(priceLabel);
        //
        // priceBox
        //
        priceBox.Location = new System.Drawing.Point(160, 172);
        priceBox.Name = "priceBox";
        priceBox.Size = new System.Drawing.Size(260, 25);
        priceBox.TabIndex = 9;
        priceBox.Minimum = 1;
        priceBox.Maximum = 100000;
        priceBox.Increment = 50;
        Controls.Add(priceBox);
        //
        // copiesLabel
        //
        copiesLabel.Location = new System.Drawing.Point(20, 213);
        copiesLabel.Name = "copiesLabel";
        copiesLabel.Size = new System.Drawing.Size(130, 24);
        copiesLabel.TabIndex = 10;
        copiesLabel.Text = "Коробок всего";
        Controls.Add(copiesLabel);
        //
        // copiesBox
        //
        copiesBox.Location = new System.Drawing.Point(160, 210);
        copiesBox.Name = "copiesBox";
        copiesBox.Size = new System.Drawing.Size(260, 25);
        copiesBox.TabIndex = 11;
        copiesBox.Minimum = 1;
        copiesBox.Maximum = 1000;
        copiesBox.Increment = 1;
        Controls.Add(copiesBox);
        //
        // errorLabel
        //
        errorLabel.Location = new System.Drawing.Point(20, 248);
        errorLabel.Name = "errorLabel";
        errorLabel.Size = new System.Drawing.Size(400, 44);
        errorLabel.TabIndex = 12;
        errorLabel.ForeColor = System.Drawing.Color.Firebrick;
        Controls.Add(errorLabel);
        //
        // saveButton
        //
        saveButton.Location = new System.Drawing.Point(190, 296);
        saveButton.Name = "saveButton";
        saveButton.Size = new System.Drawing.Size(110, 34);
        saveButton.TabIndex = 13;
        saveButton.Text = "Сохранить";
        saveButton.UseVisualStyleBackColor = true;
        saveButton.Click += Save_Click;
        Controls.Add(saveButton);
        //
        // cancelButton
        //
        cancelButton.Location = new System.Drawing.Point(310, 296);
        cancelButton.Name = "cancelButton";
        cancelButton.Size = new System.Drawing.Size(110, 34);
        cancelButton.TabIndex = 14;
        cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        cancelButton.Text = "Отмена";
        cancelButton.UseVisualStyleBackColor = true;
        Controls.Add(cancelButton);
        //
        // GameForm
        //
        AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
        ClientSize = new System.Drawing.Size(440, 346);
        AcceptButton = saveButton;
        CancelButton = cancelButton;
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowIcon = false;
        ShowInTaskbar = false;
        StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        Name = "GameForm";
        Text = "Игра";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Label titleLabel;
    private System.Windows.Forms.TextBox titleBox;
    private System.Windows.Forms.Label genreLabel;
    private System.Windows.Forms.TextBox genreBox;
    private System.Windows.Forms.Label minPlayersLabel;
    private System.Windows.Forms.NumericUpDown minPlayersBox;
    private System.Windows.Forms.Label maxPlayersLabel;
    private System.Windows.Forms.NumericUpDown maxPlayersBox;
    private System.Windows.Forms.Label priceLabel;
    private System.Windows.Forms.NumericUpDown priceBox;
    private System.Windows.Forms.Label copiesLabel;
    private System.Windows.Forms.NumericUpDown copiesBox;
    private System.Windows.Forms.Label errorLabel;
    private System.Windows.Forms.Button saveButton;
    private System.Windows.Forms.Button cancelButton;
}
