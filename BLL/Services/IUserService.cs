using BLL.DTOs;
using DAL.Entities;
using DAL.UnitOfWorks;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Services
{
    public interface IUserService
    {
        IEnumerable<UserDto> GetUsers();
        Task<Reply> RegisterAsync(RegisterDto dto, string uploadPath);
        Task<Reply> LoginAsync(LoginDto dto);
    }

    public class UserService : IUserService
    {
        private readonly IUnitOfWork unitOfWork;

        public UserService(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        public IEnumerable<UserDto> GetUsers()
        {
            var repo = unitOfWork.GetRepository<User>();
            var users = repo.Query().Include(u => u.Posts);
            return users.Select(u => new UserDto
            {
                Name = u.Name,
                Bio = u.Bio,
                AvatarUrl = u.AvatarUrl,
                UserName = u.UserName,
                PostCount = u.Posts.Count
            });
        }

        public async Task<Reply> LoginAsync(LoginDto dto)
        {
            var repo = unitOfWork.GetRepository<User>();
            var user = await repo.Query().FirstOrDefaultAsync(u => u.Email.Equals(dto.Email));
            if (user != null && dto.Email.Equals(dto.ConfirmEmail))
            {
                return Reply.Success();
            }
            return Reply.Fail("User not found!");
        }

        public async Task<Reply> RegisterAsync(RegisterDto dto, string uploadPath)
        {
            var repo = unitOfWork.GetRepository<User>();
            var user = await repo.Query().FirstOrDefaultAsync(u => u.Email.Equals(dto.Email) || u.UserName.Equals(dto.UserName));
            if (user != null)
            {
                return Reply.Fail("User already registered!");
            }

            string? avatarUrl = null;

            if (dto.AvatarUrl != null && dto.AvatarUrl.Length > 0)
            {
                string ext = Path.GetExtension(dto.AvatarUrl.FileName);
                if (new string[] { ".jpg", ".png", ".webp" }.Contains(ext))
                {
                    if (!Directory.Exists(uploadPath))
                    {
                        Directory.CreateDirectory(uploadPath);
                    }
                    string uniqueFileName = $"{Guid.NewGuid()}{ext}";
                    var fullFilePath = Path.Combine(uploadPath, uniqueFileName);
                    using (var stream = new FileStream(fullFilePath, FileMode.Create))
                    {
                        await dto.AvatarUrl.CopyToAsync(stream);
                    }
                    avatarUrl = Path.Combine("/", "uploads", uniqueFileName).Replace("\\", "/");
                }
            }

            user = new User
            {
                Email = dto.Email,
                UserName = dto.UserName,
                AvatarUrl = avatarUrl,
                Bio = dto.Bio,
                Name = dto.Name
            };
            await repo.InsertOneAsync(user);
            return await unitOfWork.CommitAsync();
        }
    }
}
