using APP.Domain;
using APP.Models;
using CORE.Models;
using CORE.Services;
using Microsoft.EntityFrameworkCore;

namespace APP.Services
{
    public class RoleService : DbService<Role>, IService<RoleRequest, RoleResponse>
    {
        public RoleService(DbContext db) : base(db)
        {
        }

        protected override IQueryable<Role> DbQuery()
        {
            return base.DbQuery().Include(r => r.UserRoles).OrderBy(r => r.Name);
        }

        public IQueryable<RoleResponse> Query()
        {
            return DbQuery().Select(r => new RoleResponse
            {
                Id = r.Id,
                Name = r.Name
            });
        }

        public RoleRequest Edit(int id)
        {
            var entity = DbSingle(id);
            if (entity is null)
                return null;
            return new RoleRequest
            {
                Id = entity.Id,
                Name = entity.Name
            };
        }

        public CommandResponse Add(RoleRequest request)
        {
            if (DbQuery().Any(r => r.Name == request.Name.Trim()))
                return Error("Role with the same name exists!");
            var entity = new Role
            {
                Name = request.Name.Trim()
            };
            DbAdd(entity);
            return Success(entity.Id, "Role created successfully.");
        }

        public CommandResponse Update(RoleRequest request)
        {
            if (DbQuery().Any(r => r.Id != request.Id && r.Name == request.Name.Trim()))
                return Error("Role with the same name exists!");
            var entity = DbSingle(request.Id);
            if (entity is null)
                return Error("Role not found!");
            entity.Name = request.Name.Trim();
            DbUpdate(entity);
            return Success(entity.Id, "Role updated successfully.");
        }

        public CommandResponse Remove(int id)
        {
            var entity = DbSingle(id);
            if (entity is null)
                return Error("Role not found!");
            // Çoka-çok: önce ara tablo kayıtları silinir (GenreService gibi).
            DbRemove(entity.UserRoles);
            DbRemove(entity);
            return Success(entity.Id, "Role deleted successfully.");
        }
    }
}