namespace WebScrapping
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            // The grid is empty until Extract Data has been clicked.
            if (booksGrid.Rows.Count == 0)
            {
                MessageBox.Show("Extract the data first.");
                return;
            }

            // Ask the user where to save the file. Filter limits the dialog to Excel workbooks.
            using var dialog = new SaveFileDialog();
            dialog.Filter = "Excel workbook (*.xlsx)|*.xlsx";
            dialog.FileName = "books.xlsx";
            dialog.Title = "Save extracted data";

            // ShowDialog waits for OK or Cancel. Anything other than OK means the user cancelled.
            if (dialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            // XLWorkbook is one Excel file. ClosedXML creates the .xlsx format for us.
            using var workbook = new ClosedXML.Excel.XLWorkbook();

            // Add a sheet named Books. Cell(row, column) starts at 1, not 0.
            var sheet = workbook.Worksheets.Add("Books");

            // Row 1 is the header row.
            sheet.Cell(1, 1).Value = "Title";
            sheet.Cell(1, 2).Value = "Price";
            sheet.Cell(1, 3).Value = "URL";

            // Excel row 2 is the first book. The grid's first row is index 0.
            var excelRow = 2;
            foreach (DataGridViewRow gridRow in booksGrid.Rows)
            {
                // Copy the three cells from this grid row. ?? "" avoids a blank null.
                sheet.Cell(excelRow, 1).Value = gridRow.Cells[titleColumn.Index].Value?.ToString() ?? "";
                sheet.Cell(excelRow, 2).Value = gridRow.Cells[priceColumn.Index].Value?.ToString() ?? "";
                sheet.Cell(excelRow, 3).Value = gridRow.Cells[urlColumn.Index].Value?.ToString() ?? "";

                // Move to the next Excel row.
                excelRow++;
            }

            // Set simple column widths so titles and URLs are readable.
            sheet.Column(1).Width = 45;
            sheet.Column(2).Width = 12;
            sheet.Column(3).Width = 80;

            // dialog.FileName is the full path the user chose. SaveAs writes the .xlsx file.
            workbook.SaveAs(dialog.FileName);

            statusLabel.Text = "Saved " + dialog.FileName;
        }

        // Runs when the user clicks Extract Data.
        // async lets us wait for the website without freezing the window.
        // sender is the button. e carries extra click information. We do not need either one here.
        private async void extractButton_Click(object sender, EventArgs e)
        {
            // Read the address typed in the URL box, and remove spaces from both ends.
            var pageUrl = urlTextBox.Text.Trim();

            // Stop here if the user left the URL box empty.
            if (pageUrl == "")
            {
                MessageBox.Show("Please enter a URL.");
                return;
            }

            // Turn the button off so a second click cannot start another download.
            extractButton.Enabled = false;

            // Remove books left in the grid from an earlier search.
            booksGrid.Rows.Clear();

            // Clear the details box from the previously opened book.
            detailsBox.Text = "Click a title to load that book's details.";

            // Tell the user that the download has started.
            statusLabel.Text = "Reading the first page...";

            // try watches the download. If something fails, we jump to catch instead of crashing.
            try
            {
                // HttpClient downloads web pages. using closes it when this block finishes.
                using var http = new HttpClient();

                // Download the first catalogue page and wait until the HTML comes back.
                // await means "wait for this, but keep the window responsive."
                var html = await http.GetStringAsync(pageUrl);

                // HtmlAgilityPack turns the HTML text into a document we can search by tag and class.
                var doc = new HtmlAgilityPack.HtmlDocument();

                // Load the downloaded HTML into that document.
                doc.LoadHtml(html);

                // Find every book card on this page.
                // //article means an <article> anywhere on the page.
                // [@class='product_pod'] means that article's class is product_pod.
                var products = doc.DocumentNode.SelectNodes("//article[@class='product_pod']");

                // SelectNodes returns null when the page has no book cards.
                if (products == null)
                {
                    statusLabel.Text = "No books found.";
                    return;
                }

                // Walk through the book cards one by one. product is the current card.
                foreach (var product in products)
                {
                    // Inside this one card, find the title link: <h3><a ...></a></h3>
                    // .// means "search only inside this card", not the whole page.
                    var link = product.SelectSingleNode(".//h3/a");

                    // Inside the same card, find the price: <p class="price_color">£51.77</p>
                    var priceNode = product.SelectSingleNode(".//p[@class='price_color']");

                    // Skip this card if the title link or the price tag is missing.
                    if (link == null || priceNode == null)
                    {
                        continue;
                    }

                    // The visible link text is cut off ("A Light in the ...").
                    // The full title is stored in the title attribute of the <a> tag.
                    // GetAttributeValue reads that attribute. "" is used if the attribute is missing.
                    // DeEntitize turns &#39; back into an apostrophe, so "Shakespeare&#39;s" becomes "Shakespeare's".
                    var title = HtmlAgilityPack.HtmlEntity.DeEntitize(link.GetAttributeValue("title", ""));

                    // InnerText is the words inside the price tag. Trim removes extra spaces.
                    var price = priceNode.InnerText.Trim();

                    // The link's href is a short path, such as catalogue/a-light-in-the-attic_1000/index.html.
                    // new Uri joins that path to the page address and gives a full https:// URL.
                    var url = new Uri(new Uri(pageUrl), link.GetAttributeValue("href", "")).ToString();

                    // Add one row to the grid. The columns are Title, Price, URL, in that order.
                    booksGrid.Rows.Add(title, price, url);
                }

                // products.Count is the number of book cards on the first page, usually 20.
                statusLabel.Text = $"Done. {products.Count} books on the first page.";
            }
            // Runs only when the try block fails, for example if the site is down.
            catch (Exception ex)
            {
                statusLabel.Text = "Could not read the page.";

                // ex.Message is the error text from .NET. Show it in a small dialog.
                MessageBox.Show(ex.Message);
            }
            // finally always runs, whether the download worked or failed.
            finally
            {
                // Turn the Extract Data button back on.
                extractButton.Enabled = true;
            }
        }

        private async void booksGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // e.RowIndex is the row that was clicked. -1 means the user clicked the column header.
            // e.ColumnIndex is the column. We only continue when that column is the title link.
            if (e.RowIndex < 0 || booksGrid.Columns[e.ColumnIndex] != titleColumn)
            {
                return;
            }

            // Read the URL we stored in this row when the grid was filled.
            // ?.ToString() means "if the cell is empty, give null instead of crashing."
            var bookUrl = booksGrid.Rows[e.RowIndex].Cells[urlColumn.Index].Value?.ToString();

            // Stop if this row has no URL.
            if (string.IsNullOrWhiteSpace(bookUrl))
            {
                return;
            }

            statusLabel.Text = "Reading book details...";

            try
            {
                // Download this one book page. This is the same download we used for the catalogue.
                using var http = new HttpClient();
                var html = await http.GetStringAsync(bookUrl);

                // Load the book page so we can search its tags.
                var doc = new HtmlAgilityPack.HtmlDocument();
                doc.LoadHtml(html);

                // The book title on this page is the text inside <h1>.
                // ?. means "if the h1 is missing, skip InnerText instead of crashing."
                var title = doc.DocumentNode.SelectSingleNode("//h1")?.InnerText.Trim();

                // The price is again <p class="price_color">.
                var price = doc.DocumentNode.SelectSingleNode("//p[@class='price_color']")?.InnerText.Trim();

                // The description is not inside the product_description div.
                // That div is only the heading "Product Description".
                // following-sibling::p[1] means the first <p> that comes right after that div.
                var description = doc.DocumentNode
                    .SelectSingleNode("//div[@id='product_description']/following-sibling::p[1]")
                    ?.InnerText
                    .Trim();

                // Some books have no description paragraph. Show a short message instead of a blank box.
                if (string.IsNullOrWhiteSpace(description))
                {
                    description = "No description on this page.";
                }

                // Put the title, the price, a blank line, and the description into the box under the grid.
                detailsBox.Text = title + Environment.NewLine
                    + price + Environment.NewLine
                    + Environment.NewLine
                    + description;

                statusLabel.Text = "Book details loaded.";
            }
            catch (Exception ex)
            {
                statusLabel.Text = "Could not read the book page.";
                MessageBox.Show(ex.Message);
            }
        }
    }
}
