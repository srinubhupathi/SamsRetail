using System;
using System.Collections.Generic;
using System.Linq;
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

namespace SAMSEncrypt
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                textBox2.Text = SAMSSecurity.EncryptString(textBox1.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error in encryption::" + ex.Message);
            }

        }

        private void button2_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                textBox1.Text = SAMSSecurity.DecryptString(textBox2.Text);
            }
            catch(Exception ex)
            {
                MessageBox.Show("Error in decryption::" + ex.Message);
            }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            textBox1.Focus();
        }
    }
}
