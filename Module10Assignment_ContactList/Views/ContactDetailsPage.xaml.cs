using Module10Assignment_ContactList.ViewModels;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Module10Assignment_ContactList.Models;
using Module10Assignment_ContactList.Services;
using Module10Assignment_ContactList.Views;
using Contact = Module10Assignment_ContactList.Models.Contact;
// I'm always afraid to not use the right "using" statements, so I just use 'em all.

namespace Module10Assignment_ContactList.Views
{
    public partial class ContactDetailsPage : ContentPage
    {
        public ContactDetailsPage(Contact selectedContact, ObservableCollection<Contact> contacts)
        {
            InitializeComponent();
            BindingContext = new ContactDetailsViewModel(selectedContact, contacts);
        }
    }
}
