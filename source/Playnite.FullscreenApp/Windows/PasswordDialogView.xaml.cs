using Playnite.Internal;
using System.Windows;

namespace Playnite.FullscreenApp.Windows
{
    public partial class PasswordDialogView : Window
    {
        public PasswordDialogView()
        {
            InitializeComponent();
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            if (PasswordManager.VerifyPassword(PasswordBox.Password))
            {
                DialogResult = true;
                Close();
            }
            else
            {
                MessageBox.Show("Incorrect password.");
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
