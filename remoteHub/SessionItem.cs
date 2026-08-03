using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace remoteHub
{
    public record SessionItem(string IP, string username, string password, string label, string group);
}