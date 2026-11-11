using DVLD_DataAccsess.DataHelper;
using DVLD_Domain.PeopleDTO;
using DVLD_Domain.Responses;

namespace DVLD_Business.BusinessPersons
{
    public static class clsFindPerson
    {
        // Exact single-person lookup; the list search uses partial matching.
        public static GenericResponse<int> GetPersonIDByNationalNo(NationalNoDTO request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.NationalNo))
                return GenericResponse<int>.Fail("National No is required.");

            request.NationalNo = request.NationalNo.Trim();
            if (request.NationalNo.Length > 20)
                return GenericResponse<int>.Fail("National No cannot exceed 20 characters.");

            return DataHelper.ExecuteScalar<int, NationalNoDTO>(
                "sp_GetPersonIDByNationalNo", request);
        }
    }
}
