using _2KursProgramming.Model;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace _2KursProgramming.View.Tabs.Controls
{
    public partial class AddressControl : UserControl
    {
        private bool _readonly;
        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool ReadOnly
        {
            get => _readonly;
            set
            {
                _readonly = value;
                PostIndexTextbox.ReadOnly = value;
                CountryTextbox.ReadOnly = value;
                CityTextbox.ReadOnly = value;
                StreetTextbox.ReadOnly = value;
                BuildingTextbox.ReadOnly = value;
                ApartmentTextbox.ReadOnly = value;
            }
        }
        private Address? _address = new Address();
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Address? ControlAddress1
        {
            set { _address = value; }
            get
            {
                if (double.TryParse(PostIndexTextbox.Text, out double K))
                {
                    _address = new Address(K, CountryTextbox.Text, CityTextbox.Text, StreetTextbox.Text, BuildingTextbox.Text, ApartmentTextbox.Text);
                }
                return _address;
            }
        }
        public AddressControl()
        {
            InitializeComponent();
            CityTextbox.Text = ControlAddress1?.City;
            CountryTextbox.Text = ControlAddress1?.Country;
            StreetTextbox.Text = ControlAddress1?.Street;
            BuildingTextbox.Text = ControlAddress1?.Building;
            ApartmentTextbox.Text = ControlAddress1?.Apartment;
        }

        private void PostIndexTextbox_TextChanged(object sender, EventArgs e)
        {
            if (PostIndexTextbox.Text == "" || (double.TryParse(PostIndexTextbox.Text, out double index) && index >= 0 && index <= 999999))
            {
                PostIndexTextbox.BackColor = Color.White;
            }
            else
            {
                PostIndexTextbox.BackColor = Color.Red;
            }
        }
        
        private void CountryTextbox_TextChanged(object sender, EventArgs e)
        {
            if (CountryTextbox.Text.Length > 50)
            {
                CountryTextbox.BackColor = Color.Red;
            }
            else
            {
                CountryTextbox.BackColor = Color.White;
            }
        }

        private void CityTextbox_TextChanged(object sender, EventArgs e)
        {
            if (CityTextbox.Text.Length > 50)
            {
                CityTextbox.BackColor = Color.Red;
            }
            else
            {
                CityTextbox.BackColor = Color.White;
            }
        }

        private void StreetTextbox_TextChanged(object sender, EventArgs e)
        {
            if (StreetTextbox.Text.Length > 100)
            {
                StreetTextbox.BackColor = Color.Red;
            }
            else
            {
                StreetTextbox.BackColor = Color.White;
            }
        }

        private void BuildingTextbox_TextChanged(object sender, EventArgs e)
        {
            ErrorProvider errorProvider1 = new ErrorProvider();
            if (BuildingTextbox.Text.Length > 10)
            {
                BuildingTextbox.BackColor = Color.Red;
            }
            else
            {
                BuildingTextbox.BackColor = Color.White;
            }
        }

        private void ApartmentTextbox_TextChanged(object sender, EventArgs e)
        {
            if (ApartmentTextbox.Text.Length > 10)
            {
                ApartmentTextbox.BackColor = Color.Red;
            }
            else
            {
                ApartmentTextbox.BackColor = Color.White;
            }
        }
        private Address TestAddress = new Address(1, "Test", "Test", "Test", "Test", "Test");
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Address AddressConstructor
        {
            get
            {
                if (double.TryParse(PostIndexTextbox.Text, out double v))
                {
                    TestAddress.Index = v;
                }
                else if (PostIndexTextbox.Text == "")
                {
                    TestAddress.Index = 0;
                }
                else
                {
                    throw new ArgumentException($"Post Index должен содержать только числа");
                }
                TestAddress.Country = CountryTextbox.Text;
                TestAddress.City = CityTextbox.Text;
                TestAddress.Street = StreetTextbox.Text;
                TestAddress.Building = BuildingTextbox.Text;
                TestAddress.Apartment = ApartmentTextbox.Text;
                return TestAddress;
            }
            set
            {

            }
        }
        public void AddressSetter(double? postindex, string? country, string? city, string? street, string? building, string? apartment)
        {
            PostIndexTextbox.Text = postindex.ToString();
            CountryTextbox.Text = country;
            CityTextbox.Text = city;
            StreetTextbox.Text = street;
            BuildingTextbox.Text= building;
            ApartmentTextbox.Text = apartment;
        }
    }
}
