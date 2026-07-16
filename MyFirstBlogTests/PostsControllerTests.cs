using System.Collections.Generic;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using MyFirstBlog.Controllers;
using MyFirstBlog.Dtos;
using MyFirstBlog.Services;
using NUnit.Framework;

namespace MyFirstBlogTests
{
    public class PostsControllerTests
    {
        private class FakePostService : IPostService
        {
            public IEnumerable<PostDto> GetPosts() => new List<PostDto>();

            public PostDto GetPost(string slug) => null;

            public PostDto CreatePost(CreatePostDto dto) => new PostDto
            {
                Title = dto.Title,
                Slug = "some-title",
                Body = dto.Description
            };
        }

        private PostsController _controller;

        [SetUp]
        public void Setup()
        {
            _controller = new PostsController(new FakePostService());
        }

        [Test]
        public void CreatePost_WithValidTitleAndDescription_Returns201WithPost()
        {
            var request = new CreatePostDto { Title = "some title", Description = "some content" };

            var result = _controller.CreatePost(request) as ObjectResult;

            Assert.That(result, Is.Not.Null);
            Assert.That(result.StatusCode, Is.EqualTo(201));

            var json = JsonSerializer.Serialize(result.Value);
            using var doc = JsonDocument.Parse(json);
            var post = doc.RootElement.GetProperty("post");
            Assert.That(post.GetProperty("title").GetString(), Is.EqualTo("some title"));
            Assert.That(post.GetProperty("description").GetString(), Is.EqualTo("some content"));
            Assert.That(post.GetProperty("slug").GetString(), Is.EqualTo("some-title"));
        }

        [Test]
        public void CreatePost_WithBlankTitle_Returns400WithErrors()
        {
            var request = new CreatePostDto { Title = "", Description = "some content" };

            var result = _controller.CreatePost(request) as ObjectResult;

            Assert.That(result, Is.Not.Null);
            Assert.That(result.StatusCode, Is.EqualTo(400));

            var json = JsonSerializer.Serialize(result.Value);
            using var doc = JsonDocument.Parse(json);
            var errors = doc.RootElement.GetProperty("errors");
            Assert.That(errors[0].GetString(), Is.EqualTo("Title cannot be blank"));
        }

        [Test]
        public void CreatePost_WithWhitespaceTitle_Returns400WithErrors()
        {
            var request = new CreatePostDto { Title = "   ", Description = "some content" };

            var result = _controller.CreatePost(request) as ObjectResult;

            Assert.That(result, Is.Not.Null);
            Assert.That(result.StatusCode, Is.EqualTo(400));
        }
    }
}
