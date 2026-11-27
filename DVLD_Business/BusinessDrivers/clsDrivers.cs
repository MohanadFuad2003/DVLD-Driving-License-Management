using DVLD_DataAccsess.DataHelper;
using DVLD_Domain.DriversDTO;
using DVLD_Domain.GenericSearch;
using DVLD_Domain.Responses;
using System.Collections.Generic;

namespace DVLD_Business.BusinessDrivers
{
    public static class clsDrivers
    {
        public static GenericResponse<List<DriverListDTO>> Search(clsGenericSearch search)
        {
            return DataHelper.ExecuteList<DriverListDTO>("sp_SearchDrivers", search);
        }
    }
}
