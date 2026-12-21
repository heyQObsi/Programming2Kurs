namespace _2KursProgramming.View.Tabs.Controls
{
    partial class AddDiscountControl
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
            AddDiscountPanel = new Panel();
            AddDiscountCombobox = new ComboBox();
            AddDiscountOkButton = new Button();
            AddDiscountCancelButton = new Button();
            AddDiscountCategoryLabel = new Label();
            AddDiscountDiscountLabel = new Label();
            AddDiscountPanel.SuspendLayout();
            SuspendLayout();
            // 
            // AddDiscountPanel
            // 
            AddDiscountPanel.Controls.Add(AddDiscountCombobox);
            AddDiscountPanel.Controls.Add(AddDiscountOkButton);
            AddDiscountPanel.Controls.Add(AddDiscountCancelButton);
            AddDiscountPanel.Controls.Add(AddDiscountCategoryLabel);
            AddDiscountPanel.Controls.Add(AddDiscountDiscountLabel);
            AddDiscountPanel.Dock = DockStyle.Fill;
            AddDiscountPanel.Location = new Point(0, 0);
            AddDiscountPanel.Name = "AddDiscountPanel";
            AddDiscountPanel.Size = new Size(336, 142);
            AddDiscountPanel.TabIndex = 0;
            // 
            // AddDiscountCombobox
            // 
            AddDiscountCombobox.FormattingEnabled = true;
            AddDiscountCombobox.Location = new Point(75, 39);
            AddDiscountCombobox.Name = "AddDiscountCombobox";
            AddDiscountCombobox.Size = new Size(242, 23);
            AddDiscountCombobox.TabIndex = 4;
            // 
            // AddDiscountOkButton
            // 
            AddDiscountOkButton.Location = new Point(101, 81);
            AddDiscountOkButton.Name = "AddDiscountOkButton";
            AddDiscountOkButton.Size = new Size(105, 41);
            AddDiscountOkButton.TabIndex = 3;
            AddDiscountOkButton.Text = "Ok";
            AddDiscountOkButton.UseVisualStyleBackColor = true;
            AddDiscountOkButton.Click += AddDiscountOkButton_Click;
            // 
            // AddDiscountCancelButton
            // 
            AddDiscountCancelButton.Location = new Point(212, 81);
            AddDiscountCancelButton.Name = "AddDiscountCancelButton";
            AddDiscountCancelButton.Size = new Size(105, 41);
            AddDiscountCancelButton.TabIndex = 2;
            AddDiscountCancelButton.Text = "Cancel";
            AddDiscountCancelButton.UseVisualStyleBackColor = true;
            AddDiscountCancelButton.Click += AddDiscountCancelButton_Click;
            // 
            // AddDiscountCategoryLabel
            // 
            AddDiscountCategoryLabel.AutoSize = true;
            AddDiscountCategoryLabel.Location = new Point(11, 42);
            AddDiscountCategoryLabel.Name = "AddDiscountCategoryLabel";
            AddDiscountCategoryLabel.Size = new Size(58, 15);
            AddDiscountCategoryLabel.TabIndex = 1;
            AddDiscountCategoryLabel.Text = "Category:";
            // 
            // AddDiscountDiscountLabel
            // 
            AddDiscountDiscountLabel.AutoSize = true;
            AddDiscountDiscountLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            AddDiscountDiscountLabel.Location = new Point(11, 15);
            AddDiscountDiscountLabel.Name = "AddDiscountDiscountLabel";
            AddDiscountDiscountLabel.Size = new Size(106, 15);
            AddDiscountDiscountLabel.TabIndex = 0;
            AddDiscountDiscountLabel.Text = "Percent Discount:";
            // 
            // AddDiscountControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(AddDiscountPanel);
            Name = "AddDiscountControl";
            Size = new Size(336, 142);
            AddDiscountPanel.ResumeLayout(false);
            AddDiscountPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel AddDiscountPanel;
        private ComboBox AddDiscountCombobox;
        private Button AddDiscountOkButton;
        private Button AddDiscountCancelButton;
        private Label AddDiscountCategoryLabel;
        private Label AddDiscountDiscountLabel;
    }
}
