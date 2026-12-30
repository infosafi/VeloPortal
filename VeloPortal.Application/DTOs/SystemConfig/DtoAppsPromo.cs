using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VeloPortal.Application.DTOs.SystemConfig
{
    public class DtoAppsPromo
    {
        public IEnumerable<dynamic>? AppPromo { get; set; }
        public IEnumerable<dynamic>? AppPromoItems { get; set; }
    }
}
