using System.Windows;
using System.Windows.Controls;

namespace WPF_Login
{
    public partial class InvoiceView : UserControl
    {
        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            Window window = Window.GetWindow(this);
            window.Content = new InvoiceView();
        }
        public InvoiceView()
        {
            InitializeComponent();

        }
    }
}