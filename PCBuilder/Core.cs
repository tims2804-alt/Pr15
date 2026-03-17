using PCBuilder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PCBuilder
{
    public class Core
    {
        private static PCBuilderDB _db;

        public static PCBuilderDB Db
        {
            get
            {
                if (_db == null)
                {
                    _db = new PCBuilderDB();
                }
                return _db;
            }
        }
    }
}
