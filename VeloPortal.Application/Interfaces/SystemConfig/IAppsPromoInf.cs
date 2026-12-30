using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VeloPortal.Application.DTOs.SystemConfig;

namespace VeloPortal.Application.Interfaces.SystemConfig
{
    public interface IAppsPromoInf
    {
        Task<DtoAppsPromo?> GetAppsPromo(string? comcod, string? app_promo_id, string? type, string? search_query, string? app_id, string? feature_id);
    }
}
