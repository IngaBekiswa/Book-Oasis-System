using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MiniProjectA_Website
{
    public partial class Dashboard : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            string role = Application["LibrarianRole"].ToString();
            if (role == "Manager" || role=="Librarian")
            {

                DashboardMember();
            }
            else
            {
                DashboardLibrarian();
            }
           
        }
        private void DashboardLibrarian()
        {
            admin_board.Visible = false;
            editBooks.Visible = false;
            borrowing.Visible = false;  
            overdues.Visible = false;
            avalableBooks.Visible = false;
            //here
            Notifications.Visible = false;
            usage.Visible = false;
            reports.Visible = false;
        }


        private void DashboardMember()
        {
            dashboard.Visible = false;
            profile.Visible = false;
            viewBooks.Visible = false;  //Search books
            viewLoans.Visible = false; //Borrowed Books
            reserve.Visible = false;
            fines.Visible = false;
            Notifications.Visible = false;
            usage.Visible = false;
           // reports.Visible= false;
        }

    }
}