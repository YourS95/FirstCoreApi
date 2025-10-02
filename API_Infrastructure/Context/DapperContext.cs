using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace API_Infrastructure.Context
{
    public class DapperContext
    {
        public IDbConnection CreateConnection(string connctionString) => new SqlConnection(connctionString);
    }
}
