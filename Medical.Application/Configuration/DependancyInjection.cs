using AutoMapper;
using Medical.Application.Automapper;
using Medical.Application.Service.Interface;
using Medical.Application.Service.ServiceClass;
using Medical.Domain.Interface;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Medical.Application.Configuration
{
    public static class DependancyInhection
    {
        public static IServiceCollection AddApplicationService(this IServiceCollection services)
        {
            services.AddScoped<IDoctorService, DocterService>();
            services.AddScoped<IAppointmentService, AppointmentService>();
            services.AddAutoMapper(typeof(AppointmentProfile).Assembly);

            return services;
        }
    }
}
