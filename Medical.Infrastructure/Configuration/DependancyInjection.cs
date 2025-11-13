using Medical.Domain.Interface;
using Medical.Infrastructure.Repository;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Medical.Infrastructure.Configuration
{
    public static class DependancyInjection
    {
        public static IServiceCollection AddInfrustructureService(this IServiceCollection services)
        {

            services.AddScoped<IAppointmentRepository, AppointmentRepository>();
            return services;
        }
      
    }
}
