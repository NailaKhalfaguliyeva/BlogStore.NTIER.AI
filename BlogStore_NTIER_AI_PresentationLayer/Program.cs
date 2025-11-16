using BlogStore_NTIER_AI_BusinessLayer.Container;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.ContainerDependencies(builder.Configuration);



builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Login/UserLogin";
    options.AccessDeniedPath = "/Login/UserLogin";
    options.LogoutPath = "/Login/Logout";
});


builder.Services.AddControllersWithViews();



var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();



app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Default}/{action=Index}/{id?}")
    .WithStaticAssets();

//app.MapControllerRoute(
//    name: "articleDetail",
//    pattern: "Article/ArticleDetail/{slug}",
//    defaults: new { controller = "Article", action = "ArticleDetail" });

app.Run();
