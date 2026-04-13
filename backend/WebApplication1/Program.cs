using System.Reflection;
using WebApplication1.Data;
using WebApplication1.Data.dto;
using WebApplication1.Exceptions;
using WebApplication1.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AddDbContext>();
builder.Services.AddAutoMapper(new[] { typeof(MappingProfile) });
builder.Services.AddScoped<IClassService, ClassService>();
builder.Services.AddScoped<IExamService, ExamService>();
builder.Services.AddScoped<ISubjectService, SubjectService>();
builder.Services.AddScoped<IExamGradeService, ExamGradeService>();
builder.Services.AddScoped<IStudentService, StudentService>();
builder.Services.AddScoped<IFinalGradeService, FinalGradeService>();
builder.Services.AddScoped<ILecturerService, LecturerService>();
builder.Services.AddScoped<ILoginService, LoginService>();

builder.Services.AddProblemDetails();

//Controllers:
builder.Services.AddControllers(options => options.Filters.Add(typeof(HttpResponseExceptionFilter)));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c => 
{
	c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
	{
		Title = "Moje Aplikacja API",
		Version = "v1",
		Description = "Dokumentacja API dla systemu zarz¹dzania uczelni¹.",
	});
});

var myAllowSpecificOrigins = "_myAllowSpecificOrigins";
builder.Services.AddCors(options =>
{
	options.AddPolicy(name: myAllowSpecificOrigins,
		policy =>
		{
			policy.WithOrigins("http://localhost:5173")
				.AllowAnyMethod()
				.AllowAnyHeader();
		});
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
	app.UseExceptionHandler();

	// Swagger
	app.UseSwagger();
	app.UseSwaggerUI(c => {
		c.SwaggerEndpoint("/swagger/v1/swagger.json", "Dziennik API");
		c.RoutePrefix = string.Empty;
	});
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseCors(myAllowSpecificOrigins);
app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
