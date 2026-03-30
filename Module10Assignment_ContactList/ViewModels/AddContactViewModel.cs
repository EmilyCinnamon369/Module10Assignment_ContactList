using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Module10Assignment_ContactList.Models;
using Module10Assignment_ContactList.Services;
using Module10Assignment_ContactList.Views;
using System.Collections.ObjectModel;

namespace Module10Assignment_ContactList.ViewModels
{
    public partial class AddContactViewModel : ObservableObject
    {
        private readonly ObservableCollection<Models.Contact> _contacts;

        [ObservableProperty]
        private string _name = string.Empty;

        [ObservableProperty]
        private string _email = string.Empty;

        [ObservableProperty]
        private string _phoneNumber = string.Empty;

        [ObservableProperty]
        private string _description = string.Empty;

        public AddContactViewModel(ObservableCollection<Models.Contact> contacts)
        {
            _contacts = contacts;
        }

        [RelayCommand]
        private async Task SaveContact()
        {
            if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Email))
            {
                await Application.Current.MainPage.DisplayAlert(
                    "Validation Error",
                    "Name and Email are required fields.",
                    "OK");
                return;
            }

            var newContact = new Models.Contact
            {
                Name = Name,
                Email = Email,
                PhoneNumber = PhoneNumber,
                Description = Description
            };

            _contacts.Add(newContact);
            Name = string.Empty;
            Email = string.Empty;
            PhoneNumber = string.Empty;
            Description = string.Empty;
            await Shell.Current.GoToAsync("//ContactsPage");
        }
    }
}