namespace MyFirstBlog.Controllers;

using Microsoft.AspNetCore.Mvc;
using MyFirstBlog.Dtos;
using MyFirstBlog.Services;

[ApiController]
[Route("posts")]

public class PostsController : ControllerBase {
    private IPostService _postService;

    public PostsController(IPostService postService) {
        _postService = postService;
    }

    // Get /posts
    [HttpGet]
    public IEnumerable<PostDto> GetPosts() {
        return _postService.GetPosts();
    }

    // Get /posts/:slug
    [HttpGet("{slug}")]
    public ActionResult<PostDto> GetPost(string slug) {
        var post = _postService.GetPost(slug);

        if (post is null) {
            return NotFound();
        }

        return post;
    }

    // Post /posts
    [HttpPost]
    public IActionResult CreatePost(CreatePostDto request) {
        if (string.IsNullOrWhiteSpace(request?.Title)) {
            return BadRequest(new { errors = new[] { "Title cannot be blank" } });
        }

        var created = _postService.CreatePost(request);

        return StatusCode(StatusCodes.Status201Created, new {
            post = new { title = request.Title, description = request.Description, slug = created.Slug }
        });
    }
}
