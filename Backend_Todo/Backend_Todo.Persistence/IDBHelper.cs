using Backend_Todo.Domain;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Backend_Todo.Persistence
{
    public interface IDBHelper
    {
        IDataReader ExecuteDataReader(string commandText, CommandType commandType, IEnumerable<IDataParameter> commandParameters = null);

        IDataReader ExecuteDataReader(string commandText, IEnumerable<IDataParameter> commandParameters);

        object ExecuteScalar(string commandText, CommandType commandType, IEnumerable<IDataParameter> commandParameters);
        object ExecuteScalar(string commandText);

        int ExecuteNonQuery(string commandText, CommandType commandType, IEnumerable<IDataParameter> commandParameters);
        ExecuteNonQueryResult<T> ExecuteNonQuery<T>(string commandText, CommandType commandType, IEnumerable<IDataParameter> commandParameters, string outParamName);
        int ExecuteNonQuery(string commandText, CommandType commandType);
        int ExecuteNonQuery(string commandText);
        int ExecuteNonQuery(string commandText, IEnumerable<IDataParameter> commandParameters);
        string GetConnectionString(); 
    }
}
