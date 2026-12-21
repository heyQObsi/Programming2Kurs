namespace _2KursProgramming.View.Tabs
{
    partial class CustomersTab
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            CustMainLayoutPanel = new TableLayoutPanel();
            CustomersPanel = new Panel();
            CustButtonPanel = new TableLayoutPanel();
            AddCustButton = new Button();
            CustRemoveButton = new Button();
            RandCustButton = new Button();
            CustEditButton = new Button();
            CustomersListbox = new ListBox();
            CustomersTxt = new Label();
            SelectedCustLayoutPanel = new TableLayoutPanel();
            SelectedCustPanel = new Panel();
            PriorityCheckBox = new CheckBox();
            addressControl1 = new _2KursProgramming.View.Tabs.Controls.AddressControl();
            FullNameTextbox = new TextBox();
            CustIdTextbox = new TextBox();
            FullNameTxt = new Label();
            CustIdTxt = new Label();
            SelectedCustomerTxt = new Label();
            NoNamePanel = new Panel();
            DiscountRemoveButton = new Button();
            DiscountAddButton = new Button();
            DiscountListbox = new ListBox();
            DiscountLabel = new Label();
            CustMainLayoutPanel.SuspendLayout();
            CustomersPanel.SuspendLayout();
            CustButtonPanel.SuspendLayout();
            SelectedCustLayoutPanel.SuspendLayout();
            SelectedCustPanel.SuspendLayout();
            NoNamePanel.SuspendLayout();
            SuspendLayout();
            // 
            // CustMainLayoutPanel
            // 
            CustMainLayoutPanel.ColumnCount = 2;
            CustMainLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 41.5286636F));
            CustMainLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58.4713364F));
            CustMainLayoutPanel.Controls.Add(CustomersPanel, 0, 0);
            CustMainLayoutPanel.Controls.Add(SelectedCustLayoutPanel, 1, 0);
            CustMainLayoutPanel.Dock = DockStyle.Fill;
            CustMainLayoutPanel.Location = new Point(0, 0);
            CustMainLayoutPanel.Name = "CustMainLayoutPanel";
            CustMainLayoutPanel.RowCount = 1;
            CustMainLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 87.33945F));
            CustMainLayoutPanel.Size = new Size(800, 587);
            CustMainLayoutPanel.TabIndex = 1;
            // 
            // CustomersPanel
            // 
            CustomersPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            CustomersPanel.BackColor = SystemColors.Menu;
            CustomersPanel.Controls.Add(CustButtonPanel);
            CustomersPanel.Controls.Add(CustomersListbox);
            CustomersPanel.Controls.Add(CustomersTxt);
            CustomersPanel.Location = new Point(3, 3);
            CustomersPanel.Name = "CustomersPanel";
            CustomersPanel.Size = new Size(326, 581);
            CustomersPanel.TabIndex = 2;
            // 
            // CustButtonPanel
            // 
            CustButtonPanel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            CustButtonPanel.ColumnCount = 4;
            CustButtonPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            CustButtonPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            CustButtonPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            CustButtonPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            CustButtonPanel.Controls.Add(AddCustButton, 0, 0);
            CustButtonPanel.Controls.Add(CustRemoveButton, 1, 0);
            CustButtonPanel.Controls.Add(RandCustButton, 3, 0);
            CustButtonPanel.Controls.Add(CustEditButton, 2, 0);
            CustButtonPanel.Location = new Point(3, 528);
            CustButtonPanel.Name = "CustButtonPanel";
            CustButtonPanel.RowCount = 1;
            CustButtonPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            CustButtonPanel.Size = new Size(320, 50);
            CustButtonPanel.TabIndex = 2;
            // 
            // AddCustButton
            // 
            AddCustButton.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            AddCustButton.Location = new Point(3, 3);
            AddCustButton.Name = "AddCustButton";
            AddCustButton.Size = new Size(74, 44);
            AddCustButton.TabIndex = 0;
            AddCustButton.Text = "Add";
            AddCustButton.UseVisualStyleBackColor = true;
            AddCustButton.Click += AddCustButton_Click;
            // 
            // CustRemoveButton
            // 
            CustRemoveButton.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            CustRemoveButton.Location = new Point(83, 3);
            CustRemoveButton.Name = "CustRemoveButton";
            CustRemoveButton.Size = new Size(74, 44);
            CustRemoveButton.TabIndex = 1;
            CustRemoveButton.Text = "Remove";
            CustRemoveButton.UseVisualStyleBackColor = true;
            CustRemoveButton.Click += CustRemoveButton_Click;
            // 
            // RandCustButton
            // 
            RandCustButton.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            RandCustButton.Location = new Point(243, 3);
            RandCustButton.Name = "RandCustButton";
            RandCustButton.Size = new Size(74, 44);
            RandCustButton.TabIndex = 2;
            RandCustButton.Text = "Random";
            RandCustButton.UseVisualStyleBackColor = true;
            RandCustButton.Click += RandCustButton_Click;
            // 
            // CustEditButton
            // 
            CustEditButton.Dock = DockStyle.Fill;
            CustEditButton.Location = new Point(163, 3);
            CustEditButton.Name = "CustEditButton";
            CustEditButton.Size = new Size(74, 44);
            CustEditButton.TabIndex = 3;
            CustEditButton.Text = "Edit";
            CustEditButton.UseVisualStyleBackColor = true;
            CustEditButton.Click += CustEditButton_Click;
            // 
            // CustomersListbox
            // 
            CustomersListbox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            CustomersListbox.FormattingEnabled = true;
            CustomersListbox.HorizontalScrollbar = true;
            CustomersListbox.Location = new Point(3, 28);
            CustomersListbox.Name = "CustomersListbox";
            CustomersListbox.Size = new Size(320, 499);
            CustomersListbox.TabIndex = 1;
            CustomersListbox.SelectedIndexChanged += CustomersListbox_SelectedIndexChanged;
            // 
            // CustomersTxt
            // 
            CustomersTxt.AutoSize = true;
            CustomersTxt.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            CustomersTxt.Location = new Point(3, 10);
            CustomersTxt.Name = "CustomersTxt";
            CustomersTxt.Size = new Size(66, 15);
            CustomersTxt.TabIndex = 0;
            CustomersTxt.Text = "Customers";
            // 
            // SelectedCustLayoutPanel
            // 
            SelectedCustLayoutPanel.ColumnCount = 1;
            SelectedCustLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            SelectedCustLayoutPanel.Controls.Add(SelectedCustPanel, 0, 0);
            SelectedCustLayoutPanel.Controls.Add(NoNamePanel, 0, 1);
            SelectedCustLayoutPanel.Dock = DockStyle.Fill;
            SelectedCustLayoutPanel.Location = new Point(335, 3);
            SelectedCustLayoutPanel.Name = "SelectedCustLayoutPanel";
            SelectedCustLayoutPanel.RowCount = 2;
            SelectedCustLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 47.16007F));
            SelectedCustLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 52.83993F));
            SelectedCustLayoutPanel.Size = new Size(462, 581);
            SelectedCustLayoutPanel.TabIndex = 3;
            // 
            // SelectedCustPanel
            // 
            SelectedCustPanel.AllowDrop = true;
            SelectedCustPanel.BackColor = SystemColors.Window;
            SelectedCustPanel.Controls.Add(PriorityCheckBox);
            SelectedCustPanel.Controls.Add(addressControl1);
            SelectedCustPanel.Controls.Add(FullNameTextbox);
            SelectedCustPanel.Controls.Add(CustIdTextbox);
            SelectedCustPanel.Controls.Add(FullNameTxt);
            SelectedCustPanel.Controls.Add(CustIdTxt);
            SelectedCustPanel.Controls.Add(SelectedCustomerTxt);
            SelectedCustPanel.Dock = DockStyle.Fill;
            SelectedCustPanel.Location = new Point(3, 3);
            SelectedCustPanel.Name = "SelectedCustPanel";
            SelectedCustPanel.Size = new Size(456, 268);
            SelectedCustPanel.TabIndex = 0;
            // 
            // PriorityCheckBox
            // 
            PriorityCheckBox.AutoSize = true;
            PriorityCheckBox.Location = new Point(73, 92);
            PriorityCheckBox.Name = "PriorityCheckBox";
            PriorityCheckBox.Size = new Size(75, 19);
            PriorityCheckBox.TabIndex = 6;
            PriorityCheckBox.Text = "Is Priority";
            PriorityCheckBox.UseVisualStyleBackColor = true;
            // 
            // addressControl1
            // 
            addressControl1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            addressControl1.BackColor = SystemColors.Window;
            addressControl1.Location = new Point(-3, 117);
            addressControl1.Name = "addressControl1";
            addressControl1.Size = new Size(459, 151);
            addressControl1.TabIndex = 0;
            // 
            // FullNameTextbox
            // 
            FullNameTextbox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            FullNameTextbox.Location = new Point(73, 63);
            FullNameTextbox.MaximumSize = new Size(500, 23);
            FullNameTextbox.Name = "FullNameTextbox";
            FullNameTextbox.Size = new Size(380, 23);
            FullNameTextbox.TabIndex = 5;
            FullNameTextbox.TextChanged += FullNameTextbox_TextChanged;
            // 
            // CustIdTextbox
            // 
            CustIdTextbox.Location = new Point(73, 34);
            CustIdTextbox.Name = "CustIdTextbox";
            CustIdTextbox.ReadOnly = true;
            CustIdTextbox.Size = new Size(137, 23);
            CustIdTextbox.TabIndex = 4;
            // 
            // FullNameTxt
            // 
            FullNameTxt.AutoSize = true;
            FullNameTxt.Location = new Point(0, 66);
            FullNameTxt.Name = "FullNameTxt";
            FullNameTxt.Size = new Size(64, 15);
            FullNameTxt.TabIndex = 2;
            FullNameTxt.Text = "Full Name:";
            // 
            // CustIdTxt
            // 
            CustIdTxt.AutoSize = true;
            CustIdTxt.Location = new Point(0, 37);
            CustIdTxt.Name = "CustIdTxt";
            CustIdTxt.Size = new Size(21, 15);
            CustIdTxt.TabIndex = 1;
            CustIdTxt.Text = "ID:";
            // 
            // SelectedCustomerTxt
            // 
            SelectedCustomerTxt.AutoSize = true;
            SelectedCustomerTxt.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            SelectedCustomerTxt.Location = new Point(0, 7);
            SelectedCustomerTxt.Name = "SelectedCustomerTxt";
            SelectedCustomerTxt.Size = new Size(113, 15);
            SelectedCustomerTxt.TabIndex = 0;
            SelectedCustomerTxt.Text = "Selected Customer";
            // 
            // NoNamePanel
            // 
            NoNamePanel.BackColor = SystemColors.Window;
            NoNamePanel.Controls.Add(DiscountRemoveButton);
            NoNamePanel.Controls.Add(DiscountAddButton);
            NoNamePanel.Controls.Add(DiscountListbox);
            NoNamePanel.Controls.Add(DiscountLabel);
            NoNamePanel.Dock = DockStyle.Fill;
            NoNamePanel.Location = new Point(3, 277);
            NoNamePanel.Name = "NoNamePanel";
            NoNamePanel.Size = new Size(456, 301);
            NoNamePanel.TabIndex = 1;
            // 
            // DiscountRemoveButton
            // 
            DiscountRemoveButton.Location = new Point(354, 74);
            DiscountRemoveButton.MaximumSize = new Size(99, 41);
            DiscountRemoveButton.MinimumSize = new Size(99, 41);
            DiscountRemoveButton.Name = "DiscountRemoveButton";
            DiscountRemoveButton.Size = new Size(99, 41);
            DiscountRemoveButton.TabIndex = 3;
            DiscountRemoveButton.Text = "Remove";
            DiscountRemoveButton.UseVisualStyleBackColor = true;
            DiscountRemoveButton.Click += DiscountRemoveButton_Click;
            // 
            // DiscountAddButton
            // 
            DiscountAddButton.Location = new Point(354, 27);
            DiscountAddButton.MaximumSize = new Size(99, 41);
            DiscountAddButton.MinimumSize = new Size(99, 41);
            DiscountAddButton.Name = "DiscountAddButton";
            DiscountAddButton.Size = new Size(99, 41);
            DiscountAddButton.TabIndex = 2;
            DiscountAddButton.Text = "Add";
            DiscountAddButton.UseVisualStyleBackColor = true;
            DiscountAddButton.Click += DiscountAddButton_Click;
            // 
            // DiscountListbox
            // 
            DiscountListbox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            DiscountListbox.FormattingEnabled = true;
            DiscountListbox.Location = new Point(3, 27);
            DiscountListbox.MaximumSize = new Size(347, 94);
            DiscountListbox.MinimumSize = new Size(347, 94);
            DiscountListbox.Name = "DiscountListbox";
            DiscountListbox.Size = new Size(347, 94);
            DiscountListbox.TabIndex = 1;
            // 
            // DiscountLabel
            // 
            DiscountLabel.AutoSize = true;
            DiscountLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            DiscountLabel.Location = new Point(-3, 9);
            DiscountLabel.Name = "DiscountLabel";
            DiscountLabel.Size = new Size(61, 15);
            DiscountLabel.TabIndex = 0;
            DiscountLabel.Text = "Discounts";
            // 
            // CustomersTab
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(CustMainLayoutPanel);
            Name = "CustomersTab";
            Size = new Size(800, 587);
            CustMainLayoutPanel.ResumeLayout(false);
            CustomersPanel.ResumeLayout(false);
            CustomersPanel.PerformLayout();
            CustButtonPanel.ResumeLayout(false);
            SelectedCustLayoutPanel.ResumeLayout(false);
            SelectedCustPanel.ResumeLayout(false);
            SelectedCustPanel.PerformLayout();
            NoNamePanel.ResumeLayout(false);
            NoNamePanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel CustMainLayoutPanel;
        private Panel CustomersPanel;
        private TableLayoutPanel CustButtonPanel;
        private Button AddCustButton;
        private Button CustRemoveButton;
        private ListBox CustomersListbox;
        private Label CustomersTxt;
        private TableLayoutPanel SelectedCustLayoutPanel;
        private Panel SelectedCustPanel;
        private TextBox FullNameTextbox;
        private TextBox CustIdTextbox;
        private Label FullNameTxt;
        private Label CustIdTxt;
        private Label SelectedCustomerTxt;
        private Panel NoNamePanel;
        private Button RandCustButton;
        private Controls.AddressControl addressControl1;
        private Button CustEditButton;
        private CheckBox PriorityCheckBox;
        private Button DiscountRemoveButton;
        private Button DiscountAddButton;
        private ListBox DiscountListbox;
        private Label DiscountLabel;
    }
}
