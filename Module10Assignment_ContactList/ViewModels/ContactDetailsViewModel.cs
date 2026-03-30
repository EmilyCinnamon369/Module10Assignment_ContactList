using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Module10Assignment_ContactList.Models;
using Module10Assignment_ContactList.Services;
using Module10Assignment_ContactList.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Contact = Module10Assignment_ContactList.Models.Contact;

namespace Module10Assignment_ContactList.ViewModels
{
    public partial class ContactDetailsViewModel : ObservableObject
    {
        private readonly ObservableCollection<Contact> _contacts;

        [ObservableProperty]
        private Contact _contact;

        [ObservableProperty]
        private bool _isEditing;

        [ObservableProperty]
        private string _editName;

        [ObservableProperty]
        private string _editEmail;

        [ObservableProperty]
        private string _editPhoneNumber;

        [ObservableProperty]
        private string _editDescription;

        public ContactDetailsViewModel(Contact contact, ObservableCollection<Contact> contacts)
        {
            _contact = contact;
            _contacts = contacts;
            IsEditing = false;
            EditName = contact.Name;
            EditEmail = contact.Email;
            EditPhoneNumber = contact.PhoneNumber;
            EditDescription = contact.Description;
        }

        [RelayCommand]
        private void EditContact()
        {
            IsEditing = true;
        }

        [RelayCommand]
        private async Task SaveContact()
        {
            if (string.IsNullOrWhiteSpace(EditName) || string.IsNullOrWhiteSpace(EditEmail))
            {
                await Application.Current.MainPage.DisplayAlert(
                    "Validation Error",
                    "Name and Email are required fields.",
                    "OK");
                return;
            }
            Contact.Name = EditName;
            Contact.Email = EditEmail;
            Contact.PhoneNumber = EditPhoneNumber;
            Contact.Description = EditDescription;
            var index = _contacts.IndexOf(Contact);
            if (index != -1)
            {
                _contacts[index] = Contact;
            }

            IsEditing = false;

            await Application.Current.MainPage.DisplayAlert(
                "Success",
                "Contact updated successfully!",
                "OK");
        }

        [RelayCommand]
        private async Task CancelEdit()
        {
            EditName = Contact.Name;
            EditEmail = Contact.Email;
            EditPhoneNumber = Contact.PhoneNumber;
            EditDescription = Contact.Description;

            IsEditing = false;
        }

        [RelayCommand]
        private async Task GoBack()
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}
