using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio.Dto
{
    public class GameServerDto
    {
        public int Id { get; set; }
        public int ServiceId { get; set; }
        public int ServerNodeId { get; set; }
        public int UserID { get; set; }
        public string GameType { get; set; } = string.Empty;
        public string IP { get; set; } = string.Empty;
        public int Port { get; set; }
    }
}
