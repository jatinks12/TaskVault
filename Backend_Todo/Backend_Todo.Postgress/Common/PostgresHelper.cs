using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Backend_Todo.Domain;
using Backend_Todo.Persistence;
using System.Net.Http.Headers;

namespace Backend_Todo.Postgress.Common
{
    public abstract class PostgresHelper:IDBHelper
    {
        private const int _DefaultCommandTimeout = 2400;

        private readonly string _connectionString; 
        public PostgresHelper(string connectionString)
        {
            _connectionString = connectionString;
        }


        public IDataReader ExecuteDataReader(string commandText , IEnumerable<IDataParameter> commandParameters = null)
        {
            return ExecuteDataReader(commandText, CommandType.Text, commandParameters);
        }

        public IDataReader ExecuteDataReader(string commandText, CommandType commandType , IEnumerable<IDataParameter> commandParameters = null)
        {
            NpgsqlConnection connection = CreateAndOpenConnection(_connectionString);
            NpgsqlCommand command = CreateCommand(connection, commandText, commandType, commandParameters);
            return command.ExecuteReader(CommandBehavior.CloseConnection);
        }

        public object ExecuteScalar(string commandText)
        {
            return ExecuteScalar(commandText, CommandType.Text, null);
        }

        public object ExecuteScalar (string commandText, CommandType commandType , IEnumerable<IDataParameter> commandParameters = null)
        {
            using (var connection = CreateAndOpenConnection(_connectionString))
            {
                using (var command = CreateCommand(connection , commandText , commandType , commandParameters))
                {
                    return command.ExecuteScalar(); 
                }
            }
        }

        public int ExecuteNonQuery(string commandText)
        {
            return ExecuteNonQuery(commandText, CommandType.Text, null); 
        }

        public int  ExecuteNonQuery(string commandText , IEnumerable<IDataParameter> commandParameters)
        {
            return ExecuteNonQuery(commandText, CommandType.Text, commandParameters);
        }

        public ExecuteNonQueryResult<T>ExecuteNonQuery<T>(string commandText , CommandType commandType , IEnumerable<IDataParameter> commandParameters)
        {
            ExecuteNonQueryResult<T> result = new ExecuteNonQueryResult<T>();
              using(var connection = CreateAndOpenConnection(_connectionString))
            {
                using (var  command = CreateCommand(connection , commandText , commandType , commandParameters))
                {
                    result.CommandResult = command.ExecuteNonQuery();
                    return result; 

                }
            }
        }

        public ExecuteNonQueryResult<T>ExecuteNonQuery<T>(string commandText  , CommandType commandType , IEnumerable<IDataParameter> commandParameters, string outParamName)
        {
            ExecuteNonQueryResult<T> result = new ExecuteNonQueryResult<T>();
            using (var connection = CreateAndOpenConnection(_connectionString))
            {
                using (var command = CreateCommand(connection , commandText , commandType , commandParameters ))
                {
                    result.CommandResult = command.ExecuteNonQuery();
                    result.Output = (T)command.Parameters[outParamName].Value;
                    return result; 
                }
            }
        }

        public int ExecuteNonQuery(string commandText , CommandType commandType)
        {
            return ExecuteNonQuery(commandText, commandType, null);
        }

        public int ExecuteNonQuery(string commandText , CommandType commandType , IEnumerable<IDataParameter> commandParameters)
        {
            using (var connection = CreateAndOpenConnection(_connectionString))
            {
                using (var command = CreateCommand(connection , commandText , commandType , commandParameters))
                {
                    return command.ExecuteNonQuery(); 
                }
            }
        }

        public NpgsqlConnection CreateAndOpenConnection()
        {
            return CreateAndOpenConnection(_connectionString);
        }
        public string GetConnectionString()
        {
            return _connectionString; 
        }

        public NpgsqlConnection CreateAndOpenConnection(string connectionString)
        {
            var connection = new NpgsqlConnection(connectionString);
            connection.Open();
            return connection; 
        }

        public NpgsqlCommand CreateDefaultCommand(NpgsqlConnection connection)
        {
            if(connection == null)
            {
                throw new ArgumentNullException("connection");
            }
            var command = connection.CreateCommand();
            command.CommandTimeout = _DefaultCommandTimeout;
            return command;
        }
        public NpgsqlCommand CreateCommand(NpgsqlConnection connection , string text)
        {
            return CreateCommand(connection, text, CommandType.Text, null);
        }

        public NpgsqlCommand CreateCommand( NpgsqlConnection connection , string text , CommandType type , IEnumerable<IDataParameter> commandParameters = null)
        {
            var command = CreateDefaultCommand(connection);
            command.CommandType = type;
            command.CommandText = text; 
            if(commandParameters != null)
            {
                command.Parameters.AddRange(commandParameters.ToArray());
            }
            return command;
        }


        protected NpgsqlConnection GetConnection()
        {
            NpgsqlConnection connection = new NpgsqlConnection(_connectionString);
            connection.Open();
            return connection; 
        }
    }

}
