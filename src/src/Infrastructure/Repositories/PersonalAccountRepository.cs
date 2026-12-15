#nullable enable
using System.Threading;
using System.Threading.Tasks;
using Domain.Abstractions.Repositories.Identity;
using Domain.Entities.Identity;
using Infrastructure.Abstractions;
using Infrastructure.Data;
using Npgsql;

namespace Infrastructure.Repositories;

public sealed class PersonalAccountRepository : RepositoryBase, IPersonalAccountRepository
{
    public PersonalAccountRepository(IDbSession session) : base(session) { }

    public async Task<PersonalAccount?> GetByUserIdAsync(int userId, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM public.personal_account WHERE user_id = @userId;";
        return await QueryFirstAsync<PersonalAccount>(sql, new { userId }, ct);
    }

    public async Task<int> UpsertAsync(PersonalAccount account, CancellationToken ct = default)
    {
        const string sql = @"
            INSERT INTO public.personal_account (
                user_id, first_name, last_name, gender, date_of_birth, experience_months,
                emergency_contact_name, emergency_contact_phone, medical_info, avatar_url, bio, telegram_link, vk_link
            )
            VALUES (
                @UserId, @FirstName, @LastName, @Gender, @DateOfBirth, @ExperienceMonths,
                @EmergencyContactName, @EmergencyContactPhone, @MedicalInfo, @AvatarUrl, @Bio, @TelegramLink, @VkLink
            )
            ON CONFLICT (user_id) DO UPDATE SET
                first_name = EXCLUDED.first_name,
                last_name = EXCLUDED.last_name,
                gender = EXCLUDED.gender,
                date_of_birth = EXCLUDED.date_of_birth,
                experience_months = EXCLUDED.experience_months,
                emergency_contact_name = EXCLUDED.emergency_contact_name,
                emergency_contact_phone = EXCLUDED.emergency_contact_phone,
                medical_info = EXCLUDED.medical_info,
                avatar_url = EXCLUDED.avatar_url,
                bio = EXCLUDED.bio,
                telegram_link = EXCLUDED.telegram_link,
                vk_link = EXCLUDED.vk_link
            RETURNING user_id;";

        try
        {
            return await ScalarAsync<int>(sql, account, ct);
        }
        catch (PostgresException ex)
        {
            throw SqlErrorTranslator.Translate(ex);
        }
    }
}