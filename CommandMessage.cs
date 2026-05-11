using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Server
{
    public class CommandMessage
    {
        public string Command { get; set; }
        public JsonElement Data { get; set; }
    }
}
