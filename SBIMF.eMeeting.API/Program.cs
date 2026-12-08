using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using SBIMF.eMeeting.API.Middlewares;
using SBIMF.eMeeting.Business.Components;
using SBIMF.eMeeting.Business.Components.Approval;
using SBIMF.eMeeting.Business.Components.Common;
using SBIMF.eMeeting.Business.Components.Login;
using SBIMF.eMeeting.Business.Components.Master;
using SBIMF.eMeeting.Business.Components.Master.UserMasterComponent;
using SBIMF.eMeeting.Business.Components.PrefixMaster;
using SBIMF.eMeeting.Business.Components.Transaction;
using SBIMF.eMeeting.Business.Components.Transaction.Agenda;
using SBIMF.eMeeting.Business.Components.Transaction.AgendaAccess;
using SBIMF.eMeeting.Business.Components.Transaction.AgendaACK;
using SBIMF.eMeeting.Business.Components.Transaction.ATR;
using SBIMF.eMeeting.Business.Components.Transaction.BOD;
using SBIMF.eMeeting.Business.Components.Transaction.Circular;
using SBIMF.eMeeting.Business.Components.Transaction.DraftMinute;
using SBIMF.eMeeting.Business.Components.Transaction.email;
using SBIMF.eMeeting.Business.Components.Transaction.GlobalSettings;
using SBIMF.eMeeting.Business.Components.Transaction.MarkAttendence;
using SBIMF.eMeeting.Business.Components.Transaction.MasterAgenda;
using SBIMF.eMeeting.Business.Components.Transaction.Meeting;
using SBIMF.eMeeting.Business.Components.Transaction.Notice;
using SBIMF.eMeeting.Business.Components.Transaction.PhotoGallery;
using SBIMF.eMeeting.Business.Components.Transaction.PolicyMaster;
using SBIMF.eMeeting.Business.Components.Transaction.Scheduler;
using SBIMF.eMeeting.Business.Components.Transaction.UploadMinute;
using SBIMF.eMeeting.Business.Components.IpadApi.Notes;
using SBIMF.eMeeting.Business.Components.IpadApi.Noting;
using SBIMF.eMeeting.Business.Components.IpadApi.RefferedAgenda;
using SBIMF.eMeeting.Business.Components.IpadApi.SharedComponent;
using SBIMF.eMeeting.Data.Persistence;
using SBIMF.eMeeting.Data.Persistence.Approval;
using SBIMF.eMeeting.Data.Persistence.ExceptionRepo;
using SBIMF.eMeeting.Data.Persistence.Login;
using SBIMF.eMeeting.Data.Persistence.Master.ForumMaster;
using SBIMF.eMeeting.Data.Persistence.Master.UserMaster;
using SBIMF.eMeeting.Data.Persistence.PrefixMaster;
using SBIMF.eMeeting.Data.Persistence.Transaction;
using SBIMF.eMeeting.Data.Persistence.Transaction.AboutUs;
using SBIMF.eMeeting.Data.Persistence.Transaction.Agenda;
using SBIMF.eMeeting.Data.Persistence.Transaction.AgendaACK;
using SBIMF.eMeeting.Data.Persistence.Transaction.BOD;
using SBIMF.eMeeting.Data.Persistence.Transaction.Circular;
using SBIMF.eMeeting.Data.Persistence.Transaction.DraftMinute;
using SBIMF.eMeeting.Data.Persistence.Transaction.Email;
using SBIMF.eMeeting.Data.Persistence.Transaction.GlobalSettings;
using SBIMF.eMeeting.Data.Persistence.Transaction.MarkAttendence;
using SBIMF.eMeeting.Data.Persistence.Transaction.MasterAgenda;
using SBIMF.eMeeting.Data.Persistence.Transaction.Meeting;
using SBIMF.eMeeting.Data.Persistence.Transaction.Notice;
using SBIMF.eMeeting.Data.Persistence.Transaction.PhotoGallery;
using SBIMF.eMeeting.Data.Persistence.Transaction.PolicyMaster;
using SBIMF.eMeeting.Data.Persistence.Transaction.scheduler;
using SBIMF.eMeeting.Data.Persistence.Transaction.UploadMinute;
using SBIMF.eMeeting.Data.Persistence.IpadApi.Noting;
using SBIMF.eMeeting.Data.Persistence.IpadApi.RefferedAgenda;
using SBIMF.eMeeting.Data.Persistence.IpadApi.SharedNoting;
using SBIMF.eMeeting.DTO;
using SBIMF.eMeeting.DTO.Login;
using SBIMF.eMeeting.DTO.Master.EntityMaster;
using SBIMF.eMeeting.DTO.Master.ForumMaster;
using SBIMF.eMeeting.DTO.Transaction.AgendaAccess;
using SBIMF.eMeeting.DTO.Transaction.Circular;
using SBIMF.eMeeting.DTO.Transaction.MasterAgenda;
using SBIMF.eMeeting.DTO.Transaction.Meeting;
using SBIMF.eMeeting.Infra.Helper.Validations;
using SBIMF.eMeeting.Interface;
using SBIMF.eMeeting.Interface.Approval;
using SBIMF.eMeeting.Interface.Exceptions;
using SBIMF.eMeeting.Interface.Login;
using SBIMF.eMeeting.Interface.Master.ForumAccessRight;
using SBIMF.eMeeting.Interface.Master.ForumMaster;
using SBIMF.eMeeting.Interface.Master.UserMaster;
using SBIMF.eMeeting.Interface.PrefixMaster;
using SBIMF.eMeeting.Interface.Transaction.AboutUs;
using SBIMF.eMeeting.Interface.Transaction.Agenda;
using SBIMF.eMeeting.Interface.Transaction.AgendaAccess;
using SBIMF.eMeeting.Interface.Transaction.AgendaACK;
using SBIMF.eMeeting.Interface.Transaction.BOD;
using SBIMF.eMeeting.Interface.Transaction.Circular;
using SBIMF.eMeeting.Interface.Transaction.DraftMinute;
using SBIMF.eMeeting.Interface.Transaction.DraftMinute;
using SBIMF.eMeeting.Interface.Transaction.Email;
using SBIMF.eMeeting.Interface.Transaction.GlobalSettings;
using SBIMF.eMeeting.Interface.Transaction.MarkAttendence;
using SBIMF.eMeeting.Interface.Transaction.MasterAgenda;
using SBIMF.eMeeting.Interface.Transaction.Meeting;
using SBIMF.eMeeting.Interface.Transaction.Notice;
using SBIMF.eMeeting.Interface.Transaction.PhotoGallery;
using SBIMF.eMeeting.Interface.Transaction.PolicyMaster;
using SBIMF.eMeeting.Interface.Transaction.Scheduler;
using SBIMF.eMeeting.Interface.Transaction.UploadMinute;
using SBIMF.eMeeting.Interface.IpadApi.Notes;
using SBIMF.eMeeting.Interface.IpadApi.Noting;
using SBIMF.eMeeting.Interface.IpadApi.RefferedAgenda;
using SBIMF.eMeeting.Interface.IpadApi.SharedNoting;
using System.Text;
using SBIMF.eMeeting.Data.Persistence.IpadApi.Notes;




namespace SBIMF.eMeeting.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", policy =>
                {
                    policy.AllowAnyOrigin()
                          .AllowAnyMethod()
                          .AllowAnyHeader();
                });
            });



            builder.Services.AddAutoMapper(cfg => { }, AppDomain.CurrentDomain.GetAssemblies());

            builder.Services.AddScoped<CommonComponent>();
            // Add services to the container.
            builder.Services.AddScoped<DbContext>();
            // Add FluentValidation
            builder.Services.AddControllers()
                .AddFluentValidation(config =>
                {
                    config.RegisterValidatorsFromAssemblyContaining<UserAuthRequestDTOValidator>();
                    config.RegisterValidatorsFromAssemblyContaining<MeetingCreateRequestDTOValidator>();
                    config.RegisterValidatorsFromAssemblyContaining<MeetingUpdateRequestDTOValidator>();

                    config.RegisterValidatorsFromAssemblyContaining<InsertCircularResolutionRequestDtoValidator>();
                    config.RegisterValidatorsFromAssemblyContaining<UpdateCircularResolutionRequestValidator>();


                    config.RegisterValidatorsFromAssemblyContaining<AgendaCreateRequestDTOValidator>();
                    config.RegisterValidatorsFromAssemblyContaining<UpdateAgendaDtoValidator>();

                });

            builder.Services.AddScoped<IUserAuthRepository, UserAuthRepository>();
            builder.Services.AddScoped<IRoleMasterRepository, RoleMasterRepository>();
            builder.Services.AddScoped<IUserMasterRepository, UserMasterRepository>();
            builder.Services.AddScoped<IEntityRepository, EntityRepository>();
            builder.Services.AddScoped<IForumRepository, ForumRepository>();
            builder.Services.AddScoped<IAccessRightRepository, AccessRightRepository>();
            builder.Services.AddScoped<IAboutUsRepository, AboutUsRepository>();
            builder.Services.AddScoped<IBODRepository, BODRepository>();
            builder.Services.AddScoped<IPrefixRepository, PrefixRepository>();
            builder.Services.AddScoped<IForumAccessRightRepository, ForumAccessRightRepository>();
            builder.Services.AddScoped<IMeetingRepository, MeetingRepository>();
            builder.Services.AddScoped<INoticeRepository, NoticeRepository>();
            builder.Services.AddScoped<IPhotoGalleryRepository, PhotoGalleryRepository>();
            builder.Services.AddScoped<IAgendaRepository, AgendaRepository>();
            builder.Services.AddScoped<IUploadMinuteRepository, UploadMinuteRepository>();
            builder.Services.AddScoped<IDraftMinuteRepository, DraftMinuteRepository>();
            builder.Services.AddScoped<IAgendaAccessRepository, AgendaAccessRepository>();
            builder.Services.AddScoped<IAgendaMasterRepository, AgendaMasterRepository>();
            builder.Services.AddScoped<ICircularResolutionRepository, CircularResolutionRepository>();
            builder.Services.AddScoped<IATRRepository, ATRRepository>();
            builder.Services.AddScoped<IMarkAttendenceRepository, MarkAttendenceRepository>();
            builder.Services.AddScoped<IPolicyMasterRepository, PolicyMasterRepository>();
            builder.Services.AddScoped<IAgendaACKRepository, AgendaACKRepository>();
            builder.Services.AddScoped<IGlobalSettingsRepository, GlobalSettingsRepository>();
            builder.Services.AddScoped<IAppovalRepository, AppovalRepository>();
            builder.Services.AddScoped<IEmailHistoryRepository, EmailHistoryRepository>();
            builder.Services.AddScoped<ISchedulerRepository, SchedulerRepository>();
            builder.Services.AddScoped<IValidator<UserAuthRequestDTO>, UserAuthRequestDTOValidator>();
            builder.Services.AddScoped<IValidator<MeetingCreateRequestDTO>, MeetingCreateRequestDTOValidator>();
            builder.Services.AddScoped<IValidator<MeetingUpdateRequestDTO>, MeetingUpdateRequestDTOValidator>();
            builder.Services.AddScoped<IValidator<AgendaCreateRequestDTO>, AgendaCreateRequestDTOValidator>();
            builder.Services.AddScoped<IValidator<UpdateAgendaDto>, UpdateAgendaDtoValidator>();
            builder.Services.AddScoped<IValidator<InsertCircularResolutionRequestDto>, InsertCircularResolutionRequestDtoValidator>();
            builder.Services.AddScoped<IValidator<UpdateCircularResolutionRequest>, UpdateCircularResolutionRequestValidator>();
            builder.Services.AddScoped<IValidator<ForumFormDto>, CreateFormDtoValidator>();
            builder.Services.AddScoped<IValidator<ForumUpdateFormDto>, UpdateFormDtoValidator>();
            builder.Services.AddScoped<IValidator<EntityFormDto>, EntityFormDtoValidator>();
            builder.Services.AddScoped<IValidator<UpdateFormEntityDto>, UpdateFormEntityDtoValidator>();
            builder.Services.AddScoped<IValidator<BODCreateRequestDTO>, BODCreateRequestDTOValidator>();
            builder.Services.AddScoped<IValidator<BODUpdateRequestDTO>, BODUpdateRequestDTOValidator>();
            builder.Services.AddScoped<IValidator<InsertRollDto>, CreateRoleNameValidator>();
            builder.Services.AddScoped<IValidator<UpdateRollDto>, UpdateRoleNameValidator>();
            builder.Services.AddScoped<IErrorLogRepository, ErrorLogRepository>();
            builder.Services.AddScoped<INotesRepository, NotesRepository>();
            builder.Services.AddScoped<IRefferedAgendaRepository, RefferedAgendaRepository>();
            builder.Services.AddScoped<ISharedNotingRepository, SharedNotingRepository>();
            builder.Services.AddScoped<INotingRepository, NotingRepository>();

            builder.Services.AddScoped<UserAuthComponent>();
            builder.Services.AddScoped<EntityComponent>();
            builder.Services.AddScoped<ForumComponent>();
            builder.Services.AddScoped<UserMasterComponent>();
            builder.Services.AddScoped<RoleMasterComponent>();
            builder.Services.AddScoped<AccessRightComponent>();
            builder.Services.AddScoped<AboutUsComponent>();
            builder.Services.AddScoped<BODComponent>();
            builder.Services.AddScoped<BODRepository>();
            builder.Services.AddScoped<PrefixComponent>();
            builder.Services.AddScoped<ForumAccessRightComponent>();
            builder.Services.AddScoped<MeetingComponent>();
            builder.Services.AddScoped<NoticeComponent>();
            builder.Services.AddScoped<PhotoGalleryComponent>();
            builder.Services.AddScoped<AgendaComponent>();
            builder.Services.AddScoped<UploadMinuteComponent>();
            builder.Services.AddScoped<DraftMinuteComponent>();
            builder.Services.AddScoped<AgendaAccessComponent>();
            builder.Services.AddScoped<AgendaMasterComponent>();
            builder.Services.AddScoped<CircularResolutionComponent>();
            builder.Services.AddScoped<AgendaACKComponent>();
            builder.Services.AddScoped<PolicyMasterComponent>();
            builder.Services.AddScoped<GlobalSettingsComponent>();
            builder.Services.AddScoped<ApprovalComponent>();
            builder.Services.AddScoped<EmailHistoryComponent>();    
            builder.Services.AddScoped<SchedulerComponent>();
            builder.Services.AddScoped<ATRComponent>();
            builder.Services.AddScoped<MarkAttendenceComponent>();
            builder.Services.AddScoped<NotesComponent>();
            builder.Services.AddScoped<RefferedAgendaComponent>();
            builder.Services.AddScoped<SharedNotingComponent>();
            builder.Services.AddScoped<NotingComponent>();

            builder.Services.AddControllers();

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new() { Title = "eMeeting API", Version = "v1" });

                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Enter 'Bearer {your token here}'"
                });

                c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
            });

            // ? JWT Authentication Configuration
            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = builder.Configuration["Jwt:Issuer"],
                        ValidAudience = builder.Configuration["Jwt:Audience"],
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
                    };
                });

            builder.Services.AddAuthorization(options =>
            {
                options.AddPolicy("MakerOnly", policy =>
                    policy.Requirements.Add(new MakerOnlyRequirement()));
            });

            builder.Services.AddSingleton<IAuthorizationHandler, MakerOnlyHandler>();
            builder.Services.AddSingleton<IAuthorizationMiddlewareResultHandler, CustomAuthorizationMiddlewareResultHandler>();






            var app = builder.Build();

            app.UseCors("AllowAll");
            //app.UseMiddleware<ExceptionMiddleware>();
            app.UseMiddleware<ExceptionHandlingMiddleware>();
            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();

            // Configure the HTTP request pipeline.            
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "eMeeting API v1");
                });
            }

            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "eMeeting API v1");
            });


            app.MapGet("/", context =>
            {
                context.Response.Redirect("/swagger");
                return Task.CompletedTask;
            });

            app.MapControllers();

            app.Run();
        }
    }
}