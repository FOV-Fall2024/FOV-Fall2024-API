using System.Reflection;
using FOV.Domain.Entities.UserAggregator.Enums;
using FOV.Presentation.Controllers.V1;
using FOV.Presentation.Infrastructure.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace FOV.Presentation.Tests;

public class ControllerAuthorizationConventionTests
{
    [Theory]
    [InlineData(typeof(EmployeeController), Role.Management)]
    [InlineData(typeof(ShiftController), Role.Management)]
    [InlineData(typeof(StatisticsController), Role.Management)]
    public void SensitiveControllers_RequireManagementAccess(Type controllerType, string expectedRoles)
    {
        var authorize = controllerType.GetCustomAttribute<AuthorizeAttribute>();

        Assert.NotNull(authorize);
        Assert.Equal(expectedRoles, authorize!.Roles);
    }

    [Theory]
    [InlineData(nameof(IngredientController.AddMultiple), Role.Management)]
    [InlineData(nameof(IngredientController.AddSingle), Role.Management)]
    [InlineData(nameof(IngredientController.Get), Role.Management)]
    [InlineData(nameof(IngredientController.TakeImportFile), Role.Management)]
    [InlineData(nameof(IngredientController.ImportFile), Role.Management)]
    public void IngredientEndpoints_RequireManagementAccess(string actionName, string expectedRoles)
    {
        var authorize = GetActionAttribute<IngredientController, AuthorizeAttribute>(actionName);

        Assert.NotNull(authorize);
        Assert.Equal(expectedRoles, authorize!.Roles);
    }

    [Theory]
    [InlineData(nameof(RefundDishInventoryController.AddSingle), Role.Management)]
    [InlineData(nameof(RefundDishInventoryController.AddMultiple), Role.Management)]
    [InlineData(nameof(RefundDishInventoryController.ExportInventoryFile), Role.Management)]
    [InlineData(nameof(RefundDishInventoryController.UploadInventoryFile), Role.Management)]
    public void RefundDishInventoryEndpoints_RequireManagementAccess(string actionName, string expectedRoles)
    {
        var authorize = GetActionAttribute<RefundDishInventoryController, AuthorizeAttribute>(actionName);

        Assert.NotNull(authorize);
        Assert.Equal(expectedRoles, authorize!.Roles);
    }

    [Theory]
    [InlineData(nameof(ScheduleController.RegisterSchedule), Role.Management)]
    [InlineData(nameof(ScheduleController.UnregisterSchedule), Role.Management)]
    [InlineData(nameof(ScheduleController.GetDailySchedule), Role.Management)]
    [InlineData(nameof(ScheduleController.GetEmployeeOfShiftOnSpecificDate), Role.Management)]
    [InlineData(nameof(ScheduleController.GetUnassignedEmployeesForShiftOnSpecificDate), Role.Management)]
    [InlineData(nameof(ScheduleController.GetWeeklyShiftCount), Role.Management)]
    public void ManagementScheduleEndpoints_RequireManagementAccess(string actionName, string expectedRoles)
    {
        var authorize = GetActionAttribute<ScheduleController, AuthorizeAttribute>(actionName);

        Assert.NotNull(authorize);
        Assert.Equal(expectedRoles, authorize!.Roles);
    }

    [Theory]
    [InlineData(nameof(AttendanceController.GenerateCheckInQRCode), Role.Management)]
    [InlineData(nameof(AttendanceController.GetDailyAttendance), Role.Management)]
    [InlineData(nameof(AttendanceController.GetQrToCheckIn), Role.Management)]
    public void ManagementAttendanceEndpoints_RequireManagementAccess(string actionName, string expectedRoles)
    {
        var authorize = GetActionAttribute<AttendanceController, AuthorizeAttribute>(actionName);

        Assert.NotNull(authorize);
        Assert.Equal(expectedRoles, authorize!.Roles);
    }

    [Theory]
    [InlineData(nameof(AttendanceController.CheckAttendance), Role.Operations)]
    [InlineData(nameof(AttendanceController.CheckIn), Role.Operations)]
    [InlineData(nameof(AttendanceController.CheckOut), Role.Operations)]
    public void OperationalAttendanceEndpoints_RequireOperationalAccess(string actionName, string expectedRoles)
    {
        var authorize = GetActionAttribute<AttendanceController, AuthorizeAttribute>(actionName);

        Assert.NotNull(authorize);
        Assert.Equal(expectedRoles, authorize!.Roles);
    }

    [Fact]
    public void FcmTokenRegistration_RequiresAuthenticatedUser()
    {
        var authorize = GetActionAttribute<FCMTokenController, AuthorizeAttribute>(nameof(FCMTokenController.AddToken));

        Assert.NotNull(authorize);
        Assert.True(string.IsNullOrEmpty(authorize!.Roles));
    }

    [Theory]
    [InlineData(nameof(FCMTokenController.TestNotify))]
    [InlineData(nameof(FCMTokenController.TestToken))]
    public void FcmDebugEndpoints_AreAdminOnlyAndDevelopmentOnly(string actionName)
    {
        var authorize = GetActionAttribute<FCMTokenController, AuthorizeAttribute>(actionName);
        var developmentOnly = GetActionAttribute<FCMTokenController, DevelopmentOnlyAttribute>(actionName);
        var apiExplorer = GetActionAttribute<FCMTokenController, ApiExplorerSettingsAttribute>(actionName);

        Assert.NotNull(authorize);
        Assert.Equal(Role.Administrator, authorize!.Roles);
        Assert.NotNull(developmentOnly);
        Assert.NotNull(apiExplorer);
        Assert.True(apiExplorer!.IgnoreApi);
    }

    [Fact]
    public void TestElkController_IsHiddenBehindDevelopmentAndAdminGuards()
    {
        var controllerType = typeof(TestELkController);
        var authorize = controllerType.GetCustomAttribute<AuthorizeAttribute>();
        var developmentOnly = controllerType.GetCustomAttribute<DevelopmentOnlyAttribute>();
        var apiExplorer = controllerType.GetCustomAttribute<ApiExplorerSettingsAttribute>();

        Assert.NotNull(authorize);
        Assert.Equal(Role.Administrator, authorize!.Roles);
        Assert.NotNull(developmentOnly);
        Assert.NotNull(apiExplorer);
        Assert.True(apiExplorer!.IgnoreApi);
    }

    private static TAttribute? GetActionAttribute<TController, TAttribute>(string actionName)
        where TController : ControllerBase
        where TAttribute : Attribute
    {
        return typeof(TController)
            .GetMethod(actionName, BindingFlags.Instance | BindingFlags.Public)
            ?.GetCustomAttribute<TAttribute>();
    }
}
