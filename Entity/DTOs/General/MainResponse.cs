using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.DTOs.General
{
    public enum StatusResponse
    {
        Success = 1,
        Error = 2
    }

    public class MainResponse
    {
        public StatusResponse Status { get; set; }
        public string Message { get; set; }
        public object Data { get; set; }
        
    }
}
