using Microsoft.OpenApi.Models; 
using TMSWebAPI.Contract.Repository;
using TMSWebAPI.Helper;
using TMSWebAPI.Master.Repository;
using TMSWebAPI.Middleware;
using TMSWebAPI.Models;
using TMSWebAPI.Repositories;
using TMSWebAPI.Repository;
using ConnectionString = TMSWebAPI.Helper.ConnectionString;

var builder = WebApplication.CreateBuilder(args);

var jwtSettingsSection = builder.Configuration.GetSection("Jwt");
builder.Services.Configure<JwtSettings>(jwtSettingsSection);

builder.Services.AddControllers(options =>
{
    options.Filters.Add<ValidateModelAttribute>(); // Add your custom validation attribute
}).ConfigureApiBehaviorOptions(options =>
{
    options.SuppressModelStateInvalidFilter = true; // Disable automatic model validation
}).AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Converters.Add(new DynamicStringConverter());
    options.JsonSerializerOptions.Converters.Add(new DynamicBoolConverter());
    options.JsonSerializerOptions.Converters.Add(new DynamicIntConverter());
    options.JsonSerializerOptions.Converters.Add(new DynamicLongConverter());
    options.JsonSerializerOptions.Converters.Add(new DynamicFloatConverter());
    options.JsonSerializerOptions.Converters.Add(new DynamicByteConverter());
    options.JsonSerializerOptions.Converters.Add(new DynamicShortConverter());
});

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
// COMBINED SWAGGER CONFIGURATION - This is the fix!
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "TMS WebAPI", Version = "v1" });

    // Define the Bearer token scheme globally
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: 'Bearer {token}'",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.OperationFilter<AuthorizeCheckOperationFilter>();
    c.SchemaFilter<SwaggerIgnoreFilter>();
});

// Bind AppSettings section from appsettings.json
builder.Services.Configure<AppSettings>(builder.Configuration.GetSection("AppSettings"));
// Register the FileService (removed duplicate registration)
builder.Services.AddScoped<FileService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSingleton<EncryptionHelper>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IGeneralRepository, GeneralRepository>();
builder.Services.AddScoped<IMenuRepository, MenuRepository>();
builder.Services.AddScoped<IRoleRepository, RoleRepository>();

//builder.Services.AddScoped<ICompanyRepository, CompanyRepository>();
builder.Services.AddScoped<IPincodeRepository, PincodeRepository>();
builder.Services.AddScoped<ICityRepository, CityRepository>();
builder.Services.AddScoped<IStateRepository, StateRepository>();

builder.Services.AddScoped<TokenService>(); 

// Anjali Codes
builder.Services.AddScoped<ICityRepository, CityRepository>();
builder.Services.AddScoped<IStateRepository, StateRepository>();
builder.Services.AddScoped<IAddressRepository, AddressRepository>();
builder.Services.AddScoped<IVendorRepository, VendorMasterRepository>();
builder.Services.AddScoped<ICompanyRepository, CompanyRepository>();
builder.Services.AddScoped<IUserWarehouseMappingRepository, UserWarehouseMappingRepository>();
builder.Services.AddScoped<IVehicleTypeRepository, VehicleTypeRepository>();
builder.Services.AddScoped<IAccountRepository, AccountRepository>();
builder.Services.AddScoped<IAccountOpeningRepository, AccountOpeningRepository>();
builder.Services.AddScoped<IAccountOpeningPartyRepository, AccountOpeningPartyRepository>();
builder.Services.AddScoped<IAirportRepository, AirportRepository>();
builder.Services.AddScoped<IRouteCityWiseRepository, RouteCityWiseRepository>();
builder.Services.AddScoped<IPackagingMeasurementRepository, PackagingMeasurementRepository>();
builder.Services.AddScoped<ICustomerContractRepository, CustomerContractRepository>();
builder.Services.AddScoped<IPartRepository, PartRepository>();
builder.Services.AddScoped<ICardRepository, CardRepository>();
builder.Services.AddScoped<ICustomerAddressRepository, CustomerAddressRepository>();
builder.Services.AddScoped<IJobOrderWorkGroupRepository, JobOrderWorkGroupRepository>();
builder.Services.AddScoped<IJobOrderTaskTypeRepository, JobOrderTaskTypeRepository>();
builder.Services.AddScoped<IVehicleColdChainRateRepository, VehicleColdChainRateRepository>();
builder.Services.AddScoped<IGstRepository, GstRepository>();
builder.Services.AddScoped<IAddressMasterRepository, AddressMasterRepository>();

// Anjali Code End

//Raj Codess

//Raj Codes
builder.Services.AddScoped<IReceiverRepository, ReceiverRepository>();//Test
builder.Services.AddScoped<IWarehouseRepository, WarehouseRepository>();//Test
builder.Services.AddScoped<IUserCompanyMappingRepository, UserCompanyMappingRepository>();//Test
builder.Services.AddScoped<IVehicleRepository, VehicleRepository>();//Test
builder.Services.AddScoped<IAccountGroupRepository, AccountGroupRepository>();//Test
builder.Services.AddScoped<IRouteRepository, RouteRepository>();//Test
builder.Services.AddScoped<IFlightRepository, FlightRepository>();//Test
builder.Services.AddScoped<IHolidayDayWiseRepository, HolidayDayWiseRepository>();//Test
builder.Services.AddScoped<IFuelSurchargeRevisionRepository, FuelSurchargeRevisionRepository>();//Test
builder.Services.AddScoped<IVehicleCapacityRateRepository, VehicleCapacityRateRepository>();//Test
builder.Services.AddScoped<IDcrRepository, DcrRepository>();
builder.Services.AddScoped<IRouteCityWiseRepository, RouteCityWiseRepository>();
builder.Services.AddScoped<ILaneRepository, LaneRepository>();//Test
builder.Services.AddScoped<ISacRepository, SacRepository>();//Test
builder.Services.AddScoped<IHsnRepository, HsnRepository>();//Test
builder.Services.AddScoped<ICustomerBillFormatRepository, CustomerBillFormatRepository>();
builder.Services.AddScoped<IExcelImportRepository, ExcelImportRepository>();
//Raj Code End
//Raj Code End

//Shiv Codes
builder.Services.AddScoped<ICustomerGroupRepository, CustomerGroupRepository>();
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<ISupplierRepository, SupplierRepository>();
builder.Services.AddScoped<IConsignorConsigneeRepository, ConsignorConsigneeRepository>();
builder.Services.AddScoped<IAccountCategoryRepository, AccountCategoryRepository>();
//Shiv Code End


//Sunny Code Sunny
builder.Services.AddScoped<IHolidayDateWiseRepository, HolidayDateWiseRepository>();
builder.Services.AddScoped<ILocationRepository, LocationRepository>();
builder.Services.AddScoped<IAssetRepository, AssetRepository>();
builder.Services.AddScoped<IZoneRepository, ZoneRepository>();
builder.Services.AddScoped<IVehicleMappingRepository, VehicleMappingRepository>();
builder.Services.AddScoped<IVehicleDocumentTypeRepository, VehicleDocumentTypeRepository>();
builder.Services.AddScoped<IFuelBrandRepository, FuelBrandRepository>();
builder.Services.AddScoped<ITripCheckListRepository, TripCheckListRepository>();
builder.Services.AddScoped<IJobOrderTaskRepository, JobOrderTaskRepository>();
builder.Services.AddScoped<ISkuRepository, SkuRepository>();
builder.Services.AddScoped<IDashboardRepository, DashboardRepository>();
builder.Services.AddScoped<IRequestLogRepository, RequestLogRepository>(); //added 28-nov
builder.Services.AddScoped<IDriverRepository, DriverRepository>(); //added 03-2026

builder.Services.AddScoped<ITmsReactAppRepository, TmsReactAppRepository>();

//Sunny Code End

// Initialize the ConnectionString class
ConnectionString.Initialize(builder.Configuration);

// Initialize the DataBaseFactory
DataBaseFactory.Initialize(builder.Configuration);

var app = builder.Build();

app.Use(async (context, next) =>
{
    Console.WriteLine($"[GLOBAL] {context.Request.Method} {context.Request.Path}");
    await next();
});

app.UseCors(option => option.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
app.UseStaticFiles(); // default wwwroot

// Serve POD images from the physical storage folder
var uploadsFolderPath = builder.Configuration.GetSection("AppSettings:UploadsFolderPath").Value;
if (!string.IsNullOrEmpty(uploadsFolderPath))
{
    var podPath = Path.Combine(uploadsFolderPath, "POD");
    if (!Directory.Exists(podPath))
    {
        Directory.CreateDirectory(podPath);
    }
    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(podPath),
        RequestPath = "/pod-images"
    });

    var pdfPath = Path.Combine(uploadsFolderPath, "DOCKET_PDFS");
    if (!Directory.Exists(pdfPath))
    {
        Directory.CreateDirectory(pdfPath);
    }
    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(pdfPath),
        RequestPath = "/docket-pdfs"
    });

    var sigPath = Path.Combine(uploadsFolderPath, "SIGNATURE");
    if (!Directory.Exists(sigPath))
    {
        Directory.CreateDirectory(sigPath);
    }
    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(sigPath),
        RequestPath = "/signatures"
    });

    // Add exactly this mapping for CBU Check Sheet photos
    var cbuPhotosPath = Path.Combine(uploadsFolderPath, "CBU_PHOTOS");
    if (!Directory.Exists(cbuPhotosPath))
    {
        Directory.CreateDirectory(cbuPhotosPath);
    }
    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(cbuPhotosPath),
        RequestPath = "/cbu-photos"
    });

    // Add exactly this mapping for Delivered photos
    var deliveredPhotosPath = Path.Combine(uploadsFolderPath, "DELIVERED_PHOTOS");
    if (!Directory.Exists(deliveredPhotosPath))
    {
        Directory.CreateDirectory(deliveredPhotosPath);
    }
    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(deliveredPhotosPath),
        RequestPath = "/delivered-photos"
    });

    // Add exactly this mapping for Part Delivery photos
    var partDeliveryPhotosPath = Path.Combine(uploadsFolderPath, "PART_DELIVERY_PHOTOS");
    if (!Directory.Exists(partDeliveryPhotosPath))
    {
        Directory.CreateDirectory(partDeliveryPhotosPath);
    }
    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(partDeliveryPhotosPath),
        RequestPath = "/part-delivery-photos"
    });

    // Add exactly this mapping for Undelivered photos
    var undeliveredPhotosPath = Path.Combine(uploadsFolderPath, "UNDELIVERED_PHOTOS");
    if (!Directory.Exists(undeliveredPhotosPath))
    {
        Directory.CreateDirectory(undeliveredPhotosPath);
    }
    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(undeliveredPhotosPath),
        RequestPath = "/undelivered-photos"
    });
}

app.UseRouting(); 

// Initialize ConnectionString with IConfiguration
ConnectionString.Initialize(app.Configuration);

app.UseMiddleware<JsonExceptionHandlingMiddleware>();

// Use the middleware
app.UseMiddleware<TokenValidationMiddleware>();



app.UseMiddleware<RequestTrackingMiddleware>(); //added 28Nov


app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "TMS WebAPI V1");
});

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();