using Dapper;
using DVLD_Domain.Responses;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;

namespace DVLD_DataAccsess.DataHelper
{
    // Runs the stored procedures with Dapper.
    // The properties of the parameters object become the procedure parameters (a DTO or new { ID = id }).
    // Every procedure returns @OutputMessage: 'Success', or the message to show to the user.
    public static class DataHelper
    {
        private const string SuccessMessage = "Success";

        private static readonly string connectionString =
            ConfigurationManager.ConnectionStrings["DVLD_ConnectionString"].ConnectionString;

        // =========================================================
        // ExecuteList: GetAll and Search, returns the rows as a list
        // =========================================================
        public static async Task<GenericResponse<List<T>>> ExecuteListAsync<T>(string procedureName, object parameters = null)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    DynamicParameters procedureParameters = CreateParameters(parameters);

                    List<T> list = (await connection.QueryAsync<T>(procedureName, procedureParameters,
                        commandType: CommandType.StoredProcedure)).ToList();

                    return CreateResponse(list, procedureParameters);
                }
            }
            catch (Exception ex)
            {
                return GenericResponse<List<T>>.Fail(GetErrorMessage(ex));
            }
        }

        // =========================================================
        // ExecuteSingleRow: GetByID, returns one row
        // =========================================================
        public static async Task<GenericResponse<T>> ExecuteSingleRowAsync<T>(string procedureName, int id) where T : class
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    DynamicParameters procedureParameters = CreateParameters(new { ID = id });

                    T item = await connection.QueryFirstOrDefaultAsync<T>(procedureName, procedureParameters,
                        commandType: CommandType.StoredProcedure);

                    GenericResponse<T> response = CreateResponse(item, procedureParameters);

                    if (response.IsSuccess && item == null)
                        return GenericResponse<T>.Fail("Record not found.");

                    return response;
                }
            }
            catch (Exception ex)
            {
                return GenericResponse<T>.Fail(GetErrorMessage(ex));
            }
        }

        // =========================================================
        // ExecuteScalar: Add and the services, returns one value (the new ID for example)
        // =========================================================
        public static async Task<GenericResponse<T>> ExecuteScalarAsync<T>(string procedureName, object parameters)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    DynamicParameters procedureParameters = CreateParameters(parameters);

                    T value = await connection.ExecuteScalarAsync<T>(procedureName, procedureParameters,
                        commandType: CommandType.StoredProcedure);

                    return CreateResponse(value, procedureParameters);
                }
            }
            catch (Exception ex)
            {
                return GenericResponse<T>.Fail(GetErrorMessage(ex));
            }
        }

        // =========================================================
        // ExecuteNonQuery: Update, Delete and Cancel
        // =========================================================
        public static async Task<GenericResponse<int>> ExecuteNonQueryAsync(string procedureName, object parameters)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    DynamicParameters procedureParameters = CreateParameters(parameters);

                    int affectedRows = await connection.ExecuteAsync(procedureName, procedureParameters,
                        commandType: CommandType.StoredProcedure);

                    return CreateResponse(affectedRows, procedureParameters);
                }
            }
            catch (Exception ex)
            {
                return GenericResponse<int>.Fail(GetErrorMessage(ex));
            }
        }

        // The procedure parameters plus @OutputMessage OUTPUT.
        private static DynamicParameters CreateParameters(object parameters)
        {
            DynamicParameters procedureParameters = new DynamicParameters(parameters);
            procedureParameters.Add("OutputMessage", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);
            return procedureParameters;
        }

        // Success when the procedure returned 'Success', otherwise its message.
        private static GenericResponse<T> CreateResponse<T>(T data, DynamicParameters procedureParameters)
        {
            string message = procedureParameters.Get<string>("OutputMessage");

            if (message == SuccessMessage)
                return GenericResponse<T>.Success(data, message);

            return GenericResponse<T>.Fail(message ?? "Output Message Was Not Returned");
        }

        // Keep the technical exception in the Visual Studio Output window.
        // Show the user a short message instead of raw SQL Server details.
        private static string GetErrorMessage(Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);

            SqlException sqlError = ex as SqlException;
            if (sqlError == null)
                return "Unable to complete the operation. Please try again.";

            switch (sqlError.Number)
            {
                case 2601:
                case 2627:
                    return "This value already exists.";
                case 547:
                    return "A related record is missing or in use. Please check the data.";
                case -2:
                    return "The database operation timed out. Please try again.";
                case 53:
                case 4060:
                case 18456:
                    return "Unable to connect to the database. Please check the connection.";
                default:
                    return "A database error occurred. Please try again.";
            }
        }
    }
}
