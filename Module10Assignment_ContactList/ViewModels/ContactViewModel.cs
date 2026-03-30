using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Module10Assignment_ContactList.Models;
using System.Collections.ObjectModel;
using Contact = Module10Assignment_ContactList.Models.Contact;

namespace Module10Assignment_ContactList.ViewModels
{
    public partial class ContactViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<Contact> _contacts;

        public ContactViewModel()
        {
            _contacts = new ObservableCollection<Contact>();
            _contacts.Add(new Contact
            {
                Id = Guid.NewGuid().ToString(),
                Name = "Jack Dackery",
                Email = "jack@email.com",
                PhoneNumber = "123-456-7890",
                Description = "Plumber"
            });
            _contacts.Add(new Contact
            {
                Id = Guid.NewGuid().ToString(),
                Name = "Daquiri Dackery",
                Email = "jane@example.com",
                PhoneNumber = "098-765-4321",
                Description = "Plumber's Wife"
            });
        }

        [RelayCommand]
        private async Task NavigateToAddContact()
        {
            await Shell.Current.GoToAsync("AddContactPage");
        }

        [RelayCommand]
        private async Task ContactSelected(Contact selectedContact)
        {
            if (selectedContact == null) return;

            var navigationParameter = new Dictionary<string, object>
            {
                { "Contact", selectedContact },
                { "Contacts", Contacts }
            };

            await Shell.Current.GoToAsync("ContactDetailsPage", navigationParameter);
        }
    }
}
