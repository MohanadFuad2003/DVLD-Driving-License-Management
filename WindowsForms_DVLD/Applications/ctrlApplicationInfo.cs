using DVLD_Business.BusinessApplications;
using DVLD_Domain.ApplicationsDTO;
using System.Windows.Forms;

namespace WindowsForms_DVLD
{
    public partial class ctrlApplicationInfo : UserControl
    {
        private int _personID;

        public ctrlApplicationInfo()
        {
            InitializeComponent();
        }

        public bool LoadApplication(int applicationID)
        {
            var response = clsApplications.GetByID(applicationID);
            if (!clsGlobal.IsSuccess(response))
                return false;

            ApplicationDetailsDTO application = response.Data;
            _personID = application.ApplicantPersonID;
            lblApplicationID.Text = application.ApplicationID.ToString();
            lblStatus.Text = application.Status;
            lblFees.Text = application.PaidFees.ToString("0.00");
            lblType.Text = application.ApplicationTypeTitle;
            lblApplicant.Text = application.FullName;
            lblApplicationDate.Text = application.ApplicationDate.ToString(clsGlobal.DateFormat);
            lblStatusDate.Text = application.LastStatusDate.ToString(clsGlobal.DateFormat);
            lblCreatedBy.Text = application.CreatedByUserName;
            return true;
        }

        private void lnkViewPerson_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (_personID > 0)
                clsGlobal.OpenDialog(new frmShowPersonDetails(_personID));
        }
    }
}
