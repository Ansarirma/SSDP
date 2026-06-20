using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSDP.Database
{
    public  class ConstantValue
    {
        public static class ConnectionStrings
        {
            public const string DefaultConnectionString = "DefaultConnectionString";
            public const string DynamicConnectionString = "DynamicConnectionString";
        }
        public enum TransactionStatus
        {
            [Description("Submitted")]
            Submitted = 1,
            [Description("PreProcess")]
            PreProcess = 2,
            [Description("Approval")]
            Approval = 3,
            [Description("Approved")]
            Approved = 4,
            [Description("Completed")]
            Completed = 5
        }
    }
}
