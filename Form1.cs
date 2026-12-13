using BrewAndBliss.Models;
using BrewAndBliss.Services;
using System.Drawing;
using System.Windows.Forms;

namespace BrewAndBliss
{
    public partial class Form1 : Form
    {
        private readonly Order _order = new Order();
        private readonly BillingService _billing = new BillingService();

        private readonly List<Product> _products = new List<Product>
        {
            new Coffee("Cappuccino", 650m, "Rich and creamy"),
            new Coffee("Latte", 700m, "Smooth and creamy"),
            new Coffee("Americano", 500m, "Classic black coffee"),
            new Bakery("ChocoMuffin", 350m, "Soft chocolate muffin"),
            new Bakery("Croissant", 400m, "Buttery, flaky pastry")
        };

        private readonly Color cream = Color.FromArgb(250, 245, 235);
        private readonly Color brown = Color.FromArgb(75, 48, 36);
        private readonly Color caramel = Color.FromArgb(190, 135, 85);

        private FlowLayoutPanel productPanel;
        private FlowLayoutPanel cartPanel;
        private Label subtotalLabel;
        private Label discountLabel;
        private Label totalLabel;
        public Form1()
        {
            InitializeComponent();
            BuildInterface();
            RefreshCart();
        }

        private void BuildInterface()
        {
            Text = "Brew & Bliss | Coffee Shop";
            Size = new Size(1200, 750);
            MinimumSize = new Size(1200, 700);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = cream;
            Font = new Font("Segoe UI", 10);

            Label heading = new Label
            {
                Text = "BREW & BLISS",
                Font = new Font("Georgia", 25, FontStyle.Bold),
                ForeColor = brown,
                Location = new Point(30, 20),
                AutoSize = true
            };

            Label subtitle = new Label
            {
                Text = "Your daily dose of happiness ☕",
                Font = new Font("Segoe UI", 11),
                ForeColor = caramel,
                Location = new Point(40, 69),
                AutoSize = true
            };

            Label menuHeading = new Label
            {
                Text = "OUR MENU",
                Font = new Font("Georgia", 17, FontStyle.Bold),
                ForeColor = brown,
                Location = new Point(35, 115),
                AutoSize = true
            };

            Controls.Add(heading);
            Controls.Add(subtitle);
            Controls.Add(menuHeading);

            productPanel = new FlowLayoutPanel
            {
                Location = new Point(30, 160),
                Size = new Size(760, 500),
                BackColor = cream,
                AutoScroll = true,
                Padding = new Padding(5),
                WrapContents = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left
            };

            Controls.Add(productPanel);

            foreach (Product product in _products)
            {
                AddProductCard(product);
            }

            Panel cartContainer = new Panel
            {
                Location = new Point(820, 115),
                Size = new Size(340, 545),
                BackColor = Color.White,
                Padding = new Padding(15),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right
            };

            Controls.Add(cartContainer);

            Label cartHeading = new Label
            {
                Text = "YOUR CART",
                Font = new Font("Georgia", 17, FontStyle.Bold),
                ForeColor = brown,
                Location = new Point(15, 15),
                AutoSize = true
            };

            cartContainer.Controls.Add(cartHeading);

            cartPanel = new FlowLayoutPanel
            {
                Location = new Point(15, 60),
                Size = new Size(310, 330),
                AutoScroll = false,
                BackColor = Color.White,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(0)
            };

            cartContainer.Controls.Add(cartPanel);

            subtotalLabel = CreateBillLabel("Subtotal: Rs. 0", 400);
            discountLabel = CreateBillLabel("Discount: Rs. 0", 430);
            totalLabel = CreateBillLabel("Total: Rs. 0", 460);

            cartContainer.Controls.Add(subtotalLabel);
            cartContainer.Controls.Add(discountLabel);
            cartContainer.Controls.Add(totalLabel);

            Button checkoutButton = new Button
            {
                Text = "CHECKOUT",
                Location = new Point(15, 510),
                Size = new Size(300, 45),
                BackColor = brown,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            checkoutButton.FlatAppearance.BorderSize = 0;
            checkoutButton.Click += Checkout;

            cartContainer.Controls.Add(checkoutButton);


            Button logoutButton = new Button
            {
                Text = "Logout",
                Size = new Size(100, 35),
                Location = new Point(ClientSize.Width - 130, 25),
                BackColor = Color.FromArgb(81, 49, 38),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Cursor = Cursors.Hand
            };

            logoutButton.FlatAppearance.BorderSize = 0;
            logoutButton.Click += (s, e) =>
            {
                DialogResult result = MessageBox.Show(
                    "Are you sure you want to logout?",
                    "Logout",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    Close();
                }
            };

            Controls.Add(logoutButton);
            logoutButton.BringToFront();

        }

        private Label CreateBillLabel(string text, int y)
        {
            return new Label
            {
                Text = text,
                Location = new Point(15, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = brown
            };
        }


        private void AddProductCard(Product product)
        {
            Panel card = new Panel
            {
                Size = new Size(225, 190),
                BackColor = Color.White,
                Margin = new Padding(8)
            };

            Label name = new Label
            {
                Text = product.Name,
                Location = new Point(12, 12),
                Size = new Size(200, 38),
                Font = new Font("Georgia", 12, FontStyle.Bold),
                ForeColor = brown,
                AutoEllipsis = true,
                TextAlign = ContentAlignment.MiddleLeft
            };

            Label category = new Label
            {
                Text = product.GetCategory(),
                Location = new Point(12, 50),
                ForeColor = caramel,
                AutoSize = true
            };

            Label description = new Label
            {
                Text = product.Description,
                Location = new Point(12, 76),
                Size = new Size(200, 45),
                ForeColor = Color.DimGray
            };

            Label price = new Label
            {
                Text = "Rs. " + product.Price,
                Location = new Point(12, 125),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = brown,
                AutoSize = true
            };

            Button addButton = new Button
            {
                Text = "ADD +",
                Location = new Point(138, 150),
                Size = new Size(75, 30),
                BackColor = caramel,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand,
                TextAlign = ContentAlignment.MiddleCenter
            };

            addButton.FlatAppearance.BorderSize = 0;

            addButton.Click += (sender, e) =>
            {
                _order.AddProduct(product, 1);
                RefreshCart();
            };

            card.Controls.Add(name);
            card.Controls.Add(category);
            card.Controls.Add(description);
            card.Controls.Add(price);
            card.Controls.Add(addButton);

            productPanel.Controls.Add(card);
        }


        private void RefreshCart()
        {
            cartPanel.Controls.Clear();

            foreach (OrderItem item in _order.Items)
            {
                TableLayoutPanel row = new TableLayoutPanel
                {
                    Size = new Size(290, 55),
                    ColumnCount = 2,
                    RowCount = 1,
                    BackColor = cream,
                    Margin = new Padding(0, 3, 0, 3),
                    Padding = new Padding(0)
                };

                row.ColumnStyles.Clear();

                row.ColumnStyles.Add(
                    new ColumnStyle(SizeType.Absolute, 175));

                row.ColumnStyles.Add(
                    new ColumnStyle(SizeType.Absolute, 100));

                Label itemLabel = new Label
                {
                    Text = $"{item.Product.Name} x {item.Quantity} - Rs. {item.TotalPrice}",
                    Dock = DockStyle.Fill,
                    Font = new Font("Segoe UI", 8.5f),
                    ForeColor = brown,
                    TextAlign = ContentAlignment.MiddleLeft,
                    AutoEllipsis = true
                };

                Button removeButton = new Button
                {
                    Text = "Remove",
                    Dock = DockStyle.Fill,
                    Margin = new Padding(0),
                    BackColor = caramel,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9, FontStyle.Bold),
                    Cursor = Cursors.Hand,
                    UseCompatibleTextRendering = true
                };

                removeButton.FlatAppearance.BorderSize = 0;

                removeButton.Click += (sender, e) =>
                {
                    RemoveItemWithDialog(item);
                };

                row.Controls.Add(itemLabel, 0, 0);
                row.Controls.Add(removeButton, 1, 0);

                cartPanel.Controls.Add(row);
            }

            decimal subtotal = _order.GetSubtotal();
            decimal discount = _billing.CalculateDiscount(subtotal);
            decimal total = _billing.CalculateFinalTotal(subtotal);

            subtotalLabel.Text = $"Subtotal: Rs. {subtotal}";
            discountLabel.Text = $"Discount: Rs. {discount}";
            totalLabel.Text = $"Total: Rs. {total}";
        }


        private void RemoveItemWithDialog(OrderItem item)
        {
            using (Form dialog = new Form())
            {
                dialog.Text = "Remove Product";
                dialog.ClientSize = new Size(800, 300);
                dialog.StartPosition = FormStartPosition.CenterParent;
                dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialog.MaximizeBox = false;
                dialog.MinimizeBox = false;
                dialog.BackColor = cream;
                dialog.Font = new Font("Segoe UI", 10);

                Label label = new Label
                {
                    Text = $"How many {item.Product.Name} would you like to remove?",
                    Location = new Point(30, 35),
                    Size = new Size(740, 65),
                    AutoSize = false,
                    ForeColor = brown,
                    Font = new Font("Segoe UI", 12),
                    TextAlign = ContentAlignment.MiddleLeft
                };

                NumericUpDown quantityInput = new NumericUpDown
                {
                    Location = new Point(30, 125),
                    Size = new Size(150, 40),
                    Minimum = 1,
                    Maximum = item.Quantity,
                    Value = 1,
                    Font = new Font("Segoe UI", 11)
                };

                Button confirmButton = new Button
                {
                    Text = "Remove",
                    Location = new Point(530, 210),
                    Size = new Size(110, 45),
                    BackColor = brown,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9, FontStyle.Bold),
                    DialogResult = DialogResult.OK,
                    Cursor = Cursors.Hand
                };

                confirmButton.FlatAppearance.BorderSize = 0;

                Button cancelButton = new Button
                {
                    Text = "Cancel",
                    Location = new Point(660, 210),
                    Size = new Size(110, 45),
                    BackColor = caramel,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9, FontStyle.Bold),
                    DialogResult = DialogResult.Cancel,
                    Cursor = Cursors.Hand
                };

                cancelButton.FlatAppearance.BorderSize = 0;

                dialog.Controls.Add(label);
                dialog.Controls.Add(quantityInput);
                dialog.Controls.Add(confirmButton);
                dialog.Controls.Add(cancelButton);

                dialog.AcceptButton = confirmButton;
                dialog.CancelButton = cancelButton;

                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    int quantity = (int)quantityInput.Value;

                    _order.RemoveProduct(item.Product.Name, quantity);
                    RefreshCart();
                }
            }
        }

        private void Checkout(object sender, EventArgs e)
        {
            if (_order.Items.Count == 0)
            {
                MessageBox.Show("Your cart is empty!");
                return;
            }

            decimal subtotal = _order.GetSubtotal();
            decimal discount = _billing.CalculateDiscount(subtotal);
            decimal total = _billing.CalculateFinalTotal(subtotal);

            string receipt = "BREW & BLISS RECEIPT\n\n";

            foreach (OrderItem item in _order.Items)
            {
                receipt += $"{item.Product.Name} x {item.Quantity} = Rs. {item.TotalPrice}\n";
            }

            receipt += "\n-------------------------\n";
            receipt += $"Subtotal: Rs. {subtotal}\n";
            receipt += $"Discount: Rs. {discount}\n";
            receipt += $"TOTAL: Rs. {total}\n";

            MessageBox.Show(
                receipt,
                "Order Confirmed",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            _order.Clear();
            RefreshCart();
        }

private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
