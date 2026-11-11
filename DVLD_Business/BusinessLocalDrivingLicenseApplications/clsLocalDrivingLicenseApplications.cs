
using DVLD_DataAccsess.DataHelper;
using DVLD_Domain.GenericID;
using DVLD_Domain.LocalDrivingLicenseApplicationsDTO;
using DVLD_Domain.Responses;
using System.Collections.Generic;

namespace DVLD_Business.BusinessLocalDrivingLicenseApplications
{
    public class clsLocalDrivingLicenseApplications
    {
        public static GenericResponse<List<LocalDrivingLicenseApplicationListDTO>> GetAll()
        {
            return DataHelper.ExecuteList<LocalDrivingLicenseApplicationListDTO>(
                "sp_GetAllLocalDrivingLicenseApplications");
        }

        public static GenericResponse<int> AddNewLocalDrivingLicenseApplication(AddLocalDrivingLicenseApplicationDTO dto) {
            if (dto == null)
                return GenericResponse<int>.Fail("Application data is required.");

            if (dto.ApplicantPersonID <= 0)
                return GenericResponse<int>.Fail("Invalid Person ID.");

            if (dto.LicenseClassID <= 0)
                return GenericResponse<int>.Fail("Invalid License Class ID.");

            if (dto.CreatedByUserID <= 0)
                return GenericResponse<int>.Fail("Invalid User ID.");

            var response = DataHelper.ExecuteScalar<int, AddLocalDrivingLicenseApplicationDTO>("sp_AddNewLocalDrivingLicenseApplication", dto);

            if (!response.IsSuccess)
                return response;

            if (response.Data <= 0)
                return GenericResponse<int>.Fail("Application could not be added.");

            return response;
        }

        public static GenericResponse<LocalDrivingLicenseApplicationDetailsDTO> GetByID(int localDrivingLicenseApplicationID)
        {
            if (localDrivingLicenseApplicationID <= 0)
                return GenericResponse<LocalDrivingLicenseApplicationDetailsDTO>.Fail("Invalid Local Driving License Application ID.");

            return DataHelper.ExecuteSingleRow<LocalDrivingLicenseApplicationDetailsDTO>("sp_GetLocalDrivingLicenseApplicationByID",
                new clsGenericID { ID = localDrivingLicenseApplicationID });
        }

        public static GenericResponse<int> UpdateLocalDrivingLicenseApplication(UpdateLocalDrivingLicenseApplicationDTO dto)
        {
            if (dto == null)
                return GenericResponse<int>.Fail("Application data is required.");

            if (dto.LocalDrivingLicenseApplicationID <= 0)
                return GenericResponse<int>.Fail("Invalid Local Driving License Application ID.");

            if (dto.LicenseClassID <= 0)
                return GenericResponse<int>.Fail("Invalid License Class ID.");

            return DataHelper.ExecuteNonQuery("sp_UpdateLocalDrivingLicenseApplication", dto);
        }
    }
}
