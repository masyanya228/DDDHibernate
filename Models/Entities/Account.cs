using BCrypt.Net;
using DDDHibernate.Attributes;
using DDDHibernate.Xtensions;
using System.ComponentModel.DataAnnotations;

namespace DDDHibernate.Models.Entities
{
    public class Account : EntityBase, IDeletableEntity, IAuditableEntity
    {
        [TitleDescribe("Логин", "")]
        public virtual string Login { get; set; }

        [TitleDescribe("Пароль", "")]
        public virtual string Secret { get; set; }

        // Навигация через промежуточную сущность
        public virtual IList<AccountRole> AccountRoles { get; set; } = new List<AccountRole>();

        // Удобный хелпер чтобы не лезть в AccountRoles напрямую
        public virtual IEnumerable<Role> Roles => AccountRoles.Select(x => x.Role);

        [TitleDescribe("Фамилия", "")]
        [RegularExpression(@"^([а-яА-Яё-]{2,24})$", ErrorMessage = "Фамилия может состоять только из русский букв")]
        public virtual string Surname { get; set; }

        [TitleDescribe("Имя", "")]
        [RegularExpression(@"^([а-яА-Яё-]{2,24})$", ErrorMessage = "Имя может состоять только из русский букв")]
        public virtual string Name { get; set; }

        [TitleDescribe("Отчество", "")]
        [RegularExpression(@"^([а-яА-Яё-]{2,24})$", ErrorMessage = "Отчество может состоять только из русский букв")]
        public virtual string LastName { get; set; }

        [TitleDescribe("Флаг 2FA")]
        public virtual bool TwoFAkeyAprooved { get; set; }

        [TitleDescribe("Ключ 2FA", "Ключ двухфакторной аутентификации")]
        public virtual string TwoFAkey { get; set; }

        [TitleDescribe("Сдвиг времени", "")]
        public virtual decimal TimeOffsetInHours { get; set; }

        [TitleDescribe("Последняя аутентификация")]
        public virtual DateTime LastEnter { get; set; }

        [TitleDescribe("Дата регистрации")]
        public virtual DateTime RegStamp { get; set; }

        [TitleDescribe("Заблокирован?")]
        public virtual bool IsBlocked { get; set; }

        [TitleDescribe("Временная блокировка истекает")]
        public virtual DateTime DynamicBlockExpiring { get; set; }

        [TitleDescribe("Причина блокировки")]
        public virtual string BlockReason { get; set; }

        [TitleDescribe("Путь до аватара")]
        public virtual string AvatarPath { get; set; } = null;

        [TitleDescribe("Id чата в Telegram")]
        public virtual string TGChatId { get; set; }
        public virtual DateTime DeletedStamp { get; set; }
        public virtual bool IsDeleted { get; set; }
        public virtual DateTime? UpdatedAt { get; set; }
        public virtual Account CreatedBy { get; set; }
        public virtual Account UpdatedBy { get; set; }

        public virtual void SetPass(string rawPass)
        {
            SetHashedPass(rawPass.GetSHA512());
        }

        public virtual void SetHashedPass(string passHash)
        {
            string mySalt = "$2a$09$DR3j6r8kI6wCAYsPXbzQ3u";
            Secret = BCrypt.Net.BCrypt.HashPassword(passHash, mySalt);
        }

        public override string ToString()
        {
            return $"{Login}" + (Name != null ? $"({Name})" : "");
        }

        public virtual bool TryAutenticate(string sourcePass)
        {
            if (sourcePass.NullOrEmpty() == null)
                return false;
            return CheckPass(sourcePass.GetSHA512());
        }

        public virtual bool CheckPass(string hashpass)
        {
            if (hashpass.NullOrEmpty() == null)
                return false;
            if (Secret.NullOrEmpty() == null)
                return false;
            if (IsBlocked)
                return false;
            try
            {
                return BCrypt.Net.BCrypt.Verify(hashpass, Secret);
            }
            catch (SaltParseException ex)
            {
                return false;
            }
        }
    }
}