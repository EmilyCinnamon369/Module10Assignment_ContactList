using Module10Assignment_ContactList.Views;

namespace Module10Assignment_ContactList
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute("AddContactPage", typeof(AddContactPage));
            Routing.RegisterRoute("ContactsPage", typeof(ContactsPage));
            Routing.RegisterRoute("ContactDetailsPage", typeof(ContactDetailsPage));
        }
    }
}
