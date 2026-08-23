using DDDHibernate.DomainServices.DomainStructure;
using DDDHibernate.Models.Entities;
using DDDHibernate.Repositories.RepositoryStructure;

namespace DDDHibernate.DomainServices
{
    public class AccountRoleService : DomainServiceBase<AccountRole>
    {
        private readonly IDomainService<Account> _accountService;
        private readonly IDomainService<Role> _roleService;

        public AccountRoleService(
            IRepository<AccountRole> repository,
            IDomainService<Account> accountService,
            IDomainService<Role> roleService) : base(repository)
        {
            _accountService = accountService;
            _roleService = roleService;
        }

        public async Task<Result<AccountRole>> AssignRoleAsync(
    Account account,
    Role role,
    CancellationToken ct = default,
    string assignedBy = null)
        {
            try
            {
                if (account.AccountRoles.Any(x => x.Role.Id == role.Id))
                    return Result<AccountRole>.Fail("Role already assigned to this account");

                var accountRole = new AccountRole
                {
                    Account = account,
                    Role = role,
                };

                account.AccountRoles.Add(accountRole);
                role.AccountRoles.Add(accountRole);

                return await SaveAsync(accountRole, ct);
            }
            catch (Exception ex)
            {
                return Result<AccountRole>.Fail(ex.Message);
            }
        }

        public async Task<Result<bool>> RevokeRoleAsync(
            Account account,
            Role role,
            CancellationToken ct = default)
        {
            try
            {
                var accountRole = account.AccountRoles
                    .FirstOrDefault(x => x.Role.Id == role.Id);

                if (accountRole is null)
                    return Result<bool>.NotFound();

                account.AccountRoles.Remove(accountRole);
                role.AccountRoles.Remove(accountRole);

                return await DeleteAsync(accountRole, ct);
            }
            catch (Exception ex)
            {
                return Result<bool>.Fail(ex.Message);
            }
        }

        public IQueryable<Role> GetRolesForAccount(Guid accountId)
        {
            return Repository.GetAll()
                .Where(x => x.Account.Id == accountId)
                .Select(x => x.Role);
        }

        public IQueryable<Account> GetAccountsWithRole(Guid roleId)
        {
            return Repository.GetAll()
                .Where(x => x.Role.Id == roleId)
                .Select(x => x.Account);
        }
    }
}
