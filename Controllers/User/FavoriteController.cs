    using System.Security.Claims;
    using Boolmify.Dtos.Favorite;
    using Boolmify.Interfaces.USerService;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    namespace Boolmify.Controllers.User;
    [ApiController]
    [Route("api/user/[controller]")]
    [Authorize(Roles ="Admin,User")]
    
    public class FavoriteController:ControllerBase
    {
        private readonly IFavoriteService _favoriteService;

        public FavoriteController(IFavoriteService favoriteService)
        {
            _favoriteService = favoriteService;
        }
        
        private int GetUserId() =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [HttpPost("toggle/{ProductId}")]
        public async Task<IActionResult> ToggleFavorite([FromRoute] int ProductId)
        {
            var userId = GetUserId();
            
            var resualt = await _favoriteService.ToggleFavoriteAsync(userId, ProductId);
            if (!resualt) return BadRequest("Operation failed");
            return Ok(new {message = "Favorite status updated successfully"});
            
        }

        [HttpGet("IsFavorite/{ProductId}")]
        public async Task<IActionResult> IsFavorite([FromRoute] int ProductId)
        {
            var userId = GetUserId();
            var isFavorite = await _favoriteService.IsFavoriteAsync(userId, ProductId);
            return Ok(new {ProductId , isFavorite});
        }

        [HttpGet("MyFavorites")]
        public async Task<ActionResult<IEnumerable<FavoriteDto>>> MyFavorites()
        {
            var userId = GetUserId();
            var favorites = await _favoriteService.GetFavoritesAsync(userId);
            return Ok(favorites);
        }
    }