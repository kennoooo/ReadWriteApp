using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReadWriteApp
{
    public static class Core
    {

        public static UPEntities DB = new UPEntities();

        public static User CurrentUser;
    }
}