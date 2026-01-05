using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ASP.NETCRUD
{
    public partial class NewEmpReg : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            
            
        }

        protected void CVEmp_ServerValidate(object source, ServerValidateEventArgs args)
        {
            if (!args.Value.StartsWith("EMP"))
            {
                args.IsValid = false;
                
            }
            else
            {
                //args.IsValid = true;
                LblMsg.Text = "New Employee is Added..";
            }
        }
    }
}