using Back_EndAPI.Entities;
using Back_EndAPI.Data;
using ClassLibrary.DTOs;
using Microsoft.EntityFrameworkCore;

namespace Back_EndAPI.Services
{
    public class EmployeeService 
    {
        private readonly AppDbContext _context;

        public EmployeeService(AppDbContext context)    
        {
            _context = context;
        }

     
        public async Task<employeeA?> GetEmployeeWithRolesAsync(int id)
        {
            var employee = await _context.Set<Employee>()
                .Include(e => e.EmployeeRoles)
                    .ThenInclude(er => er.Role)
                        .ThenInclude(r => r.RolePermissions)
                            .ThenInclude(rp => rp.Permission)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (employee == null)
                return null;

            return new employeeA
            {
                Id = employee.Id,
                Name = employee.Name,
                Birthdate = employee.Birthdate,
                Ssn = employee.Ssn,
                Hiredate = employee.Hiredate,
                Terminationdate = employee.Terminationdate,
                Roles = employee.EmployeeRoles
                    .Select(er => new employeeRole
                    {
                        RoleId = er.RoleId,
                        RoleName = er.Role.Name,
                        RoleDescription = er.Role.Description,
                        GrantedDate = er.GrantedDate,
                        RevokedDate = er.RevokedDate,
                        Permissions = er.Role.RolePermissions
                            .Select(rp => new permissioncs
                            {
                                Id = rp.Permission.Id,
                                PermissionName = rp.Permission.PermissionName,
                                PermissionDescription = rp.Permission.PermissionDescription
                            })
                            .ToList()
                    })
                    .ToList()
            };
        }

        public async Task<List<employeeA>> GetAllEmployeesWithRolesAsync()
        {
            return await _context.Set<Employee>()
                .Include(e => e.EmployeeRoles)
                    .ThenInclude(er => er.Role)
                        .ThenInclude(r => r.RolePermissions)
                            .ThenInclude(rp => rp.Permission)
                .Select(e => new employeeA
                {
                    Id = e.Id,
                    Name = e.Name,
                    Birthdate = e.Birthdate,
                    Ssn = e.Ssn,
                    Hiredate = e.Hiredate,
                    Terminationdate = e.Terminationdate,
                    Roles = e.EmployeeRoles
                        .Select(er => new employeeRole
                        {
                            RoleId = er.RoleId,
                            RoleName = er.Role.Name,
                            RoleDescription = er.Role.Description,
                            GrantedDate = er.GrantedDate,
                            RevokedDate = er.RevokedDate,
                            Permissions = er.Role.RolePermissions
                                .Select(rp => new permissioncs
                                {
                                    Id = rp.Permission.Id,
                                    PermissionName = rp.Permission.PermissionName,
                                    PermissionDescription = rp.Permission.PermissionDescription
                                })
                                .ToList()
                        })
                        .ToList()
                })
                .ToListAsync();
        }
    }
}