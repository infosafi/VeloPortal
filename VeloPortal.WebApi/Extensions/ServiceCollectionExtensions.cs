using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using VeloPortal.Application.Interfaces.AccountsFinance;
using VeloPortal.Application.Interfaces.Authentication;
using VeloPortal.Application.Interfaces.CEM;
using VeloPortal.Application.Interfaces.Documentation;
using VeloPortal.Application.Interfaces.FacilityManagement;
using VeloPortal.Application.Interfaces.Procurement;
using VeloPortal.Application.Interfaces.ProjectImplementation;
using VeloPortal.Application.Interfaces.ProjectManagement;
using VeloPortal.Application.Interfaces.Sales;
using VeloPortal.Application.Interfaces.SystemConfig;
using VeloPortal.Application.Settings;
using VeloPortal.Domain.Extensions;
using VeloPortal.Infrastructure.Data.DataContext;
using VeloPortal.Infrastructure.Data.Repositories.AccountsFinance;
using VeloPortal.Infrastructure.Data.Repositories.Authentication;
using VeloPortal.Infrastructure.Data.Repositories.CEM;
using VeloPortal.Infrastructure.Data.Repositories.Documentation;
using VeloPortal.Infrastructure.Data.Repositories.FacilityManagement;
using VeloPortal.Infrastructure.Data.Repositories.Procurement;
using VeloPortal.Infrastructure.Data.Repositories.ProjectImplementation;
using VeloPortal.Infrastructure.Data.Repositories.ProjectManagement;
using VeloPortal.Infrastructure.Data.Repositories.Sales;
using VeloPortal.Infrastructure.Data.Repositories.SystemConfig;
using VeloPortal.Infrastructure.Service;

namespace VeloPortal.WebApi.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddAppServices(this IServiceCollection services, IConfiguration Configuration)
        {
            // Add services to the container.

            services.AddControllers()
                 .AddJsonOptions(options =>
                 {
                     options.JsonSerializerOptions.PropertyNamingPolicy = null; // Keep C# casing (PascalCase)
                     // Apply the custom DateTime converter globally
                     options.JsonSerializerOptions.Converters.Add(new DateTimeExtensions.CustomDateTimeConverter());
                 });
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            services.AddEndpointsApiExplorer();

            #region DbConnection services start

            var connectionString = Configuration.GetConnectionString("VelocityDBConnection");

            services.AddDbContextFactory<VeloPortalDbContext>(opt => opt.UseSqlServer(connectionString));

            ////Data Protection
            services.AddDataProtection()
                   // use 14-day lifetime instead of 90-day lifetime
                   .PersistKeysToDbContext<VeloPortalDbContext>()
                   .SetDefaultKeyLifetime(TimeSpan.FromDays(14));

            // for log DB
            var connectionStringlog = Configuration.GetConnectionString("VelocityLogConnection");

            services.AddDbContextFactory<VeloPortalLogContext>(opt => opt.UseSqlServer(connectionStringlog));

            ////Data Protection
            services.AddDataProtection()
                   // use 14-day lifetime instead of 90-day lifetime
                   .PersistKeysToDbContext<VeloPortalLogContext>()
                   .SetDefaultKeyLifetime(TimeSpan.FromDays(14));

            #endregion DbConnection service end

            // Cross-Origin Resource Sharing (CORS)
            services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", builder =>
                {
                    builder.AllowAnyOrigin()
                           .AllowAnyMethod()
                           .AllowAnyHeader();
                });

                //options.AddPolicy("AllowSpecific",
                //        builder =>
                //        {
                //            builder.WithOrigins(
                //                "https://itechvelocity.com",
                //                "https://erp.itechvelocity.com"
                //            )
                //            .AllowAnyHeader()
                //            .AllowAnyMethod();
                //        });
            });

            services.Configure<FtpSettings>(
            Configuration.GetSection("FtpSettings"));
            services.AddScoped<IFtpService, FtpService>();

            #region System configuration Service add
            services.AddScoped<IAppManagement, AppManagementRepository>();
            services.AddScoped<IIndustries, IndustriesRepository>();
            services.AddScoped<IResCodeInf, ResCodeInfRepository>();
            services.AddScoped<IAccCodeInf, AccCodeInfRepository>();
            services.AddScoped<ISysGenInf, SysGenInfRepository>();
            services.AddScoped<IComApiInf, ComApiInfRepository>();
            services.AddScoped<IMessagelog, MessagelogRepository>();
            #endregion

            #region start Project Management Service add
            services.AddScoped<IUnitInfo, UnitInfoRepository>();
            services.AddScoped<IUnitAmenities, UnitAmenitiesRepository>();

            #endregion

            #region Sales Service add
            services.AddScoped<IMoneyRcptPmnt, MoneyReceiptRepository>();
            services.AddScoped<ISalesReport, SalesReportRepository>();
            services.AddScoped<ICustomerInf, CustomerInfRepository>();
            #endregion

            #region start Authentication Service add
            services.AddScoped<IPortalAuthUser, PortalAuthUserRepository>();
            services.AddScoped<IPassRecovery, PassRecoveryRepository>();
            services.AddScoped<ILoginLogs, LoginLogsRepository>();
            services.AddMemoryCache();
            services.AddScoped<ISecureOtp, SecureOtpRepository>();
            #endregion

            #region start AcccountsFinance Service add
            services.AddScoped<IFinCompReq, FinCompReqRepository>();
            #endregion

            #region Documentation Service add
            services.AddScoped<IDocInfDet, DocInfDetRepository>();
            #endregion

            #region start Service Request add
            services.AddScoped<IServReqInf, ServReqInfRepository>();
            services.AddScoped<IAdvicesInf, AdvicesInfRepository>();
            services.AddScoped<IReservationInf, ReservationInfRepository>();
            #endregion

            #region start Vendor add
            services.AddScoped<IVendorProfile, VendorRepository>();
            #endregion

            #region Procurement Service add
            services.AddScoped<ISupplierInf, SupplierInfRepository>();
            services.AddScoped<IPurRFQInf, PurRFQInfRepository>();
            services.AddScoped<IPurOrderInf, PurOrderInfRepository>();
            #endregion

            #region Project Implementation
            services.AddScoped<IContractorProfile, ContractorRepository>();
            #endregion
            #region Apps Promotion
            services.AddScoped<IAppsPromoInf, AppsPromoInfRepository>();
            #endregion

            #region CEM
            services.AddScoped<IPrjCustSelection, PrjCustSelectionRepository>();
            #endregion


            return services;
        }
    }
}
