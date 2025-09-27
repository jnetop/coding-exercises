using Microsoft.AspNetCore.Mvc;
using System.Net;
using UserTracking.Api.Models.Requests;
using UserTracking.Api.Models.Responses;
using UserTracking.Api.Validators;
using UserTracking.Behavior.Enums;
using UserTracking.Behavior.Models;
using UserTracking.Behavior.Services.Interfaces;

namespace UserTrackingApi.Api.Controllers
{
    [ApiController]
    [Route("v1/[controller]")]
    public class UserTrackingController(ILogger<UserTrackingController> _logger,
                                        IUserActivityService _service) : ControllerBase
    {
        [HttpPut]
        public IActionResult Put(PutUserActivityRequest userActivity)
        {
            try
            {
                var validator = new PutUserActivityRequestValidator();

                var validationResult = validator.Validate(userActivity);

                if (validationResult.IsValid)
                {
                    _service.Produce(new UserActivity
                    {
                        CreatedAtDt = DateTime.UtcNow,
                        EventType = Enum.Parse<EventType>(userActivity.EventType),
                        Username = userActivity.Username
                    });
                    return Ok();
                }
                else
                {
                    return BadRequest(new ApiResponse<object>
                    {
                        Success = false,
                        Error = new()
                        {
                            Code = validationResult.Errors.First().ErrorCode,
                            Message = validationResult.Errors.First().ErrorMessage,
                        }
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "The request have failed.");
                return StatusCode((int)HttpStatusCode.InternalServerError, new ApiResponse<object>
                {
                    Success = true,
                    Error = new()
                    {
                        Code = HttpStatusCode.InternalServerError.ToString(),
                        Message = "The request have failed."
                    }
                });
            }
        }

        [HttpGet("list")]
        public IActionResult List()
        {
            try
            {
                return Ok(new ApiResponse<IEnumerable<UserActivityResponse>>
                {
                    Success = true,
                    Data = _service.List().Select(u => new UserActivityResponse
                    {
                        CreatedAtDt = u.CreatedAtDt,
                        Username = u.Username,
                        EventType = u.EventType.ToString()
                    })
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "The request have failed.");
                return StatusCode((int)HttpStatusCode.InternalServerError, new ApiResponse<IEnumerable<UserActivity>>
                { 
                    Success = false,
                    Error = new()
                    {
                        Code = HttpStatusCode.InternalServerError.ToString(),
                        Message = "The request have failed."
                    }
                });
            }
        }
    }
}
