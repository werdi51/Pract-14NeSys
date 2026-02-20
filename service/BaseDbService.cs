using pract12True.data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pract12True.service
{
    public class BaseDbService
    {
        private BaseDbService() 
        {
            context = new DataBaseSinQ();
        }
        private static BaseDbService? instance;
        public static BaseDbService Instance
        {
            get
            {

                if (instance == null)
                    instance = new BaseDbService();
                return instance;

            }
        }
            private DataBaseSinQ context;
            public DataBaseSinQ Context => context;
        }
    }
