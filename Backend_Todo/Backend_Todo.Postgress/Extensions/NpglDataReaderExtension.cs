using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Backend_Todo.Postgress.Extensions
{
    public static class NpglDataReaderExtension
    {



        public static bool IsDBNull(this IDataReader reader, string column)
        {
            if(reader == null)
            {
                throw new ArgumentNullException("reader");
            }
            return reader.IsDBNull(reader.GetOrdinal(column));
        }
        public static Int64 GetInt64(this IDataReader reader , string column)
        {
            if(reader == null)
            {
                throw new ArgumentNullException("reader");
            }
            else if(reader.IsDBNull(column))
            {
                return -1;
            }
            return reader.GetInt64(reader.GetOrdinal(column));
        }
        public static Int64 GetInt64 (this IDataReader reader , string column , long nullValue)
        {
            if(reader == null)
            {
                throw new ArgumentNullException("reader");
            }
            return reader.IsDBNull(column) ? nullValue : reader.GetInt64(reader.GetOrdinal(column));
        }

        public static String GetString(this IDataReader reader , string column)
        {
            if(reader == null)
            {
                throw new ArgumentNullException("reader");
            }
            else if (reader.IsDBNull(column))
            {
                return string.Empty;
            }
            return reader.GetString(reader.GetOrdinal(column));
        }

        public static DateTime GetDateTime(this IDataReader reader , string column)
        {
            if(reader == null)
            {
                throw new ArgumentException("reader");
            }
            return reader.GetDateTime(reader.GetOrdinal(column));
        }

        public static DateTime GetDateTime (this IDataReader reader , string column , DateTime nullValue)
        {
            if(reader == null)
            {
                throw new ArgumentNullException("reader");
            }
            return reader.IsDBNull(column) ? nullValue : reader.GetDateTime(reader.GetOrdinal(column));
        }

        public static Int16 GetInt16(this IDataReader reader , string column)
        {
            if(reader == null)
            {
                throw new ArgumentNullException("reader");
            }
            return reader.GetInt16(reader.GetOrdinal(column));
        }

        public static Int16 GetInt16(this IDataReader reader , string column , Int16 nullValue)
        {
            if(reader == null)
            {
                throw new ArgumentNullException("reader");
            }
            return reader.IsDBNull(column) ? nullValue : reader.GetInt16(reader.GetOrdinal(column));
        }
    }
}
