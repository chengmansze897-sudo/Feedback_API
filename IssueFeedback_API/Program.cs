using IssueFeedback_API.Data;
using IssueFeedback_API.Model;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ===== 1. 配置数据库连接 =====
builder.Services.AddDbContext<ApplicationDBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

// ===== 2. 添加 CORS =====
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// ===== 3. 添加 JWT 认证 =====
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes("System7SecretKey1234567890123456")
            )
        };
    });

// ===== 4. 添加授权服务 =====
builder.Services.AddAuthorization();

// ===== 5. 添加控制器 =====
builder.Services.AddControllers();

// ===== 6. 添加 Swagger =====
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ===== 7. 注册邮件服务 =====
builder.Services.Configure<MailSettings>(builder.Configuration.GetSection("MailSettings"));
builder.Services.AddTransient<IEmailService, EmailService>();

var app = builder.Build();

// ===== 8. 使用 CORS =====
app.UseCors("AllowReactApp");

// ===== 9. 使用 Swagger =====
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// ===== 10. HTTPS 重定向 =====
app.UseHttpsRedirection();

// ===== 11. 认证和授权 =====
app.UseAuthentication();
app.UseAuthorization();

// ===== 12. 映射控制器 =====
app.MapControllers();

// ===== 13. 运行 =====
app.Run();