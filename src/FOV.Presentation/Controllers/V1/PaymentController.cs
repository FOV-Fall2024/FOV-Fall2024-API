using System.Globalization;
using System.Text;
using System.Web;
using FOV.Application.Features.Payments.Commands;
using FOV.Application.Features.Payments.Commands.ConfirmRecievedMoney;
using FOV.Application.Features.Payments.Commands.Create;
using FOV.Application.Features.Payments.Commands.CreateVNPayPayment;
using FOV.Application.Features.Payments.Commands.FinishPayment;
using FOV.Application.Features.Payments.Queries;
using FOV.Domain.Entities.UserAggregator.Enums;
using FOV.Presentation.Infrastructure.Core;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FOV.Presentation.Controllers.V1;

public class PaymentController(ISender sender) : DefaultController
{
    private readonly ISender _sender = sender;

    [HttpPost("{orderId:guid}/cash")]
    public async Task<IActionResult> CreatePayment(Guid orderId, [FromQuery] string? PhoneNumber, [FromQuery] bool UsePoints, [FromQuery] int? PointsToApply, [FromBody] FeedbackRequest? feedback)
    {
        var command = new CreatePaymentCommands(PhoneNumber, UsePoints, PointsToApply)
        {
            OrderId = orderId,
            Feedback = feedback?.Feedback
        };
        var response = await _sender.Send(command);
        return Ok(new OK_Result<Guid>("Đợi nhân viên xác nhận thanh toán", response));
    }

    [HttpPost("{orderId:guid}/vn-pay")]
    public async Task<IActionResult> CreateVNPayPayment(Guid orderId, [FromQuery] string? PhoneNumber, [FromQuery] bool UsePoints, [FromQuery] int? PointsToApply, [FromBody] FeedbackRequest? feedback)
    {
        var command = new VNPayPaymentCommand(PhoneNumber, UsePoints, PointsToApply)
        {
            OrderId = orderId,
            Feedback = feedback?.Feedback
        };
        var response = await _sender.Send(command);
        return Ok(response);
    }

    [HttpPatch("{orderId:guid}/confirm")]
    public async Task<IActionResult> ConfirmPayment(Guid orderId)
    {
        var command = new FinishPaymentCommand(orderId);
        var response = await _sender.Send(command);
        return Ok(response);
    }
    [Authorize(Roles = Role.Manager)]
    [HttpPatch("{orderId:guid}/confirm-received-money")]
    public async Task<IActionResult> ConfirmReceivedMoney(Guid orderId)
    {
        var command = new ConfirmReceivedMoneyCommand(orderId);
        var response = await _sender.Send(command);
        return Ok(response);
    }
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] GetPaymentsRequest command)
    {
        var response = await _sender.Send(command);
        return Ok(response);
    }
    [HttpGet("payment-confirm")]
    public async Task<IActionResult> PaymentConfirm()
    {
        if (!Request.QueryString.HasValue)
        {
            return BadRequest(new Error<string>("Thiếu dữ liệu callback từ VNPay", ErrorStatusCodeConfig.BAD_REQUEST));
        }

        var queryString = HttpUtility.ParseQueryString(Request.QueryString.Value);
        var requiredFields = new[]
        {
            "vnp_Amount",
            "vnp_BankCode",
            "vnp_BankTranNo",
            "vnp_CardType",
            "vnp_OrderInfo",
            "vnp_PayDate",
            "vnp_ResponseCode",
            "vnp_TmnCode",
            "vnp_TransactionNo",
            "vnp_TransactionStatus",
            "vnp_TxnRef",
            "vnp_SecureHash"
        };

        var missingFields = requiredFields.Where(field => string.IsNullOrWhiteSpace(queryString[field])).ToArray();
        if (missingFields.Length > 0)
        {
            return BadRequest(new Error<object>(
                "Callback VNPay không hợp lệ",
                ErrorStatusCodeConfig.BAD_REQUEST,
                new { MissingFields = missingFields }));
        }

        if (!long.TryParse(queryString["vnp_TransactionNo"], NumberStyles.Integer, CultureInfo.InvariantCulture, out var transactionNumber))
        {
            return BadRequest(new Error<string>("Mã giao dịch VNPay không hợp lệ", ErrorStatusCodeConfig.BAD_REQUEST));
        }

        var responseQuery = BuildSignedResponseQuery(queryString);
        if (string.IsNullOrWhiteSpace(responseQuery))
        {
            return BadRequest(new Error<string>("Không thể dựng dữ liệu xác thực chữ ký VNPay", ErrorStatusCodeConfig.BAD_REQUEST));
        }

        var command = new VNPayCallbackCommand(
            vnp_Amount: queryString["vnp_Amount"]!,
            vnp_BankCode: queryString["vnp_BankCode"]!,
            vnp_BankTranNo: queryString["vnp_BankTranNo"]!,
            vnp_CardType: queryString["vnp_CardType"]!,
            orderInfo: queryString["vnp_OrderInfo"]!,
            vnp_PayDate: queryString["vnp_PayDate"]!,
            vnp_ResponseCode: queryString["vnp_ResponseCode"]!,
            vnp_TmnCode: queryString["vnp_TmnCode"]!,
            vnpayTranId: transactionNumber,
            vnp_TransactionStatus: queryString["vnp_TransactionStatus"]!,
            vnp_TxnRef: queryString["vnp_TxnRef"]!,
            vnp_SecureHash: queryString["vnp_SecureHash"]!,
            responseQuery: responseQuery
        );

        var response = await _sender.Send(command);
        return response.Success ? Ok(response) : BadRequest(response);
    }

    private static string BuildSignedResponseQuery(System.Collections.Specialized.NameValueCollection queryString)
    {
        var filteredKeys = queryString.AllKeys
            .Where(key => !string.IsNullOrWhiteSpace(key))
            .Where(key => !string.Equals(key, "vnp_SecureHash", StringComparison.OrdinalIgnoreCase))
            .Where(key => !string.Equals(key, "vnp_SecureHashType", StringComparison.OrdinalIgnoreCase))
            .OrderBy(key => key, StringComparer.Ordinal);

        var builder = new StringBuilder();
        foreach (var key in filteredKeys)
        {
            var value = queryString[key!];
            if (string.IsNullOrWhiteSpace(value))
            {
                continue;
            }

            if (builder.Length > 0)
            {
                builder.Append('&');
            }

            builder.Append(HttpUtility.UrlEncode(key));
            builder.Append('=');
            builder.Append(HttpUtility.UrlEncode(value));
        }

        return builder.ToString();
    }
}
