using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Entities
{
    public class CouchbaseDbConfig
    {
        public string ConnectionString { get; set; } = default!;
        public string UserName { get; set; } = default!;
        public string Password { get; set; } = default!;

    }
    public class ModelWTF
    {
        public string Click { get; set; }
        public string WithJson { get; set; }
        public int Number { get; set; }
    }
    public class ModelWTF2
    {
        public ModelWTF model { get; set; }
    }
}
