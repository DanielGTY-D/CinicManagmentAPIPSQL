using System;
using Application.DTOs.User;

namespace Application.DTOs.Admin;

public class AdminResponseDto : BaseResponseDto
{
    public UserResponseDto User { get; set; } = null!;
}
