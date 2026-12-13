using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Module4.Core.Options;
using Module4.Infrastructure.Persistence;

namespace Module4.Infrastructure;

public static partial class DependencyInjection
{
    public static IServiceCollection AddModule4Orders(this IServiceCollection s, IConfiguration c)
    {
        s.AddDbContext<CloneEbayContext>(o =>
            o.UseSqlServer(c.GetConnectionString("Default")));
        s.Configure<CheckoutOptions>(o =>
        {
            var section = c.GetSection(CheckoutOptions.SectionName);
            if (int.TryParse(section[nameof(CheckoutOptions.PaymentTimeoutMinutes)], NumberStyles.Integer, CultureInfo.InvariantCulture, out var timeout))
                o.PaymentTimeoutMinutes = timeout;
            if (decimal.TryParse(section[nameof(CheckoutOptions.CodDepositPercent)], NumberStyles.Number, CultureInfo.InvariantCulture, out var deposit))
                o.CodDepositPercent = deposit;
            if (int.TryParse(section[nameof(CheckoutOptions.MaxQuantityPerLine)], NumberStyles.Integer, CultureInfo.InvariantCulture, out var maxQty))
                o.MaxQuantityPerLine = maxQty;
        });
        s.AddSingleton(TimeProvider.System);

        RegisterOrderStatus(s);
        RegisterCoupons(s);
        RegisterInventory(s);
        RegisterCheckoutPlan(s);
        RegisterCheckout(s);
        RegisterCancel(s);
        RegisterQuery(s);

        return s;
    }

    static partial void RegisterOrderStatus(IServiceCollection services);
    static partial void RegisterCoupons(IServiceCollection services);
    static partial void RegisterInventory(IServiceCollection services);
    static partial void RegisterCheckoutPlan(IServiceCollection services);
    static partial void RegisterCheckout(IServiceCollection services);
    static partial void RegisterCancel(IServiceCollection services);
    static partial void RegisterQuery(IServiceCollection services);
}
