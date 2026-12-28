namespace GameRental_WinForms;

partial class MainForm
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
        tabs = new System.Windows.Forms.TabControl();
        tabGames = new System.Windows.Forms.TabPage();
        tabClients = new System.Windows.Forms.TabPage();
        tabRentals = new System.Windows.Forms.TabPage();
        statusStrip = new System.Windows.Forms.StatusStrip();
        statusLabel = new System.Windows.Forms.ToolStripStatusLabel();
        gameSearch = new System.Windows.Forms.TextBox();
        gameGenre = new System.Windows.Forms.ComboBox();
        gameSort = new System.Windows.Forms.ComboBox();
        gamesGrid = new System.Windows.Forms.DataGridView();
        colTitle = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colGenre = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colPlayers = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colCopies = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colFree = new System.Windows.Forms.DataGridViewTextBoxColumn();
        addGameButton = new System.Windows.Forms.Button();
        editGameButton = new System.Windows.Forms.Button();
        deleteGameButton = new System.Windows.Forms.Button();
        clientSearch = new System.Windows.Forms.TextBox();
        clientsGrid = new System.Windows.Forms.DataGridView();
        colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colPhone = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colGamesOut = new System.Windows.Forms.DataGridViewTextBoxColumn();
        addClientButton = new System.Windows.Forms.Button();
        editClientButton = new System.Windows.Forms.Button();
        deleteClientButton = new System.Windows.Forms.Button();
        rentalSearch = new System.Windows.Forms.TextBox();
        rentalFilter = new System.Windows.Forms.ComboBox();
        rentalsGrid = new System.Windows.Forms.DataGridView();
        colGame = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colClient = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colOut = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colPlanned = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colState = new System.Windows.Forms.DataGridViewTextBoxColumn();
        addRentalButton = new System.Windows.Forms.Button();
        returnButton = new System.Windows.Forms.Button();
        editRentalButton = new System.Windows.Forms.Button();
        deleteRentalButton = new System.Windows.Forms.Button();
        reportsButton = new System.Windows.Forms.Button();
        SuspendLayout();
        //
        // tabs
        //
        tabs.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        tabs.Controls.Add(tabGames);
        tabs.Controls.Add(tabClients);
        tabs.Controls.Add(tabRentals);
        tabs.Location = new System.Drawing.Point(12, 12);
        tabs.Name = "tabs";
        tabs.SelectedIndex = 0;
        tabs.Size = new System.Drawing.Size(956, 548);
        tabs.TabIndex = 0;
        Controls.Add(tabs);
        //
        // tabGames
        //
        tabGames.Name = "tabGames";
        tabGames.Size = new System.Drawing.Size(948, 516);
        tabGames.Text = "Игры";
        tabGames.UseVisualStyleBackColor = true;
        //
        // tabClients
        //
        tabClients.Name = "tabClients";
        tabClients.Size = new System.Drawing.Size(948, 516);
        tabClients.Text = "Клиенты";
        tabClients.UseVisualStyleBackColor = true;
        //
        // tabRentals
        //
        tabRentals.Name = "tabRentals";
        tabRentals.Size = new System.Drawing.Size(948, 516);
        tabRentals.Text = "Прокат";
        tabRentals.UseVisualStyleBackColor = true;
        //
        // gameSearch
        //
        gameSearch.Location = new System.Drawing.Point(10, 10);
        gameSearch.Name = "gameSearch";
        gameSearch.Size = new System.Drawing.Size(240, 25);
        gameSearch.TabIndex = 0;
        gameSearch.PlaceholderText = "Поиск по названию";
        gameSearch.TextChanged += GameFilter_Changed;
        tabGames.Controls.Add(gameSearch);
        //
        // gameGenre
        //
        gameGenre.Location = new System.Drawing.Point(260, 10);
        gameGenre.Name = "gameGenre";
        gameGenre.Size = new System.Drawing.Size(180, 25);
        gameGenre.TabIndex = 1;
        gameGenre.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        gameGenre.SelectedIndexChanged += GameFilter_Changed;
        tabGames.Controls.Add(gameGenre);
        //
        // gameSort
        //
        gameSort.Location = new System.Drawing.Point(450, 10);
        gameSort.Name = "gameSort";
        gameSort.Size = new System.Drawing.Size(200, 25);
        gameSort.TabIndex = 2;
        gameSort.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        gameSort.SelectedIndexChanged += GameFilter_Changed;
        tabGames.Controls.Add(gameSort);
        //
        // gamesGrid
        //
        gamesGrid.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        gamesGrid.Location = new System.Drawing.Point(10, 48);
        gamesGrid.Name = "gamesGrid";
        gamesGrid.Size = new System.Drawing.Size(928, 412);
        gamesGrid.TabIndex = 3;
        gamesGrid.AllowUserToAddRows = false;
        gamesGrid.AllowUserToDeleteRows = false;
        gamesGrid.AllowUserToResizeRows = false;
        gamesGrid.AutoGenerateColumns = false;
        gamesGrid.BackgroundColor = System.Drawing.SystemColors.Window;
        gamesGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gamesGrid.MultiSelect = false;
        gamesGrid.ReadOnly = true;
        gamesGrid.RowHeadersVisible = false;
        gamesGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        tabGames.Controls.Add(gamesGrid);
        //
        // colTitle
        //
        colTitle.DataPropertyName = "Title";
        colTitle.HeaderText = "Название";
        colTitle.Name = "colTitle";
        colTitle.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
        gamesGrid.Columns.Add(colTitle);
        //
        // colGenre
        //
        colGenre.DataPropertyName = "Genre";
        colGenre.HeaderText = "Жанр";
        colGenre.Name = "colGenre";
        colGenre.Width = 140;
        gamesGrid.Columns.Add(colGenre);
        //
        // colPlayers
        //
        colPlayers.DataPropertyName = "Players";
        colPlayers.HeaderText = "Игроков";
        colPlayers.Name = "colPlayers";
        colPlayers.Width = 90;
        gamesGrid.Columns.Add(colPlayers);
        //
        // colPrice
        //
        colPrice.DataPropertyName = "PricePerDay";
        colPrice.HeaderText = "Тенге в сутки";
        colPrice.Name = "colPrice";
        colPrice.Width = 120;
        gamesGrid.Columns.Add(colPrice);
        //
        // colCopies
        //
        colCopies.DataPropertyName = "Copies";
        colCopies.HeaderText = "Всего";
        colCopies.Name = "colCopies";
        colCopies.Width = 80;
        gamesGrid.Columns.Add(colCopies);
        //
        // colFree
        //
        colFree.DataPropertyName = "CopiesFree";
        colFree.HeaderText = "Свободно";
        colFree.Name = "colFree";
        colFree.Width = 90;
        gamesGrid.Columns.Add(colFree);
        //
        // addGameButton
        //
        addGameButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        addGameButton.Location = new System.Drawing.Point(10, 470);
        addGameButton.Name = "addGameButton";
        addGameButton.Size = new System.Drawing.Size(110, 34);
        addGameButton.TabIndex = 4;
        addGameButton.Text = "Добавить";
        addGameButton.UseVisualStyleBackColor = true;
        addGameButton.Click += AddGame_Click;
        tabGames.Controls.Add(addGameButton);
        //
        // editGameButton
        //
        editGameButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        editGameButton.Location = new System.Drawing.Point(130, 470);
        editGameButton.Name = "editGameButton";
        editGameButton.Size = new System.Drawing.Size(110, 34);
        editGameButton.TabIndex = 5;
        editGameButton.Text = "Изменить";
        editGameButton.UseVisualStyleBackColor = true;
        editGameButton.Click += EditGame_Click;
        tabGames.Controls.Add(editGameButton);
        //
        // deleteGameButton
        //
        deleteGameButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        deleteGameButton.Location = new System.Drawing.Point(250, 470);
        deleteGameButton.Name = "deleteGameButton";
        deleteGameButton.Size = new System.Drawing.Size(110, 34);
        deleteGameButton.TabIndex = 6;
        deleteGameButton.Text = "Удалить";
        deleteGameButton.UseVisualStyleBackColor = true;
        deleteGameButton.Click += DeleteGame_Click;
        tabGames.Controls.Add(deleteGameButton);
        //
        // clientSearch
        //
        clientSearch.Location = new System.Drawing.Point(10, 10);
        clientSearch.Name = "clientSearch";
        clientSearch.Size = new System.Drawing.Size(300, 25);
        clientSearch.TabIndex = 7;
        clientSearch.PlaceholderText = "Поиск по имени или телефону";
        clientSearch.TextChanged += ClientFilter_Changed;
        tabClients.Controls.Add(clientSearch);
        //
        // clientsGrid
        //
        clientsGrid.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        clientsGrid.Location = new System.Drawing.Point(10, 48);
        clientsGrid.Name = "clientsGrid";
        clientsGrid.Size = new System.Drawing.Size(928, 412);
        clientsGrid.TabIndex = 8;
        clientsGrid.AllowUserToAddRows = false;
        clientsGrid.AllowUserToDeleteRows = false;
        clientsGrid.AllowUserToResizeRows = false;
        clientsGrid.AutoGenerateColumns = false;
        clientsGrid.BackgroundColor = System.Drawing.SystemColors.Window;
        clientsGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        clientsGrid.MultiSelect = false;
        clientsGrid.ReadOnly = true;
        clientsGrid.RowHeadersVisible = false;
        clientsGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        tabClients.Controls.Add(clientsGrid);
        //
        // colName
        //
        colName.DataPropertyName = "FullName";
        colName.HeaderText = "Фамилия и имя";
        colName.Name = "colName";
        colName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
        clientsGrid.Columns.Add(colName);
        //
        // colPhone
        //
        colPhone.DataPropertyName = "Phone";
        colPhone.HeaderText = "Телефон";
        colPhone.Name = "colPhone";
        colPhone.Width = 200;
        clientsGrid.Columns.Add(colPhone);
        //
        // colGamesOut
        //
        colGamesOut.DataPropertyName = "GamesOut";
        colGamesOut.HeaderText = "Игр на руках";
        colGamesOut.Name = "colGamesOut";
        colGamesOut.Width = 130;
        clientsGrid.Columns.Add(colGamesOut);
        //
        // addClientButton
        //
        addClientButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        addClientButton.Location = new System.Drawing.Point(10, 470);
        addClientButton.Name = "addClientButton";
        addClientButton.Size = new System.Drawing.Size(110, 34);
        addClientButton.TabIndex = 9;
        addClientButton.Text = "Добавить";
        addClientButton.UseVisualStyleBackColor = true;
        addClientButton.Click += AddClient_Click;
        tabClients.Controls.Add(addClientButton);
        //
        // editClientButton
        //
        editClientButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        editClientButton.Location = new System.Drawing.Point(130, 470);
        editClientButton.Name = "editClientButton";
        editClientButton.Size = new System.Drawing.Size(110, 34);
        editClientButton.TabIndex = 10;
        editClientButton.Text = "Изменить";
        editClientButton.UseVisualStyleBackColor = true;
        editClientButton.Click += EditClient_Click;
        tabClients.Controls.Add(editClientButton);
        //
        // deleteClientButton
        //
        deleteClientButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        deleteClientButton.Location = new System.Drawing.Point(250, 470);
        deleteClientButton.Name = "deleteClientButton";
        deleteClientButton.Size = new System.Drawing.Size(110, 34);
        deleteClientButton.TabIndex = 11;
        deleteClientButton.Text = "Удалить";
        deleteClientButton.UseVisualStyleBackColor = true;
        deleteClientButton.Click += DeleteClient_Click;
        tabClients.Controls.Add(deleteClientButton);
        //
        // rentalSearch
        //
        rentalSearch.Location = new System.Drawing.Point(10, 10);
        rentalSearch.Name = "rentalSearch";
        rentalSearch.Size = new System.Drawing.Size(300, 25);
        rentalSearch.TabIndex = 12;
        rentalSearch.PlaceholderText = "Поиск по игре или клиенту";
        rentalSearch.TextChanged += RentalFilter_Changed;
        tabRentals.Controls.Add(rentalSearch);
        //
        // rentalFilter
        //
        rentalFilter.Location = new System.Drawing.Point(320, 10);
        rentalFilter.Name = "rentalFilter";
        rentalFilter.Size = new System.Drawing.Size(180, 25);
        rentalFilter.TabIndex = 13;
        rentalFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        rentalFilter.SelectedIndexChanged += RentalFilter_Changed;
        tabRentals.Controls.Add(rentalFilter);
        //
        // rentalsGrid
        //
        rentalsGrid.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        rentalsGrid.Location = new System.Drawing.Point(10, 48);
        rentalsGrid.Name = "rentalsGrid";
        rentalsGrid.Size = new System.Drawing.Size(928, 412);
        rentalsGrid.TabIndex = 14;
        rentalsGrid.AllowUserToAddRows = false;
        rentalsGrid.AllowUserToDeleteRows = false;
        rentalsGrid.AllowUserToResizeRows = false;
        rentalsGrid.AutoGenerateColumns = false;
        rentalsGrid.BackgroundColor = System.Drawing.SystemColors.Window;
        rentalsGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        rentalsGrid.MultiSelect = false;
        rentalsGrid.ReadOnly = true;
        rentalsGrid.RowHeadersVisible = false;
        rentalsGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        tabRentals.Controls.Add(rentalsGrid);
        //
        // colGame
        //
        colGame.DataPropertyName = "GameTitle";
        colGame.HeaderText = "Игра";
        colGame.Name = "colGame";
        colGame.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
        rentalsGrid.Columns.Add(colGame);
        //
        // colClient
        //
        colClient.DataPropertyName = "ClientName";
        colClient.HeaderText = "Клиент";
        colClient.Name = "colClient";
        colClient.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
        rentalsGrid.Columns.Add(colClient);
        //
        // colOut
        //
        colOut.DataPropertyName = "DateOutText";
        colOut.HeaderText = "Выдана";
        colOut.Name = "colOut";
        colOut.Width = 100;
        rentalsGrid.Columns.Add(colOut);
        //
        // colPlanned
        //
        colPlanned.DataPropertyName = "DatePlannedText";
        colPlanned.HeaderText = "Вернуть до";
        colPlanned.Name = "colPlanned";
        colPlanned.Width = 110;
        rentalsGrid.Columns.Add(colPlanned);
        //
        // colTotal
        //
        colTotal.DataPropertyName = "Total";
        colTotal.HeaderText = "Сумма, тг";
        colTotal.Name = "colTotal";
        colTotal.Width = 100;
        rentalsGrid.Columns.Add(colTotal);
        //
        // colState
        //
        colState.DataPropertyName = "State";
        colState.HeaderText = "Состояние";
        colState.Name = "colState";
        colState.Width = 180;
        rentalsGrid.Columns.Add(colState);
        //
        // addRentalButton
        //
        addRentalButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        addRentalButton.Location = new System.Drawing.Point(10, 470);
        addRentalButton.Name = "addRentalButton";
        addRentalButton.Size = new System.Drawing.Size(120, 34);
        addRentalButton.TabIndex = 15;
        addRentalButton.Text = "Выдать игру";
        addRentalButton.UseVisualStyleBackColor = true;
        addRentalButton.Click += AddRental_Click;
        tabRentals.Controls.Add(addRentalButton);
        //
        // returnButton
        //
        returnButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        returnButton.Location = new System.Drawing.Point(140, 470);
        returnButton.Name = "returnButton";
        returnButton.Size = new System.Drawing.Size(150, 34);
        returnButton.TabIndex = 16;
        returnButton.Text = "Принять возврат";
        returnButton.UseVisualStyleBackColor = true;
        returnButton.Click += ReturnRental_Click;
        tabRentals.Controls.Add(returnButton);
        //
        // editRentalButton
        //
        editRentalButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        editRentalButton.Location = new System.Drawing.Point(300, 470);
        editRentalButton.Name = "editRentalButton";
        editRentalButton.Size = new System.Drawing.Size(110, 34);
        editRentalButton.TabIndex = 17;
        editRentalButton.Text = "Изменить";
        editRentalButton.UseVisualStyleBackColor = true;
        editRentalButton.Click += EditRental_Click;
        tabRentals.Controls.Add(editRentalButton);
        //
        // deleteRentalButton
        //
        deleteRentalButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        deleteRentalButton.Location = new System.Drawing.Point(420, 470);
        deleteRentalButton.Name = "deleteRentalButton";
        deleteRentalButton.Size = new System.Drawing.Size(110, 34);
        deleteRentalButton.TabIndex = 18;
        deleteRentalButton.Text = "Удалить";
        deleteRentalButton.UseVisualStyleBackColor = true;
        deleteRentalButton.Click += DeleteRental_Click;
        tabRentals.Controls.Add(deleteRentalButton);
        //
        // reportsButton
        //
        reportsButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        reportsButton.Location = new System.Drawing.Point(540, 470);
        reportsButton.Name = "reportsButton";
        reportsButton.Size = new System.Drawing.Size(110, 34);
        reportsButton.TabIndex = 19;
        reportsButton.Text = "Отчёты";
        reportsButton.UseVisualStyleBackColor = true;
        reportsButton.Click += Reports_Click;
        tabRentals.Controls.Add(reportsButton);
        //
        // statusStrip
        //
        statusStrip.Items.Add(statusLabel);
        statusStrip.Name = "statusStrip";
        //
        // statusLabel
        //
        statusLabel.Name = "statusLabel";
        Controls.Add(statusStrip);
        //
        // MainForm
        //
        AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
        ClientSize = new System.Drawing.Size(980, 590);
        MinimumSize = new System.Drawing.Size(780, 420);
        StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        Name = "MainForm";
        Text = "Прокат настольных игр";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private System.Windows.Forms.TabControl tabs;
    private System.Windows.Forms.TabPage tabGames;
    private System.Windows.Forms.TabPage tabClients;
    private System.Windows.Forms.TabPage tabRentals;
    private System.Windows.Forms.StatusStrip statusStrip;
    private System.Windows.Forms.ToolStripStatusLabel statusLabel;
    private System.Windows.Forms.TextBox gameSearch;
    private System.Windows.Forms.ComboBox gameGenre;
    private System.Windows.Forms.ComboBox gameSort;
    private System.Windows.Forms.DataGridView gamesGrid;
    private System.Windows.Forms.DataGridViewTextBoxColumn colTitle;
    private System.Windows.Forms.DataGridViewTextBoxColumn colGenre;
    private System.Windows.Forms.DataGridViewTextBoxColumn colPlayers;
    private System.Windows.Forms.DataGridViewTextBoxColumn colPrice;
    private System.Windows.Forms.DataGridViewTextBoxColumn colCopies;
    private System.Windows.Forms.DataGridViewTextBoxColumn colFree;
    private System.Windows.Forms.Button addGameButton;
    private System.Windows.Forms.Button editGameButton;
    private System.Windows.Forms.Button deleteGameButton;
    private System.Windows.Forms.TextBox clientSearch;
    private System.Windows.Forms.DataGridView clientsGrid;
    private System.Windows.Forms.DataGridViewTextBoxColumn colName;
    private System.Windows.Forms.DataGridViewTextBoxColumn colPhone;
    private System.Windows.Forms.DataGridViewTextBoxColumn colGamesOut;
    private System.Windows.Forms.Button addClientButton;
    private System.Windows.Forms.Button editClientButton;
    private System.Windows.Forms.Button deleteClientButton;
    private System.Windows.Forms.TextBox rentalSearch;
    private System.Windows.Forms.ComboBox rentalFilter;
    private System.Windows.Forms.DataGridView rentalsGrid;
    private System.Windows.Forms.DataGridViewTextBoxColumn colGame;
    private System.Windows.Forms.DataGridViewTextBoxColumn colClient;
    private System.Windows.Forms.DataGridViewTextBoxColumn colOut;
    private System.Windows.Forms.DataGridViewTextBoxColumn colPlanned;
    private System.Windows.Forms.DataGridViewTextBoxColumn colTotal;
    private System.Windows.Forms.DataGridViewTextBoxColumn colState;
    private System.Windows.Forms.Button addRentalButton;
    private System.Windows.Forms.Button returnButton;
    private System.Windows.Forms.Button editRentalButton;
    private System.Windows.Forms.Button deleteRentalButton;
    private System.Windows.Forms.Button reportsButton;
}
