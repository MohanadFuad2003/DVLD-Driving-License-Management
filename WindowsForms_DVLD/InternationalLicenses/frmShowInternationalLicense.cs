using DVLD_Business.BusinessInternationalLicenses;
using DVLD_Domain.InternationalLicensesDTO;
using System;
using System.Windows.Forms;

namespace WindowsForms_DVLD
{
    public partial class frmShowInternationalLicense : Form
    {
        private readonly int _internationalLicenseID;

        public frmShowInternationalLicense(int internationalLicenseID)
        {
            InitializeComponent();
            _internationalLicenseID = internationalLicenseID;
        }

        private async void frmShowInternationalLicense_Load(object sender, EventArgs e)
        {
            var response = await clsInternationalLicenses.GetByIDAsync(_internationalLicenseID);
            if (!clsGlobal.IsSuccess(response))
            {
                Close();
                return;
            }

            InternationalLicenseDetailsDTO license = response.Data;
            lblFullName.Text = license.FullName;
            lblInternationalLicenseID.Text = license.InternationalLicenseID.ToString();
            lblLicenseID.Text = license.IssuedUsingLocalLicenseID.ToString();
            lblNationalNo.Text = license.NationalNo;
            lblGender.Text = license.Gendor == 0 ? "Male" : "Female";
            lblIssueDate.Text = license.IssueDate.ToString(clsGlobal.DateFormat);
            lblApplicationID.Text = license.ApplicationID.ToString();
            lblIsActive.Text = license.IsActive ? "Yes" : "No";
            lblDateOfBirth.Text = license.DateOfBirth.ToString(clsGlobal.DateFormat);
            lblDriverID.Text = license.DriverID.ToString();
            lblExpirationDate.Text = license.ExpirationDate.ToString(clsGlobal.DateFormat);
            clsGlobal.ShowPersonImage(picPerson, license.ImagePath, license.Gendor);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
