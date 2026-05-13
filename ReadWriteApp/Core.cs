using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReadWriteApp
{
    public static class Core
    {

        public static ReadWriteDbEntities DB = new ReadWriteDbEntities();

        public static User CurrentUser;
    }
}