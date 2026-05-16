using LibraryApi.DTOs;
using LibraryApi.Models;
using LibraryApi.Repositories;

namespace LibraryApi.Services;

public interface IMemberService
{
    Task<IEnumerable<MemberDto>> GetAllAsync();
    Task<MemberDto?> GetByIdAsync(int id);
    Task<MemberDto> CreateAsync(CreateMemberDto dto);
    Task<bool> UpdateAsync(int id, UpdateMemberDto dto);
    Task<bool> DeleteAsync(int id);
}

public class MemberService : IMemberService
{
    private readonly IMemberRepository _members;

    public MemberService(IMemberRepository members) => _members = members;

    public async Task<IEnumerable<MemberDto>> GetAllAsync()
        => (await _members.GetAllAsync()).Select(Map);

    public async Task<MemberDto?> GetByIdAsync(int id)
    {
        var m = await _members.GetByIdAsync(id);
        return m is null ? null : Map(m);
    }

    public async Task<MemberDto> CreateAsync(CreateMemberDto dto)
    {
        var member = new Member
        {
            FullName = dto.FullName,
            Email = dto.Email,
            Phone = dto.Phone,
            JoinedOn = DateTime.UtcNow
        };
        await _members.AddAsync(member);
        await _members.SaveChangesAsync();
        return Map(member);
    }

    public async Task<bool> UpdateAsync(int id, UpdateMemberDto dto)
    {
        var m = await _members.GetByIdAsync(id);
        if (m is null) return false;
        m.FullName = dto.FullName;
        m.Email = dto.Email;
        m.Phone = dto.Phone;
        _members.Update(m);
        await _members.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var m = await _members.GetByIdAsync(id);
        if (m is null) return false;
        _members.Remove(m);
        await _members.SaveChangesAsync();
        return true;
    }

    private static MemberDto Map(Member m) => new(m.Id, m.FullName, m.Email, m.Phone, m.JoinedOn);
}
