using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Core.Entities
{
    [Table("Cliente")]
    public class Cliente
    {
        public int ClienteId { get; set; }
        public string Contrasena { get; set; }
        public string Estado { get; set; }
        public int PersonaId { get; set; }
    }
}
