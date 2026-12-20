using DVLD_Business.BusinessLicenses;
using DVLD_Domain.LicensesDTO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsForms_DVLD
{
    public partial class ctrlLicenseCard : UserControl
    {
        // null when no license is shown.
        public LicenseDetailsDTO License { get; private set; }

        public ctrlLicenseCard()
        {
            InitializeComponent();
        }

        public async Task<bool> LoadLicenseAsync(int licenseID)
        {
            var response = await clsLicenses.GetByIDAsync(licenseID);
            if (!clsGlobal.IsSuccess(response))
            {
                Clear();
                return false;
            }

            License = response.Data;
            lblClassName.Text = License.ClassName;
            lblFullName.Text = License.FullName;
            lblLicenseID.Text = License.LicenseID.ToString();
            lblNationalNo.Text = License.NationalNo;
            lblGender.Text = License.Gendor == 0 ? "Male" : "Female";
            lblIssueDate.Text = License.IssueDate.ToString(clsGlobal.DateFormat);
            lblIssueReason.Text = License.IssueReason;
            lblNotes.Text = License.Notes ?? "No Notes";
            lblIsActive.Text = License.IsActive ? "Yes" : "No";
            lblDateOfBirth.Text = License.DateOfBirth.ToString(clsGlobal.DateFormat);
            lblDriverID.Text = License.DriverID.ToString();
            lblExpirationDate.Text = License.ExpirationDate.ToString(clsGlobal.DateFormat);
            lblIsDetained.Text = License.IsDetained ? "Yes" : "No";
            clsGlobal.ShowPersonImage(picPerson, License.ImagePath, License.Gendor);
            return true;
        }

        public void Clear()
        {
            License = null;

            foreach (Label label in new[] { lblClassName, lblFullName, lblLicenseID, lblNationalNo, lblGender, lblIssueDate,
                                            lblIssueReason, lblNotes, lblIsActive, lblDateOfBirth, lblDriverID,
                                            lblExpirationDate, lblIsDetained })
                label.Text = "N/A";

            clsGlobal.ShowPersonImage(picPerson, null, 0);
        }
    }
}
