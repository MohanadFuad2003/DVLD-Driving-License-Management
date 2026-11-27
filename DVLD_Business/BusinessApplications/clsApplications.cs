using DVLD_DataAccsess.DataHelper;
using DVLD_Domain.ApplicationsDTO;
using DVLD_Domain.GenericSearch;
using DVLD_Domain.Responses;
using System.Collections.Generic;

namespace DVLD_Business.BusinessApplications
{
    public static class clsApplications
    {
        public static GenericResponse<List<ApplicationListDTO>> Search(clsGenericSearch search)
        {
            return DataHelper.ExecuteList<ApplicationListDTO>("sp_SearchApplications", search);
        }

        public static GenericResponse<ApplicationDetailsDTO> GetByID(int applicationID)
        {
            return DataHelper.ExecuteSingleRow<ApplicationDetailsDTO>("sp_GetApplicationByID", applicationID);
        }

        public static GenericResponse<int> Cancel(int applicationID)
        {
            return DataHelper.ExecuteNonQuery("sp_CancelApplication", new { ID = applicationID });
        }
    }
}
