using BLL.DTOs;
using DAL.Entities;
using DAL.UnitOfWorks;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Services
{
    public interface IPostService
    {
        IEnumerable<PostListItemDto> GetPosts();
        Task<PostDetailDto?> GetPost(int id);
        Task<Reply> CreatePostAsync(NewPostDto dto);
        Task<Reply> DeletePostAsync(int id);
        Task<EditPostDto?> GetPostForEditAsync(int id);
        Task<Reply> UpdatePostAsync(int id, EditPostDto dto);
    }

    public class PostService : IPostService
    {
        private readonly IUnitOfWork unitOfWork;

        public PostService(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        public async Task<Reply> CreatePostAsync(NewPostDto dto)
        {
            var post = new Post
            {
                Title = dto.Title,
                Content = dto.Content,
                CategoryId = dto.CategoryId,
                AuthorId = dto.AuthorId,
                CoverImageUrl = dto.CoverImageUrl,
                Tags = dto.Tags?.Split(',').Select(t => new Tag { Name = t }).ToList() ?? []
            };
            var repo = unitOfWork.GetRepository<Post>();
            await repo.InsertOneAsync(post);
            return await unitOfWork.CommitAsync();
        }

        public async Task<Reply> DeletePostAsync(int id)
        {
            var repo = unitOfWork.GetRepository<Post>();
            var post = await repo.Query().FirstOrDefaultAsync(x => x.Id == id);
            if (post != null)
            {
                repo.DeleteOne(post);
                return await unitOfWork.CommitAsync();
            }
            return Reply.Fail("Post not found!");
        }

        public Task<PostDetailDto?> GetPost(int id)
        {
            throw new NotImplementedException();
        }

        public Task<EditPostDto?> GetPostForEditAsync(int id)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<PostListItemDto> GetPosts()
        {
            var repo = unitOfWork.GetRepository<Post>();
            var posts = repo.Query()
                            .Include(p => p.Category)
                            .Include(p => p.Author)
                            .Include(p => p.Reactions)
                            .Include(p => p.Tags)
                            .Include(p => p.Comments);

            return posts.Select(x => new PostListItemDto
            {
                Id = x.Id,
                Title = x.Title,
                AuthorId = x.AuthorId,
                AuthorName = x.Author.UserName ?? x.Author.Name ?? x.Author.Email,
                CategoryId = x.CategoryId,
                CategoryName = x.Category.Name,
                CoverImageUrl = x.CoverImageUrl,
                PublishedAt = x.PublishedAt,
                ViewCount = x.ViewCount,
                CommentCount = x.Comments.Count,
                Reactions = x.Reactions.GroupBy(r => r.Type)
                                       .Select(grp => new ReactionDto
                                       {
                                           Type = grp.Key,
                                           Count = grp.Count()
                                       })
                                       ,
                Tags = x.Tags.Select(x => x.Name)
            });
        }

        public Task<Reply> UpdatePostAsync(int id, EditPostDto dto)
        {
            throw new NotImplementedException();
        }
    }
}
