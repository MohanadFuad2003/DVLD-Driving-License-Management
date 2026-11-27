using DVLD_DataAccsess.DataHelper;
using DVLD_Domain.GenericSearch;
using DVLD_Domain.LocalDrivingLicenseApplicationsDTO;
using DVLD_Domain.Responses;
using System.Collections.Generic;

namespace DVLD_Business.BusinessLocalDrivingLicenseApplications
{
    public static class clsLocalDrivingLicenseApplications
    {
        public static GenericResponse<List<LocalDrivingLicenseApplicationListDTO>> Search(clsGenericSearch search)
        {
            return DataHelper.ExecuteList<LocalDrivingLicenseApplicationListDTO>(
                "sp_SearchLocalDrivingLicenseApplications", search);
        }

        public static GenericResponse<LocalDrivingLicenseApplicationDetailsDTO> GetByID(int localDrivingLicenseApplicationID)
        {
            return DataHelper.ExecuteSingleRow<LocalDrivingLicenseApplicationDetailsDTO>("sp_GetLocalDrivingLicenseApplicationByID", localDrivingLicenseApplicationID);
        }

        public static GenericResponse<int> Add(AddLocalDrivingLicenseApplicationDTO application)
        {
            return DataHelper.ExecuteScalar<int>("sp_AddNewLocalDrivingLicenseApplication", application);
        }

        public static GenericResponse<int> Update(UpdateLocalDrivingLicenseApplicationDTO application)
        {
            return DataHelper.ExecuteNonQuery("sp_UpdateLocalDrivingLicenseApplication", application);
        }
    }
}
