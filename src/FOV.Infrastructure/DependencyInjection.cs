using FOV.Domain.Entities.UserAggregator;
using FOV.Infrastructure.Caching.CachingService;
using FOV.Infrastructure.Caching.ICachingService;
using FOV.Infrastructure.Configuration;
using FOV.Infrastructure.Elastic.IService;
using FOV.Infrastructure.Elastic.Service;
using FOV.Infrastructure.FCM;
using FOV.Infrastructure.FirebaseDB;
using FOV.Infrastructure.Helpers.FirebaseHandler;
using FOV.Infrastructure.Helpers.QRCodeGeneratorHelper;
using FOV.Infrastructure.Notifications.Web.SignalR.Notification.Setup;
using FOV.Infrastructure.Notifications.Web.SignalR.Order.Setup;
using FOV.Infrastructure.Repository.IRepositories;
using FOV.Infrastructure.Repository.Repositories;
using FOV.Infrastructure.UnitOfWork.IUnitOfWorkSetup;
using FOV.Infrastructure.Constant;
using Microsoft.AspNetCore.Identity;

namespace FOV.Infrastructure;
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureDI(this IServiceCollection services)
    {
        services.AddSingleton<IUserElasticService, UserElasticService>();
        services.AddSingleton<ICurrentTime, CurrentTime>();

        services.AddScoped<IIngredientGeneralRepository, IngredientGeneralRepository>();
        services.AddScoped<IIngredientTypeRepository, IngredientTypeRepository>();
        services.AddScoped<ITableRepository, TableRepository>();
        services.AddScoped<IRestaurantRepository, RestaurantRepository>();
        services.AddScoped<IDishRepository, DishRepository>();
        services.AddScoped<IIngredientRepository, IngredientRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IDishComboRepository, DishComboRepository>();
        services.AddScoped<IComboRepository, ComboRepository>();
        services.AddScoped<IDishIngredientRepository, DishIngredientRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IOrderDetailRepository, OrderDetailRepository>();
        services.AddScoped<IShiftRepository, ShiftRepository>();
        services.AddScoped<IWaiterScheduleRepository, WaiterScheduleRepository>();
        services.AddScoped<IDishGeneralRepository, DishGeneralRepository>();
        services.AddScoped<IDishIngredientGeneralRepository, DishIngredientGeneralRepository>();
        services.AddSingleton<StorageHandler>();
        services.AddSingleton<QRCodeGeneratorHandler>();
        services.AddScoped<IUnitOfWorks, UnitOfWorks>();
        services.AddScoped<IIngredientSupplyRequestRepository, IngredientSupplyRequestRepository>();
        services.AddScoped<IIngredientSupplyRequestDetailRepository, IngredientSupplyRequestDetailRepository>();
        services.AddScoped<IIngrdientTransactionRepository, IngrdientTransactionRepository>();
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<IPaymentRepository, PaymentRepository>();
        services.AddScoped<IAttendanceRepository, AttendanceRepository>();
        services.AddScoped<IIngredientUnitRepository, IngredientUnitRepository>();
        services.AddScoped<IRefundDishInventoryRepository, RefundDishInventoryRepository>();
        services.AddScoped<IRefundDishInventoryTransactionRepository, RefundDishInventoryTransactionRepository>();
        services.AddScoped<IDishGeneralImageRepository, DishGeneralImageRepository>();
        services.AddScoped<IIngredientMeasureRepository, IngredientMeasureRepository>();
        services.AddScoped<ISalaryRepository, SalaryRepository>();
        services.AddScoped<IShiftRestaurantRepository, ShiftRestaurantRepository>();
        services.AddScoped<IOrderResponsibilityRepository, OrderResponsibilityRepository>();
        services.AddScoped<IWaiterSalaryRepository, WaiterSalaryRepository>();
        services.AddScoped<FCMTokenHandler>();
        services.AddScoped<CloudMessagingHandlers>();
        services.AddScoped<NotificationHandler>();
        services.AddSingleton<FirebaseClientFactory>();
        services.AddSingleton<OrderHub>();
        services.AddSingleton<NotificationHub>();
        return services;
    }
}
