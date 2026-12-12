namespace _2KursProgramming.View.Tabs.Controls
{
    partial class PriorityOrdersTab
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
            addressControl1 = new AddressControl();
            PrioretyOrderListbox = new ListBox();
            PrioretyIdTextbox = new TextBox();
            PrioretyCreatedTextbox = new TextBox();
            NotPrioretyStatusCombobox = new ComboBox();
            PrioretyIDLabel = new Label();
            PrioretyCreatedLabel = new Label();
            NotPrioretyStatusLabel = new Label();
            label4 = new Label();
            PrioretyOrderItemsLabel = new Label();
            label6 = new Label();
            PrioretyStatusLabel = new Label();
            PrioretyStatusCombobox = new ComboBox();
            PrioretyAddButton = new Button();
            PrioretyRemoveButton = new Button();
            PrioretyClearButton = new Button();
            PrioretyAmountLabel = new Label();
            PrioretyPriceLabel = new Label();
            panel1 = new Panel();
            SuspendLayout();
            // 
            // addressControl1
            // 
            addressControl1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            addressControl1.BackColor = SystemColors.Window;
            addressControl1.Location = new Point(4, 135);
            addressControl1.Name = "addressControl1";
            addressControl1.Size = new Size(554, 151);
            addressControl1.TabIndex = 0;
            // 
            // PrioretyOrderListbox
            // 
            PrioretyOrderListbox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            PrioretyOrderListbox.FormattingEnabled = true;
            PrioretyOrderListbox.Location = new Point(3, 325);
            PrioretyOrderListbox.Name = "PrioretyOrderListbox";
            PrioretyOrderListbox.Size = new Size(554, 184);
            PrioretyOrderListbox.TabIndex = 1;
            // 
            // PrioretyIdTextbox
            // 
            PrioretyIdTextbox.Location = new Point(74, 36);
            PrioretyIdTextbox.Name = "PrioretyIdTextbox";
            PrioretyIdTextbox.ReadOnly = true;
            PrioretyIdTextbox.Size = new Size(142, 23);
            PrioretyIdTextbox.TabIndex = 2;
            // 
            // PrioretyCreatedTextbox
            // 
            PrioretyCreatedTextbox.Location = new Point(74, 65);
            PrioretyCreatedTextbox.Name = "PrioretyCreatedTextbox";
            PrioretyCreatedTextbox.ReadOnly = true;
            PrioretyCreatedTextbox.Size = new Size(142, 23);
            PrioretyCreatedTextbox.TabIndex = 3;
            // 
            // NotPrioretyStatusCombobox
            // 
            NotPrioretyStatusCombobox.FormattingEnabled = true;
            NotPrioretyStatusCombobox.Location = new Point(74, 94);
            NotPrioretyStatusCombobox.Name = "NotPrioretyStatusCombobox";
            NotPrioretyStatusCombobox.Size = new Size(142, 23);
            NotPrioretyStatusCombobox.TabIndex = 4;
            // 
            // PrioretyIDLabel
            // 
            PrioretyIDLabel.AutoSize = true;
            PrioretyIDLabel.Location = new Point(3, 39);
            PrioretyIDLabel.Name = "PrioretyIDLabel";
            PrioretyIDLabel.Size = new Size(21, 15);
            PrioretyIDLabel.TabIndex = 5;
            PrioretyIDLabel.Text = "ID:";
            // 
            // PrioretyCreatedLabel
            // 
            PrioretyCreatedLabel.AutoSize = true;
            PrioretyCreatedLabel.Location = new Point(3, 68);
            PrioretyCreatedLabel.Name = "PrioretyCreatedLabel";
            PrioretyCreatedLabel.Size = new Size(51, 15);
            PrioretyCreatedLabel.TabIndex = 6;
            PrioretyCreatedLabel.Text = "Created:";
            // 
            // NotPrioretyStatusLabel
            // 
            NotPrioretyStatusLabel.AutoSize = true;
            NotPrioretyStatusLabel.Location = new Point(3, 97);
            NotPrioretyStatusLabel.Name = "NotPrioretyStatusLabel";
            NotPrioretyStatusLabel.Size = new Size(42, 15);
            NotPrioretyStatusLabel.TabIndex = 7;
            NotPrioretyStatusLabel.Text = "Status:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label4.Location = new Point(4, 7);
            label4.Name = "label4";
            label4.Size = new Size(92, 13);
            label4.TabIndex = 8;
            label4.Text = "Selected Order";
            // 
            // PrioretyOrderItemsLabel
            // 
            PrioretyOrderItemsLabel.AutoSize = true;
            PrioretyOrderItemsLabel.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            PrioretyOrderItemsLabel.Location = new Point(4, 309);
            PrioretyOrderItemsLabel.Name = "PrioretyOrderItemsLabel";
            PrioretyOrderItemsLabel.Size = new Size(72, 13);
            PrioretyOrderItemsLabel.TabIndex = 9;
            PrioretyOrderItemsLabel.Text = "Order Items";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label6.Location = new Point(248, 7);
            label6.Name = "label6";
            label6.Size = new Size(97, 13);
            label6.TabIndex = 10;
            label6.Text = "Priorety Options";
            // 
            // PrioretyStatusLabel
            // 
            PrioretyStatusLabel.AutoSize = true;
            PrioretyStatusLabel.Location = new Point(251, 39);
            PrioretyStatusLabel.Name = "PrioretyStatusLabel";
            PrioretyStatusLabel.Size = new Size(42, 15);
            PrioretyStatusLabel.TabIndex = 12;
            PrioretyStatusLabel.Text = "Status:";
            // 
            // PrioretyStatusCombobox
            // 
            PrioretyStatusCombobox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            PrioretyStatusCombobox.FormattingEnabled = true;
            PrioretyStatusCombobox.Location = new Point(322, 36);
            PrioretyStatusCombobox.Name = "PrioretyStatusCombobox";
            PrioretyStatusCombobox.Size = new Size(142, 23);
            PrioretyStatusCombobox.TabIndex = 11;
            // 
            // PrioretyAddButton
            // 
            PrioretyAddButton.Location = new Point(4, 562);
            PrioretyAddButton.Name = "PrioretyAddButton";
            PrioretyAddButton.Size = new Size(106, 40);
            PrioretyAddButton.TabIndex = 13;
            PrioretyAddButton.Text = "Add Item";
            PrioretyAddButton.UseVisualStyleBackColor = true;
            PrioretyAddButton.Click += PrioretyAddButton_Click;
            // 
            // PrioretyRemoveButton
            // 
            PrioretyRemoveButton.Location = new Point(116, 562);
            PrioretyRemoveButton.Name = "PrioretyRemoveButton";
            PrioretyRemoveButton.Size = new Size(106, 40);
            PrioretyRemoveButton.TabIndex = 14;
            PrioretyRemoveButton.Text = "Remove Item";
            PrioretyRemoveButton.UseVisualStyleBackColor = true;
            PrioretyRemoveButton.Click += PrioretyRemoveButton_Click;
            // 
            // PrioretyClearButton
            // 
            PrioretyClearButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            PrioretyClearButton.Location = new Point(451, 562);
            PrioretyClearButton.Name = "PrioretyClearButton";
            PrioretyClearButton.Size = new Size(106, 40);
            PrioretyClearButton.TabIndex = 15;
            PrioretyClearButton.Text = "Clear Order";
            PrioretyClearButton.UseVisualStyleBackColor = true;
            PrioretyClearButton.Click += PrioretyClearButton_Click;
            // 
            // PrioretyAmountLabel
            // 
            PrioretyAmountLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            PrioretyAmountLabel.AutoSize = true;
            PrioretyAmountLabel.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            PrioretyAmountLabel.Location = new Point(502, 517);
            PrioretyAmountLabel.Name = "PrioretyAmountLabel";
            PrioretyAmountLabel.Size = new Size(53, 13);
            PrioretyAmountLabel.TabIndex = 16;
            PrioretyAmountLabel.Text = "Amount:";
            // 
            // PrioretyPriceLabel
            // 
            PrioretyPriceLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            PrioretyPriceLabel.AutoSize = true;
            PrioretyPriceLabel.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            PrioretyPriceLabel.Location = new Point(497, 534);
            PrioretyPriceLabel.Name = "PrioretyPriceLabel";
            PrioretyPriceLabel.Size = new Size(58, 25);
            PrioretyPriceLabel.TabIndex = 17;
            PrioretyPriceLabel.Text = "0,00";
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.Window;
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(568, 618);
            panel1.TabIndex = 18;
            // 
            // PriorityOrdersTab
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(PrioretyPriceLabel);
            Controls.Add(PrioretyAmountLabel);
            Controls.Add(PrioretyClearButton);
            Controls.Add(PrioretyRemoveButton);
            Controls.Add(PrioretyAddButton);
            Controls.Add(PrioretyStatusLabel);
            Controls.Add(PrioretyStatusCombobox);
            Controls.Add(label6);
            Controls.Add(PrioretyOrderItemsLabel);
            Controls.Add(label4);
            Controls.Add(NotPrioretyStatusLabel);
            Controls.Add(PrioretyCreatedLabel);
            Controls.Add(PrioretyIDLabel);
            Controls.Add(NotPrioretyStatusCombobox);
            Controls.Add(PrioretyCreatedTextbox);
            Controls.Add(PrioretyIdTextbox);
            Controls.Add(PrioretyOrderListbox);
            Controls.Add(addressControl1);
            Controls.Add(panel1);
            Name = "PriorityOrdersTab";
            Size = new Size(568, 618);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private AddressControl addressControl1;
        private ListBox PrioretyOrderListbox;
        private TextBox PrioretyIdTextbox;
        private TextBox PrioretyCreatedTextbox;
        private ComboBox NotPrioretyStatusCombobox;
        private Label PrioretyIDLabel;
        private Label PrioretyCreatedLabel;
        private Label NotPrioretyStatusLabel;
        private Label label4;
        private Label PrioretyOrderItemsLabel;
        private Label label6;
        private Label PrioretyStatusLabel;
        private ComboBox PrioretyStatusCombobox;
        private Button PrioretyAddButton;
        private Button PrioretyRemoveButton;
        private Button PrioretyClearButton;
        private Label PrioretyAmountLabel;
        private Label PrioretyPriceLabel;
        private Panel panel1;
    }
}
