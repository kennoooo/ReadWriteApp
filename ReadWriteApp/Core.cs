using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReadWriteApp
{
    public static class Core
    {

        public static ReadWriteDbEntities4 DB = new ReadWriteDbEntities4();

        public static User CurrentUser;
    }
}