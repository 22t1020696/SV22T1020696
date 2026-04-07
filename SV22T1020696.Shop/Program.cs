using Microsoft.AspNetCore.Authentication.Cookies;

using SV22T1020696.BusinessLayers; // 🔥 ĐÚNG

using SV22T1020696.DataLayers.Interfaces;

using SV22T1020696.DataLayers.SQLServer;



var builder = WebApplication.CreateBuilder(args);



Configuration.Initialize(

    builder.Configuration.GetConnectionString("LiteCommerceDB")

);



// Add services

builder.Services.AddControllersWithViews();

builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>

{

    options.IdleTimeout = TimeSpan.FromHours(1);

    options.Cookie.HttpOnly = true;

    options.Cookie.IsEssential = true;

});

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)

    .AddCookie(options =>

    {

        options.LoginPath = "/Account/Login";

        options.AccessDeniedPath = "/Account/AccessDenied";

        options.ExpireTimeSpan = TimeSpan.FromDays(7);

    });



// DI Repository

builder.Services.AddScoped<ICustomerRepository>(sp =>

{

    var connectionString = builder.Configuration.GetConnectionString("LiteCommerceDB");

    return new CustomerRepository(connectionString!);

});



var app = builder.Build();

if (!app.Environment.IsDevelopment())

{

    app.UseExceptionHandler("/Home/Error");

}



app.UseStaticFiles();

app.UseRouting();

app.UseSession();

app.UseAuthentication();

app.UseAuthorization();



app.MapControllerRoute(

    name: "default",

    pattern: "{controller=ShopProduct}/{action=Index}/{id?}");



app.Run();