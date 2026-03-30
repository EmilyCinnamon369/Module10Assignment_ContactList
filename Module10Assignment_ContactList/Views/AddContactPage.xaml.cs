using Module10Assignment_ContactList.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Module10Assignment_ContactList.Models;
using System.Collections.ObjectModel;

namespace Module10Assignment_ContactList.Views
{
    public partial class AddContactPage : ContentPage
    {
        public AddContactPage(AddContactViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
