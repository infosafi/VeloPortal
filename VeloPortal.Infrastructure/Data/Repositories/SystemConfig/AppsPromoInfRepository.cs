using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VeloPortal.Application.DTOs.SystemConfig;
using VeloPortal.Application.Interfaces.SystemConfig;
using VeloPortal.Application.Settings;
using VeloPortal.Domain.Extensions;
using VeloPortal.Infrastructure.Data.DataContext;
using VeloPortal.Infrastructure.Data.SPHelper;

namespace VeloPortal.Infrastructure.Data.Repositories.SystemConfig
{
    public class AppsPromoInfRepository : IAppsPromoInf
    {
        private readonly IDbContextFactory<VeloPortalDbContext> _dbContextFactory;
        private readonly ILogger<AppsPromoInfRepository> _logger;
        private readonly IConfiguration _configuration;
        private readonly SPProcessAccess? _spProcessAccess;

        public AppsPromoInfRepository(IDbContextFactory<VeloPortalDbContext> dbContextFactory, ILogger<AppsPromoInfRepository> logger, IResCodeInf rescodeInf, IMapper mapper, IConfiguration configuration)
        {
            _logger = logger;
            _configuration = configuration;
            var connectionString = _configuration.GetConnectionString(DefaultSettings.DefaultDbconnection);
            _spProcessAccess = new SPProcessAccess(connectionString);
        }

        public async Task<DtoAppsPromo?> GetAppsPromo(string? comcod, string? app_promo_id, string? type, string? search_queary, string? app_id, string? feature_id)
        {
            try
            {
                await Task.Delay(1);

                if (_spProcessAccess == null)
                {
                    _logger.LogWarning("_spProcessAccess is not initialized.");
                    return null;
                }

                DataSet? ds = _spProcessAccess.GetTransInfo20(comcod ?? "", "itv_sys.SP_APPS_MANAGER", "Get_Apps_Promotions", app_promo_id ?? "", type ?? "", search_queary ?? "", app_id ?? "0", feature_id ?? "0");

                if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                {
                    return null;
                }

                var promo = ds.Tables[0].DataTableToDynamicList();
                var items = ds.Tables[1].DataTableToDynamicList();

                return new DtoAppsPromo
                {
                    AppPromo = promo,
                    AppPromoItems = items
                };
            }
            catch (Exception ex)
            {
                ErrorTrackingExtension.SetError(ex);
                _logger.LogError(ex, "Apps Promo Info retrieval failed");
                return null;
            }
        }

    }
}
