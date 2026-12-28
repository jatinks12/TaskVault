using System;
using System.Collections.Generic;
using System.Text;

namespace Backend_Todo.Postgress.Common
{
    public abstract class BaseRepository:PostgresHelper
    {
        public BaseRepository(string connectionString):base(connectionString){}

        protected abstract string TableName { get; }

        protected virtual string DefaultOrderBy { get; } 

        protected virtual string DefaultStortBy { get => "ASC"; } 
        



    }
}
