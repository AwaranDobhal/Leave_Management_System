using LeaveManagementPortal.Services;
using Data_Layer;
using Service_Layer;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

// FIXED: Map the interface to the concrete class (I_ConnectionImplementation)
builder.Services.AddScoped<I_DatabaseConnection, I_ConnectionImplementation>();
builder.Services.AddScoped<EmployeeDB>();
builder.Services.AddScoped<DepartmentDB>();
builder.Services.AddScoped<LeaveCategoryDB>();
builder.Services.AddScoped<ApplyLeaveDB>();
builder.Services.AddScoped<ApplyWfhDB>();
builder.Services.AddScoped<DesignationDB>();
builder.Services.AddScoped<ApplyOnDutyDB>();


// Register the Service Layer
builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddScoped<IDepartmentService, DepartmentService>();
builder.Services.AddScoped<ILeaveService, LeaveService>();
builder.Services.AddScoped<IApplyLeaveService, ApplyLeaveService>();
builder.Services.AddScoped<IApplyWfhService, ApplyWfhService>();
builder.Services.AddScoped<IDesignationService, DesignationService>();
builder.Services.AddScoped<IApplyOnDutyService, ApplyOnDutyService>();

builder.Services.AddSession();

//Register authentication services
builder.Services.AddAuthentication("CookieAuth").AddCookie("CookieAuth", options =>
{
    options.LoginPath = "/Accounts/Login";
});



var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseAuthentication();
app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();
app.UseSession();
app.MapStaticAssets();
app.MapRazorPages().WithStaticAssets();

app.Run();