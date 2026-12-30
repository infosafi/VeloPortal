using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeloPortal.Application.DTOs.SystemConfig;
using VeloPortal.Application.Interfaces.SystemConfig;
using VeloPortal.Application.Settings;
using VeloPortal.Domain.Extensions;

namespace VeloPortal.WebApi.Controllers.V1.SystemConfig
{
    [ApiVersion("1.0")]
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [Authorize]

    public class AppsController(IAppManagement _appManagement, IAppsPromoInf _appsPromoInf) : Controller
    {

        #region Apps Feature Authorization

        /// <summary>
        /// Gets App Feature Authorization information
        /// </summary>
        /// <param name="appid">this is App ID such like 1</param>  
        /// <param name="app_feature_id">this is App Feature ID such like 1</param>  
        /// <param name="comcode">this is company code such like 11001</param>  
        /// <param name="app_object">this is App Object such like 51/93/95/98/99</param>  
        /// <returns>List of  App Feature Authorization data</returns>
        [HttpGet("get-apps-feature-auth")]
        public async Task<IActionResult> GetAppsFeatAuth(string? appid, string? app_feature_id, string? comcode, string? app_object)
        {
            if (string.IsNullOrWhiteSpace(appid))
            {
                return BadRequest(ApiResponse<string>.FailureResponse("App ID is Required", message: "App ID is null or empty"));
            }
            var response = await _appManagement.GetAppsFeatAuth(appid, app_feature_id, comcode, app_object);
            if (response == null)
            {
                return NotFound(ApiResponse<string>.FailureResponse("Not Found!", message: "App Feature Authorization information not found"));
            }
            return Ok(ApiResponse<IEnumerable<dynamic>?>.SuccessResponse(response, message: "App Feature Authorization information found"));
        }

        #endregion

        #region Apps Promotion
        /// <summary>
        /// Get Apps Promotion Information and Details
        /// </summary>
        /// <param name="comcod">Company Code</param>
        /// <param name="app_promo_id">Apps Promotion ID (optional)</param>
        /// <param name="type">Apps Type (IMAGE/VIDEO)</param>
        /// <param name="search_queary">Search by album title</param>
        /// <param name="app_id">search by app id </param>
        /// <param name="feature_id">Search by feature id</param>
        /// <returns>Apps Promotion Information</returns>
        [HttpGet("get-apps-promo")]
        public async Task<IActionResult> GetAppsPromo(string? comcod, string? app_promo_id, string? type, string? search_queary, string? app_id, string? feature_id)
        {
            if (string.IsNullOrWhiteSpace(comcod))
            {
                var err = "Company Code is required!";

                return BadRequest(ApiResponse<DtoAppsPromo>.FailureResponse(new List<string> { err }, err));
            }

            var response = await _appsPromoInf.GetAppsPromo(comcod, app_promo_id, type, search_queary, app_id, feature_id);

            if (response == null)
            {
                return NotFound(ApiResponse<DtoAppsPromo>.FailureResponse(new List<string> { "Apps Promotion Information not found" }, ErrorTrackingExtension.ErrorMsg ?? "Error Occured"));
            }

            return Ok(ApiResponse<DtoAppsPromo>.SuccessResponse(response, message: "Apps Promotion Data Found"));
        }

        #endregion

    }
}
