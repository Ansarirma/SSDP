using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSDP.Common.Models
{
    public class ResponseLoginModel
    {
        public ResponseLoginModel()
        {
            AccessToken = new AccessToken();
        }
        public string EmailAddress { get; set; } = string.Empty;
        public string FristName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string ID { get; set; } = string.Empty;
        public virtual AccessToken AccessToken { get; set; }
    }
}
