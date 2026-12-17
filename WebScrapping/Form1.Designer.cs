namespace WebScrapping
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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

        private void InitializeComponent()
        {
            urlLabel = new Label();
            urlTextBox = new TextBox();
            saveButton = new Button();
            extractButton = new Button();
            booksGrid = new DataGridView();
            titleColumn = new DataGridViewLinkColumn();
            priceColumn = new DataGridViewTextBoxColumn();
            urlColumn = new DataGridViewTextBoxColumn();
            detailsLabel = new Label();
            detailsBox = new TextBox();
            statusLabel = new Label();
            ((System.ComponentModel.ISupportInitialize)booksGrid).BeginInit();
            SuspendLayout();
            // 
            // urlLabel
            // 
            urlLabel.AutoSize = true;
            urlLabel.Location = new Point(18, 27);
            urlLabel.Name = "urlLabel";
            urlLabel.Size = new Size(38, 20);
            urlLabel.TabIndex = 7;
            urlLabel.Text = "URL:";
            // 
            // urlTextBox
            // 
            urlTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            urlTextBox.Location = new Point(69, 21);
            urlTextBox.Margin = new Padding(3, 4, 3, 4);
            urlTextBox.Name = "urlTextBox";
            urlTextBox.Size = new Size(777, 27);
            urlTextBox.TabIndex = 6;
            urlTextBox.Text = "https://books.toscrape.com/index.html";
            // 
            // saveButton
            // 
            saveButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            saveButton.Location = new Point(864, 19);
            saveButton.Margin = new Padding(3, 4, 3, 4);
            saveButton.Name = "saveButton";
            saveButton.Size = new Size(149, 37);
            saveButton.TabIndex = 5;
            saveButton.Text = "Save to Excel";
            saveButton.UseVisualStyleBackColor = true;
            saveButton.Click += saveButton_Click;
            // 
            // extractButton
            // 
            extractButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            extractButton.Location = new Point(1024, 19);
            extractButton.Margin = new Padding(3, 4, 3, 4);
            extractButton.Name = "extractButton";
            extractButton.Size = new Size(146, 37);
            extractButton.TabIndex = 4;
            extractButton.Text = "Extract Data";
            extractButton.UseVisualStyleBackColor = true;
            extractButton.Click += extractButton_Click;
            // 
            // booksGrid
            // 
            booksGrid.AllowUserToAddRows = false;
            booksGrid.AllowUserToDeleteRows = false;
            booksGrid.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            booksGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            booksGrid.Columns.AddRange(new DataGridViewColumn[] { titleColumn, priceColumn, urlColumn });
            booksGrid.Location = new Point(18, 75);
            booksGrid.Margin = new Padding(3, 4, 3, 4);
            booksGrid.Name = "booksGrid";
            booksGrid.ReadOnly = true;
            booksGrid.RowHeadersVisible = false;
            booksGrid.RowHeadersWidth = 51;
            booksGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            booksGrid.Size = new Size(1152, 453);
            booksGrid.TabIndex = 3;
            booksGrid.CellContentClick += booksGrid_CellContentClick;
            // 
            // titleColumn
            // 
            titleColumn.HeaderText = "Title";
            titleColumn.LinkBehavior = LinkBehavior.HoverUnderline;
            titleColumn.MinimumWidth = 6;
            titleColumn.Name = "titleColumn";
            titleColumn.ReadOnly = true;
            titleColumn.TrackVisitedState = false;
            titleColumn.Width = 320;
            // 
            // priceColumn
            // 
            priceColumn.HeaderText = "Price";
            priceColumn.MinimumWidth = 6;
            priceColumn.Name = "priceColumn";
            priceColumn.ReadOnly = true;
            priceColumn.Width = 90;
            // 
            // urlColumn
            // 
            urlColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            urlColumn.HeaderText = "URL";
            urlColumn.MinimumWidth = 6;
            urlColumn.Name = "urlColumn";
            urlColumn.ReadOnly = true;
            // 
            // detailsLabel
            // 
            detailsLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            detailsLabel.AutoSize = true;
            detailsLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            detailsLabel.Location = new Point(18, 544);
            detailsLabel.Name = "detailsLabel";
            detailsLabel.Size = new Size(114, 20);
            detailsLabel.TabIndex = 2;
            detailsLabel.Text = "Product details";
            // 
            // detailsBox
            // 
            detailsBox.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            detailsBox.Location = new Point(18, 576);
            detailsBox.Margin = new Padding(3, 4, 3, 4);
            detailsBox.Multiline = true;
            detailsBox.Name = "detailsBox";
            detailsBox.ReadOnly = true;
            detailsBox.ScrollBars = ScrollBars.Vertical;
            detailsBox.Size = new Size(1151, 212);
            detailsBox.TabIndex = 1;
            detailsBox.Text = "Click a title to load that book's details.";
            // 
            // statusLabel
            // 
            statusLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            statusLabel.Location = new Point(18, 805);
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(1152, 31);
            statusLabel.TabIndex = 0;
            statusLabel.Text = "Paste a URL and click Extract Data.";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1189, 853);
            Controls.Add(statusLabel);
            Controls.Add(detailsBox);
            Controls.Add(detailsLabel);
            Controls.Add(booksGrid);
            Controls.Add(extractButton);
            Controls.Add(saveButton);
            Controls.Add(urlTextBox);
            Controls.Add(urlLabel);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(912, 651);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Books Web Scraper (.NET 11)";
            ((System.ComponentModel.ISupportInitialize)booksGrid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label urlLabel;
        private TextBox urlTextBox;
        private Button saveButton;
        private Button extractButton;
        private DataGridView booksGrid;
        private DataGridViewLinkColumn titleColumn;
        private DataGridViewTextBoxColumn priceColumn;
        private DataGridViewTextBoxColumn urlColumn;
        private Label detailsLabel;
        private TextBox detailsBox;
        private Label statusLabel;
    }
}
