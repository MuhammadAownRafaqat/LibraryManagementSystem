namespace LibraryApi.DTOs;

public record MemberDto(int Id, string FullName, string Email, string Phone, DateTime JoinedOn);

public record CreateMemberDto(string FullName, string Email, string Phone);

public record UpdateMemberDto(string FullName, string Email, string Phone);
