using DVLD_Domain.GenericID;
using DVLD_Domain.Responses;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace DVLD_DataAccsess.DataHelper
{
    public static class DataHelper
    {
        private const string SuccessMessage = "Success";

        private static readonly string connectionString =ConfigurationManager.ConnectionStrings["DVLD_ConnectionString"].ConnectionString;

        // =========================================================
        // MapRow
        // Convert one database Row into DTO object
        // =========================================================
        private static T MapRow<T>(SqlDataReader reader) where T : new()
        {
            T item = new T();

            var properties = typeof(T).GetProperties();

            foreach (var property in properties)
            {
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    if (string.Equals(property.Name, reader.GetName(i), StringComparison.OrdinalIgnoreCase))
                    {
                        if (!reader.IsDBNull(i))
                        {
                            property.SetValue(item, reader.GetValue(i));
                        }

                        break;
                    }
                }
            }

            return item;
        }

        // =========================================================
        // AddParameters
        // Convert DTO Properties into SQL Parameters
        // =========================================================
        private static void AddParameters<T>(SqlCommand command, T data)
        {
            var properties = typeof(T).GetProperties();

            foreach (var property in properties)
            {
                // Example: FirstName -> @FirstName
                string parameterName = "@" + property.Name;

                // Get Property value from DTO     
                object value = property.GetValue(data); // exmple: data.FirstName -> "John" 

                // Add SQL Parameter
                command.Parameters.AddWithValue(parameterName, value ?? DBNull.Value);
            }
        }

        // =========================================================
        // AddOutputMessageParameter
        // Add @OutputMessage OUTPUT to Stored Procedure
        // =========================================================
        private static SqlParameter AddOutputMessageParameter(SqlCommand command)
        {
            SqlParameter outputParameter = command.Parameters.Add("@OutputMessage", SqlDbType.NVarChar, 500);

            outputParameter.Direction = ParameterDirection.Output;

            return outputParameter;
        }

        // =========================================================
        // GetOutputMessage
        // Read message returned from Stored Procedure
        // =========================================================
        private static string GetOutputMessage(SqlParameter outputParameter)
        {
            if (outputParameter.Value == null || outputParameter.Value == DBNull.Value)
            {
                return "Output Message Was Not Returned";
            }

            return outputParameter.Value.ToString();
        }

        // Keep the technical exception in the Visual Studio Output window.
        // Show the user a short message instead of raw SQL Server details.
        private static string GetErrorMessage(Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);

            SqlException sqlError = ex as SqlException;
            if (sqlError != null)
            {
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

            return "Unable to complete the operation. Please try again.";
        }

        // =========================================================
        // ExecuteList
        // Used for GetAll operations
        // Returns List<T>
        // =========================================================


        public static GenericResponse<List<T>> ExecuteList<T,TData>( string procedureName, TData data) where T : new()
        {
            try
            {
                List<T> list = new List<T>();
                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand(procedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure; 
                    AddParameters(command, data); 
                    SqlParameter outputMessageParameter = AddOutputMessageParameter(command);
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())  {
                            list.Add(MapRow<T>(reader));
                        }
                    }

                    string message = GetOutputMessage(outputMessageParameter);

                    if (string.Equals(message,SuccessMessage, StringComparison.OrdinalIgnoreCase))
                    {
                        return GenericResponse<List<T>>.Success(list, message);
                    }

                    return GenericResponse<List<T>>.Fail(message);
                }
            }
            catch (Exception ex) {

                return GenericResponse<List<T>>.Fail(GetErrorMessage(ex));

            }
        }


       

        public static GenericResponse<List<T>> ExecuteList<T>(string procedureName) where T : new()
        {
            try {
                List<T> list = new List<T>();

                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand(procedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    SqlParameter outputMessageParameter = AddOutputMessageParameter(command);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(MapRow<T>(reader));
                        }
                    }

                    string message = GetOutputMessage(outputMessageParameter);

                    if (string.Equals(message, SuccessMessage, StringComparison.OrdinalIgnoreCase))
                    {
                        return GenericResponse<List<T>>.Success(list, message);
                    }

                    return GenericResponse<List<T>>.Fail(message);
                }
            }
            catch (Exception ex)
            {
                return GenericResponse<List<T>>.Fail(GetErrorMessage(ex));
            }
        }

        // =========================================================
        // ExecuteNonQuery
        // Used for INSERT / UPDATE / DELETE
        // =========================================================
        public static GenericResponse<int> ExecuteNonQuery<T>(string procedureName, T data)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand(procedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    AddParameters(command, data);

                    SqlParameter outputMessageParameter = AddOutputMessageParameter(command);

                    connection.Open();

                    int affectedRows = command.ExecuteNonQuery();

                    string message = GetOutputMessage(outputMessageParameter);

                    if (string.Equals(message, SuccessMessage, StringComparison.OrdinalIgnoreCase))
                    {
                        return GenericResponse<int>.Success(affectedRows, message);
                    }

                    return GenericResponse<int>.Fail(message);
                }
            }
            catch (Exception ex)
            {
                return GenericResponse<int>.Fail(GetErrorMessage(ex));
            }
        }

        // =========================================================
        // ExecuteSingleRow
        // Used for GetByID
        // =========================================================
        public static GenericResponse<T> ExecuteSingleRow<T>(string procedureName, clsGenericID data) where T : new()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand(procedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    // clsGenericID.ID -> @ID
                    AddParameters(command, data);

                    SqlParameter outputMessageParameter = AddOutputMessageParameter(command);

                    connection.Open();

                    T item = default(T);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            item = MapRow<T>(reader);
                        }
                    }

                    string message = GetOutputMessage(outputMessageParameter);

                    if (string.Equals(message, SuccessMessage, StringComparison.OrdinalIgnoreCase))
                    {
                        if (object.Equals(item, default(T)))
                            return GenericResponse<T>.Fail("Record not found.");

                        return GenericResponse<T>.Success(item, message);
                    }

                    return GenericResponse<T>.Fail(message);
                }
            }
            catch (Exception ex)
            {
                return GenericResponse<T>.Fail(GetErrorMessage(ex));
            }
        }

        // =========================================================
        // ExecuteScalar
        // Used when Stored Procedure returns one single value
        // With Input Parameters
        // =========================================================
        public static GenericResponse<TResult> ExecuteScalar<TResult, TData>(string procedureName, TData data)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand(procedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    AddParameters(command, data);

                    SqlParameter outputMessageParameter = AddOutputMessageParameter(command);

                    connection.Open();

                    object value = command.ExecuteScalar();

                    string message = GetOutputMessage(outputMessageParameter);

                    if (!string.Equals(message, SuccessMessage, StringComparison.OrdinalIgnoreCase))
                    {
                        return GenericResponse<TResult>.Fail(message);
                    }

                    if (value == null || value == DBNull.Value)
                    {
                        return GenericResponse<TResult>.Success(default(TResult), message);
                    }

                    Type resultType = Nullable.GetUnderlyingType(typeof(TResult)) ?? typeof(TResult);
                    TResult result = (TResult)Convert.ChangeType(value, resultType);

                    return GenericResponse<TResult>.Success(result, message);
                }
            }
            catch (Exception ex)
            {
                return GenericResponse<TResult>.Fail(GetErrorMessage(ex));
            }
        }
    }
}
