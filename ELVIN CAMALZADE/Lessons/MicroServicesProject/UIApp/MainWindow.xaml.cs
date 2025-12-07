using Newtonsoft.Json;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Net;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using UIApp.Entities;

namespace UIApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window,INotifyPropertyChanged
    {
        HttpClient httpClient = new HttpClient();
        HttpResponseMessage response = new HttpResponseMessage();

        private ObservableCollection<Contact>? allContacts;
        public ObservableCollection<Contact>? AllContacts { get => allContacts;set
            {
                allContacts = value;
                OnPropertyChanged();
            }
        }
        private Contact? contact;
        public Contact ? Contact { get => contact; set
            {
                contact = value;
                OnPropertyChanged();
            } }

        public MainWindow()
        {
            InitializeComponent();
            Contact = new Contact();
            this.DataContext = this;
            
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string ? name = null)
        {
            PropertyChangedEventHandler? handler = PropertyChanged;
            if(handler != null)
            {
                handler(this, new PropertyChangedEventArgs(name));
            }
        }

        private void GetAll_Click(object sender, RoutedEventArgs e)
        {
            GetAllContacts();
        }

        private async void GetAllContacts()
        {
            response = await httpClient.GetAsync($"https://localhost:22950/c");
            var str = await response.Content.ReadAsStringAsync();
            var items = JsonConvert.DeserializeObject<List<Contact>>(str);
            AllContacts = new ObservableCollection<Contact>(items);
        }

        private void DeleteContact_Click(object sender, RoutedEventArgs e)
        {
            RemoveContact();
        }

        private async void RemoveContact()
        {
            if(Contact != null && Contact.Id != 0)
            {
                response = await httpClient.DeleteAsync($"https://localhost:22950/c/{Contact.Id}");
                if(response.StatusCode == HttpStatusCode.NoContent)
                {
                    GetAllContacts();
                    MessageBox.Show("User has been deleted succesfully !");
                }
            }
            else
            {
                MessageBox.Show("Please selecect one user to delete !");
            }
            Contact = new Contact();
        }

        private void addcontact_btn_Click(object sender, RoutedEventArgs e)
        {

        }

        private void updatecontact_btn_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}