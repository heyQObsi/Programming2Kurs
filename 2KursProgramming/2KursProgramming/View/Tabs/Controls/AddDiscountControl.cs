using _2KursProgramming.Model.Enums;
using _2KursProgramming.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace _2KursProgramming.View.Tabs.Controls
{
    public partial class AddDiscountControl : UserControl
    {
        public AddDiscountControl()
        {
            InitializeComponent();
            AddDiscountCombobox.DataSource = Enum.GetValues(typeof(Category));
        }
        public Category SelectedCategory
        {
            get => (Category)AddDiscountCombobox.SelectedItem;
        }

        private void AddDiscountOkButton_Click(object sender, EventArgs e)
        {
            this.ParentForm.DialogResult = DialogResult.OK;
        }

        private void AddDiscountCancelButton_Click(object sender, EventArgs e)
        {
            this.ParentForm?.Close();
        }
    }
}
