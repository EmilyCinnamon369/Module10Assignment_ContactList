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
    public partial class ContactsPage : ContentPage
    {
        public ContactsPage(ContactViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
