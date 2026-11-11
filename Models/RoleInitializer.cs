using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BlogDemo.Models
{
    public class RoleInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            var roleManager = new RoleManager<IdentityRole>(new RoleStore<IdentityRole>(context));

            if (!context.Roles.Any())
            {
                foreach (UserRole role in Enum.GetValues(typeof(UserRole)))
                {
                    roleManager.Create(new IdentityRole(role.ToString()));
                }
            }
        }
    }
}