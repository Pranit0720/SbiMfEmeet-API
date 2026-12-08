using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.Business.Components.Common
{
    public class MakerOnlyRequirement : IAuthorizationRequirement { }

    public class MakerOnlyHandler : AuthorizationHandler<MakerOnlyRequirement>
    {
        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, MakerOnlyRequirement requirement)
        {
            if (context.User.HasClaim("role", "Maker")) // Your logic here
            {
                context.Succeed(requirement);
            }

            return Task.CompletedTask;
        }
    }

}
