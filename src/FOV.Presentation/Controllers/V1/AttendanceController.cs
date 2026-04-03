using FOV.Application.Features.Attendances.Commands.CheckAttendance;
using FOV.Application.Features.Attendances.Commands.CheckIn;
using FOV.Application.Features.Attendances.Commands.CheckOut;
using FOV.Application.Features.Attendances.Commands.GenerateCheckInQRCode;
using FOV.Application.Features.Attendances.Queries.GetDailyAttendances;
using FOV.Application.Features.Attendances.Queries.GetQRShiftOfRestaurants;
using FOV.Domain.Entities.UserAggregator.Enums;
using FOV.Presentation.Infrastructure.Core;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FOV.Presentation.Controllers.V1;

public class AttendanceController(ISender sender) : DefaultController
{
    private readonly ISender _sender = sender;

    [Authorize(Roles = Role.Management)]
    [HttpPost("generate-checkin-qr-code")]
    public async Task<IActionResult> GenerateCheckInQRCode(GenerateCheckInQRCodeCommand command)
    {
        var result = await _sender.Send(command);
        return Ok(result);
    }

    [Authorize(Roles = Role.Operations)]
    [HttpPost]
    public async Task<IActionResult> CheckAttendance(CheckAttendanceCommand command)
    {
        var result = await _sender.Send(command);
        return Ok(new { message = result });
    }

    [Authorize(Roles = Role.Management)]
    [HttpGet("daily")]
    public async Task<IActionResult> GetDailyAttendance([FromQuery] GetDailyAttendanceCommand command)
    {
        var result = await _sender.Send(command);
        return Ok(result);
    }

    [Authorize(Roles = Role.Operations)]
    [HttpPost("checkin")]
    public async Task<IActionResult> CheckIn([FromQuery] Guid restaurantId, [FromQuery] Guid shiftId, [FromQuery] DateOnly date, [FromBody] CheckInCommand command)
    {
        command.RestaurantId = restaurantId;
        command.ShiftId = shiftId;
        command.CheckInTime = DateTime.Now.AddHours(7);
        command.Date = date;

        var attendanceId = await _sender.Send(command);

        return Ok(new OK_Result<Guid>("Điểm danh thành công", attendanceId));
    }

    [Authorize(Roles = Role.Operations)]
    [HttpPost("checkout")]
    public async Task<IActionResult> CheckOut([FromQuery] Guid shiftId, [FromQuery] DateOnly date, [FromBody] CheckOutCommand command)
    {
        command.ShiftId = shiftId;
        command.Date = date;
        command.CheckOutTime = DateTime.Now.AddHours(7);
        var attendanceId = await _sender.Send(command);
        return Ok(new OK_Result<Guid>("Check-out thành công", attendanceId));
    }

    [Authorize(Roles = Role.Management)]
    [HttpGet("qr")]
    public async Task<IActionResult> GetQrToCheckIn([FromQuery] GetQRShiftOfRestaurantCommand command)
    {
        var result = await _sender.Send(command);
        return Ok(result);
    }
}
