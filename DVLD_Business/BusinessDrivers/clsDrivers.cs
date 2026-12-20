using DVLD_DataAccsess.DataHelper;
using DVLD_Domain.DriversDTO;
using DVLD_Domain.GenericSearch;
using DVLD_Domain.Responses;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DVLD_Business.BusinessDrivers
{
    public static class clsDrivers
    {
        public static async Task<GenericResponse<List<DriverListDTO>>> SearchAsync(clsGenericSearch search)
        {
            return await DataHelper.ExecuteListAsync<DriverListDTO>("sp_SearchDrivers", search);
        }
    }
}
