using Module10Assignment_ContactList.ViewModels;
using Module10Assignment_ContactList.Views;

namespace Module10Assignment_ContactList;

public partial class App : Application
{
    private readonly ContactViewModel _contactViewModel;
    private readonly AddContactViewModel _addContactViewModel;

    public App(ContactViewModel contactViewModel, AddContactViewModel addContactViewModel)
    {
        InitializeComponent();

        _contactViewModel = contactViewModel;
        _addContactViewModel = addContactViewModel;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell())
        {
            Title = "Contact Manager"
        };
    }
}