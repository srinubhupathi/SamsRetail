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
using System.Windows.Shapes;
using SAMSData;
namespace SAMSClient
{
    /// <summary>
    /// Interaction logic for ProductsPage.xaml
    /// </summary>
    public partial class UsersPage : Window
    {
        SAMSManager sm = new SAMSManager();

        public UsersPage()
        {
            InitializeComponent();            
        
            
        }

        

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
              

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }



        private void populateUsers()
        {
            //IQueryable<SAMSUser> ulist = sm.GetUserList();
            //IList<SAMSUser> userList = new IList<SAMSUser>();

            //foreach (SAMSUser s in ulist)
            //{
            //    SAMSUser su= new SAMSUser() ;
            //    su.UserID = s.UserID;
            //    su.UserName = SAMSSecurity.DecryptString(s.UserName);
            //    su.Password = SAMSSecurity.DecryptString(s.Password);
            //    su.UserLevel = SAMSSecurity.DecryptString(s.UserLevel);
            //    userList.Add(s);
            //}

            //attGrid.ItemsSource = userList;
        }

        
        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            ClearProductDetails();
        }

        #region Private Methods

        private void ClearProductDetails()
        {
            txtUserName.Text = "";
            txtPassword.Text = "";
        }


        private void SetUserData(SAMSUser su)
        {
            txtUserName.Text = SAMSSecurity.DecryptString(su.UserName);
            txtPassword.Text = SAMSSecurity.DecryptString(su.Password);
        }

        #endregion

   

        private void attGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                
                    //MessageBox.Show(productsView.SelectedValue.ToString());                    
                    SAMSUser item = sm.GetUser(Convert.ToInt32(attGrid.SelectedValue));
                    SetUserData(item);                

            }
            catch
            {
            }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            populateUsers();
        }


      
    
    }
}
